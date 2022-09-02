using System;

namespace MMXOnline;

public class Pickup : Actor
{
	public float healAmount;

	public PickupType pickupType;

	public Pickup(Point pos, string sprite, ushort? netId, bool ownedByLocalPlayer)
		: base(sprite, pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		base.collider.wallOnly = true;
		base.collider.isTrigger = false;
	}

	public override void update()
	{
		base.update();
		int leeway = 500;
		if ((ownedByLocalPlayer && pos.x > (float)(Global.level.width + leeway)) || pos.x < (float)(-leeway) || pos.y > (float)(Global.level.height + leeway) || pos.y < (float)(-leeway))
		{
			destroySelf();
		}
	}

	public void spawnPickupRpc(PickupTypeRpc pickupTypeRpc)
	{
		if (ownedByLocalPlayer && netId.HasValue)
		{
			byte[] xBytes = BitConverter.GetBytes(pos.x);
			byte[] yBytes = BitConverter.GetBytes(pos.y);
			byte[] netProjIdByte = BitConverter.GetBytes(netId.Value);
			Global.serverClient?.rpc(RPC.spawnPickup, (byte)pickupTypeRpc, xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], netProjIdByte[0], netProjIdByte[1]);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is Character)
		{
			Character chr = other.gameObject as Character;
			if (!chr.ownedByLocalPlayer)
			{
				return;
			}
			if (pickupType == PickupType.Health)
			{
				if (!(chr.player.health >= chr.player.maxHealth) || chr.player.hasSubtankCapacity())
				{
					chr.addHealth(healAmount);
					destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
				}
			}
			else if (pickupType == PickupType.Ammo && (chr.player.isZero || chr.player.isVile || (chr.player.weapon != null && !(chr.player.weapon.ammo >= chr.player.weapon.maxAmmo))) && (!chr.player.isVile || !(chr.player.vileAmmo >= chr.player.vileMaxAmmo)))
			{
				chr.addAmmo(healAmount);
				destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
			}
		}
		else if (other.gameObject is RideArmor)
		{
			RideArmor rideArmor = other.gameObject as RideArmor;
			if (!rideArmor.ownedByLocalPlayer || rideArmor.character == null)
			{
				return;
			}
			if (pickupType == PickupType.Health)
			{
				if (rideArmor.health >= rideArmor.maxHealth)
				{
					if (rideArmor.character != null && rideArmor.character.player.health >= rideArmor.character.player.maxHealth)
					{
						return;
					}
					rideArmor.character.addHealth(healAmount);
				}
				else
				{
					rideArmor.addHealth(healAmount);
				}
				destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
			}
			else
			{
				_ = pickupType;
				_ = 1;
			}
		}
		else if (other.gameObject is Maverick maverick && maverick.ownedByLocalPlayer && pickupType == PickupType.Health && (maverick.health < maverick.maxHealth || maverick.netOwner.hasSubtankCapacity()))
		{
			maverick.addHealth(healAmount, fillSubtank: true);
			destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
		}
	}
}
