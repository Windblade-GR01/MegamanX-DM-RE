namespace MMXOnline;

public class WallKick : CharState
{
	public int kickDir;

	public float kickSpeed;

	public WallKick(int kickDir)
		: base("wall_kick", "wall_kick_shoot")
	{
		enterSound = "wallkick";
		this.kickDir = kickDir;
		kickSpeed = kickDir * 150;
		accuracy = 5;
	}

	public override void update()
	{
		base.update();
		if (kickSpeed != 0f)
		{
			kickSpeed = Helpers.toZero(kickSpeed, 800f * Global.spf, kickDir);
			bool stopMove = false;
			if (base.player.input.isHeld("left", base.player) && !base.player.input.isHeld("right", base.player) && kickSpeed < 0f)
			{
				stopMove = true;
			}
			if (base.player.input.isHeld("right", base.player) && !base.player.input.isHeld("left", base.player) && kickSpeed > 0f)
			{
				stopMove = true;
			}
			if (!stopMove)
			{
				character.move(new Point(kickSpeed, 0f));
			}
		}
		airCode();
		if (!character.reversedGravity && character.vel.y > 0f || character.reversedGravity && character.vel.y < 0f)
		{
			character.changeState(new Fall());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		Point wallSparkPoint = character.pos.addxy(12 * character.xDir, 0f);
		Rect rect = new Rect(wallSparkPoint.addxy(-2f, -2f), wallSparkPoint.addxy(2f, 2f));
		if (Global.level.checkCollisionShape(rect.getShape(), null) != null)
		{
			new Anim(wallSparkPoint, "wall_sparks", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
		character.wallKickCooldown = 0.35f;
		if (character.isDashing)
		{
			kickSpeed *= 1.25f;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
