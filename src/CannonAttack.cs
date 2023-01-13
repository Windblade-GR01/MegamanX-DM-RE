using System.Linq;

namespace MMXOnline;

public class CannonAttack : CharState
{
	public CannonAttack()
		: base("idle_shoot", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		if (wasVileHovering && character.isShootingLongshotGizmo) {
			character.vileHoverTime += Global.spf / 6;
		}
		if (!character.isShootingLongshotGizmo)
		{
			if (character.grounded) {
				groundCodeWithMove();
			}
			if (character.sprite.isAnimOver()) {
				character.changeToIdleOrFall();
			}
		}
	}

	public static void shootLogic(Character character)
	{
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			Point shootVel = character.getVileShootVel(aimable: true);
			Point poi = character.sprite.getCurrentFrame().POIs[0];
			if (character.sprite.name == "vilemk2_grab")
			{
				poi.x -= 5f;
				poi.y += 5f;
			}
			poi.x *= character.xDir;
			Player player = character.player;
			Point muzzlePos = character.pos.add(poi);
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
			new Anim(muzzlePos, muzzleSprite, character.getShootXDir(), player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer: true, character).angle = new Point(shootVel.x, (float)character.getShootXDir() * shootVel.y).angle;
			new VileCannonProj(player.weapons.FirstOrDefault((Weapon w) => w is VileCannon) as VileCannon, muzzlePos, character.getShootXDir(), character.longshotGizmoCount, player, player.getNextActorNetId(), shootVel, rpc: true);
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
			sprite = "hover";
			defaultSprite = sprite;
			character.changeSpriteFromName("hover", resetFrame: true);
			character.useGravity = false;
			character.vel.y = 0;
			wasHover = true;
		}
		base.onEnter(oldState);
		if (wasHover) {
			wasVileHovering = true;
		}
		shootLogic(character);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.isShootingLongshotGizmo = false;
		character.useGravity = true;
	}
}
