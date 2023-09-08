namespace MMXOnline;

public class LaunchOShoot : MaverickState
{
	private int shootState;

	private bool isGrounded;

	private float afterShootTime;

	public LaunchOShoot(bool isGrounded)
		: base(isGrounded ? "shoot" : "air_shoot", "")
	{
		this.isGrounded = isGrounded;
		landSprite = "shoot";
		jumpSprite = "air_shoot";
		landJumpFrameReset = false;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (isGrounded && !maverick.grounded)
		{
			sprite = "air_shoot";
			maverick.changeSpriteFromName(sprite, resetFrame: true);
			isGrounded = false;
		}
		else if (!isGrounded && maverick.grounded)
		{
			maverick.changeState(new MIdle());
			return;
		}
		if (!isGrounded)
		{
			airCode();
		}
		attackJump();
		LaunchOctopus lo = maverick as LaunchOctopus;
		Point? shootPos = lo.getFirstPOI();
		if (shootState == 0 && shootPos.HasValue)
		{
			shootState = 1;
			maverick.playSound("torpedo", forcePlay: false, sendRpc: true);
			if (maverick.ammo >= 1f)
			{
				new LaunchOMissile(lo.missileWeapon, shootPos.Value.addxy(0f, -3f), lo.xDir, base.player, new Point(1f, -0.2f), base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.ammo >= 2f)
			{
				new LaunchOMissile(lo.missileWeapon, shootPos.Value.addxy(0f, 0f), lo.xDir, base.player, new Point(1f, -0.05f), base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.ammo >= 3f)
			{
				new LaunchOMissile(lo.missileWeapon, shootPos.Value.addxy(0f, 5f), lo.xDir, base.player, new Point(1f, 0.25f), base.player.getNextActorNetId(), rpc: true);
			}
			maverick.ammo -= 2f;
			if (maverick.ammo < 0f)
			{
				maverick.ammo = 0f;
			}
		}
		if (shootState == 1 && (base.isAI || base.input.isPressed("shoot", base.player)))
		{
			maverick.frameSpeed = 0f;
			shootState = 2;
		}
		if (shootState == 2)
		{
			afterShootTime += Global.spf;
			if (afterShootTime > 0.325f)
			{
				shootState = 3;
				maverick.frameSpeed = 1f;
				sprite += "2";
				maverick.changeSpriteFromName(sprite, resetFrame: true);
				maverick.playSound("torpedo", forcePlay: false, sendRpc: true);
				shootPos = lo.getFirstPOI();
				if (maverick.ammo >= 1f)
				{
					new LaunchOMissile(lo.missileWeapon, shootPos.Value.addxy(0f, -3f), lo.xDir, base.player, new Point(1f, -0.2f), base.player.getNextActorNetId(), rpc: true);
				}
				if (maverick.ammo >= 2f)
				{
					new LaunchOMissile(lo.missileWeapon, shootPos.Value.addxy(0f, 0f), lo.xDir, base.player, new Point(1f, -0.05f), base.player.getNextActorNetId(), rpc: true);
				}
				if (maverick.ammo >= 3f)
				{
					new LaunchOMissile(lo.missileWeapon, shootPos.Value.addxy(0f, 5f), lo.xDir, base.player, new Point(1f, 0.25f), base.player.getNextActorNetId(), rpc: true);
				}
				maverick.ammo -= 2f;
				if (maverick.ammo < 0f)
				{
					maverick.ammo = 0f;
				}
			}
		}
		if (maverick.ammo == 0f || lo.isAnimOver())
		{
			if (maverick.grounded)
			{
				lo.changeState(new MIdle());
			}
			else
			{
				lo.changeState(new MFall());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
