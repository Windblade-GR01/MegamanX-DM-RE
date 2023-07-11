using System.Collections.Generic;

namespace MMXOnline;

public class BoundBlaster : AxlWeapon
{
	public List<BoundBlasterProj> lemons = new();

	public BoundBlaster(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "boundBlaster", "boundBlaster", "boundBlaster", "movingWheel" };
		rateOfFire = 0.15f;
		index = 134;
		weaponBarBaseIndex = 35;
		weaponSlotIndex = 55;
		killFeedIndex = 70;
		sprite = "axl_arm_boundblaster";
		flashSprite = "axl_pistol_flash";
		chargedFlashSprite = "axl_pistol_flash_charged";
		altFireCooldown = 2f;
		if (altFire == 1)
		{
			shootSounds[3] = "boundBlaster";
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel > 0) {
			if (altFire == 0) {
				return 6;
			} else {
				return 3;
			}
		}
		return 0.75f;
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
		if (Global.level.checkCollisionPoint(bulletPos, new List<GameObject>())?.gameObject is Wall wall && player.character != null)
		{
			float distToCenter = bulletPos.distanceTo(player.character.getCenterPos());
			Point rayOrigin = bulletPos.add(bulletDir.times(0f - distToCenter));
			Point rayDir = bulletDir.times(distToCenter + 3f);
			Point? intersectPoint = wall.collider.shape.getIntersectPoint(rayOrigin, rayDir);
			if (intersectPoint.HasValue)
			{
				bulletPos = intersectPoint.Value.add(bulletDir.times(-3f));
			}
		}
		if (chargeLevel < 3)
		{
			var proj = new BoundBlasterProj(weapon, bulletPos, xDir, player, bulletDir, netId, rpc: true);
			lemons.Add(proj);
			RPC.playSound.sendRpc(shootSounds[0], player.character?.netId);
		}
		else if (altFire == 0)
		{
			new MovingWheelProj(weapon, bulletPos, (bulletDir.x > 0f) ? 1 : (-1), player, netId, rpc: true);
			RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
		}
		else
		{
			new BoundBlasterAltProj(weapon, bulletPos, xDir, player, bulletDir, netId, rpc: true);
			RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
		}
	}

	public bool projNumCheck(bool isDarkness) {
		if (lemons.Count == 0) {
			return true;
		}
		for (int i = lemons.Count - 1; i >= 0; i--) {
			if (lemons[i].destroyed || lemons[i].time > 0.8f || lemons[i].bounces >= 6) {
				lemons.RemoveAt(i);
			}
		}
		if (lemons.Count < 3 || isDarkness && lemons.Count < 6) {
			return true;
		}
		return false;
	}
}
