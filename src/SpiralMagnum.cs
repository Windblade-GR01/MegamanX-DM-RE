using System.Collections.Generic;

namespace MMXOnline;

public class SpiralMagnum : AxlWeapon
{
	public SpiralMagnum(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "spiralMagnum", "spiralMagnum", "spiralMagnum", "sniperMissile" };
		rateOfFire = 0.75f;
		altFireCooldown = 2f;
		index = 131;
		weaponBarBaseIndex = 34;
		weaponSlotIndex = 54;
		killFeedIndex = 69;
		sprite = "axl_arm_spiralmagnum2";
		flashSprite = "axl_pistol_flash";
		chargedFlashSprite = "axl_pistol_flash";
		if (altFire == 1)
		{
			sprite = "axl_arm_spiralmagnum";
			altFireCooldown = 1f;
			shootSounds[1] = "spiralMagnum";
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 3 && altFire == 0)
		{
			return 8f;
		}
		return 4f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (!player.ownedByLocalPlayer || player.character == null)
		{
			return;
		}
		Point bulletDir = Point.createFromAngle(angle);
		Projectile bullet = null;
		Point origPos = bulletPos;
		if (chargeLevel == 3 && altFire == 0)
		{
			player.character.sniperMissileProj = new SniperMissileProj(weapon, bulletPos, player, bulletDir, netId, rpc: true);
			RPC.playSound.sendRpc(shootSounds[3], player.character.netId);
			return;
		}
		new SpiralMagnumShell(bulletPos.add(player.character.getAxlBulletDir().times(-20f)), -player.character.xDir, player.getNextActorNetId(), sendRpc: true);
		if (!player.character.isZooming())
		{
			bullet = new SpiralMagnumProj(weapon, bulletPos, 0f, 0, player, bulletDir, target, headshotTarget, netId);
		}
		else
		{
			float jumpDist = 0f;
			if (headshotTarget != null || target != null)
			{
				bulletPos = player.axlGenericCursorWorldPos;
				jumpDist = bulletPos.distanceTo(bulletPos);
			}
			bullet = new SpiralMagnumProj(weapon, bulletPos, jumpDist, 1, player, bulletDir, target, headshotTarget, netId);
			new AssassinBulletTrailAnim(origPos, bullet);
			player.character.zoomCharge = 0f;
			ammo = maxAmmo;
		}
		RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, origPos, xDir, angle);
	}
}
