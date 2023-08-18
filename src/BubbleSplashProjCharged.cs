namespace MMXOnline;

public class BubbleSplashProjCharged : Projectile {
	public Character character;

	public float yPos;

	public float initTime;

	public int type;

	public BubbleSplashProjCharged(
		int type, Weapon weapon, Point pos, int xDir, Player player, float time, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 75f, 1f, player, "bubblesplash_proj1",
		0, 0.25f, netProjId, player.ownedByLocalPlayer
	) {
		useGravity = false;
		fadeSprite = "bubblesplash_pop";
		if (type == 0) {
			damager.damage = 0;
			damager.hitCooldown = 0;
			damager.flinch = 0;
			projId = (int)NewProjIds.BubbleSplashShield;
		}
		if (type == 1) {
			changeSprite("bubblesplash_proj2", resetFrame: true);
		}
		if (type == 2) {
			changeSprite("bubblesplash_proj3", resetFrame: true);
		}

		this.type = type;
		character = player.character;
		initTime = time;
		base.time = time;
		sprite.wrapMode = "loop";
		projId = (int)ProjIds.BubbleSplashCharged;
		destroyOnHit = false;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (character == null ||
			!Global.level.gameObjects.Contains(character) ||
			type != 0 && !(character.player.weapon is BubbleSplash)
		) {
			destroySelf();
			return;
		}
		time += Global.spf;
		if (time > 2f) {
			time = 0f;
		}
		float x = 20f * MathF.Sin(time * 5f);
		yPos = -15f * time;
		Point newPos = character.pos.addxy(x, yPos);
		changePos(newPos);
		zIndex = ZIndex.Default;
	}

	public override void onDestroy() {
		if (character != null) {
			character.chargedBubbles.Remove(this);
		}
	}

	public override void onDamageHit(IDamagable damagable, bool didDamage) {
		if (!ownedByLocalPlayer) {
			return;
		}
		if (didDamage && type != 0) {
			destroyOnHit = true;
		}
	}

	public override void onCollision(CollideData other) {
		base.onCollision(other);
		// We get a typecast of the actor object.
		Actor actor = other.gameObject as Actor;
		// Return if what hit is not a actor.
		// Or if it's not owned by us.
		if (actor == null || !actor.ownedByLocalPlayer) {
			return;
		}
		// Check if it's on our team. If not return.
		if (actor.getOwner()?.teamAlliance == damager.owner.teamAlliance) {
			return;
		}
		// Check if is a playable entity.
		if (actor is not Character && actor is not Maverick && actor is not Hunter) {
			return;
		}
		// Run actual push code here.
		actor.changePos(getCenterPos());
	}
}
