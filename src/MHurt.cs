namespace MMXOnline;

public class MHurt : MaverickState
{
	public int hurtDir;

	public float flinchTime;

	public float hurtSpeed;

	public MHurt(int dir, int flinchFrames) : base("hurt") {
		hurtDir = dir;
		hurtSpeed = dir * 100;
		flinchTime = (float)flinchFrames * (1f / 60f);
		usesDefaultLand = true;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (oldState is MFly)
		{
			wasFlying = true;
			maverick.useGravity = false;
		}
		else if (oldState.wasFlying && (oldState is StormEDiveState || oldState is StormEAirShootState || oldState is StormEEggState || oldState is MorphMSweepState || oldState is MorphMShootAir || oldState is BHornetShootState || oldState is BHornetShoot2State || oldState is BHornetStingState))
		{
			wasFlying = true;
			maverick.useGravity = false;
		}
		/*
		if (shouldKnockUp())
		{
			maverick.vel.y = -100f;
		}
		*/
		if (!maverick.sprite.name.EndsWith("hurt")) {
			maverick.changeSpriteFromName("die", resetFrame: true);
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}

	public bool noMove()
	{
		if (!(maverick is LaunchOctopus) && !(maverick is StormEagle) && !(maverick is FlameMammoth) && !(maverick is BlizzardBuffalo) && !(maverick is GravityBeetle) && !(maverick is TunnelRhino))
		{
			return maverick is WheelGator;
		}
		return true;
	}

	public bool shouldKnockUp()
	{
		if (!(maverick is StingChameleon) && !(maverick is Velguarder) && !(maverick is WireSponge))
		{
			return maverick is ChillPenguin;
		}
		return true;
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (hurtSpeed != 0f)
			{
				hurtSpeed = Helpers.toZero(hurtSpeed, 400f * Global.spf, hurtDir);
				maverick.move(new Point(hurtSpeed, 0f));
			}
			if (stateTime >= flinchTime)
			{
				maverick.changeToIdleFallOrFly();
			}
		}
	}
}
