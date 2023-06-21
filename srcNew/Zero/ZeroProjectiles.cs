using System;
using SFML.Graphics;

namespace MMXOnline;

public class AwakenedSaberProj : Projectile {
	public AwakenedSaberProj(
		int saberId, float maxTime,
		Weapon weapon, Point pos,
		int xDir, Player player,
		ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 300f, 2f,
		player, "zsaber_shot", 0, 0.25f,
		netProjId, player.ownedByLocalPlayer
	) {
		if (maxTime > 4) {
			maxTime = 4;
		}
		reflectable = true;
		destroyOnHit = true;
		fadeOnAutoDestroy = true;
		this.maxTime = maxTime;
		projId = (int)NewProjIds.AwakenedZeroSaber;
		Character character = player.character;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir, new byte[] { (byte)saberId , (byte)(maxTime*60f)});
		}
		projId = saberId;
	}
}

public abstract class ZeroGroundAttackState : CharState {
	private bool fired;

	private string sound;
	private int attackNum;

	private int projFrame = Int32.MaxValue;
	private float projMaxTime = 0.2f;
	private int projId = (int)ProjIds.ZSaber1;
	private int comboFrame = Int32.MaxValue;

	public ZeroGroundAttackState(int attackNum) : base(getSpr(attackNum)) {
		if (attackNum == 0) {
			sound = "saber1";
			projMaxTime = 0.2f;
			projId = (int)ProjIds.ZSaber1;
			comboFrame = 6;
			projFrame = 5;
		} else if (attackNum == 1) {
			sound = "saber2";
			projMaxTime = 0.2f;
			projId = (int)ProjIds.ZSaber2;
			comboFrame = 5;
			projFrame = 4;
		} else if (attackNum == 2) {
			sound = "saber3";
			projMaxTime = 0.5f;
			projId = (int)ProjIds.ZSaber3;
			projFrame = 5;
		} else if (attackNum == 3 || attackNum == 4) {
			sound = "saber1";
			projMaxTime = 0.2f;
			projId = (int)ProjIds.ZSabercrouch;
			projFrame = 4;
			if (attackNum == 4) {
				sound = "saber3";
				projMaxTime = 0.5f;
			}
		} else if (attackNum == 5) {
			sound = "saber3";
			projMaxTime = 0.25f;
			projId = (int)ProjIds.Shippuuga;
			projFrame = 4;
		}
		this.attackNum = attackNum;
	}

	public override void update() {
		base.update();
		if (character.isAwakenedZero() && character.frameIndex >= projFrame && !fired) {
			fired = true;
			if (attackNum != 2) {
			character.playSound("saberShot", forcePlay: false, sendRpc: true);}
			if (attackNum == 2) {
			character.playSound("AzsaberX5", forcePlay: false, sendRpc: true);}
			new AwakenedSaberProj(
				projId, projMaxTime,
				player.zSaberWeapon,
				character.pos.addxy(30 * character.xDir, -20f),
				character.xDir,
				player,
				player.getNextActorNetId(),
				rpc: true
			);
		}
		if (attackNum < 2 && character.sprite.frameIndex >= comboFrame) {
			int attackDir = character.getZeroAttackYDir();
			bool lenientAttackPressed = (
				player.input.isPressed("shoot", player) ||
				character.framesSinceLastAttack < 5
			);
			if (attackNum >= 1) {
				if (attackDir == -1 && character.updateZeroGroundUpCommands()) { return; }
				if (attackDir == 1 && character.updateZeroDownSpCommands()) { return; }
				if (attackDir == 0 && character.updateZeroGroundSpecials()) { return; }
			}
			if (lenientAttackPressed) {
				if (character.isAwakenedGenmuZero() && attackNum >= 1) {
					character.changeState(new GenmuState(), forceChange: true);
					return;
				}
				ZeroGroundAttackState targetState;
				if (attackNum == 0) {
					targetState = new ZeroSlash2();
				} else if (attackDir == 1) {
					targetState = new ZeroSlashCrouchEx();
				} else {
					targetState = new ZeroSlash3();
				}
				character.changeState(targetState, true);
				return;
			}
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.turnToInput(player.input, player);
		character.playSound(sound, forcePlay: false, sendRpc: true);
	}

	public static string getSpr(int attackNum) {
		if (attackNum == 0) {
			return "attack";
		} else if (attackNum == 1) {
			return "attack2";
		} else if (attackNum == 2) {
			return "attack3";
		} else if (attackNum == 3 || attackNum == 4) {
			return "attack_crouch";
		} else if (attackNum == 5) {
			return "attack_dash2";
		}
		return "attack";
	}
}

public class ZeroSlash1: ZeroGroundAttackState {
	public ZeroSlash1() : base(0) {
	}
}
public class ZeroSlash2: ZeroGroundAttackState {
	public ZeroSlash2() : base(1) {
	}
}
public class ZeroSlash3: ZeroGroundAttackState {
	public ZeroSlash3() : base(2) {
	}
}
public class ZeroSlashCrouch: ZeroGroundAttackState {
	public ZeroSlashCrouch() : base(3) {
	}
}
public class ZeroSlashCrouchEx: ZeroGroundAttackState {
	public ZeroSlashCrouchEx() : base(4) {
	}
}
public class ZeroSlashDash: ZeroGroundAttackState {
	public ZeroSlashDash() : base(5) {
	}
}

public abstract class ZeroGroundPunches : CharState {
	private bool fired;

	private string sound;
	private int attackNum;

	private int projFrame;
	private float projMaxTime;
	private int projId;
	private int comboFrame = Int32.MaxValue;

	public ZeroGroundPunches(int attackNum) : base(getSpr(attackNum)) {
		if (attackNum == 0) {
			sound = "punch1";
			projMaxTime = 0.2f;
			projId = (int)ProjIds.KKnuckle;
			comboFrame = 3;
			projFrame = 3;
		} else if (attackNum == 1) {
			sound = "punch2";
			projMaxTime = 0.2f;
			projId = (int)ProjIds.KKnuckle2;
			comboFrame = 4;
			projFrame = 3;
		}
		this.attackNum = attackNum;
	}

	public override void update() {
		base.update();
		if (character.isAwakenedZero() && character.frameIndex >= projFrame && !fired) {
			fired = true;
			character.playSound("saberShot", forcePlay: false, sendRpc: true);
			Projectile saberHitbox = character.getZeroProjFromHitbox(null, character.pos);
			saberHitbox.destroySelf();
			new AwakenedSaberProj(
				projId, projMaxTime,
				player.zSaberWeapon,
				character.pos.addxy(30 * character.xDir, -20f),
				character.xDir,
				player,
				player.getNextActorNetId(),
				rpc: true
			);
		}
		if (character.sprite.frameIndex >= comboFrame) {
			int attackDir = character.getZeroAttackYDir();
			bool lenientAttackPressed = (
				player.input.isPressed("shoot", player) ||
				character.framesSinceLastAttack < 5
			);
			if (attackNum == 1) {
				if (attackDir == -1 && character.updateZeroGroundUpCommands()) { return; }
				if (attackDir == 1 && character.updateZeroDownSpCommands()) { return; }
				if (attackDir == 0 && character.updateZeroGroundSpecials()) { return; }
			}
			if (attackNum == 0 && lenientAttackPressed) {
				character.changeState(new ZeroPunch2(), true);
				return;
			}
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.turnToInput(player.input, player);
		character.playSound(sound, forcePlay: false, sendRpc: true);
	}

	public static string getSpr(int attackNum) {
		if (attackNum == 0) {
			return "punch";
		} else if (attackNum == 1) {
			return "punch2";
		}
		return "punch";
	}
}


public class ZeroPunch1 : ZeroGroundPunches {
	public ZeroPunch1() : base(0) {
	}
}

public class ZeroPunch2 : ZeroGroundPunches {
	public ZeroPunch2() : base(1) {
	}
}


public class MaverickGigaAttack : CharState {
	public bool playedSound;
	public bool hasShot;

	public MaverickGigaAttack() : base("rekkoha") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (character.frameIndex == 5 && !playedSound) {
			playedSound = true;
			character.playSound("crashX2", forcePlay: false, sendRpc: true);
			character.shakeCamera(sendRpc: true);
		}
		if (character.frameIndex == 6 && !hasShot) {
			hasShot = true;
			Point currentPos = character.pos;
			int currentXDir = character.xDir;
			float rockVel = 450;
			float rockVel2 = 440;
			float rockVel3 = 430;
			float rockOfsset = 15;
			float rockOfsset2 = 35;
			float rockOfsset3 = 55;

			new MaverickZeroRockProj(
				rockVel, player.zSaberWeapon, currentPos.addxy(-rockOfsset, 0f),
				currentXDir, player, player.getNextActorNetId(), rpc: true
			);
			new MaverickZeroRockProj(
				rockVel, player.zSaberWeapon, currentPos.addxy(rockOfsset, 0f),
				currentXDir, player, player.getNextActorNetId(), rpc: true
			);
			Global.level.delayedActions.Add(new DelayedAction(delegate {
				new MaverickZeroRockProj(
					rockVel2, player.zSaberWeapon, currentPos.addxy(-rockOfsset2, 0f),
					currentXDir, player, player.getNextActorNetId(), rpc: true
				);
				new MaverickZeroRockProj(
					rockVel2, player.zSaberWeapon, currentPos.addxy(rockOfsset2, 0f),
					currentXDir, player, player.getNextActorNetId(), rpc: true
				);
			}, 0.1f));
			Global.level.delayedActions.Add(new DelayedAction(delegate {
				new MaverickZeroRockProj(
					rockVel3, player.zSaberWeapon, currentPos.addxy(-rockOfsset3, 0f),
					currentXDir, player, player.getNextActorNetId(), rpc: true
				);
				new MaverickZeroRockProj(
					rockVel3, player.zSaberWeapon, currentPos.addxy(rockOfsset3, 0f),
					currentXDir, player, player.getNextActorNetId(), rpc: true
				);
			}, 0.2f));
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		player.zeroGigaAttackWeapon.shootTime = 1.5f;
	}
}

public class MaverickZeroRockProj : Projectile {
	public MaverickZeroRockProj(
		float jumpForce, Weapon weapon, Point pos, int xDir,
		Player player, ushort netProjId, bool rpc = false)
	: base(
		weapon, pos, xDir, 0f, 2f, player, "fakezero_rock", 4, 0.2f, netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)NewProjIds.MaverickZeroRock;
		maxTime = 1.25f;
		useGravity = true;
		vel = new Point(0f, -jumpForce);
		fadeOnAutoDestroy = true;
		fadeSprite = "dust";
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) { 
			return;
		}
		if (time > Global.spf2) {
			destroyOnHitWall = true;
		}
	}
}
