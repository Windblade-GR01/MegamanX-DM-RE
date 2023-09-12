using System.Collections.Generic;

namespace MMXOnline;

public class BoomerKuwanger : Maverick
{
	public BoomerKBoomerangWeapon boomerangWeapon = new BoomerKBoomerangWeapon();

	public BoomerKDeadLiftWeapon deadLiftWeapon;

	private BoomerKBoomerangProj internalBoomerangProj;

	public BoomerKBoomerangProj boomerangProj {
		get {
			if (internalBoomerangProj != null && internalBoomerangProj.destroyed) {
				internalBoomerangProj = null;
			}
			return internalBoomerangProj;
		}
		set {
			if (internalBoomerangProj != null && !internalBoomerangProj.destroyed) {
				internalBoomerangProj.destroySelf();
			}
			internalBoomerangProj = value;
		}
	} 

	public bool bald;

	public float dashSoundCooldown;

	public float teleportCooldown;

	public float aiAproachCooldown = 0;

	public BoomerKuwanger(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(BoomerKDeadLiftState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		deadLiftWeapon = new BoomerKDeadLiftWeapon(player);
		gravityModifier = 1.25f;
		weapon = new Weapon(WeaponIds.BoomerKGeneric, 97);
		awardWeaponId = WeaponIds.Boomerang;
		weakWeaponId = WeaponIds.Torpedo;
		weakMaverickWeaponId = WeaponIds.LaunchOctopus;
		netActorCreateId = NetActorCreateId.BoomerKuwanger;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 40;
		usesAmmo = true;
		barIndexes = (58, 47);
		grayAmmoLevel = 8;
	}

	public override void update() {
		base.update();
		Helpers.decrementTime(ref dashSoundCooldown);
		Helpers.decrementTime(ref teleportCooldown);
		Helpers.decrementTime(ref aiAproachCooldown);
		if (!(state is BoomerKTeleportState)) {
			rechargeAmmo(4f);
		}
		if (!ownedByLocalPlayer) {
			return;
		}
		if (bald && boomerangProj == null) {
			bald = false;
		}
		if (sprite.name == "boomerk_catch" && sprite.isAnimOver()) {
			changeSpriteFromName(state.sprite, resetFrame: true);
		}
		if (aiBehavior == MaverickAIBehavior.Control) {
			if (state.canActGround || state.canActAir) {
				if (state is not BoomerKDashState && !state.canActAir) {
					if (base.input.isHeld("left", player)) {
						xDir = -1;
						changeState(new BoomerKDashState("left"));
						return;
					}
					if (base.input.isHeld("right", player)) {
						xDir = 1;
						changeState(new BoomerKDashState("right"));
						return;
					}
				}
				string dashControl;
				if (shootPressed() && !bald) {
					changeState(getShootState());
				} else if (specialPressed() && !bald && !state.canActAir) {
					changeState(new BoomerKDeadLiftState());
				} else if (
					player.dashPressed(out dashControl) &&
					teleportCooldown == 0f && !bald && ammo >= 8f
					&& ctfFlag == null
				) {
					deductAmmo(8);
					changeState(new BoomerKTeleportState());
				}
			}
			if (!bald &&
				state is BoomerKTeleportState teleportState &&
				teleportState.onceTeleportInSound &&
				specialPressed()
			) {
				changeState(new BoomerKDeadLiftState());
			}
		}
		/*else {
			if (bald || (!(state is MIdle) && !(state is MRun) && !(state is BoomerKDashState))) {
				return;
			}
			foreach (Player enemyPlayer in Global.level.players) {
				if (enemyPlayer.character != null && enemyPlayer != player) {
					Character chr = enemyPlayer.character;
					if (!chr.canBeDamaged(player.alliance, player.id, null)) {
						break;
					}
					if (isFacing(chr) && getCenterPos().distanceTo(chr.getCenterPos()) < 10f) {
						changeState(new BoomerKDeadLiftState());
					}
				}
			}
		}*/
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 180;
	}

	public override string getMaverickPrefix()
	{
		return "boomerk";
	}

	public MaverickState getShootState()
	{
		return new MShoot(delegate(Point pos, int xDir)
		{
			bald = true;
			playSound("boomerkBoomerang", forcePlay: false, sendRpc: true);
			float throwDirAngle = 25f;
			Point inputDir = base.input.getInputDir(player);
			if (inputDir.x != 0f && inputDir.y == 0f)
			{
				throwDirAngle = 0f;
			}
			else if (inputDir.x != 0f && inputDir.y != 0f)
			{
				throwDirAngle = 30 * MathF.Sign(inputDir.y);
			}
			else if (inputDir.x == 0f && inputDir.y != 0f)
			{
				throwDirAngle = 60 * MathF.Sign(inputDir.y);
			}
			boomerangProj = new BoomerKBoomerangProj(
				boomerangWeapon, pos, xDir, this, throwDirAngle,
				player, player.getNextActorNetId(), sendRpc: true
			);
		}, null);
	}

	public override MaverickState[] summonerStates() {
		var shootState = getShootState();
		var grabState = new BoomerKDeadLiftState();
		return new MaverickState[] {
			shootState,
			shootState,
			grabState,
			grabState
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		bool canGrabTarget = (
			target is Character chara && chara.canBeGrabbed(player.id, (int)ProjIds.BoomerKDeadLift) ||
			target is Maverick mvrk && mvrk.canBeGrabbed(player.id, (int)ProjIds.BoomerKDeadLift)
		);

		if (!bald && enemyDist <= 25 && canGrabTarget) {
			aiStates.Add(new BoomerKDeadLiftState());
		}
		if ((enemyDist >= 26 && canGrabTarget || enemyDist <= 80 && !canGrabTarget) &&
			(bald || Helpers.randomRange(0, 3) == 3
		)) {
			aiStates.Add(new BoomerKTeleportState());
		}
		if (!bald && (enemyDist > 25 || Helpers.randomRange(0, 1) == 1)) {
			aiStates.Add(getShootState());
		}

		return aiStates.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("boomerk_deadlift"))
		{
			return new GenericMeleeProj(deadLiftWeapon, centerPoint, ProjIds.BoomerKDeadLift, player, 0f, 0, 0f, this);
		}
		return null;
	}

	public void setTeleportCooldown()
	{
		teleportCooldown = 0.15f;
	}
}
