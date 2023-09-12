namespace MMXOnline;

public class Dash : CharState
{
	public float dashTime;

	public string initialDashButton;

	public int initialDashDir;

	public Dash(string initialDashButton)
		: base("dash", "dash_shoot", "attack_dash")
	{
		enterSound = "dash";
		this.initialDashButton = initialDashButton;
		accuracy = 10;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.turnToInput(player.input, player);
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
		character.globalCollider = character.getDashingCollider();
		new Anim(character.getDashSparkEffectPos(initialDashDir), "dash_sparks", initialDashDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);

		if (player.isGrapplerVile() && !character.isInvulnerableAttack()) {
			isGrabbing = true;
			character.changeSpriteFromName("dash_grab_st", resetFrame: true);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}

	public static void dashBackwardsCode(Character character, int initialDashDir)
	{
		if (!character.player.isAxl)
		{
			return;
		}
		if (character.xDir != initialDashDir)
		{
			if (!character.sprite.name.EndsWith("backwards"))
			{
				character.changeSpriteFromName("dash_backwards", resetFrame: false);
			}
		}
		else if (character.sprite.name.EndsWith("backwards"))
		{
			character.changeSpriteFromName("dash", resetFrame: false);
		}
	}

	public override void update()
	{
		dashBackwardsCode(character, initialDashDir);
		base.update();
		groundCode();
		if (!base.player.input.isHeld(initialDashButton, base.player))
		{
			changeToIdle();
			return;
		}
		// Comment this if Wavedash is enabled.
		if (dashTime <= Global.spf * 8 && player.isAxl && Options.main.axlAimMode != 2) {
			character.turnToInput(player.input, player);
		}
		// Wavedash.
		/*
		if (dashTime <= Global.spf * 8) {
			character.turnToInput(player.input, player);
			if (character.xDir != initialDashDir && !player.isAxl) {
				character.backDashVel = (float)character.xDir * 160;
				character.xDir *= -1;
				character.changeToIdleOrFall();
			}
		}
		*/
		if (player.isSigma &&
			player.input.isPressed("special1", player) &&
			character.ctfFlag == null &&
			character.leapSlashCooldown == 0f
		) {
			character.changeState(new SigmaWallDashState(-1, fromGround: true), forceChange: true);
			return;
		}
		dashTime += Global.spf;
		float modifier = 1f;
		bool unlimitedDash = player.isVile && player.hasModule(VileModuleIds.DemonImpulse);

		if ((double)dashTime > 0.6 * (double)modifier * (unlimitedDash ? 2.5f : 1)) {
			changeToIdle();
			return;
		}
		Point move = new Point(0f, 0f);
		if (base.player.isX && base.player.hasBootsArmor(1))
		{
			modifier = 1.15f;
		}
		if (base.player.isX && base.player.hasBootsArmor((int)ArmorId.Xtreme)) {
			modifier = 1.08f;
		}
		if (base.player.character.sprite.name.EndsWith("unpo_grab_dash"))
		{
			modifier = 1.25f;
		}
		move.x = character.getRunSpeed() * character.getDashSpeed() * (float)initialDashDir * modifier;
		character.move(move);
		if ((double)stateTime > 0.1)
		{
			stateTime = 0f;
			new Anim(character.getDashDustEffectPos(initialDashDir), "dust", initialDashDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
	}
}
