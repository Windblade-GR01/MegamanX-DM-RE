namespace MMXOnline;

public class WallSlide : CharState
{
	public int wallDir;

	public float dustTime;

	public Wall wall;

	public WallSlide(int wallDir, Wall wall)
		: base("wall_slide", "wall_slide_shoot", "wall_slide_attack")
	{
		enterSound = "wallslide";
		this.wallDir = wallDir;
		this.wall = wall;
		accuracy = 2;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.dashedInAir = 0;
		character.quakeBlazerBounces = 0;
		if (base.player.isAI)
		{
			character.ai.jumpTime = 0f;
		}
	}

	public override void update()
	{
		base.update();
		if (character.grounded)
		{
			character.changeState(new Idle());
			return;
		}
		if (base.player.input.isPressed("jump", base.player))
		{
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
			character.vel.y = 0f - character.getJumpPower();
			character.changeState(new WallKick(wallDir * -1));
			return;
		}
		if (base.player.isSigma && base.player.input.isPressed("special1", base.player) && character.flag == null)
		{
			int yDir = (base.player.input.isHeld("down", base.player) ? 1 : (-1));
			character.changeState(new SigmaWallDashState(yDir, fromGround: false), forceChange: true);
			return;
		}
		character.useGravity = false;
		character.vel.y = 0f;
		if ((double)stateTime > 0.15)
		{
			if (character.strikeChainProj == null)
			{
				bool num = ((wallDir == -1) ? base.player.input.isHeld("left", base.player) : base.player.input.isHeld("right", base.player));
				Wall hitWall = getHitWall(character, wallDir, 0f)?.gameObject as Wall;
				if (!num || hitWall == null || !hitWall.collider.isClimbable)
				{
					base.player.character.changeState(new Fall());
				}
			}
			character.move(new Point(0f, 100f * character.getYMod()));
		}
		dustTime += Global.spf;
		if ((double)stateTime > 0.2 && (double)dustTime > 0.1)
		{
			dustTime = 0f;
			Point animPoint = character.pos.addxy(12 * character.xDir, 0f);
			Rect rect = new Rect(animPoint.addxy(-3f, -3f), animPoint.addxy(3f, 3f));
			if (Global.level.checkCollisionShape(rect.getShape(), null) != null)
			{
				new Anim(animPoint, "dust", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			}
		}
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		base.onExit(newState);
	}
}
