using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Hyouretsuzan : CharState
{
	public Weapon weapon;

	public bool canFreeze;

	public HyouretsuzanType type => (HyouretsuzanType)weapon.type;

	public Hyouretsuzan(Weapon weapon)
		: base(getSpriteName(weapon.type) + "_fall", "", "", getSpriteName(weapon.type) + "_start")
	{
		this.weapon = weapon;
	}

	public static string getSpriteName(int type)
	{
		return type switch
		{
			0 => "hyouretsuzan", 
			1 => "rakukojin", 
			_ => "quakeblazer", 
		};
	}

	public override void update()
	{
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (isUnderwaterQuakeBlazer() && !sprite.EndsWith("_water"))
		{
			transitionSprite = transitionSprite ?? "";
			sprite += "_water";
			defaultSprite += "_water";
			character.changeSpriteFromName(sprite, resetFrame: false);
		}
		base.update();
		airCode();

		float moveSpeed = character.getRunSpeed();
		if (type == HyouretsuzanType.Rakukojin) {
			moveSpeed *= 0.3f;
		}

		if (type != HyouretsuzanType.DropKick)
		{
			if (base.player.input.isHeld("left", base.player))
			{
				character.xDir = -1;
				character.move(new Point(-moveSpeed, 0f));
			}
			else if (base.player.input.isHeld("right", base.player))
			{
				character.xDir = 1;
				character.move(new Point(moveSpeed, 0f));
			}
		}
	}

	public bool isUnderwaterQuakeBlazer()
	{
		if (character.isUnderwater())
		{
			return type == HyouretsuzanType.QuakeBlazer;
		}
		return false;
	}

	public void quakeBlazerExplode(bool hitGround)
	{
		if (!character.ownedByLocalPlayer || isUnderwaterQuakeBlazer())
		{
			return;
		}
		if (!character.sprite.name.Contains("_start") || character.frameIndex > 0)
		{
			character.playSound("circleBlazeExplosion", forcePlay: false, sendRpc: true);
			new QuakeBlazerExplosionProj(weapon, character.pos.addxy(10 * character.xDir, -10f), character.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (!hitGround)
		{
			if (base.player.input.isHeld("jump", base.player) && character.quakeBlazerBounces < 1)
			{
				character.vel.y = -300f;
				character.quakeBlazerBounces++;
			}
			character.changeState(new Fall(), forceChange: true);
		}
		weapon.shootTime = weapon.rateOfFire;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (type == HyouretsuzanType.Rakukojin) {
			character.deltaPos.y = 0;
			character.prevPos.y = 0;
			character.vel.y = 0f;
		}
		if (character.vel.y < 0f)
		{
			character.vel.y = 0f;
		}
		if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null)
		{
			canFreeze = true;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
