namespace MMXOnline;

public class SigmaBallShoot : CharState
{
	private bool shot;

	public SigmaBallShoot(string transitionSprite = "")
		: base("shoot", "", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (character.sprite.loopCount > 0 && !base.player.input.isHeld("special1", base.player))
		{
			character.changeState(new Idle(), forceChange: true);
			return;
		}
		Point vel = new Point(0f, 0.2f);
		bool lHeld = base.player.input.isHeld("left", base.player) && !base.player.isAI;
		bool rHeld = base.player.input.isHeld("right", base.player) && !base.player.isAI;
		bool num = base.player.input.isHeld("up", base.player) || base.player.isAI;
		bool dHeld = base.player.input.isHeld("down", base.player) && !base.player.isAI;
		if (lHeld)
		{
			character.xDir = -1;
			vel.x = -2f;
		}
		else if (rHeld)
		{
			character.xDir = 1;
			vel.x = 2f;
		}
		if (num)
		{
			vel.y = -1f;
			if (vel.x == 0f)
			{
				vel.x = (float)character.xDir * 0.5f;
			}
		}
		else if (dHeld)
		{
			vel.y = 1f;
			if (vel.x == 0f)
			{
				vel.x = (float)character.xDir * 0.5f;
			}
		}
		else
		{
			vel.x = character.xDir;
		}
		if (!num && !dHeld && (lHeld || rHeld))
		{
			vel.y = 0f;
			vel.x = character.xDir;
		}
		if (character.sprite.frameIndex == 0)
		{
			shot = false;
		}
		if (character.sprite.frameIndex == 1 && !shot)
		{
			shot = true;
			Point poi = character.getFirstPOI() ?? character.getCenterPos();
			base.player.sigmaAmmo -= 7f;
			if (base.player.sigmaAmmo < 0f)
			{
				base.player.sigmaAmmo = 0f;
			}
			character.sigmaAmmoRechargeCooldown = character.sigmaHeadBeamTimeBeforeRecharge;
			character.playSound("energyBall", forcePlay: false, sendRpc: true);
			new SigmaBallProj(base.player.sigmaBallWeapon, poi, character.xDir, base.player, base.player.getNextActorNetId(), vel.normalize(), rpc: true);
			new Anim(poi, "sigma_proj_ball_muzzle", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
		if (character.sprite.loopCount > 5 || base.player.sigmaAmmo <= 0f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.vel = default(Point);
	}
}
