using System.Collections.Generic;

namespace MMXOnline;

public class Buster3Proj : Projectile
{
	public int numHits = 0;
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
		if (type == 0)
		{
			damager.flinch = 13;
		}
		if (type == 1)
		{
			damager.flinch = 13;
			damager.damage = 3f;
			changeSprite("buster3_x2", resetFrame: true);
		}
		if (type == 2)
		{
			destroyOnHit = false;
			damager.damage = 2f;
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
		if (type == 3)
		{
			damager.damage = 4f;
			changeSprite("buster4_x3", resetFrame: true);
			fadeSprite = "buster4_x2_fade";
			vel.x = 0f;
			maxTime = 0.95f; // 0.75
		}
		if (type == 4)
		{
			damager.flinch = 13;
			damager.damage = 3f;
			changeSprite("buster3_xtreme", resetFrame: true);
			fadeSprite = "buster3_xtreme_fade";
		}
		if (type == 5)
		{
			damager.flinch = 13;
			damager.damage = 3f;
			changeSprite("buster3_x2", resetFrame: true);
		}
		if (type == 6)
		{
			damager.flinch = 13;
			damager.damage = 3f;
			changeSprite("buster3_x3", resetFrame: true);
		}
		if (type == 8)
		{
			damager.flinch = 13;
			damager.damage = 3f;
			changeSprite("buster3_x4", resetFrame: true);
		}
		if (type == 7)
		{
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
		if (type == 10) {
			maxTime = 1.2f;
			vel.x = 0f;
			damager.damage = 4f;
			changeSprite("buster4_def", resetFrame: true);
			fadeSprite = "buster4_x2_fade";
			fadeOnAutoDestroy = true;
		}
		reflectable = true;
		projId = 2;
		if (weapon is Buster busterWeapon)
		{
			damager.damage = busterWeapon.getDamage(damager.damage);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, (byte)type);
		}
	}

	public override void update()
	{
		base.update();
		if (type == 3)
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
		if (type == 6) {
			partTime += Global.spf;
			if (partTime > 0.07f){
				partTime = 0f;
				new Anim(
					pos.addRand(0, 16), "buster4_x3_part",
					1, null, destroyOnEnd: true
				).acc = new Point((1f + vel.x) , 0f);
			}
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (type == 2 || type == 7)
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
	public override void onHitDamagable(IDamagable damagable) {
		
		base.onHitDamagable(damagable);
		if (type == 2 ){
		if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId)) {
			if (damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) &&
				damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
			) {
				numHits++;
				if (damager.damage > 1) {
					updateDamager(2, 0);
				}
			}
			if (numHits >= 2) {
			 updateDamager(1, 0);
			}
			if (numHits >= 3) {
			destroySelf();
			}
		}
	    }
    }
} 
