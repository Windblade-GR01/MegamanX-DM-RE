using System.Collections.Generic;

namespace MMXOnline;

public class TornadoProj : Projectile
{
	public Sprite spriteStart;

	public List<Sprite> spriteMids = new List<Sprite>();

	public Sprite spriteEnd;

	public float length = 1f;

	public float maxSpeed = 300f;

	public float tornadoTime;

	public float blowModifier = 0.15f;

	public TornadoProj(Weapon weapon, Point pos, int xDir, bool isStormE, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 200f, 1f, player, "tornado_mid", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = (isStormE ? 263 : 18);
		if (isStormE)
		{
			blowModifier = 0.6f;
			damager.hitCooldown = 0.5f;
			speed = 400f;
			maxSpeed = 400f;
		}
		maxTime = 2f;
		sprite.visible = false;
		spriteStart = Global.sprites["tornado_start"].clone();
		for (int i = 0; i < 6; i++)
		{
			Sprite midSprite = Global.sprites["tornado_mid"].clone();
			midSprite.visible = false;
			spriteMids.Add(midSprite);
		}
		spriteEnd = Global.sprites["tornado_end"].clone();
		vel.x = 0f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void render(float x, float y)
	{
		spriteStart.draw(base.frameIndex, pos.x + x, pos.y + y, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		int spriteMidLen = 16;
		int i = 0;
		for (i = 0; (float)i < length; i++)
		{
			spriteMids[i].visible = true;
			spriteMids[i].draw(base.frameIndex, pos.x + x + (float)(i * xDir * spriteMidLen), pos.y + y, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		}
		spriteEnd.draw(base.frameIndex, pos.x + x + (float)(i * xDir * spriteMidLen), pos.y + y, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		if (Global.showHitboxes)
		{
			_ = base.collider;
		}
	}

	public override void update()
	{
		base.update();
		int topX = 0;
		int topY = 0;
		int spriteMidLen = 16;
		int spriteEndLen = 14;
		float botX = length * (float)spriteMidLen + (float)spriteEndLen;
		int botY = 32;
		base.globalCollider = new Collider(new Rect(topX, topY, botX, botY).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
		tornadoTime += Global.spf;
		if (tornadoTime > 0.2f)
		{
			if (length < 6f)
			{
				length += 1f;
			}
			else
			{
				vel.x = maxSpeed * (float)xDir;
			}
			tornadoTime = 0f;
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (!(damagable is Character character) || character.isImmuneToKnockback())
		{
			return;
		}
		if (character.isClimbingLadder())
		{
			character.setFall();
		}
		else if (!character.pushedByTornadoInFrame)
		{
			float modifier = 1f;
			if (character.grounded)
			{
				modifier = 1f;
			}
			if (character.charState is Crouch)
			{
				modifier = 0.25f;
			}
			if (character.charState.invincible)
			{
				modifier = 1f;
			}
			if (character.isDashing)
			{
				modifier = 0.25f;
			}
			character.move(new Point(maxSpeed * 1.2f * (float)xDir * modifier * blowModifier, 0f));
			character.pushedByTornadoInFrame = true;
		}
	}
}
