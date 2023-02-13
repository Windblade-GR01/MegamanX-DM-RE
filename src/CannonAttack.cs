using System.Linq;

namespace MMXOnline;

public class CannonAttack : CharState
{
	private bool isGizmo;

	public CannonAttack(bool isGizmo, bool grounded)
		: base(getSprite(isGizmo, grounded), "", "", "")
	{
		this.isGizmo = isGizmo;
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
		if (!character.isShootingLongshotGizmo && character.sprite.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}

	public static void shootLogic(Character character)
	{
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
			new VileCannonProj(player.weapons.FirstOrDefault((Weapon w) => w is VileCannon) as VileCannon, shootPos, character.getShootXDir(), character.longshotGizmoCount, player, player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		shootLogic(character);
		character.useGravity = false;
		character.stopMoving();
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
