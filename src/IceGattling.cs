using System.Collections.Generic;

namespace MMXOnline;

public class IceGattling : AxlWeapon
{
	public IceGattling(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "iceGattling", "iceGattling", "iceGattling", "gaeaShield" };
		rateOfFire = 0.1f;
		index = 136;
		weaponBarBaseIndex = 37;
		weaponSlotIndex = 57; 
		killFeedIndex = 72;
		sprite = "axl_arm_icegattling";
		flashSprite = "axl_pistol_flash"/*"icegattling_flash"*/;
		chargedFlashSprite = "axl_pistol_flash";

	}
	public override float whiteAxlAmmoMod()
	{
		return 0.5f;
	}
	public override float whiteAxlFireRateMod()
	{
		return 2f;
	}
	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel >= 3)
		{
			return 1.5f;
		}
		return 0.375f;
	}
	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (player.ownedByLocalPlayer)
		{
			Point bulletDir = Point.createFromAngle(angle);
			Projectile bullet = null;
			switch (chargeLevel)
			{
			case 4:
				player.character.gaeaShield = new GaeaShieldProj(weapon, bulletPos, xDir, player, netId, rpc: true);
				RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
				break;
			default:
				bullet = new IceGattlingProj(weapon, bulletPos, xDir, player, bulletDir, netId);
				RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, xDir, angle);
				break;
			}
		}
	}
}
