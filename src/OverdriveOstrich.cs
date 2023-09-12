using System;
using System.Collections.Generic;

namespace MMXOnline;

public class OverdriveOstrich : Maverick
{
	public float dashDist;

	public float baseSpeed;

	public float accSpeed;

	public int lastDirX;

	public float crystalizeCooldown;

	public float dustSpeed => 300f;

	public float skidSpeed => 300f;

	public float damageSpeed => 299f;

	public float wallSkidSpeed => 300f;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.OverdriveOGeneric, 149);
	}

	public OverdriveOstrich(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(OverdriveOShootState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(OverdriveOShoot2State), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 2f));
		stateCooldowns.Add(typeof(OverdriveOJumpKickState), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 1f));
		weapon = getWeapon();
		awardWeaponId = WeaponIds.SonicSlicer;
		weakWeaponId = WeaponIds.CrystalHunter;
		weakMaverickWeaponId = WeaponIds.CrystalSnail;
		netActorCreateId = NetActorCreateId.OverdriveOstrich;
		netOwner = player;
		canDoubleJump = true;
		baseSpeed = 10;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Helpers.decrementTime(ref crystalizeCooldown);
		if (lastDirX != xDir) {
			accSpeed = 0f;
			dashDist = 0f;
		}
		lastDirX = xDir;
		if (state is MRun || (
			input.checkXDir(player) != 0 && (
				state is MJumpStart ||
				state is MJump || 
				state is MFall ||
				state is MLand ||
				state is OverdriveOShootState ||
				state is OverdriveOShoot2State
			)
		)) {
			dashDist += accSpeed * Global.spf;
			accSpeed += Global.spf * 800f;
			if (accSpeed > 300f)
			{
				accSpeed = 300f;
			}
		}
		else if (
			!state.canActAir &&
			!state.canActGround &&
			state is not MJumpStart &&
			state is not MJump && 
			state is not MFall &&
			state is not MLand &&
			state is not OverdriveOSkidState &&
			state is not OverdriveOJumpKickState &&
			state is not OverdriveOShootState &&
			state is not OverdriveOShoot2State
		) {
			accSpeed = 0f;
		}
		if (state.canActGround || state.canActAir || state is OverdriveOShootState || state is OverdriveOShoot2State) {
			float inputDir = input.checkXDir(player);
			if (inputDir != (float)xDir) {
				accSpeed = Helpers.lerp(accSpeed, 0f, Global.spf * 5f);
			}
		}
		if (state is OverdriveOShootState || state is OverdriveOShoot2State) {
			bool canMove = input.checkXDir(player) == xDir;
			Point moveAmount = new Point(getRunSpeed() * (float)xDir, 0f);
			if (moveAmount.magnitude > 0f) {
				move(moveAmount);
			}
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state.canActGround) {
			if (base.input.isPressed("shoot", player)) {
				changeState(new OverdriveOShootState());
			} else if (base.input.isPressed("special1", player)) {
				changeState(new OverdriveOShoot2State());
			} else if (base.input.isPressed("dash", player) && ctfFlag == null) {
				changeState(new OverdriveOJumpKickState());
			}
		} else if (state.canActAir) {
			if (base.input.isPressed("shoot", player)) {
				changeState(new OverdriveOShootState());
			} else if (base.input.isPressed("special1", player)) {
				changeState(new OverdriveOShoot2State());
			}
		}
	}

	public override float getRunSpeed()
	{
		if (ctfFlag != null) {
			return 96;
		}
		float speed = baseSpeed + accSpeed;
		if (!state.canActAir &&
			!state.canActGround &&
			state is not MJumpStart &&
			state is not MJump && 
			state is not MFall &&
			state is not MLand &&
			state is not OverdriveOSkidState &&
			state is not OverdriveOJumpKickState &&
			state is not OverdriveOShootState &&
			state is not OverdriveOShoot2State
		) {
			return Math.Max(100, speed);
		}
		return speed;
	}

	public override float getDashSpeed()
	{
		if (getRunSpeed() > 150f)
		{
			return 1f;
		}
		return dashSpeed;
	}

	public override string getMaverickPrefix()
	{
		return "overdriveo";
	}

	public override MaverickState[] summonerStates() {
		var shootState = new OverdriveOShootState();
		return new MaverickState[] {
			shootState,
			shootState,
			new OverdriveOShoot2State(),
			new OverdriveOJumpKickState(),
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		aiStates.Add(new OverdriveOShootState());
		if (enemyDist <= 60) {
			aiStates.Add(new OverdriveOShoot2State());
		}
		if (enemyDist <= 120) {
			aiStates.Add(new OverdriveOJumpKickState());
		}
		return aiStates.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("skip"))
		{
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.OverdriveOMelee,
				player, 2f, 13, 1.5f,
				owningActor: this
			);
		}
		/*
		if (sprite.name.EndsWith("_run") && MathF.Abs(deltaPos.x) >= damageSpeed * Global.spf)
		{
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.OverdriveOMelee,
				player, 2f, 13, 1f,
				owningActor: this
			);
		}
		*/
		return null;
	}

	/*
	public override void updateProjFromHitbox(Projectile proj)
	{
		if (sprite.name.EndsWith("_run"))
		{
			if (MathF.Abs(deltaPos.x) >= damageSpeed * Global.spf)
			{
				proj.damager.damage = 2f;
			}
			else
			{
				proj.damager.damage = 0f;
			}
		}
	}
	*/
}
