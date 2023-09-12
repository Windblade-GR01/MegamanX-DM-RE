namespace MMXOnline;

public class RideArmorState
{
	public string sprite;

	public string defaultSprite;

	public string attackSprite;

	public string carrySprite;

	public string transitionSprite;

	public Point busterOffset;

	public RideArmor rideArmor;

	public Collider lastLeftWall;

	public Collider lastRightWall;

	public float stateTime;

	public string enterSound;

	public float framesJumpNotHeld;

	public float shootHeldTime;

	public Character character => rideArmor.character;

	public Player player
	{
		get
		{
			Player charPlayer = character?.player;
			if (charPlayer != null)
			{
				return charPlayer;
			}
			if (rideArmor.ownedByMK5)
			{
				return rideArmor.netOwner;
			}
			return null;
		}
	}

	public RideArmorState(string sprite, string attackSprite = null, string carrySprite = null, string transitionSprite = null)
	{
		this.sprite = (string.IsNullOrEmpty(transitionSprite) ? sprite : transitionSprite);
		this.transitionSprite = transitionSprite;
		defaultSprite = sprite;
		this.attackSprite = attackSprite;
		this.carrySprite = carrySprite;
		stateTime = 0f;
	}

	public bool canAttack()
	{
		if (!string.IsNullOrEmpty(attackSprite))
		{
			return !character.isInvulnerable(ignoreRideArmorHide: false, factorHyperMode: true);
		}
		return false;
	}

	public virtual void onExit(RideArmorState newState)
	{
		if (!(newState is RAJump) && !(newState is RAFall) && !(newState is RADash) && !(newState is RAGoliathShoot))
		{
			rideArmor.isDashing = false;
		}
	}

	public virtual void onEnter(RideArmorState oldState)
	{
		if (!string.IsNullOrEmpty(enterSound))
		{
			rideArmor.playSound(enterSound);
		}
	}

	public bool inTransition()
	{
		if ((rideArmor.raNum == 3 || Global.level.rideArmorFlight) && rideArmor.sprite.name.Contains("frog_activating")) {
			return false;
		}
		string realTransitionSprite = transitionSprite?.Replace("ridearmor", rideArmor?.getRaTypeName() ?? "") ?? transitionSprite;
		if (!string.IsNullOrEmpty(transitionSprite) && sprite == transitionSprite && rideArmor?.sprite?.name != null)
		{
			return rideArmor.sprite.name.Contains(realTransitionSprite);
		}
		return false;
	}

	public virtual void update()
	{
		stateTime += Global.spf;
	}

	public void airCode()
	{
		if (player == null)
		{
			return;
		}
		if (rideArmor.grounded)
		{
			if (rideArmor.raNum == 3)
			{
			rideArmor.playSound("ridewalk2X3");
			}
			if (rideArmor.raNum != 1 && rideArmor.raNum != 2 && rideArmor.raNum != 3 && rideArmor.raNum != 4)
			{
			rideArmor.playSound("ridewalk");
			}
			if (rideArmor.raNum == 1 || rideArmor.raNum == 2 || rideArmor.raNum == 3)
			{
			rideArmor.playSound("ridewalkX3");
			}
			if (rideArmor.raNum == 4)
			{
			rideArmor.playCrashSound();
			rideArmor.shakeCamera(sendRpc: true);
			}
			string ts = "ridearmor_land".Replace("ridearmor", rideArmor.getRaTypeName());
			if (!rideArmor.isAttacking() || rideArmor.raNum == 2 || rideArmor.raNum == 3)
			{
				rideArmor.changeState(new RAIdle(ts, true));
			}
			else
			{
				int oldFrameIndex = rideArmor.sprite.frameIndex;
				float oldFrameTime = rideArmor.sprite.frameTime;
				rideArmor.changeState(new RAIdle(ts, true));
				string attackSprite = rideArmor.rideArmorState.attackSprite;
				rideArmor.changeSprite(attackSprite, resetFrame: false);
				rideArmor.frameIndex = oldFrameIndex;
				rideArmor.frameTime = oldFrameTime;
			}
			if (rideArmor.consecutiveJump < 2)
			{
				rideArmor.consecutiveJumpTimeout = 0.25f;
			}
			else
			{
				rideArmor.consecutiveJump = 0;
			}
			return;
		}
		RAJump raJump = rideArmor.rideArmorState as RAJump;
		if (character?.ai == null && (rideArmor.gravityWellModifier >= 0f && (raJump == null || !raJump.isLeapFrog)))
		{
			if (!player.input.isHeld("jump", player) && rideArmor.vel.y < 0f)
			{
				framesJumpNotHeld += 1f;
				if (framesJumpNotHeld > 3f)
				{
					framesJumpNotHeld = 0f;
					rideArmor.vel.y = 0f;
				}
			}
			if (player.input.isHeld("jump", player))
			{
				framesJumpNotHeld = 0f;
			}
		}
		if (Global.level.checkCollisionActor(rideArmor, 0f, -1f) != null && rideArmor.vel.y < 0f)
		{
			rideArmor.vel.y = 0f;
		}
		Point move = new Point(0f, 0f);
		if (player.input.isHeld("left", player))
		{
			move.x = (0f - rideArmor.getRunSpeed()) * rideArmor.getDashSpeed();
			rideArmor.xDir = -1;
		}
		else if (player.input.isHeld("right", player))
		{
			move.x = rideArmor.getRunSpeed() * rideArmor.getDashSpeed();
			rideArmor.xDir = 1;
		}
		if (move.magnitude > 0f)
		{
			rideArmor.move(move);
		}
		if (rideArmor.raNum == 3 && player.input.isPressed("dash", player) && player.input.isHeld("down", player))
		{
			rideArmor.changeState(new RAGroundPoundStart(), forceChange: true);
		}
	}

	public void commonGroundCode()
	{
		if (!rideArmor.grounded)
		{
			rideArmor.changeState(new RAFall());
		}
		else
		{
			rideArmor.isSwimming = false;
		}
	}

	public bool jumpPressed()
	{
		if (player.input.isPressed("jump", player))
		{
			return !player.input.isHeld("up", player);
		}
		return false;
	}

	public void groundCode()
	{
		commonGroundCode();
		if (rideArmor.isAttacking()) {
			return;
		}
		if (rideArmor.ownedByLocalPlayer && rideArmor.character != null
			&& rideArmor.character.player.isAI && !rideArmor.isAttacking()
			&& Global.level.getTriggerList(rideArmor, 0f, 0f, null, typeof(JumpZone)).Count > 0
		) {
			rideArmor.vel.y = 0f - rideArmor.getJumpPower();
			rideArmor.changeState(new RAJump());
			if (!rideArmor.ownedByLocalPlayer) {
				return;
			}
			if (rideArmor.raNum >= 1 && rideArmor.raNum <= 4) {
				rideArmor.playSound("ridejumpX3", sendRpc: true);
			} else {
				rideArmor.playSound("ridejump", sendRpc: true);
			}
		}
		else if (jumpPressed()) {
			rideArmor.vel.y = 0f - rideArmor.getJumpPower();
			rideArmor.changeState(new RAJump());
			if (!rideArmor.ownedByLocalPlayer) {
				return;
			}
			if (rideArmor.raNum >= 1 && rideArmor.raNum <= 4) {
				rideArmor.playSound("ridejumpX3", sendRpc: true);
			} else {
				rideArmor.playSound("ridejump", sendRpc: true);
			}
		}
		else if (!player.input.isHeld("down", player) &&
			!rideArmor.isDashing &&
			player.input.isPressed("taunt", player)
		) {
			rideArmor.changeState(new RATaunt());
		}
	}
}
