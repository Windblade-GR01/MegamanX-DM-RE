using System.Collections.Generic;

namespace MMXOnline;

public class FlameBurner : AxlWeapon
{
	public FlameBurner(int altFire)
		: base(altFire)
	{ 
		shootSounds = new List<string> { "flameBurner", "flameBurner", "flameBurner", "circleBlaze" };
		rateOfFire = 0.075f;
		altFireCooldown = 1.5f;
		index = 137;
		weaponBarBaseIndex = 38;
		weaponSlotIndex = 58;
		killFeedIndex = 73;
		sprite = "axl_arm_flameburner";
		if (altFire == 1)
		{
			shootSounds[3] = "flameBurner2";
			altFireCooldown = 1f;
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel >= 3)
		{
			if (altFire == 0)
			{
				return 6;
			}
			return 3;
		}
		return 0.375f;
	}
    public override float whiteAxlAmmoMod()
	{
		return 0.5f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (!player.ownedByLocalPlayer)
		{
			return;
		}
		Point bulletDir = Point.createFromAngle(angle);
		if (chargeLevel < 3)
		{
			if (player != null && player.character?.isUnderwater() == false)
			{
				new FlameBurnerProj(weapon, bulletPos, xDir, player, bulletDir, netId, sendRpc: true);
				//new FlameBurnerProj(weapon, bulletPos.add(bulletDir.times(5f)), xDir, player, Point.createFromAngle(angle + (float)Helpers.randomRange(-10, 10)), player.getNextActorNetId(), sendRpc: true);
				//new FlameBurnerProj(weapon, bulletPos.add(bulletDir.times(10f)), xDir, player, Point.createFromAngle(angle + (float)Helpers.randomRange(-10, 10)), player.getNextActorNetId(), sendRpc: true);
			}
			RPC.playSound.sendRpc(shootSounds[0], player.character?.netId);
		}
		else if (altFire == 0)
		{
			new CircleBlazeProj(weapon, bulletPos, xDir, player, bulletDir, netId, sendRpc: true);
			RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
		}
		else
		{
			new FlameBurnerAltProj(weapon, bulletPos, xDir, player, bulletDir, netId, sendRpc: true);
			RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
		}
	}
}
