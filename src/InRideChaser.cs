using System.Linq;

namespace MMXOnline;

public class InRideChaser : CharState
{
	public InRideChaser(string transitionSprite = "")
		: base("rc_idle", "", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (Global.level.isRace())
		{
			if (base.player.input.isHeld("weaponleft", base.player))
			{
				character.camOffsetX -= Global.spf * 150f;
				character.camOffsetX = MathF.Round(character.camOffsetX);
				if (character.camOffsetX < -100f)
				{
					character.camOffsetX = -100f;
				}
			}
			else if (base.player.input.isHeld("weaponright", base.player))
			{
				character.camOffsetX += Global.spf * 150f;
				character.camOffsetX = MathF.Round(character.camOffsetX);
				if (character.camOffsetX > 100f)
				{
					character.camOffsetX = 100f;
				}
			}
		}
		if (character.rideChaser == null || character.rideChaser.destroyed)
		{
			if (Global.level.isRace())
			{
				character.applyDamage(null, null, 2000f, null);
			}
			else
			{
				character.changeToIdleOrFall();
			}
			return;
		}
		if (!Global.level.isRace() && character.player.input.isHeld("up", base.player) && character.player.input.isPressed("jump", base.player) && !character.rideChaser.isTurning)
		{
			character.vel.y = 0f - character.getJumpPower();
			character.incPos(new Point(0f, -5f));
			character.changeState(new Jump(), forceChange: true);
		}
		if (Global.level.gameMode.isOver)
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.stopMoving();
		character.useGravity = false;
		character.setGlobalColliderTrigger(boolValue: true);
		if (base.player.weapons.FirstOrDefault((Weapon m) => m is MechMenuWeapon) is MechMenuWeapon mechWeapon)
		{
			mechWeapon.isMenuOpened = false;
		}
		character.rideChaser.setzIndex(character.zIndex - 1);
		if (character.isCharging())
		{
			character.stopCharge();
		}
	}

	public override void onExit(CharState newState)
	{
		character.rideChaser = null;
		character.useGravity = true;
		character.setGlobalColliderTrigger(boolValue: false);
		base.onExit(newState);
	}
}
