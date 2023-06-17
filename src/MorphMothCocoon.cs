using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class MorphMothCocoon : Maverick
{
	public float flyingAmmo;

	public float scrapRegenTime;

	public Point latchPos;

	public float latchLen;

	public int scrapAbsorbed;

	public float smokeTime;

	public float selfDestructTime;

	private float crashCooldown;

	public MaverickWeapon parentWeapon; 

	public bool isBurned => sprite.name.Contains("_burn");

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.MorphMCGeneric, 145);
	}

	public MorphMothCocoon(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg, MaverickWeapon parentWeapon,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(MorphMCThreadState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		weapon = getWeapon();
		base.angle = 0f;
		ammo = 0f;
		spriteToCollider["*_hang"] = getDashCollider();
		awardWeaponId = WeaponIds.SilkShot;
		weakWeaponId = WeaponIds.SpeedBurner;
		weakMaverickWeaponId = WeaponIds.FlameStag;
		netActorCreateId = NetActorCreateId.MorphMothCocoon;
		netOwner = player;
		this.parentWeapon = parentWeapon;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 14;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref crashCooldown);
		zIndex = -3000001L;
		if (selfDestructTime > 0f)
		{
			addRenderEffect(RenderEffectType.Shake);
			addRenderEffect(RenderEffectType.Hit);
		}
		xScale = 1f + (float)scrapAbsorbed / 64f;
		yScale = 1f + (float)scrapAbsorbed / 64f;
		if (!ownedByLocalPlayer)
		{
			return;
		}
		scrapRegenTime += Global.spf;
		if (scrapRegenTime > 0.5f)
		{
			scrapRegenTime = 0f;
			ammo += 1f;
			if (ammo > maxAmmo)
			{
				ammo = maxAmmo;
			}
		}
		if (isBurned)
		{
			Helpers.decrementTime(ref smokeTime);
			if (smokeTime == 0f)
			{
				smokeTime = 0.2f;
				new Anim(getCenterPos().addxy(0f, -10f).addRand(10, 10), "dust", 1, null, destroyOnEnd: true).vel = new Point(0f, -50f);
			}
			if (isAnimOver() && state is MorphMCHangState)
			{
				changeSpriteFromName(state.sprite, resetFrame: true);
			}
		}
		if (!(state is MorphMCHangState) && !(state is MFall))
		{
			base.angle = 0f;
		}
		if (aiBehavior != MaverickAIBehavior.Control) {
			return;
		}
		if (state is MIdle || state is MRun) {
			if (input.isPressed("dash", player) && input.isHeld("up", player)) {
				changeState(new MorphMCThreadState());
			}
			else if (base.input.isPressed("dash", player) || base.input.isPressed("shoot", player)) {
				changeState(new MorphMCSpinState());
			}
		} else if (
			(state is MJump || state is MFall) &&
			(base.input.isPressed("dash", player) ||
			base.input.isPressed("shoot", player))
		) {
			changeState(new MorphMCSpinState());
		}
		if (selfDestructTime == 0f &&
			input.isPressed("special1", player) && (
				state is MIdle || state is MRun ||
				state is MJump || state is MFall
			)
		) {
			selfDestructTime = 1.1f;
			changeForm();
			playSound("morphmMorph", forcePlay: false, sendRpc: true);
			//RPC.actorToggle.sendRpc(netId, RPCActorToggleType.MorphMothCocoonSelfDestruct);
		}
	}

	public void changeForm() {
		if (!ownedByLocalPlayer) {
			return;
		}
		bool isUsingMaverick = (player.currentMaverick == this);
		var mothWeapon = parentWeapon as MorphMothWeapon;
		mothWeapon.isMoth = true;
		Point spawnPos = getCenterPos().addxy(0f, 0f);
		mothWeapon.summon(player, pos, pos, xDir, isMothHatch: false);
		mothWeapon.maverick.invulnTime = 0.2f;
		mothWeapon.maverick.health = health;
		(mothWeapon.maverick as MorphMoth).cocoonAmmo = ammo;
		mothWeapon.maverick.ammo = flyingAmmo;
		if (isUsingMaverick) {
			player.character?.becomeMaverick(mothWeapon.maverick);
		}
		playSound("morphmHatch", forcePlay: false, sendRpc: true);
		new Anim(mothWeapon.maverick.getCenterPos().addxy(0f, -10f), "morphmc_part_left", 1, player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true) {
			vel = new Point(-100f, 100f),
			ttl = 1f,
			xScale = xScale,
			yScale = yScale
		};
		new Anim(mothWeapon.maverick.getCenterPos().addxy(0f, -10f), "morphmc_part_right", 1, player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true) {
			vel = new Point(100f, 100f),
			ttl = 1f,
			xScale = xScale,
			yScale = yScale
		};
		destroySelf();
	}

	public override string getMaverickPrefix()
	{
		return "morphmc";
	}

	public override Point getCenterPos()
	{
		return pos.addxy(0f, height * yScale / 2f);
	}

	public override MaverickState[] summonerStates() {
		var shootState = new MorphMCSpinState();
		var threadState = new MorphMCThreadState();
		return new MaverickState[] {
			shootState,
			shootState,
			shootState,
			threadState,
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[] { new MorphMCSpinState() };
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Collider getGlobalCollider()
	{
		return new Collider(Rect.createFromWH(0f, 0f, 16f * xScale, 14f * yScale).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getHangingCollider()
	{
		return new Collider(Rect.createFromWH(0f, 0f, 16f * xScale, 23f * yScale).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("spin"))
		{
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.MorphMCSpin,
				player, 1f, 0, 0.5f,
				owningActor: this
			);
		}
		if (sprite.name.Contains("hang"))
		{
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.MorphMCSwing,
				player, 0f, 26, 0.5f,
				owningActor: this
			);
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj)
	{
		if (proj.projId == 316)
		{
			float damage = 1f;
			int flinch = 0;
			if (deltaPos.magnitude > 300f * Global.spf * Helpers.progress(scrapAbsorbed, 32f))
			{
				damage = 4f;
				flinch = 26;
			}
			else if (deltaPos.magnitude > 200f * Global.spf * Helpers.progress(scrapAbsorbed, 32f))
			{
				damage = 2f;
				flinch = 13;
			}
			proj.damager.damage = damage;
			proj.damager.flinch = flinch;
		}
		else if (proj.projId == 317)
		{
			if (deltaPos.magnitude > 250f * Global.spf)
			{
				proj.damager.damage = 4f;
			}
			else
			{
				proj.damager.damage = 0f;
			}
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is Wall && sprite.name.Contains("spin") && deltaPos.magnitude > 200f * Global.spf && deltaPos.angleWith(other.getNormalSafe()) > 135f)
		{
			crash();
		}
	}

	public void crash()
	{
		if (crashCooldown == 0f)
		{
			playSound("morphmCrash");
			shakeCamera();
			crashCooldown = 0.25f;
		}
	}

	public void setLatchPos(Point pos)
	{
		latchPos = pos;
	}

	public void setLatchLen()
	{
		latchLen = pos.y - latchPos.y;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (sprite.name.Contains("latch") || sprite.name.Contains("hang"))
		{
			Point origin = getFirstPOIOrDefault();
			DrawWrappers.DrawLine(origin.x, origin.y, latchPos.x, latchPos.y, Color.Black, 3f, -3000100L);
			DrawWrappers.DrawLine(origin.x, origin.y, latchPos.x, latchPos.y, Color.White, 1f, -3000100L);
		}
	}

	public void absorbScrap()
	{
		scrapAbsorbed++;
		if (scrapAbsorbed > 32)
		{
			scrapAbsorbed = 32;
		}
	}

	public MaverickState burn()
	{
		if (isBurned)
		{
			return null;
		}
		if (isUnderwater())
		{
			return null;
		}
		playSound("morphmBurn", forcePlay: false, sendRpc: true);
		if (state is MorphMCHangState)
		{
			changeSpriteFromName("burn_hang", resetFrame: true);
			return null;
		}
		return new MorphMCBurnState();
	}

	public static Actor getHealTarget(Maverick maverick)
	{
		return Global.level.getTargets(
			maverick.pos, maverick.player.alliance,
			checkWalls: true, 40f, isRequesterAI: true,
			includeAllies: true, maverick
		).FirstOrDefault(
			(Actor t) => (
				t is Character character && (
					character.player.alliance != maverick.player.alliance ||
					character.player.health < character.player.maxHealth && character.player != maverick.player
				)
			)
		);
	}
}
