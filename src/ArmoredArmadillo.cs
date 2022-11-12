namespace MMXOnline;

public class ArmoredArmadillo : Maverick
{
	public ArmoredAProjWeapon projWeapon = new ArmoredAProjWeapon();

	public ArmoredAChargeReleaseWeapon chargeReleaseWeapon = new ArmoredAChargeReleaseWeapon();

	public ArmoredARollWeapon rollWeapon;

	public const float rollTransJumpPower = 250f;

	public bool noArmor;

	public ArmoredArmadillo(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		rollWeapon = new ArmoredARollWeapon(player);
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(ArmoredARollEnterState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 4f));
		spriteToCollider.Add("roll", getRollCollider());
		awardWeaponId = WeaponIds.RollingShield;
		weakWeaponId = WeaponIds.ElectricSpark;
		weakMaverickWeaponId = WeaponIds.SparkMandrill;
		netActorCreateId = NetActorCreateId.ArmoredArmadillo;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void setHealth(float lastHealth)
	{
		base.setHealth(lastHealth);
		if (health < maxHealth * 0.5f)
		{
			removeArmor(playAnim: false);
		}
	}

	public void removeArmor(bool playAnim)
	{
		if (!noArmor)
		{
			noArmor = true;
			changeSpriteFromName(state.sprite, resetFrame: true);
			if (playAnim)
			{
				Anim.createGibEffect("armoreda_armorpiece", getCenterPos(), player, GibPattern.Radial, 100f, 200f, 0f, 25f, sendRpc: true);
				playSound("explosion", forcePlay: false, sendRpc: true);
			}
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (state is ArmoredARollState)
		{
			drainAmmo(4f);
		}
		else if (!(state is ArmoredARollEnterState) && !(state is ArmoredARollExitState))
		{
			rechargeAmmo(2f);
		}
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			if (state is MIdle || state is MRun)
			{
				if (shootPressed())
				{
					changeState(getShootState(isAI: false));
				}
				else if (specialPressed() && !noArmor)
				{
					changeState(new ArmoredAGuardState());
				}
				else if (base.input.isPressed("dash", player) && ammo > 8f)
				{
					deductAmmo(8);
					changeState(new ArmoredARollEnterState());
				}
			}
		}
		else if (state is MIdle || state is MRun || state is MShoot)
		{
			bool shouldGuard = false;
			Rect rect = base.collider.shape.getRect();
			if (xDir == -1)
			{
				rect.x1 -= rect.w() * 3f;
			}
			else
			{
				rect.x2 += rect.w() * 3f;
			}
			foreach (CollideData trigger in Global.level.getTriggerList(rect.getShape(), typeof(Projectile)))
			{
				if (trigger.gameObject is Projectile proj && proj.owner.alliance != player.alliance && MathF.Sign(proj.deltaPos.x) != xDir)
				{
					shouldGuard = true;
					break;
				}
			}
			if (shouldGuard)
			{
				changeState(new ArmoredAGuardState());
			}
		}
		if (!(state is ArmoredAZappedState) && !(state is MDie) && !noArmor && health < maxHealth * 0.5f)
		{
			removeArmor(playAnim: true);
		}
	}

	public override string getMaverickPrefix()
	{
		return "armoreda";
	}

	public bool hasNoArmor()
	{
		return sprite.name.Contains("armoreda_na_");
	}

	public Collider getRollCollider()
	{
		return new Collider(new Rect(0f, 0f, 32f, 26f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, 0, new Point(0f, 0f));
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: true),
			new ArmoredAGuardState(),
			new ArmoredARollEnterState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[1] { getShootState(isAI: true) }.GetRandomItem();
	}

	private MaverickState getShootState(bool isAI)
	{
		MShoot shootState = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("energyBall", forcePlay: false, sendRpc: true);
			new ArmoredAProj(projWeapon, pos, xDir, player, player.getNextActorNetId(), null, null, rpc: true);
		}, null);
		if (isAI)
		{
			shootState.consecutiveData = new MaverickStateConsecutiveData(0, 6, 0.33f);
		}
		return shootState;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("roll"))
		{
			return new GenericMeleeProj(rollWeapon, centerPoint, ProjIds.ArmoredARoll, player, hasNoArmor() ? 2 : 3);
		}
		return null;
	}
}
