namespace MMXOnline;

public class WheelGSpitState : MaverickState
{
	private bool shotOnce;

	//private float damageEaten;

	public WheelGSpitState()
		: base("eat_spit", "")
	{
		//this.damageEaten = damageEaten;
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();

		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			maverick.playSound("wheelgSpit", forcePlay: false, sendRpc: true);
			Point moveDir = new Point(maverick.xDir, 0f);
			foreach (Actor target in Global.level.getTargets(shootPos.Value, maverick.player.alliance, checkWalls: true))
			{
				Point dirTo = shootPos.Value.directionToNorm(target.getCenterPos());
				if (dirTo.isSideways() && MathF.Sign(dirTo.x) == maverick.xDir)
				{
					moveDir = dirTo;
					break;
				}
			}
			new WheelGSpitProj((maverick as WheelGator).weapon, shootPos.Value, maverick.xDir, moveDir, base.player, base.player.getNextActorNetId(), rpc: true);
			maverick.ammo -= 1f;
		}
		if (maverick.isAnimOver())
		{
			if (maverick.ammo > 0f && (isAI || input.isHeld("shoot", player)))
			{
				maverick.frameIndex = maverick.sprite.frames.Count - 2;
				shotOnce = false;
			}
			else
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.frameSpeed = 1f;
	}
}
