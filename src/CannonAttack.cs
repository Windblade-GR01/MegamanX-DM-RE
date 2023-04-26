using System.Linq;

namespace MMXOnline;

public class CannonAttack : CharState 
{
	private bool isGizmo;

	public VileCannon weapon;

	public CannonAttack(VileCannon weapon, bool isGizmo, bool grounded)
		: base(getSprite(isGizmo, grounded), "", "", "")
	{
		this.weapon = weapon;
		this.isGizmo = isGizmo;
		isVileAttack = true;
	}

	public static string getSprite(bool isGizmo, bool grounded)
	{
		if (isGizmo)
		{
			if (!grounded)
			{
				return "cannon_gizmo_air";
			}
			return "idle_gizmo";
		}
		if (!grounded)
		{
			return "cannon_air";
		}
		return "idle_shoot";
	}

	public override void update()
	{
		base.update();
		if (wasVileHovering && character.isShootingLongshotGizmo) {
			character.vileHoverTime += Global.spf / 6;
		}
		if (!character.isShootingLongshotGizmo) {
			if (character.grounded) {
				//groundCode();
				if (sprite == "cannon_air") {
					sprite = "idle_shoot";
					character.changeSpriteFromName(sprite, resetFrame: false);
					character.playSound("land", forcePlay: false, sendRpc: true);
				}
				else if (sprite == "cannon_gizmo_air") {
					sprite = "idle_gizmo";
					character.changeSpriteFromName(sprite, resetFrame: false);
					character.playSound("land", forcePlay: false, sendRpc: true);
				}
			} else {
				airChecks();
				if (!wasVileHovering) {
					wallClimbCheck();
					airMove();
				}
			}
			if (stateTime > VileWeaponData.shootTime) {
				character.changeToIdleOrFall();
			}
		} else {
			airChecks();
			character.usedAmmoLastFrame = true;
			if (weapon.shootTime <= 0) {
				shootLogic(character, weapon);
				character.longshotGizmoCount++;
				player.vileAmmo -= weapon.vileAmmoUsage;
				if (player.vileAmmo < 0f) {
					player.vileAmmo = 0f;
				}
				if (character.longshotGizmoCount >= 5 || player.vileAmmo <= weapon.vileAmmoUsage) {
					character.longshotGizmoCount = 0;
					character.isShootingLongshotGizmo = false;
				} else {
					weapon.shootTime = weapon.gizmoFireRate;
				}
			}
		}
	}

	public static void shootLogic(Character character, VileCannon weapon) {
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			Point shootVel = character.getVileShootVel(aimable: true);
			Player player = character.player;
			character.playSound("frontrunner", forcePlay: false, sendRpc: true);
			string muzzleSprite = "cannon_muzzle";
			if (player.cannonWeapon.type == 1)
			{
				muzzleSprite += "_fb";
			}
			if (player.cannonWeapon.type == 2)
			{
				muzzleSprite += "_lg";
			}
			Point shootPos = character.setCannonAim(new Point(shootVel.x, shootVel.y));
			if (character.sprite.name.EndsWith("_grab"))
			{
				shootPos = character.getFirstPOIOrDefault("s");
			}
			new Anim(shootPos, muzzleSprite, character.getShootXDir(), player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer: true, character).angle = new Point(shootVel.x, (float)character.getShootXDir() * shootVel.y).angle;
			new VileCannonProj(weapon, shootPos, character.getShootXDir(), character.longshotGizmoCount, player, player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		bool wasHover = false;
		if (!character.grounded && character.isVileMK5 &&
			(oldState is VileHover || oldState is AirDash || (
				oldState.wasVileHovering && oldState is not Fall && oldState is not Jump
			))
		) {
			character.useGravity = false;
			character.vel.y = 0;
			wasHover = true;
		}
		base.onEnter(oldState);
		if (wasHover) {
			wasVileHovering = true;
		}
		shootLogic(character, weapon);

		if (character.isShootingLongshotGizmo) {
			character.useGravity = false;
			character.stopMovingWeak();
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.isShootingLongshotGizmo = false;
		character.useGravity = true;
		if (isGizmo)
		{
			character.gizmoCooldown = 0.5f;
		}
	}
}
