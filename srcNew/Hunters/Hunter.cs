using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class Hunter : Actor, IDamagable {
	// Root player.
	public Player player;
	public string maverickSpriteName;
	// State.
	public HunterState hunterState;
	// HP variables.
	public double health = 10;
	public double maxHealth = 10;
	public double shieldHealth = 0;
	public double maxShieldHealth = 0;
	public double shieldRegenTimer = 0;
	public double mercyFrames = 0;
	public double healAmount = 0;
	public double healTime = 4;
	public bool healSoundPlayed = false;

	// Movement variables.
	public float walkSpeed = 1.5f;
	public float jumpSpeed = -5.325f;
	public float wallJumpSpeed = 2f;
	public float gravity {
		get {
			if (isUnderwater()) return 0.125f;
			return 0.25f;
		}
	}
	public float terminalGravity {
		get {
			if (isUnderwater()) return 2.875f;
			return 5.75f;
		}
	}
	public float wallJumpTime = 0;
	public int wallJumpDir = 1;
	public float maxWallJumpTime = 4f;
	bool wasInWater = false;
	public bool canFall = false;
	public bool canDoubleJump = false;
	int checkLadderDownTime = 0;

	// Ai and control.
	public int slotNumber = -1;
	public int currentOffset;
	public bool isAI => player.character.selectedHunter != slotNumber;
	public Hunter leader => player.character.maverickHunters[player.character.selectedHunter];
	public Hunter[] team => player.character.maverickHunters;
	public Character character => player.character;
	public int hpBarPos = 40;
	public int aiCooldown = 0;
	public int maxAiCooldown = 45;

	// Creation function.
	public Hunter(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base("hoganmer_idle", pos, netId, ownedByLocalPlayer, false) {
		this.player = owner;
		maverickSpriteName = "vile";
		changeSprite("idle", resetFrame: true);
		useGravity = false;
		canFall = true;
		hunterState = new HtStandState(this);

		if (this.player != Global.level.mainPlayer) {
			zIndex = ++Global.level.autoIncCharZIndex;
		} else {
			zIndex = -1000000L;
		}
	}

	// -------------------------------------------------------------------------------------
	public override Collider getGlobalCollider() {
		return new Collider(
			new Rect(0f, 0f, 18f, 34f).getPoints(),
			isTrigger: false,
			this,
			isClimbable: false,
			isStatic: false,
			0,
			new Point(0f, 0f)
		);
	}

	// -------------------------------------------------------------------------------------
	// Main charcurrentOffset
	// -------------------------------------------------------------------------------------
	public override void preUpdate() {
		base.preUpdate();
		hunterState?.preUpdate();

		if (player.health == 0 && health > 0) {
			health = 0;
			shieldHealth = 0;
			
			changeState(new HtDeathState(this, true));
			int? assisterProjId = null;
			int? assisterWeaponId = null;
			Player killer = null;
			Player assister = null;
			int? weaponIndex = null;
			getKillerAndAssister(
				player, ref killer, ref assister, ref weaponIndex,
				ref assisterProjId, ref assisterWeaponId
			);
			creditHunterKill(killer, assister, weaponIndex);
		}
	}

	public override void update() {
		if (!ownedByLocalPlayer) {
			return;
		}

		// HP Recovery.
		bool healSoundPlayed = false;
		if (healAmount > 0) {
			if (healTime >= 4) {
				healAmount -= 1;
				health += 1;
				healTime = 0;
				if (health > maxHealth) {
					healAmount = 0;
					health = maxHealth;
				} else if (player == Global.level.mainPlayer)  {
					playSound("heal", forcePlay: true, sendRpc: true);
					healSoundPlayed = true;
				}
				if (healAmount <= 0) {
					healTime = 4;
				}
			} else {
				healTime += 1;
			}
		}

		// Shield regen.
		if (shieldHealth < maxShieldHealth) {
			if (shieldRegenTimer < 120) {
				shieldRegenTimer++;
			} else {
				shieldRegenTimer = 0;
				shieldHealth++;
				if (!healSoundPlayed) {
					playSound("heal", forcePlay: true, sendRpc: true);
				}
			}
		}

		updateProjectileCooldown();
		bool underWater = isUnderwater();
		if (grounded || underWater) {
			canDoubleJump = true;
		}
		if (ownedByLocalPlayer) {
			if (!isAI) {
				inputUpdate();
			}
			else {
				aiUpdate();
			}
			if (canFall && !grounded) {
				if (vel.y < terminalGravity * 60 || wasInWater != underWater) {
					vel.y += gravity * gravityModifier * gravityWellModifier * 60f;
					if (vel.y > terminalGravity * 60) vel.y = terminalGravity * 60f;
					wasInWater = underWater;
				}
			}
		}
		if (wallJumpTime > 0) {
			move(new Point(wallJumpSpeed * wallJumpDir * 60f, 0), true);
			wallJumpTime--;
		}
		base.update();
		hunterState?.update();

		if (pos.y > Global.level.killY && health > 0) {
			applyDamage(null, null, (float)(shieldHealth + health), null);
		}
	}

	public void walk() {
		if (isAI) {
			walkAI();
			return;
		}
		int movedir = 0;
		if (inputHeld("left")) movedir -= 1;
		if (inputHeld("right")) movedir += 1;

		if (movedir != 0 && wallJumpTime <= 0) {
			xDir = movedir;
			move(new Point(movedir * walkSpeed * 60, 0));
		}
	}

	public override void postUpdate() {
		base.postUpdate();
		hunterState?.postUpdate();
		if (ownedByLocalPlayer && slotNumber == character.selectedHunter) {
			changeRootPos();
		}
	}

	public void changeState(HunterState newState) {
		if (hunterState != newState) {
			HunterState oldState = hunterState;
			newState.hunter = this;
			changeSprite(newState.sprite, resetFrame: true);
			oldState?.onExit(newState);
			hunterState = newState;
			newState.onEnter(oldState);
		}
	}

	public virtual void inputUpdate() {
		bool wallJump = false;
		if (isNearWall() && vel.y >= 1) { wallJump = true; }

		if (hunterState?.ctrl == true) {
			if (grounded) {
				if (inputPressed("jump")) {
					if (inputHeld("down")) {
						checkLadderDownTime = 10;
					} else {
						changeState(new HtJumpState(this, false));
					}
				}
				else if ((inputHeld("left") ^ inputHeld("right")) && hunterState is not HtWalkState) {
					changeState(new HtWalkState(this));
				}
			}
			if (!grounded) {
				if (inputPressed("jump") && (canDoubleJump || wallJump)) {
					if (wallJump) {
						wallJumpTime = maxWallJumpTime;
						wallJumpDir = -xDir;
						new Anim(
							pos.addxy(9 * xDir, -2f), "wall_sparks",
							xDir, player.getNextActorNetId(),
							destroyOnEnd: true, sendRpc: true
						);
					} else {
						canDoubleJump = false;
					}
					changeState(new HtJumpState(this, true));
				}
			}
			if (canFall && !grounded && (vel.y / 60) < 0 && !inputHeld("jump")) {
				vel.y *= 0.5f;
			}

			if (inputPressed("weaponright")) {
				if (character.selectedHunter != 0 && inputHeld("left")
				&& team[0] != null && team[0].health > 0 && !team[0].destroyed) {
					character.changeHunter(0);
				}
				else if (character.selectedHunter != 1 && inputHeld("right")
				&& team[1] != null && team[1].health > 0 && !team[1].destroyed) {
					character.changeHunter(1);
				}
				else if (character.selectedHunter != 2 && inputHeld("up")
				&& team[2] != null && team[2].health > 0 && !team[2].destroyed) {
					character.changeHunter(2);
				}
				else if (character.selectedHunter != 3 && inputHeld("down")
				&& team[3] != null && team[3].health > 0 && !team[3].destroyed) {
					character.changeHunter(3);
				}
			}
		}
		checkLadderDown = checkLadderDownTime > 0;
		if (checkLadderDownTime > 0) checkLadderDownTime--;
	}

	public virtual bool isNearWall() {
		int movedir = 0;
		if (!isAI) {
			if (inputHeld("left")) movedir -= 1;
			if (inputHeld("right")) movedir += 1;
		} else {
			movedir = xDir;
		}
		if (movedir != 0) {
			List<CollideData> hits = Global.level.checkCollisionsActor(this, movedir, 0);
			foreach (CollideData colObj in hits) {
				if (colObj.gameObject is Wall wall && wall.collider.isClimbable) {
					return true;
				}
			}
		}
		return false;
	}

	// ---------------------------------------------------------------------------------
	// Input check
	public bool inputHeld(string button) {
		return player.input.isHeld(button, player);
	}

	public bool inputPressed(string button) {
		return player.input.isPressed(button, player);
	}

	// ---------------------------------------------------------------------------------
	// AI Stuff
	public virtual void aiUpdate() {
		bool wallJump = false;
		if (isNearWall() && vel.y >= 3) { wallJump = true; }

		if (aiCooldown > 0 && hunterState.ctrl) {
			aiCooldown--;
		}
		if (aiCooldown <= 0 && hunterState.ctrl) {
			Actor target = Global.level.getClosestTarget(
				pos,
				player.alliance, true,
				null, true
			);
			if (target != null) {
				if (pickAiAttack()) {
					float dist = target.pos.x - pos.x;
					if (dist < 0) xDir = -1;
					else if (dist > 0) xDir = 1;
					aiCooldown = maxAiCooldown;
					return;
				}
			}
		}
		if (hunterState.ctrl && MathF.Abs(leader.pos.x - pos.x) > followDistance() + 2) {
			if (Global.level.getTriggerList(this, 0f, 0f, null, typeof(JumpZone)).Count > 0) {
				if (grounded) {
					changeState(new HtJumpState(this, false));
				}
				else if ((canDoubleJump || wallJump) && vel.y >= 0) {
					if (wallJump) {
						wallJumpTime = maxWallJumpTime;
						wallJumpDir = -xDir;
						new Anim(
							pos.addxy(9 * xDir, -2f), "wall_sparks",
							xDir, player.getNextActorNetId(),
							destroyOnEnd: true, sendRpc: true
						);
					} else {
						canDoubleJump = false;
					}
					changeState(new HtJumpState(this, false));
				}
			}
			else if (grounded && hunterState is not HtWalkState) {
				changeState(new HtWalkState(this));
			}
		}
	}

	public virtual bool pickAiAttack() {
		return false;
	}

	public virtual void walkAI() {
		float dist = leader.pos.x - pos.x;
		if (MathF.Abs(dist) > followDistance()) {
			int movedir = 0;
			if (dist < 0) movedir = -1;
			else if (dist > 0) movedir = 1;

			if (movedir != 0) {
				xDir = movedir;
				move(new Point(movedir * walkSpeed * 60, 0));
			}
		}
	}

	public int followDistance() {
		if (grounded) {
			return currentOffset * 32;
		} else {
			return currentOffset * 10;
		}
	}

	public void changeRootPos() {
		float[] dist = {pos.x - character.pos.x, pos.y - character.pos.y };

		if (MathF.Abs(dist[0]) > 4) {
			character.pos.x += 4 * MathF.Sign(dist[0]);
		} else {
			character.pos.x = pos.x;
		}
		if (MathF.Abs(dist[1]) > 4) {
			character.pos.y += 4 * MathF.Sign(dist[1]);
		} else {
			character.pos.y = pos.y;
		}
	}

	// -------------------------------------------------------------------------------------
	// Damage interface
	public void setMaxHealth() {
		double hpMul = player.getHealthModifier();
		health = 10 * hpMul;
		maxHealth = 10 * hpMul;
		shieldHealth = (2+player.heartTanks) * hpMul;
		maxShieldHealth = 2 * hpMul;
	}

	public void applyDamage(Player attacker, int? weaponIndex, float damage, int? projId) {
		if (!ownedByLocalPlayer) {
			return;
		}
		if (damage > 0 && ownedByLocalPlayer) {
			if (shieldHealth > 0) {
				shieldHealth -= damage;
				if (shieldHealth < 0) {
					health += shieldHealth;
					shieldHealth = 0;
				}
			} else {
				health -= damage;
			}

			if (attacker != null && attacker != player && weaponIndex.HasValue && damage > 0) {
				damageHistory.Add(new DamageEvent(attacker, weaponIndex.Value, projId, envKillOnly: false, Global.time));
			}

			shieldRegenTimer = 0;
		}

		if (health <= 0f && ownedByLocalPlayer) {
			health = 0f;
			var isLastHunter = true;
			if (hunterState is not HtDeathState) {
				for (int i = character.selectedHunter + 1; i < character.selectedHunter + 4; i++) {
					if (team[(i % 4)] != null && team[(i % 4)].health > 0 && !team[(i % 4)].destroyed) {
						character.changeHunter(i % 4);
						isLastHunter = false;
						break;
					}
				}
				if (isLastHunter) {
					character.killPlayer(null, null, null, null);
				}

				changeState(new HtDeathState(this, !isLastHunter));
				int? assisterProjId = null;
				int? assisterWeaponId = null;
				Player killer = null;
				Player assister = null;
				getKillerAndAssister(
					player, ref killer, ref assister, ref weaponIndex,
					ref assisterProjId, ref assisterWeaponId
				);
				creditHunterKill(killer, assister, weaponIndex);
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId) {
		if (player.alliance != damagerAlliance && mercyFrames <= 0) {
			return true;
		}
		return false;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return (mercyFrames > 0);
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance) {
		return (health > 0 && health < maxHealth);
	}

	public void heal(float amount, bool allowStacking = true) {
		healAmount += amount;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false) {
		if (allowStacking || !(this.healAmount > 0f)) {
			commonHealLogic(healer, healAmount, player.health, player.maxHealth, drawHealText);
			addHealth(healAmount);
		}
	}

	public void addHealth(float amount) {
		if (player.health >= player.maxHealth) {
			player.fillSubtank(amount);
		}
		healAmount += amount;
	}

	public void updateHeal() {
		if (health >= maxHealth) {
			healAmount = 0f;
			healTime = 0;
		}
		if (healAmount > 0f && health > 0f)
		{
			healTime += (double)Global.spf;
			if (healTime > 0.05)
			{
				healTime = 0f;
				healAmount--;
				health++;
				if (health > maxHealth) health = maxHealth;
				if (player == Global.level.mainPlayer) {
					playSound("heal");
				}
			}
		}
	}

	public override void changeSprite(string spriteName, bool resetFrame) {
		if (resetFrame) {
			frameIndex = 0;
			frameTime = 0f;
			animTime = 0f;
		}
		base.changeSprite(maverickSpriteName + "_" + spriteName, resetFrame);
	}

	// ------------------------------------------------
	// Death state
	public void creditHunterKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			killer.addKill();
			if (Global.isHost && (
				Global.level.gameMode is TeamDeathMatch ||
				Global.level.isRaidBossMode() ||
				Global.level.isTripleTeamMode()
			)) {
				if (killer.alliance == 0) {
					Global.level.gameMode.bluePoints++;
				} else if (killer.alliance == 1) {
					Global.level.gameMode.redPoints++;
				} else if (killer.alliance == 2) {
					Global.level.gameMode.team3Points++;
				} else if (killer.alliance == 3) {
					Global.level.gameMode.team4Points++;
				}
				Global.level.gameMode.syncTeamScores();
			}
			killer.awardScrap();
			killer.onKillEffects();
		}
		if (assister != null && assister != player) {
			assister.addAssist();
			assister.awardScrap();
			assister.onKillEffects();
		}
		Global.level.gameMode.addKillFeedEntry(
			new KillFeedEntry(killer, assister, player, weaponIndex),
			sendRpc: ownedByLocalPlayer
		);
	}

	public override void onCollision(CollideData other) {
		base.onCollision(other);
		if (other.gameObject is KillZone) {
			applyDamage(null, null, (float)(shieldHealth + health), null);
		}
		if (other.gameObject is Ladder) {
			canDoubleJump = true;
		}
	}

	// -------------------------------------------------------------------------------------
	// Player comunication
	public static Point getHuntersCenterPoint(Point?[] positions) {
		float posX = positions[0].Value.x;
		float posY = positions[0].Value.y;
		int size = 1;

		while (positions[size] != null) {
			posX += positions[size].Value.x;
			posY += positions[size].Value.y;
			size++;
		}
		posX /= size;
		posY /= size;

		return new Point(posX, posY);
	}

	public override void render(float x, float y) {
		base.render(x, y);

		if (health <= 0) {
			return;
		}
		if ((Global.level.mainPlayer.id != player.id && player.alliance == Global.level.mainPlayer.alliance)
			|| (player.id == Global.level.mainPlayer.id && isAI)
		) {
			drawHPBar();
		}
	}

	public void drawHPBar() {
		float healthPct = (float)(health / maxHealth);
		float width = healthPct * 20f;
		float shieldWidth = (float)(shieldHealth / maxHealth) * 20f;
		Color color = new Color(64, 255, 64);

		if (healthPct <= 0.66 && healthPct >= 0.33) {
			color = new Color(255, 216, 64);
		}
		else if (healthPct < 0.33) {
			color = new Color(255, 64, 64);
		}

		DrawWrappers.DrawRect(pos.x - 11f, pos.y - 5f - hpBarPos, pos.x + 11f, pos.y - hpBarPos, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
		DrawWrappers.DrawRect(pos.x - 10f, pos.y - 4f - hpBarPos, pos.x - 10f + width, pos.y - 1f - hpBarPos, filled: true, color, 0f, 999999L);
		if (shieldHealth > 0) {
			var shieldColor = new Color(128, 128, 255);
			DrawWrappers.DrawRect(pos.x - 10f, pos.y - 4f - hpBarPos, pos.x - 10f + shieldWidth, pos.y - 1f - hpBarPos, filled: true, shieldColor, 0f, 999999L);
		}
	}
}
