namespace MMXOnline;

public class SigmaWallDashState : CharState
{
	private bool fired;

	private int yDir;

	private Point vel;

	private bool fromGround;

	public SigmaWallDashState(int yDir, bool fromGround)
		: base("wall_dash", "", "", "")
	{
		this.yDir = yDir;
		this.fromGround = fromGround;
		superArmor = true;
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character == null)
		{
			return false;
		}
		return character.player?.isSigma1() == true;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		float xSpeed = 350f;
		if (!fromGround)
		{
			character.xDir *= -1;
		}
		else
		{
			character.unstickFromGround();
			character.incPos(new Point(0f, -5f));
		}
		character.isDashing = true;
		character.dashedInAir++;
		character.stopMoving();
		vel = new Point((float)character.xDir * xSpeed, yDir * 100);
		character.useGravity = false;
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		character.leapSlashCooldown = 2f;
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (Global.level.checkCollisionActor(character, vel.x * Global.spf, vel.y * Global.spf)?.gameObject is Wall)
		{
			if (Global.level.checkCollisionActor(character, vel.x * Global.spf, 0f)?.gameObject is Wall wall2 && wall2.collider.isClimbable)
			{
				character.changeState(new WallSlide(character.xDir, wall2.collider), forceChange: true);
			}
			else if (vel.y > 0f)
			{
				character.changeState(new Idle(), forceChange: true);
			}
			else
			{
				character.isDashing = true;
				character.changeState(new Fall(), forceChange: true);
			}
		}
		character.move(vel);
		if (stateTime > 0.7f)
		{
			character.changeState(new Fall(), forceChange: true);
		}
		if (fired) {
			character.sigmaAmmoRechargeCooldown = character.sigma1AmmoMaxCooldown;
		}
		if (player.input.isPressed("shoot", player) &&
			!fired &&
			character.saberCooldown == 0f &&
			character.invulnTime == 0f &&
			player.sigmaAmmo >= character.sigma1SuperSlashAmmoUse
		) {
			if (yDir == 0) {
				character.changeState(new SigmaSlashState(new Dash("dash")), forceChange: true);
				return;
			}
			player.sigmaAmmo -= character.sigma1SuperSlashAmmoUse;
			character.sigmaAmmoRechargeCooldown = character.sigma1AmmoMaxCooldown;
			fired = true;
			character.saberCooldown = character.sigmaSaberMaxCooldown;
			character.playSound("saberShot", forcePlay: false, sendRpc: true);
			character.changeSpriteFromName("wall_dash_attack", resetFrame: true);
			Point off = new Point(30f, -20f);
			new SigmaSlashProj(base.player.sigmaSlashWeapon, character.pos.addxy(off.x * (float)character.xDir, off.y), character.xDir, base.player, base.player.getNextActorNetId(), 5f, 26, rpc: true);
		}
	}
}
