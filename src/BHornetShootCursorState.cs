namespace MMXOnline;

public class BHornetShootCursorState : MaverickState
{
	private bool shotOnce;

	public BHornetShootCursorState(bool isGrounded) : base(isGrounded ? "attack" : "fly_attack", "") {
		superArmor = true;
		landSprite = "attack";
		jumpSprite = "fly_attack";
		landJumpFrameReset = false;
	}

	public override void update()
	{
		base.update();
		if (!wasFlying) {
			airMove();
			attackJump();
		}
		if (maverick.grounded && maverick.sprite.name.EndsWith("fly_attack")) {
			maverick.changeSpriteFromName("attack", false);
		}
		BlastHornet bh = maverick as BlastHornet;
		Point? shootPos = maverick.getFirstPOI("s");
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			Point inputDir = base.input.getInputDir(base.player);
			if (inputDir.x != (float)maverick.xDir)
			{
				inputDir.x = 0f;
			}
			if (inputDir.x == 0f && inputDir.y == 0f)
			{
				inputDir.x = maverick.xDir;
			}
			bh.cursor = new BHornetCursorProj(maverick.weapon, shootPos.Value, maverick.xDir, inputDir, bh, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleFallOrFly();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (wasFlying)
		{
			maverick.useGravity = false;
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
