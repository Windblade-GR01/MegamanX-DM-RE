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
	public double mercyFrames = 0;
	public float walkSpeed = 1.6f;
	public float jumpSpeed = -5f;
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
	bool wasInWater = false;
	public bool canFall = false;
	public bool canDoubleJump = false;
	int checkLadderDownTime = 0;

	// Ai and control.
	public int slotNumber = -1;
	public bool isAI => player.character.selectedHunter != slotNumber;
	public Hunter leader => player.character.maverickHunters[player.character.selectedHunter];
	public Hunter[] team => player.character.maverickHunters;
	public Character character => player.character;

	public Hunter(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base("hoganmer_idle", pos, netId, ownedByLocalPlayer, false) {
		this.player = owner;
		maverickSpriteName = "vile";
		changeSprite("idle", resetFrame: true);
		useGravity = false;
		canFall = true;
		hunterState = new HtStandState(this);
	}

	// -------------------------------------------------------------------------------------
	public int getOffset() {
		if (slotNumber - character.selectedHunter < 0)
			return 4 + (slotNumber - character.selectedHunter);
		else
			return slotNumber - character.selectedHunter;
	}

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
	// Main char
	// -------------------------------------------------------------------------------------
	public override void preUpdate() {
		base.preUpdate();
		hunterState?.preUpdate();

		if (player.health == 0) {
			health = 0;
			shieldHealth = 0;
			changeState(new HtDeathState(this, true));
		}
	}

	public override void update() {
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
		base.update();
		hunterState?.update();
	}

	public void walk() {
		if (isAI) {
			walkAI();
			return;
		}
		int movedir = 0;
		if (player.input.isHeld("left", player)) movedir -= 1;
		if (player.input.isHeld("right", player)) movedir += 1;

		if (movedir != 0) {
			xDir = movedir;
			move(new Point(movedir * walkSpeed * 60, 0));
		}
	}

	public override void postUpdate() {
		base.postUpdate();
		hunterState?.postUpdate();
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
		if (hunterState?.ctrl == true) {
			if (grounded) {
				if (player.input.isPressed("jump", player)) {
					if (player.input.isHeld("down", player)) {
						checkLadderDownTime = 10;
					} else {
						changeState(new HtJumpState(this, false));
					}
				}
				else if ((player.input.isHeld("left", player) ^ player.input.isHeld("right", player))) {
					changeState(new HtWalkState(this));
				}
			}
			if (!grounded) {
				if (player.input.isPressed("jump", player) && canDoubleJump) {
					changeState(new HtJumpState(this, true));
					canDoubleJump = false;
				}
			}
			if (canFall && !grounded && (vel.y / 60) < 0 && !player.input.isHeld("jump", player)) {
				vel.y *= 0.5f;
			}

			if (player.input.isPressed("weaponright", player)) {
				if (player.input.isHeld("left", player) && team[0]?.health > 0) {
					character.selectedHunter = 0;
				}
				else if (player.input.isHeld("right", player) && team[1]?.health > 0) {
					character.selectedHunter = 1;
				}
				else if (player.input.isHeld("up", player) && team[2]?.health > 0) {
					character.selectedHunter = 2;
				}
				else if (player.input.isHeld("down", player) && team[3]?.health > 0) {
					character.selectedHunter = 3;
				}
			}
		}
		checkLadderDown = checkLadderDownTime > 0;
		if (checkLadderDownTime > 0) checkLadderDownTime--;
	}

	// ---------------------------------------------------------------------------------
	// AI Stuff
	public virtual void aiUpdate() {
		if (MathF.Abs(leader.pos.x - pos.x) > followDistance() + 2) {
			if (Global.level.getTriggerList(this, 0f, 0f, null, typeof(JumpZone)).Count > 0) {
				if (grounded) {
					changeState(new HtJumpState(this, false));
				}
				else if (canDoubleJump && vel.y >= 0) {
					canDoubleJump = false;
					changeState(new HtJumpState(this, false));
				}
			}
			else if (grounded) {
				changeState(new HtWalkState(this));
			}
		}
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
		if (grounded)
			return getOffset() * 31;
		else
			return getOffset() * 10;
	}

	// -------------------------------------------------------------------------------------
	// Damage interface
	public void setMaxHealth() {
		double hpMul = player.getHealthModifier();
		health = 10 * hpMul;
		maxHealth = 10 * hpMul;
		shieldHealth = player.heartTanks * hpMul;
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId) {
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
			}
			else {
				health -= damage;
			}
		}

		if (health <= 0f && ownedByLocalPlayer) {
			health = 0f;
			var isLastHunter = true;
			if (hunterState is not HtDeathState) {
				for (int i = character.selectedHunter + 1; i < character.selectedHunter + 4; i++) {
					if (team[(i % 4)].health > 0) {
						character.selectedHunter = (i % 4);
						isLastHunter = false;
						break;
					}
				}
				if (isLastHunter) {
					character.killPlayer(null, null, null, null);
				}

				changeState(new HtDeathState(this, false));
				int? assisterProjId = null;
				int? assisterWeaponId = null;
				Player killer = null;
				Player assister = null;
				getKillerAndAssister(
					ref killer, ref assister, ref weaponIndex,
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

	public bool canBeHealed(int healerAlliance) {
		return (health > 0 && health < maxHealth);
	}

	public void heal(float healAmount, bool allowStacking = true) {
		health += healAmount;
	}

	public override void changeSprite(string spriteName, bool resetFrame) {
		base.changeSprite(maverickSpriteName + "_" + spriteName, resetFrame);
	}

	// ------------------------------------------------
	// Death state
	public void creditHunterKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			killer.addKill();
			if (Global.level.gameMode is TeamDeathMatch && Global.isHost) {
				if (player.alliance == 1) {
					Global.level.gameMode.bluePoints++;
				}
				if (player.alliance == 0) {
					Global.level.gameMode.redPoints++;
				}
				Global.level.gameMode.syncTeamScores();
			}
			killer.awardScrap(1);
		}
		if (assister != null && assister != player) {
			assister.addAssist();
			assister.addKill();
			assister.awardScrap(1);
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
		float width = healthPct * 30f;
		float shieldWidth = (float)(shieldHealth / maxHealth) * 30f;
		Color color = new Color(64, 255, 64);

		if (healthPct <= 0.66 && healthPct >= 0.33) {
			color = new Color(255, 216, 64);
		}
		else if (healthPct < 0.33) {
			color = new Color(255, 64, 64);
		}

		float yOff = 40f;
		DrawWrappers.DrawRect(pos.x - 16f, pos.y - 5f - yOff, pos.x + 16f, pos.y - yOff, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
		DrawWrappers.DrawRect(pos.x - 15f, pos.y - 4f - yOff, pos.x - 15f + width, pos.y - 1f - yOff, filled: true, color, 0f, 999999L);
		if (shieldHealth > 0) {
			var shieldColor = new Color(128, 128, 255);
			DrawWrappers.DrawRect(pos.x - 15f, pos.y - 4f - yOff, pos.x - 15f + shieldWidth, pos.y - 1f - yOff, filled: true, shieldColor, 0f, 999999L);
		}
	}
}