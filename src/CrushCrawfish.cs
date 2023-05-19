using System.Collections.Generic;

namespace MMXOnline;

public class CrushCrawfish : Maverick
{
	public Weapon meleeWeapon;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.CrushCGeneric, 155);
	}

	public static Weapon getMeleeWeapon(Player player)
	{
		return new Weapon(WeaponIds.CrushCGeneric, 155, new Damager(player, 1f, 0, 0f));
	}

	public CrushCrawfish(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(CrushCShootArmState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(CrushCDashState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.5f));
		weapon = getWeapon();
		meleeWeapon = getMeleeWeapon(player);
		awardWeaponId = WeaponIds.SpinningBlade;
		weakWeaponId = WeaponIds.TriadThunder;
		weakMaverickWeaponId = WeaponIds.VoltCatfish;
		netActorCreateId = NetActorCreateId.CrushCrawfish;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 36;
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		bool isJumping = state is MJump || state is MFall;
		if (state is MIdle || state is MRun || isJumping)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(new CrushCShootArmState());
			}
			else if (base.input.isPressed("special1", player))
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new CrushCDashState());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "crushc";
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] summonerStates() {
		var shootState = new CrushCShootArmState();
		return new MaverickState[] {
			shootState,
			shootState,
			getShootState(isAI: true),
			new CrushCDashState()
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (enemyDist <= 110) {
			aiStates.Add(new CrushCShootArmState());
		}
		aiStates.Add(getShootState(isAI: true));
		aiStates.Add(new CrushCDashState());

		return aiStates.ToArray();
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("crushcShoot", forcePlay: false, sendRpc: true);
			new CrushCProj(weapon, pos, xDir, player, player.getNextActorNetId(), sendRpc: true);
		}, null);
		if (isAI)
		{
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 2, 0.05f);
		}
		return mshoot;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.EndsWith("_dash") && grounded)
		{
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.CrushCGrab,
				player, 0f, 0, 0f, this
			);
		}
		return null;
	}
}
