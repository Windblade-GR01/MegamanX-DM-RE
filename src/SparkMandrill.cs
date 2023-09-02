using System.Collections.Generic;

namespace MMXOnline;

public class SparkMandrill : Maverick
{
	public SparkMPunchWeapon punchWeapon;

	public SparkMSparkWeapon sparkWeapon;

	public SparkMStompWeapon stompWeapon;

	public SparkMPunchWeapon airPunchWeapon;

	public SparkMandrill(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		isHeavy = true;
		punchWeapon = new SparkMPunchWeapon(player);
		sparkWeapon = new SparkMSparkWeapon(player);
		stompWeapon = new SparkMStompWeapon(player);
		airPunchWeapon = new SparkMPunchWeapon(player);
		airPunchWeapon.damager.damage = 2;

		stateCooldowns.Add(typeof(SparkMPunchState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(SparkMDashPunchState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 1.5f));
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 1.5f));
		spriteToCollider.Add("dash_punch", getDashCollider());
		weapon = new Weapon(WeaponIds.SparkMGeneric, 94);
		awardWeaponId = WeaponIds.ElectricSpark;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		netActorCreateId = NetActorCreateId.SparkMandrill;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 50;
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		bool isJumping = state is MFall || state is MJump;

		if (state is MIdle || state is MRun || isJumping)
		{
			if (specialPressed() && !isJumping)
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
		if ((state is MJump || state is MFall) && base.input.isHeld("up", player))
		{
			CollideData hit = Global.level.checkCollisionActor(this, 0f, -15f);
			if (vel.y < 0f && hit?.gameObject is Wall wall && !wall.topWall)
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
			playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
			new TriadThunderProjCharged(sparkWeapon, pos, xDir, 1, player, player.getNextActorNetId(), rpc: true);
			new TriadThunderProjCharged(sparkWeapon, pos, -xDir, 1, player, player.getNextActorNetId(), rpc: true);
		}, null);
	}

	
	public override MaverickState[] summonerStates() {
		var shootState = new SparkMPunchState();
		return new MaverickState[] {
			shootState,
			shootState,
			getShootState(),
			new SparkMDashPunchState(),
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
			if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		aiStates.Add(new SparkMDashPunchState());
		aiStates.Add(new SparkMPunchState());
		if (enemyDist <= 40) {
			aiStates.Add(getShootState());
		} else {
			aiStates.Add(new MRun());
		}
		return aiStates.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("dash_punch"))
		{
			if (grounded) {
				return new GenericMeleeProj(
					punchWeapon, centerPoint, ProjIds.SparkMPunch,
					player, owningActor: this
				);
			} else {
				return new GenericMeleeProj(
					airPunchWeapon, centerPoint, ProjIds.SparkMPunch,
					player, owningActor: this
				);
			}
		} else if (sprite.name.Contains("punch")) {
			return new GenericMeleeProj(
				airPunchWeapon, centerPoint, ProjIds.SparkMPunch,
				player, owningActor: this
			);
		}
		if (sprite.name.Contains("shoot"))
		{
			return new GenericMeleeProj(
				sparkWeapon, centerPoint, ProjIds.SparkMSpark,
				player, owningActor: this
			);
		}
		if (sprite.name.Contains("fall"))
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
				return new GenericMeleeProj(
					stompWeapon, centerPoint, ProjIds.GBeetleStomp,
					player, stompWeapon.damager.damage * damagePercent,
					owningActor: this
				);
			}
		}
		return null;
	}
}
