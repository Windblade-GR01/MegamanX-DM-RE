using System;
using System.Collections.Generic;

namespace MMXOnline;

public class TornadoProjCharged : Projectile
{
	public Sprite spriteStart;

	public List<Sprite> bodySprites = new List<Sprite>();

	public int length = 1;

	public float groundY;

	public const int maxLength = 10;

	public float maxSpeed = 100f;

	public const float pieceHeight = 32f;

	public float growTime;

	public float maxLengthTime;

	private Player player;

	public TornadoProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 1f, player, "tornado_charge", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 19;
		sprite.visible = false;
		spriteStart = Global.sprites["tornado_charge"].clone();
		for (int i = 0; i < 10; i++)
		{
			Sprite midSprite = Global.sprites["tornado_charge"].clone();
			midSprite.visible = false;
			bodySprites.Add(midSprite);
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		this.player = player;
		//reflectableByFlameBurner = true;
	}

	public override void render(float x, float y)
	{
		spriteStart.draw(base.frameIndex, pos.x + x, pos.y + y, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		for (int i = 0; i < length && i < bodySprites.Count; i++)
		{
			bodySprites[i].visible = true;
			bodySprites[i].draw(base.frameIndex, pos.x + x, pos.y + y - (float)i * 32f, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		}
		if (Global.showHitboxes)
		{
			_ = base.collider;
		}
	}

	public void ground()
	{
		CollideData ground = Global.level.raycast(pos.addxy(0f, -10f), pos.addxy(0f, Global.level.height), new List<Type> { typeof(Wall) });
		if (ground != null)
		{
			pos.y = ground.hitData.hitPoint.Value.y;
		}
	}

	public override void update()
	{
		base.update();
		float botY = 32f + (float)length * 32f;
		base.globalCollider = new Collider(new Rect(0f, 0f, 64f, botY).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
		growTime += Global.spf;
		if ((double)growTime > 0.01)
		{
			if (length < 10)
			{
				length++;
				incPos(new Point(0f, 16f));
			}
			growTime = 0f;
		}
		if (length >= 10)
		{
			maxLengthTime += Global.spf;
			if (maxLengthTime > 1f)
			{
				destroySelf();
			}
		}
	}

		public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (damagable is Character chr)
		{
			float modifier = 0.8f;
			if (chr.isUnderwater())
			{
				modifier = 1.6f;
			}
			if (!chr.isImmuneToKnockback())
			{
				float xMoveVel = MathF.Sign(pos.x - chr.pos.x);
				chr.move(new Point(xMoveVel * 100f * modifier, 0));
				if (MathF.Abs(pos.x - chr.pos.x) <= 35f) {
					chr.move(new Point(xMoveVel * 50f * modifier, -225f));
					chr.vel.y = 0;
				}
			}
		}
	}
}

