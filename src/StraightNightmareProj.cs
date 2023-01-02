using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class StraightNightmareProj : Projectile
{
	public List<Sprite> spriteMids = new List<Sprite>();

	public float length = 4f;

	private const int maxLen = 8;

	public float maxSpeed = 400f;

	public float tornadoTime;

	public float blowModifier = 0.25f;

	public float soundTime;

	public StraightNightmareProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "straightnightmare_proj", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 186;
		maxTime = 2f;
		sprite.visible = false;
		for (int i = 0; i < 8; i++)
		{
			Sprite midSprite = Global.sprites["straightnightmare_proj"].clone();
			midSprite.visible = false;
			spriteMids.Add(midSprite);
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void render(float x, float y)
	{
		int spriteMidLen = 12;
		int i = 0;
		for (i = 0; (float)i < length; i++)
		{
			spriteMids[i].visible = true;
			spriteMids[i].draw(base.frameIndex, pos.x + x + (float)(i * xDir * spriteMidLen), pos.y + y, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		}
		if (Global.showHitboxes && base.collider != null)
		{
			DrawWrappers.DrawPolygon(base.collider.shape.points, new Color(0, 0, byte.MaxValue, 128), fill: true, 1000000L);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref soundTime);
		if (soundTime == 0f)
		{
			playSound("straightNightmare");
			soundTime = 0.1f;
		}
		int topX = 0;
		int topY = 0;
		int spriteMidLen = 12;
		float botX = length * (float)spriteMidLen;
		int botY = 40;
		base.globalCollider = new Collider(new Rect(topX, topY, botX, botY).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
		tornadoTime += Global.spf;
		if (tornadoTime > 0.05f)
		{
			if (length < 8f)
			{
				length += 1f;
			}
			tornadoTime = 0f;
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (!(damagable is Character character) || character.charState.invincible || character.isImmuneToKnockback())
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
				modifier = 0.5f;
			}
			if (character.charState is Crouch)
			{
				modifier = 0.25f;
			}
			character.move(new Point(maxSpeed * 0.9f * (float)xDir * modifier * blowModifier, 0f));
			character.pushedByTornadoInFrame = true;
		}
	}
}
