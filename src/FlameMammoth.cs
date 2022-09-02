namespace MMXOnline;

public class FlameMammoth : Maverick
{
	public FlameMStompWeapon stompWeapon;

	public FlameMammoth(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stompWeapon = new FlameMStompWeapon(player);
		stateCooldowns.Add(typeof(FlameMOilState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		isHeavy = true;
		useHitboxes = true;
		awardWeaponId = WeaponIds.FireWave;
		weakWeaponId = WeaponIds.Tornado;
		weakMaverickWeaponId = WeaponIds.StormEagle;
		netActorCreateId = NetActorCreateId.FlameMammoth;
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
				changeState(new FlameMOilState());
			}
		}
		else if ((state is MJump || state is MFall) && base.input.isPressed("dash", player) && getDistFromGround() > 75f)
		{
			changeState(new FlameMJumpPressState());
		}
	}

	public override string getMaverickPrefix()
	{
		return "flamem";
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot shootState = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("flamemShoot", forcePlay: false, sendRpc: true);
			new FlameMFireballProj(new FlameMFireballWeapon(), pos, xDir, player.input.isHeld("down", player), player, player.getNextActorNetId(), rpc: true);
		}, null);
		if (isAI)
		{
			shootState.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.5f);
		}
		return shootState;
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: true),
			new FlameMOilState(),
			new MJumpStart()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: true),
			new FlameMOilState(),
			new MJumpStart()
		}.GetRandomItem();
	}

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (sprite.name.Contains("fall") && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			float damage = 0f;
			if (deltaPos.y > 100f * Global.spf)
			{
				damage = 2f;
			}
			if (deltaPos.y > 200f * Global.spf)
			{
				damage = 4f;
			}
			if (deltaPos.y > 300f * Global.spf)
			{
				damage = 6f;
			}
			if (damage > 0f)
			{
				stompWeapon.applyDamage(damagable, weakness: false, this, 220, damage);
			}
		}
	}
}
