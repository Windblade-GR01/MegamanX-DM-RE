namespace MMXOnline;

public class LadderClimb : CharState
{
	public Ladder ladder;

	public float snapX;

	public float? incY;

	public LadderClimb(Ladder ladder, float snapX, float? incY = null)
		: base("ladder_climb", "ladder_shoot", "ladder_attack", "ladder_start")
	{
		this.ladder = ladder;
		this.snapX = MathF.Round(snapX);
		this.incY = incY;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.changePos(new Point(snapX, character.pos.y));
		if (incY.HasValue)
		{
			character.incPos(new Point(0f, incY.Value));
		}
		if (character.player == Global.level.mainPlayer)
		{
			Global.level.lerpCamTime = 0.25f;
		}
		character.stopMoving();
		character.useGravity = false;
		character.dashedInAir = 0;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.frameSpeed = 1f;
		character.useGravity = true;
	}

	public override void update()
	{
		base.update();
		character.changePos(new Point(snapX, character.pos.y));
		character.xPushVel = 0f;
		character.vel.x = 0f;
		character.vel.y = 0f;
		if (inTransition())
		{
			return;
		}
		if (base.player.isVile && character.vileLadderShootCooldown == 0f)
		{
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		if (character.isAttacking() || character.isSigmaShooting())
		{
			character.frameSpeed = 1f;
		}
		else
		{
			character.frameSpeed = 0f;
		}
		if (character.canClimbLadder())
		{
			if (base.player.input.isHeld("up", base.player))
			{
				character.move(new Point(0f, -75f));
				character.frameSpeed = 1f;
			}
			else if (base.player.input.isHeld("down", base.player))
			{
				character.move(new Point(0f, 75f));
				character.frameSpeed = 1f;
			}
		}
		float ladderTop = ladder.collider.shape.getRect().y1;
		float yDist = character.physicsCollider.shape.getRect().y2 - ladderTop;
		if (!ladder.collider.isCollidingWith(character.physicsCollider) || MathF.Abs(yDist) < 12f)
		{
			if (base.player.input.isHeld("up", base.player))
			{
				float targetY = ladderTop - 1f;
				if (Global.level.checkCollisionActor(character, 0f, targetY - character.pos.y) == null && MathF.Abs(targetY - character.pos.y) < 20f)
				{
					character.changeState(new LadderEnd(targetY));
				}
			}
			else
			{
				character.changeState(new Fall());
			}
		}
		else if (!base.player.isAI && base.player.input.isPressed("jump", base.player) && !character.isAttacking())
		{
			dropFromLadder();
		}
		if (character.grounded)
		{
			character.changeState(new Idle());
		}
	}

	public void dropFromLadder()
	{
		character.changeState(new Fall());
	}
}
