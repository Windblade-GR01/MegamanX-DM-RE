using System.Collections.Generic;

namespace MMXOnline;

public class PlasmaGun : AxlWeapon
{
	public PlasmaGun(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "plasmaGun", "plasmaGun", "plasmaGun", "plasmaGun" };
		rateOfFire = 0.75f;
		altFireCooldown = 3f;
		index = 135;
		weaponBarBaseIndex = 36;
		weaponSlotIndex = 56;
		killFeedIndex = 71;
		sprite = "axl_arm_plasmagun";
		if (altFire == 1)
		{
			altFireCooldown = 0.1f;
			shootSounds[3] = "";
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel >= 3)
		{
			if (altFire == 0)
			{
				return 4.5f;
			}
			return 0.375f;
		}
		return 3;
	}

	public override float whiteAxlFireRateMod()
	{
		return 1.25f;
	}
	public override float whiteAxlAmmoMod()
	{
		return 0.5f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (player.ownedByLocalPlayer)
		{
			Point bulletDir = Point.createFromAngle(angle);
			if (chargeLevel < 3)
			{
				new Anim(bulletPos, "plasmagun_effect", 1, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true)
				{
					angle = angle,
					host = player.character
				};
				new PlasmaGunProj(weapon, bulletPos, xDir, player, bulletDir, netId, sendRpc: true);
				RPC.playSound.sendRpc(shootSounds[0], player.character?.netId);
			}
			else if (altFire == 0)
			{
				new VoltTornadoProj(weapon, player.character.pos, xDir, player, netId, sendRpc: true);
				RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
				shootTime = 0;
			}
			else if (player.character.plasmaGunAltProj == null)
			{
				player.character.plasmaGunAltProj = new PlasmaGunAltProj(weapon, bulletPos, cursorPos, 1, player, netId, sendRpc: true);
			}
		}
	}
}
