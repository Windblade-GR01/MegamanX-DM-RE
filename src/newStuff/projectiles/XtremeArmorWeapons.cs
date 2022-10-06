using System.Collections.Generic;
using SFML.Graphics;
namespace MMXOnline;

public class MegaCrush : Weapon {
	public static float stunTime = 1.5f;
	
	public MegaCrush() {
		shootSounds = new List<string> { "gigaCrush", "gigaCrush", "gigaCrush", "gigaCrush" };
		rateOfFire = 1f;
		ammo = 0f;
		index = (int)NewWeaponIds.MegaCrush;
		weaponBarBaseIndex = 25;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 25;
		killFeedIndex = 13;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (player.character.ownedByLocalPlayer) {
			player.character.changeState(new MegaCrushCharState(), forceChange: true);
		}
		new MegaCrushEffect(player.character);
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 16f;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		return ammo >= (float)(player.hasChip(3) ? 16 : 16);
	}
}


public class MegaCrushCharState : CharState {
	private MegaCrushProj proj;

	Point moveDir = new(0, -20);

	private bool fired;

	public MegaCrushCharState()
		: base("gigacrush", "", "", "") {
		invincible = true;
	}

	public override void update() {
		base.update();
		if (character.frameIndex == 4 && !fired) {
			fired = true;
			proj = new MegaCrushProj(new MegaCrush(), character.getCenterPos(), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.sprite.isAnimOver() || character.frameIndex == 6) {
			character.changeState(new Idle(), forceChange: true);
		}

		if (stateTime <= 1.6) {
			character.vel.x = moveDir.x * (1f - stateTime / 1.6f);
			character.vel.y = moveDir.y * (1f - stateTime / 1.6f);
		} else {
			character.vel.x = 0;
			character.vel.y = 0;
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;

		if (player.input.isHeld("left", base.player)) {
			moveDir.x = -40f;
			moveDir.y = -10;
		} else if (player.input.isHeld("right", base.player)) {
			moveDir.x = 40f;
			moveDir.y = -10;
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		base.player.character.useGravity = true;
	}
}

public class MegaCrushProj : Projectile {
	public float radius = 10f;

	public MegaCrushProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "empty", 0, 0.5f, netProjId, player.ownedByLocalPlayer) {
		maxTime = 0.4f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		vel = default(Point);
		projId = (int)NewProjIds.MegaCrush;
		shouldVortexSuck = false;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (isRunByLocalPlayer()) {
			foreach (GameObject item in Global.level.getGameObjectArray()) {
				Actor actor = item as Actor;
				IDamagable damagable = item as IDamagable;
				if (actor != null && damagable != null && damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, null) && !(actor.pos.distanceTo(pos) > radius + 15f)) {
					damager.applyDamage(damagable, weakness: false, weapon, this, projId);
				}
			}
		}
		radius += Global.spf * 400f;
	}

	public override void render(float x, float y) {
		base.render(x, y);
				double transparency = (time - 0.2) / (maxTime - 0.2);
		if (transparency < 0) { transparency = 0; }
		Color col1 = new(238, 226, 142, (byte)(225.0 - 225.0 * transparency));
		Color col2 = new(255, 250, 230, (byte)(225.0 - 225.0 * transparency));
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: true, col1, 5f, zIndex + 1, isWorldPos: true, col2);
	}
}

public class MegaCrushEffect : Effect
{ 
	public Character character;

	private float frame1Time;

	private float frame2Time;

	private float time;

	Color colour = new(244, 238, 195, 164);
	Color colourLines = new(136, 184, 248, 200);

	public MegaCrushEffect(Character character)
		: base(character.pos)
	{
		this.character = character;
	}

	public override void update()
	{
		base.update();
		pos = character.pos;
		time += Global.spf;
		if (time > 3f)
		{
			destroySelf();
		}
		else if (!(character.sprite.name != "mmx_gigacrush") && character.frameIndex <= 2)
		{
			if (character.frameIndex < 2)
			{
				frame1Time += Global.spf;
			}
			if (character.frameIndex == 2)
			{
				frame2Time += Global.spf;
			}
		}
	}

	public override void render(float offsetX, float offsetY)
	{
		base.render(offsetX, offsetY);
		if (character.sprite.name != "mmx_gigacrush" || character.frameIndex > 2)
		{
			return;
		}
		Point pos = character.getCenterPos();
		if (character.frameIndex < 2)
		{
			for (int i = 0; i < 8; i++)
			{
				float angle = i * 45;
				float ox = (float)Helpers.randomRange(10, 30) * Helpers.cosd(angle) * (float)(MathF.Round(25f * frame1Time / 1.5f) % 5);
				float oy = (float)Helpers.randomRange(10, 30) * Helpers.sind(angle) * (float)(MathF.Round(25f * frame1Time / 1.5f) % 5);
				DrawWrappers.DrawLine(pos.x + ox, pos.y + oy, pos.x + ox * 2f, pos.y + oy * 2f, colourLines, 1f, character.zIndex);
			}
		}
		else if (character.frameIndex == 2)
		{
			float radius = 150f - frame2Time * 150f / 0.5f;
			if (radius > 0f)
			{
					byte colour2 = (byte)(255.0 - 255.0 * ((radius-75) / 75.0));
					byte colour1 = 255;
					if (radius <= 75) {
						colour2 = 0;
						colour1 = (byte)(255.0 - 255.0 * (radius / 75.0));
					}
					Color colour = new(128, colour1, colour2, 164);
					DrawWrappers.DrawCircle(pos.x, pos.y, radius, filled: true, colour, 0f, -2000001L);
			}
		}
	}
}


public class XtremeChargeShot : CharState {
	private bool fired;

	private int type;

	static Buster tempBuster = new Buster();

	public XtremeChargeShot(int type)
		: base("x2_shot", "", "", "") {
		this.type = type;
	}

	public override void update() {
		base.update();
		if (!character.grounded) {
			airCode();
			if (base.player.input.isHeld("dash", base.player)) {
				character.isDashing = true;
			}
		}
		if (!fired && character.currentFrame.getBusterOffset().HasValue) {
			fired = true;
			if (type == 0) {
				new Buster3Proj(base.player.weapon, character.getShootPos(), character.getShootXDir(), 2, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (type == 1) {
				Weapon wp = base.player.weapon;
				if (wp is not Buster) {
					wp = tempBuster;
				}
				new Buster2Proj(wp, character.getShootPos(), character.getShootXDir(), base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (character.isAnimOver()) {
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		bool air = !character.grounded;
		if (type == 0 && !air) {
			character.changeSpriteFromName("x2_shot", resetFrame: true);
		}
		if (type == 1 && !air) {
			character.changeSpriteFromName("x2_shot2", resetFrame: true);
		}
		if (type == 0 && air) {
			character.changeSpriteFromName("x2_air_shot", resetFrame: true);
			landSprite = "x2_shot";
		}
		if (type == 1 && air) {
			character.changeSpriteFromName("x2_air_shot2", resetFrame: true);
			landSprite = "x2_shot2";
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
	}
}

