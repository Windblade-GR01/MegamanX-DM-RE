namespace MMXOnline;

public class RAIdle : RideArmorState
{
	private float attackCooldown;
	private bool isLanding = false;

	public RAIdle(string transitionSprite = "", bool isLanding = false)
		: base("ridearmor_idle", "ridearmor_attack", "ridearmor_carry", transitionSprite)
	{
		this.isLanding = isLanding;
	}

	public override void update()
	{
		base.update();
		if ((inTransition() && (!(transitionSprite == "frog_land") || rideArmor.frameIndex <= 1)) || base.character == null || !(base.character.charState is InRideArmor))
		{
			return;
		}
		Helpers.decrementTime(ref attackCooldown);
		if (rideArmor.grabbedCharacter != null && rideArmor.sprite.name == "ridearmor_grab_punch" && rideArmor.sprite.frameIndex == 2 && attackCooldown == 0f)
		{
			attackCooldown = 0.5f;
			base.character.player.mechPunchWeapon.applyDamage(rideArmor.grabbedCharacter, weakness: false, rideArmor, 141, 3f, 0);
			rideArmor.playSound("hurt");
		}
		if (rideArmor.raNum == 1 && base.player.input.isHeld("shoot", base.player) && !rideArmor.isAttacking() && !base.character.isInvulnBS.getValue())
		{
			shootHeldTime += Global.spf;
			if (shootHeldTime > 0.5f)
			{
				shootHeldTime = 0f;
				rideArmor.chainSoundTime = 1f;
				rideArmor.changeState(new RAChainCharge(), forceChange: true);
			}
		}
		if (rideArmor.isAttacking())
		{
			shootHeldTime = 0f;
		}
		if (base.character.flag == null)
		{
			if (base.player != null && base.player.isVile && base.player.input.isHeld("down", base.player))
			{
				(base.character.charState as InRideArmor).setHiding(isHiding: true);
				if (!rideArmor.isAttacking())
				{
					if (base.player.input.isHeld("left", base.player))
					{
						rideArmor.xDir = -1;
					}
					if (base.player.input.isHeld("right", base.player))
					{
						rideArmor.xDir = 1;
					}
				}
				commonGroundCode();
				return;
			}
			(base.character.charState as InRideArmor).setHiding(isHiding: false);
		}
		bool num = base.player.input.isHeld("jump", base.player);
		bool dashHeld = base.player.input.isHeld("dash", base.player) && base.character.flag == null;
		if (num && rideArmor.raNum == 3 && base.character.flag == null)
		{
			if (rideArmor.consecutiveJumpTimeout > 0f && base.character.flag == null && !rideArmor.isUnderwater())
			{
				rideArmor.consecutiveJumpTimeout = 0f;
				rideArmor.consecutiveJump++;
			}
			string sound = "frogJump1";
			float modifier2 = 1f;
			if (rideArmor.consecutiveJump == 1)
			{
				sound = "frogJump2";
				modifier2 = 1.25f;
			}
			else if (rideArmor.consecutiveJump == 2)
			{
				sound = "frogJump3";
				modifier2 = 1.5f;
			}
			if (dashHeld)
			{
				modifier2 *= 0.75f;
			}
			rideArmor.playSound(sound);
			rideArmor.vel.y = (0f - rideArmor.getJumpPower()) * 1.5f * modifier2;
			rideArmor.changeState(new RAJump(isLeapFrog: false, dashHeld));
			return;
		}
		if ((base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player)) && !rideArmor.isAttacking())
		{
			if (base.player.input.isHeld("left", base.player))
			{
				rideArmor.xDir = -1;
			}
			if (base.player.input.isHeld("right", base.player))
			{
				rideArmor.xDir = 1;
			}
			if (rideArmor.raNum == 3)
			{
				dashHeld = base.player.input.isHeld("dash", base.player) && base.character.flag == null;
				float modifier = (dashHeld ? 0.75f : 1f);
				rideArmor.playSound("rideArmorJump");
				rideArmor.vel.y = (0f - rideArmor.getJumpPower()) * modifier;
				rideArmor.changeState(new RAJump(isLeapFrog: true, dashHeld));
				return;
			}
			rideArmor.changeState(new RARun());
		}
		groundCode();
		if (base.player.input.isPressed("dash", base.player) && rideArmor.canDash())
		{
			rideArmor.changeState(new RADash());
		}
		if (Global.level.gameMode.isOver && base.player != null && base.character != null && Global.level.gameMode.playerWon(base.player) && base.player.isVile && base.character.rideArmor != null)
		{
			if (base.character.charState is InRideArmor inRideArmor)
			{
				inRideArmor.setHiding(isHiding: false);
			}
			rideArmor.changeState(new RATaunt());
		}
	}
	public override void onEnter(RideArmorState oldState) {
		base.onEnter(oldState);
		if (rideArmor.ownedByLocalPlayer == true && isLanding && rideArmor.raNum != 3) {
			new RideStompProj(
				new Point(rideArmor.pos.x, rideArmor.pos.y), rideArmor.xDir,
				rideArmor.raNum,
				rideArmor.player, rideArmor.player.getNextActorNetId(), true
			);
			isLanding = false;
		}
	}
}
