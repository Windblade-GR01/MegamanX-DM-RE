namespace MMXOnline;

public class FSplasherState : CharState
{
	public float dashTime;

	public Projectile fSplasherProj;

	public FSplasherState()
		: base("dash", "")
	{
		enterSound = "fsplasher";
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.isDashing = true;
		character.useGravity = false;
		character.vel = new Point(0f, 0f);
		character.dashedInAir++;
		character.globalCollider = character.getDashingCollider();
		character.lastAirDashWasSide = true;
		fSplasherProj = new FSplasherProj(base.player.zeroAirSpecialWeapon, character.pos, character.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		if (fSplasherProj != null)
		{
			fSplasherProj.destroySelf();
			fSplasherProj = null;
		}
		character.player.zeroAirSpecialWeapon.shootTime = 1f;
		base.onExit(newState);
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		return character.flag == null;
	}

	public override void update()
	{
		base.update();
		float upSpeed = 0f;
		Point inputDir = base.player.input.getInputDir(base.player);
		upSpeed = ((inputDir.y < 0f) ? (-1f) : ((!(inputDir.y > 0f)) ? 0f : 1f));
		if (fSplasherProj != null)
		{
			fSplasherProj.incPos(character.deltaPos);
		}
		if (Global.level.checkCollisionActor(character, character.xDir, upSpeed) != null)
		{
			character.changeState(new Fall(), forceChange: true);
			return;
		}
		float modifier = 1.5f;
		dashTime += Global.spf;
		if ((double)dashTime > 0.6)
		{
			character.changeState(new Fall());
			return;
		}
		Point move = new Point(0f, 0f);
		move.x = character.getRunSpeed(isAirDash: true) * character.getDashSpeed() * (float)character.xDir * modifier;
		move.y = upSpeed * 100f;
		character.move(move);
		if ((double)stateTime > 0.1)
		{
			stateTime = 0f;
		}
	}
}
