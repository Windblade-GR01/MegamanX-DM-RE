namespace MMXOnline;

public class WSpongeSideChainState : MaverickState
{
	private WSpongeSideChainProj proj;

	private new int jumpFramesHeld;

	private new const int maxJumpFrames = 10;

	private bool jumpedOnce;

	private float spinTime;

	public WSpongeSideChainState(float spinTime)
		: base("vine_throw", "")
	{
		this.spinTime = spinTime;
	}

	public override void update()
	{
		base.update();
		maverick.stopOnCeilingHit();

		bool jumpHeld = base.input.isHeld("jump", base.player);
		if (jumpHeld)
		{
			jumpFramesHeld++;
			if (jumpFramesHeld >= 6)
			{
				jumpHeld = false;
			}
		}
		if (!jumpHeld && !jumpedOnce && jumpFramesHeld > 0 && maverick.canUseAirRisingAttacks)
		{
			maverick.canUseAirRisingAttacks = false;
			jumpedOnce = true;
			maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier();
			jumpFramesHeld = 0;
			maverick.changeSprite("vinethrow_jump", resetFrame: true);
		}
		if (!maverick.grounded && (proj == null || !proj.isLatched()))
		{
			Point inputDir = base.input.getInputDir(base.player);
			if (MathF.Sign(inputDir.x) == maverick.xDir)
			{
				maverick.move(new Point(inputDir.x * 150f, 0f));
			}
			if (Global.level.checkCollisionActor(maverick, 0f, -1f) != null && maverick.vel.y < 0f)
			{
				maverick.vel.y = 0f;
			}
		}
		if (!maverick.grounded && maverick.sprite.name.EndsWith("wsponge_vinethrow_jump"))
		{
			maverick.changeSpriteFromName("vine_throw", resetFrame: true);
		}
		if (proj == null && maverick.getFirstPOI().HasValue)
		{
			proj = new WSpongeSideChainProj((maverick as WireSponge).chainWeapon, maverick.getFirstPOIOrDefault(), maverick.xDir, maverick, spinTime, base.player, base.player.getNextActorNetId(), rpc: true);
			maverick.playSound("wspongeChain", forcePlay: false, sendRpc: true);
		}
		else if (proj != null)
		{
			if (base.input.isPressed("shoot", base.player) && !proj.reversed)
			{
				proj.reverseDir();
			}
			if (proj.destroyed)
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public new float getJumpModifier()
	{
		if (jumpFramesHeld >= 6) {
			return 1f;
		}
		return 0.25f + 0.75f * ((float)jumpFramesHeld / 6f);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
		maverick.useGravity = true;
	}

	public override void onEnter(MaverickState oldState) {
		base.onExit(oldState);
	}
}
