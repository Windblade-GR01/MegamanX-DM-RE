namespace MMXOnline;

public class RAFall : RideArmorState
{
	public bool hovering;

	private bool hoveredOnce;

	private float hoverTime;

	public Anim hoverExhaust;

	private float swimTime;

	private bool lastFrameWasUnderwater;

	public RAFall()
		: base("ridearmor_fall", "ridearmor_attack_air", "ridearmor_carry_air")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			airCode();
			var rideArmorState = player.character?.charState as InRideArmor;
			if (rideArmorState == null || rideArmorState.isHiding == false) {
				if (rideArmor.raNum == 0 || rideArmor.raNum == 4 || rideArmor.raNum == 5 ||
					(rideArmor.raNum == 1 && rideArmor.xPushVel == 0)
				) {
					defaultHoverCode();
				}
				if (rideArmor.raNum == 2) {
					hawkHoverCode();
				} else if (rideArmor.raNum == 3) {
					frogHoverCode();
				}
			}
		}
	}

	private float getHoverVelY(float velY)
	{
		if (rideArmor.gravityWellModifier > 1f)
		{
			velY = 53f;
		}
		return velY;
	}

	private void defaultHoverCode()
	{
		updateHoverExhaustPos();
		if (base.player.input.isPressed("jump", base.player)
			|| ((hovering || (player != null && player.isAI)) && base.player.input.isHeld("jump", base.player)))
		{
			if (!hoveredOnce)
			{
				hovering = true;
			}
		}
		else
		{
			hovering = false;
		}
		if (hovering)
		{
			hoverExhaust.visible = true;
			if (rideArmor.raNum != 0) {
				hoverTime += Global.spf * 2;
				rideArmor.vel.y = getHoverVelY(-95f);
			} else {
				hoverTime += Global.spf * 4f;
				rideArmor.vel.y = getHoverVelY(-135f);
			}
			if (hoverTime > 1f)
			{
				hovering = false;
				hoveredOnce = true;
			}
		}
		else
		{
			hoverExhaust.visible = false;
		}
	}

	private void hawkHoverCode()
	{
		if (base.player.input.isHeld("jump", base.player) && base.character?.ctfFlag == null)
		{
			if (rideArmor.pos.y > -5f)
			{
				hovering = true;
			}
			else
			{
				rideArmor.flyTime += Global.spf;
				hovering = false;
			}
		}
		else
		{
			hovering = false;
		}
		if (hovering)
		{
			rideArmor.flyTime += Global.spf;
			if (rideArmor.flyTime > rideArmor.maxFlyTime)
			{
				hovering = false;
			}
		}
		if (hovering)
		{
			if (!rideArmor.sprite.name.Contains("hover") && !rideArmor.sprite.name.Contains("attack"))
			{
				rideArmor.changeSprite("hawk_hover", resetFrame: true);
			}
			rideArmor.vel.y = getHoverVelY(-106f);
			if (rideArmor.hawkSlowTime > 0 ) rideArmor.vel.y /= 2;
		}
		else if (rideArmor.raNum == 3 && rideArmor.sprite.name.Contains("hover"))
		{
			rideArmor.changeSprite("hawk_fall", resetFrame: true);
		}
	}

	private void frogHoverCode()
	{
		if (base.player.input.isHeld("jump", base.player) && rideArmor.isUnderwater() && base.character?.ctfFlag == null)
		{
			hovering = true;
			rideArmor.isSwimming = true;
		}
		else
		{
			hovering = false;
		}
		if (hovering)
		{
			if (swimTime < 1f)
			{
				swimTime += Global.spf;
			}
			else
			{
				swimTime = 1f;
			}
			rideArmor.flyTime += Global.spf;
			if (rideArmor.flyTime > 6f)
			{
				hovering = false;
			}
		}
		else if (swimTime > 0f)
		{
			swimTime -= Global.spf;
		}
		else
		{
			swimTime = 0f;
		}
		if (rideArmor.sprite.name.Contains("swim"))
		{
			rideArmor.sprite.frameSpeed = swimTime * 0.75f + 0.25f;
		}
		if (hovering)
		{
			if (!rideArmor.sprite.name.Contains("swim") && !rideArmor.sprite.name.Contains("attack"))
			{
				rideArmor.changeSprite("frog_swim", resetFrame: true);
			}
			rideArmor.vel.y = -106f;
		}
		else if (rideArmor.raNum == 3 && rideArmor.sprite.name.Contains("swim") && swimTime == 0f)
		{
			rideArmor.changeSprite("frog_fall", resetFrame: true);
		}
		if (!rideArmor.isUnderwater() && lastFrameWasUnderwater && base.player.input.isHeld("jump", base.player) && base.player.input.isHeld("up", base.player))
		{
			rideArmor.vel.y = -425f;
		}
		lastFrameWasUnderwater = rideArmor.isUnderwater();
	}

	public void updateHoverExhaustPos()
	{
		hoverExhaust.xDir = rideArmor.xDir;
		float xOff = -25f;
		if (rideArmor.sprite.name.Contains("attack") || rideArmor.sprite.name.Contains("carry"))
		{
			xOff = -20f;
		}
		hoverExhaust.pos = rideArmor.pos.addxy(xOff * (float)rideArmor.xDir, -32f);
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		hoverExhaust = new Anim(rideArmor.pos, "ridearmor_hover", rideArmor.xDir, null, destroyOnEnd: false);
		hoverExhaust.visible = false;
		hoverExhaust.setzIndex(-2000001L);
		updateHoverExhaustPos();
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		hoverExhaust.destroySelf();
	}
}
