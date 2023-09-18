using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class AssassinBullet : AxlWeapon
{
	public AssassinBullet()
		: base(0)
	{
		sprite = "axl_arm_pistol";
		flashSprite = "axl_pistol_flash_charged";
		chargedFlashSprite = "axl_pistol_flash_charged";
		shootSounds = new List<string> { "assassinate", "assassinate", "assassinate", "assassinate" };
		index = 130;
		weaponBarBaseIndex = 28;
		weaponBarIndex = 28;
		weaponSlotIndex = 47;
		killFeedIndex = 61;
		isRealWeapon = false;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return 0f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (player.assassinHitPos == null)
		{
			player.assassinHitPos = player.character.getFirstHitPos(150f);
		}
		AssassinBulletProj bullet = new AssassinBulletProj(weapon, bulletPos, player.assassinHitPos.hitPos, xDir, player, target, headshotTarget, netId);
		bullet.applyDamage(player.assassinHitPos.hitGos.ElementAtOrDefault(0), player.assassinHitPos.isHeadshot);
		if (player.ownedByLocalPlayer)
		{
			new AssassinBulletTrailAnim(bulletPos, bullet);
			RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, xDir, angle);
		}
	}
}
