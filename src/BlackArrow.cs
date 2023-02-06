using System.Collections.Generic;

namespace MMXOnline;

public class BlackArrow : AxlWeapon
{
	public BlackArrow(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "blackArrow", "blackArrow", "blackArrow", "blackArrow" };
		rateOfFire = 0.4f;
		altFireCooldown = 0.8f;
		index = 132;
		weaponBarBaseIndex = 33;
		weaponSlotIndex = 53;
		killFeedIndex = 68;
		sprite = "axl_arm_blackarrow";
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 3)
		{
			if (altFire == 1)
			{
				return 6f;
			}
			return 4f;
		}
		return 2f;
	}

	public override float whiteAxlFireRateMod()
	{
		return 1f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (player.ownedByLocalPlayer)
		{
			Point bulletDir = Point.createFromAngle(angle);
			if (chargeLevel < 3)
			{
				new BlackArrowProj(weapon, bulletPos, player, bulletDir, 0, netId, rpc: true);
			}
			else if (altFire == 0)
			{
				new WindCutterProj(weapon, bulletPos, player, bulletDir, netId, rpc: true);
			}
			else
			{
				shootTime = altShootTime;
				new BlackArrowProj(weapon, bulletPos, player, bulletDir, 1, netId, rpc: true);
				new BlackArrowProj(weapon, bulletPos, player, Point.createFromAngle(angle - 30f), 1, player.getNextActorNetId(), rpc: true);
				new BlackArrowProj(weapon, bulletPos, player, Point.createFromAngle(angle + 30f), 1, player.getNextActorNetId(), rpc: true);
			}
			if (player.character != null)
			{
				RPC.playSound.sendRpc(shootSounds[0], player.character.netId);
			}
		}
	}
	public override float whiteAxlAmmoMod()
	{
		return 0.5f;
	}
}
