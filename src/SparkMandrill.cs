namespace MMXOnline;

public class SparkMandrill : Maverick
{
	public SparkMPunchWeapon punchWeapon;

	public SparkMSparkWeapon sparkWeapon;

	public SparkMStompWeapon stompWeapon;

	public SparkMandrill(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		useHitboxes = true;
		isHeavy = true;
		punchWeapon = new SparkMPunchWeapon(player);
		sparkWeapon = new SparkMSparkWeapon(player);
		stompWeapon = new SparkMStompWeapon(player);
		stateCooldowns.Add(typeof(SparkMPunchState), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(SparkMDashPunchState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 0.75f));
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 2f));
		spriteToCollider.Add("dash_punch", getDashCollider());
		awardWeaponId = WeaponIds.ElectricSpark;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		netActorCreateId = NetActorCreateId.SparkMandrill;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MIdle || state is MRun)
		{
			if (specialPressed())
			{
				changeState(getShootState());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new SparkMDashPunchState());
			}
			else if (shootPressed())
			{
				changeState(new SparkMPunchState());
			}
		}
		else if ((state is MJump || state is MFall) && base.input.isHeld("up", player))
		{
			CollideData hit = Global.level.checkCollisionActor(this, 0f, -15f);
			if (vel.y < 0f && hit != null)
			{
				changeState(new SparkMClimbState(hit.getHitPointSafe()));
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "sparkm";
	}

	public MaverickState getShootState()
	{
		return new MShoot(delegate(Point pos, int xDir)
		{
			shakeCamera(sendRpc: true);
			playSound("sparkmSpark", forcePlay: false, sendRpc: true);
			new TriadThunderProjCharged(sparkWeapon, pos, xDir, 1, player, player.getNextActorNetId(), rpc: true);
			new TriadThunderProjCharged(sparkWeapon, pos, -xDir, 1, player, player.getNextActorNetId(), rpc: true);
		}, null);
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			new SparkMPunchState(),
			getShootState(),
			new SparkMDashPunchState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[2]
		{
			getShootState(),
			new SparkMDashPunchState()
		}.GetRandomItem();
	}

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (sprite.name.Contains("punch") && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			punchWeapon.applyDamage(damagable, weakness: false, this, 199);
		}
		if (sprite.name.Contains("shoot") && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			sparkWeapon.applyDamage(damagable, weakness: false, this, 201);
		}
		if (sprite.name.Contains("fall") && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			float damagePercent = 0f;
			if (deltaPos.y > 100f * Global.spf)
			{
				damagePercent = 0.5f;
			}
			if (deltaPos.y > 200f * Global.spf)
			{
				damagePercent = 0.75f;
			}
			if (deltaPos.y > 300f * Global.spf)
			{
				damagePercent = 1f;
			}
			if (damagePercent > 0f)
			{
				stompWeapon.applyDamage(damagable, weakness: false, this, 200, stompWeapon.damager.damage * damagePercent);
			}
		}
	}
}
