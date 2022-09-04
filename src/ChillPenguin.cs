namespace MMXOnline;

public class ChillPenguin : Maverick
{
	public ChillPIceShotWeapon iceShotWeapon = new ChillPIceShotWeapon();

	public ChillPIceStatueWeapon iceStatueWeapon = new ChillPIceStatueWeapon();

	public ChillPIceBlowWeapon iceWindWeapon = new ChillPIceBlowWeapon();

	public ChillPBlizzardWeapon blizzardWeapon = new ChillPBlizzardWeapon();

	public ChillPSlideWeapon slideWeapon;

	public ChillPenguin(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		useHitboxes = true;
		slideWeapon = new ChillPSlideWeapon(player);
		stateCooldowns.Add(typeof(ChillPIceBlowState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		stateCooldowns.Add(typeof(ChillPSlideState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.5f));
		stateCooldowns.Add(typeof(ChillPBlizzardState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 3f));
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		spriteToCollider.Add("slide", getDashCollider());
		awardWeaponId = WeaponIds.ShotgunIce;
		weakWeaponId = WeaponIds.FireWave;
		weakMaverickWeaponId = WeaponIds.FlameMammoth;
		netActorCreateId = NetActorCreateId.ChillPenguin;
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
			if (shootPressed())
			{
				changeState(getShootState(isAI: false));
			}
			else if (specialPressed())
			{
				changeState(new ChillPIceBlowState());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new ChillPSlideState(isAI: false));
			}
			else if (base.input.isPressed("down", player))
			{
				player.removeOwnedIceStatues();
			}
		}
		else if ((state is MJump || state is MFall) && base.input.isHeld("special1", player) && vel.y < 0f && Global.level.checkCollisionActor(this, 0f, -65f) != null)
		{
			changeState(new ChillPBlizzardState(isAI: false));
		}
	}

	public override string getMaverickPrefix()
	{
		return "chillp";
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			new ChillPIceProj(iceShotWeapon, pos, xDir, player, base.input.isHeld("down", player) ? 1 : 0, player.getNextActorNetId(), null, rpc: true);
		}, null);
		if (isAI)
		{
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.5f);
		}
		return mshoot;
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: true),
			new ChillPIceBlowState(),
			new ChillPSlideState(isAI: true)
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[2]
		{
			getShootState(isAI: true),
			new ChillPIceBlowState()
		}.GetRandomItem();
	}

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (isSlidingAndCanDamage() && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			slideWeapon.applyDamage(damagable, weakness: false, this, 225);
		}
	}

	public bool isSlidingAndCanDamage()
	{
		if (sprite.name.EndsWith("slide"))
		{
			return MathF.Abs(deltaPos.x) > 1.66f;
		}
		return false;
	}
}
