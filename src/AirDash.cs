namespace MMXOnline;

public class AirDash : CharState
{
	public float dashTime;

	public string initialDashButton;

	public int initialDashDir;

	public AirDash(string initialDashButton) 
		: base("dash", "dash_shoot")
	{
		enterSound = "DashX2";
		this.initialDashButton = initialDashButton;
		accuracy = 10;
	}

	public override void update()
	{
		Dash.dashBackwardsCode(character, initialDashDir);
		base.update();
		if (!base.player.input.isHeld(initialDashButton, base.player)
			|| (character.isVileMK5 && character.vileHoverTime >= character.vileMaxHoverTime))
		{
			character.changeToIdleOrFall();
			return;
		}
		if (character.isVileMK5) {
			character.vileHoverTime += Global.spf * 1.125f;
		}
		float modifier = 1f;
		if (base.player.isX && base.player.hasBootsArmor(2))
		{
			modifier = 1.15f;
		}
		if (base.player.character.sprite.name.EndsWith("unpo_grab_dash"))
		{
			modifier = 1.25f;
		}
		bool unlimitedDash = player.isVile && player.hasModule(VileModuleIds.DemonImpulse);
		dashTime += Global.spf;
		if ((double)dashTime > 0.6 * (double)modifier *  (unlimitedDash ? 1.5f : 1))
		{
			character.changeState(new Fall());
			return;
		}
		Point move = new Point(0f, 0f);
		move.x = character.getRunSpeed(isAirDash: true) * character.getDashSpeed() * (float)initialDashDir * modifier;
		character.move(move);
		if ((double)stateTime > 0.1)
		{
			stateTime = 0f;
		}

		if (player.input.isHeld("left", player) && player.input.isHeld("right", player)) {
			return;
		}
		if (player.input.isHeld("left", player) &&
			lastRightWallCollider == null &&
			lastLeftWallCollider != null
		) {
			player.character.changeState(new WallSlide(-1, lastLeftWallCollider));
		}
		if (player.input.isHeld("right", player) &&
			lastLeftWallCollider == null &&
			lastRightWallCollider != null
		) {
			player.character.changeState(new WallSlide(1, lastRightWallCollider));
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		initialDashDir = character.xDir;
		if (base.player.isAxl)
		{
			AxlWeapon axlWeapon = base.player.axlWeapon;
			if (axlWeapon != null && axlWeapon.isTwoHanded(includeDoubleBullet: false))
			{
				if (base.player.input.isHeld("left", base.player))
				{
					initialDashDir = -1;
				}
				else if (base.player.input.isHeld("right", base.player))
				{
					initialDashDir = 1;
				}
			}
		}
		character.isDashing = true;
		character.useGravity = false;
		character.vel = new Point(0f, 0f);
		character.dashedInAir++;
		character.globalCollider = character.getDashingCollider();
		character.lastAirDashWasSide = true;
		new Anim(character.getDashSparkEffectPos(initialDashDir), "dash_sparks", initialDashDir, null, destroyOnEnd: true);

		if (player.isGrapplerVile() && !character.isInvulnerableAttack()) {
			isGrabbing = true;
			character.changeSpriteFromName("dash_grab_st", resetFrame: true);
		}
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		base.onExit(newState);
	}
}
