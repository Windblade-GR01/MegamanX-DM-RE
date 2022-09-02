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
		if (!character.isShootingLongshotGizmo)
		{
			groundCodeWithMove();
			if (character.sprite.isAnimOver())
			{
				character.changeState(new Idle(), forceChange: true);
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
		base.onEnter(oldState);
		shootLogic(character);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.isShootingLongshotGizmo = false;
	}
}
