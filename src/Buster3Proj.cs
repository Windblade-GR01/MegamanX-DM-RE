using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Buster3Proj : Projectile
{
	public int type;

	public List<Sprite> spriteMids = new List<Sprite>();

	public List<Sprite> spriteMids2 = new List<Sprite>();

	private float partTime;

	public Buster3Proj(
		Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 350f, 3f, player, "buster3", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		this.type = type;
		maxTime = 0.5f;
		fadeSprite = "buster3_fade";
		fadeOnAutoDestroy = true;
		projId = (int)ProjIds.Buster3;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir, (byte)type);
		}
		if (type == 0) {
			damager.flinch = 13;
		}
		if (type == 1) {
			damager.damage = 4f;
			changeSprite("buster3_x2", resetFrame: true);
			projId = (int)ProjIds.Buster4;
		}
		if (type == 2) {
			projId = (int)ProjIds.Buster4;
			damager.damage = 4f;
			changeSprite("buster4_x2", resetFrame: true);
			fadeSprite = "buster4_x2_fade";
			for (int i = 0; i < 4; i++)
			{
				Sprite midSprite = Global.sprites["buster4_x2_orbit"].clone();
				spriteMids.Add(midSprite);
				midSprite = Global.sprites["buster4_x2_orbit"].clone();
				spriteMids2.Add(midSprite);
			}
		}
		if (type == 3) {
			projId = (int)ProjIds.Buster4;
			damager.damage = 4f;
			changeSprite("buster4_x3", resetFrame: true);
			fadeSprite = "buster4_x2_fade";
			vel.x = 0f;
			maxTime = 0.95f; // 0.95 // 0.75
		}
		if (type == 4) {
			projId = (int)ProjIds.Buster4;
			damager.damage = 4f;
			changeSprite("buster3_x3", resetFrame: true);
			fadeSprite = "buster4_x2_fade";
			vel.x = 0f;
			maxTime = 0.95f;
			fadeOnAutoDestroy = true;
		}
		if (type == 5) {
			changeSprite("buster3_xtreme", resetFrame: true);
			fadeSprite = "buster3_xtreme_fade";
		}
		if (type == 8) {
			damager.flinch = 13;
			vel.x = 240 * Math.Sign(vel.x);
			maxTime = 0.6f;
			changeSprite("buster3_x4", resetFrame: true);
			fadeSprite = "buster2_fade";
		}
		if (type == 10) {
			projId = (int)ProjIds.Buster4;
			maxTime = 1.2f;
			vel.x = 0f;
			damager.damage = 4f;
			changeSprite("buster4_def", resetFrame: true);
			fadeSprite = "buster4_x2_fade";
			fadeOnAutoDestroy = true;
		}
		// Very old ammo based buster code.
		/*if (weapon is Buster busterWeapon) {
			damager.damage = busterWeapon.getDamage(damager.damage);
		}*/
		reflectable = true;
		forceDeflect = true;
		if (player.isRaidBoss) {
			reflectable = false;
		}
	}

	public override void update()
	{
		base.update();
		if (type == 3 || type == 4 || type == 8)
		{
			vel.x += Global.spf * (float)xDir * 550f;
			if (MathF.Abs(vel.x) > 300f)
			{
				vel.x = 300 * xDir;
			}
		}
		if (type == 10 && vel.x < 350) {
			vel.x += Global.spf * (float)xDir * 550f;
			if (MathF.Abs(vel.x) > 350f) {
				vel.x = 350 * xDir;
			}
		}
		if (type == 3 || type == 10) {
			partTime += Global.spf;
			if (partTime > 0.05f){
				partTime = 0f;
				new Anim(
					pos.addRand(0, 16), "buster4_x3_part",
					1, null, destroyOnEnd: true
				).acc = new Point((0f - vel.x) * 3f, 0f);
			}
		}
		if (ownedByLocalPlayer && (type == 3 || type == 4)) {
			Actor closestEnemy = Global.level.getClosestTarget(
				new Point (pos.x + (40f * (float)xDir), pos.y),
				damager.owner.alliance,
				checkWalls: false, 120
			);
			if (closestEnemy == null) {
				return;
			}

			Point enemyPos = closestEnemy.pos;

			if (closestEnemy is Character chara) {
				enemyPos = chara.getCenterPos();
			}

			if (enemyPos.y + 1 < pos.y) {
				move(new Point(0, -25));
			}
			if (enemyPos.y - 1 > pos.y) {
				move(new Point(0, 25));
			}
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (type == 2)
		{
			for (int j = 0; j < 4; j++)
			{
				float t = Global.time - (float)j * 0.05f;
				float sinX = 10f * MathF.Sin(Global.time * 15f);
				float sinY = 15f * MathF.Sin(t * 20f);
				spriteMids[j].draw(spriteMids[j].frameIndex, pos.x + x + sinX - (float)(j * xDir * 3), pos.y + y + sinY, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
				spriteMids[j].update();
			}
			for (int i = 0; i < 4; i++)
			{
				float t2 = Global.time - 1f - (float)i * 0.05f;
				float sinX2 = 10f * MathF.Sin((Global.time - 1f) * 15f);
				float sinY2 = 15f * MathF.Sin(t2 * 20f);
				spriteMids2[i].draw(spriteMids2[i].frameIndex, pos.x + x + sinX2 - (float)(i * xDir * 3), pos.y + y + sinY2, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
				spriteMids2[i].update();
			}
		}
	}
}
