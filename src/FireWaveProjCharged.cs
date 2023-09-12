namespace MMXOnline;

public class FireWaveProjCharged : Projectile {
	public Sprite spriteMid;

	public Sprite spriteTop;

	public float riseY;

	public float parentTime;

	public FireWaveProjCharged child;

	public bool reversedOnce;

	public int timesReversed;

	private float soundCooldown;

	public FireWaveProjCharged(
		Weapon weapon, Point pos, int xDir, Player player,
		float parentTime, ushort netProjId, int timesReversed, bool rpc = false
	) : base(
		weapon, pos, xDir, 0f, 1f, player, "fire_wave_charge", 0, 1f, netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)ProjIds.FireWaveCharged;
		maxTime = 30;
		spriteMid = Global.sprites["fire_wave_charge"].clone();
		spriteMid.visible = false;
		spriteTop = Global.sprites["fire_wave_charge"].clone();
		spriteTop.visible = false;
		useGravity = true;
		base.collider.wallOnly = false;
		base.frameSpeed = 0f;
		this.parentTime = parentTime;
		destroyOnHit = false;
		shouldShieldBlock = false;
		this.timesReversed = timesReversed;
		new Anim(base.pos.clone(), "fire_wave_charge_flash", 1, null, destroyOnEnd: true);
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void render(float x, float y) {
		sprite.draw(base.frameIndex, pos.x + x, pos.y + y - riseY, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		spriteMid.draw(MathF.Round(base.frameIndex + sprite.frames.Count / 3) % sprite.frames.Count, pos.x + x, pos.y + y - 6f - riseY, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		spriteTop.draw(MathF.Round(base.frameIndex + sprite.frames.Count / 2) % sprite.frames.Count, pos.x + x, pos.y + y - 12f - riseY, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
	}

	public override void update() {
		base.update();
		if (isUnderwater()) {
			destroySelf();
			return;
		}
		if (soundCooldown > 0f) {
			soundCooldown = Helpers.clampMin0(soundCooldown - Global.spf);
		}
		base.frameSpeed = 1f;
		if (time >= 0.16f) {
			spriteTop.visible = true;
			spriteMid.visible = true;
			riseY += Global.spf * 75f;
		}
		if (time >= 0.48f) {
			destroySelf();
		}
		if (time <= 0.2f || child != null || parentTime >= 3f) {
			return;
		}
		if (soundCooldown == 0f) {
			playSound("fireWave");
			soundCooldown = 0.25f;
		}
		if (!ownedByLocalPlayer) {
			return;
		}
		CollideData wall = Global.level.checkCollisionActor(this, 16 * xDir, -4f);
		int sign = 1;
		if (wall != null &&
			wall.gameObject is Wall &&
			wall.hitData.normal.HasValue &&
			!wall.hitData.normal.Value.isAngled()
		) {
			sign = -1;
			timesReversed++;
		}
		if (timesReversed > 0) {
			destroySelf();
		} else {
			child = new FireWaveProjCharged(
				weapon, pos.addxy(16 * xDir, 0f), xDir * sign, damager.owner,
				time + parentTime, Global.level.mainPlayer.getNextActorNetId(), timesReversed, rpc: true
			);
			if (releasePlasma && !hasReleasedPlasma) {
				child.releasePlasma = true;
			}
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		(damagable as Character)?.unfreezeIfFrozen();
		if (child != null && hasReleasedPlasma) {
			child.hasReleasedPlasma = true;
		}
	}

	public override void onDestroy() {
		new Anim(pos.addxy(0f, -24f - riseY), "fire_wave_charge_fade", 1, null, destroyOnEnd: true);
	}

	public void putOutFire() {
		destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
	}
}
