using System;

namespace MMXOnline;

public class ShotgunIceProjSled : Projectile
{
	public Character character;

	private bool setVelOnce;

	private float lastY;

	private int heightIncreaseDir;

	private float nonRideTime;

	public bool ridden;

	public ShotgunIceProjSled(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 2f, player, "shotgun_ice_charge", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 25;
		fadeSound = "iceBreak";
		shouldShieldBlock = false;
	}

	public void increaseVel()
	{
		if (time > 3f)
		{
			float increaseFactor = 1f;
			vel.x += (float)MathF.Sign(vel.x) * Global.spf * 100f * increaseFactor;
			if (MathF.Abs(vel.x) > 200f)
			{
				damager.damage = 5f;
			}
			if (MathF.Abs(vel.x) > 225f)
			{
				damager.damage = 6f;
			}
			if (MathF.Abs(vel.x) > 250f)
			{
				damager.damage = 7f;
			}
			if (MathF.Abs(vel.x) > 275f)
			{
				damager.damage = 8f;
			}
			if (MathF.Abs(vel.x) > 300f)
			{
				damager.damage = 9f;
			}
			if (MathF.Abs(vel.x) > 325f)
			{
				damager.damage = 10f;
			}
			if (MathF.Abs(vel.x) > 350f)
			{
				damager.damage = 11f;
			}
			if (MathF.Abs(vel.x) > 375f)
			{
				damager.damage = 12f;
			}
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (sprite.frameIndex == sprite.frames.Count - 1)
		{
			//damager.flinch = 26;
			useGravity = true;
		}
		if (time > 3f)
		{
			if (!setVelOnce)
			{
				setVelOnce = true;
				damager.damage = 4f;
				damager.flinch = 26;
				vel.x = xDir * 175;
			}
			base.animTime += Global.spf;
			if ((double)base.animTime > 0.15)
			{
				base.animTime = 0f;
				if (grounded)
				{
					new Anim(pos, "sled_scrape_part", Math.Sign(vel.x), null, destroyOnEnd: true);
				}
			}
			if (lastY - pos.y > 0f && heightIncreaseDir == 0)
			{
				heightIncreaseDir = -Math.Sign(vel.x);
			}
			if (heightIncreaseDir != 0)
			{
				vel.x += heightIncreaseDir * 10;
				if (MathF.Abs(vel.x) >= 175f)
				{
					heightIncreaseDir = 0;
				}
			}
			CollideData hit = Global.level.checkCollisionActor(this, Math.Sign(vel.x), 0f);
			if (hit != null && hit.gameObject is Wall && hit.hitData.normal.HasValue && MathF.Abs(hit.hitData.normal.Value.x) > 0.5f)
			{
				destroySelf();
				return;
			}
		}
		CollideData hitAbove = Global.level.checkCollisionActor(this, 0f, -2f);
		if (hitAbove != null && hitAbove.gameObject is Character chr && chr.player == damager.owner && chr.charState is Fall)
		{
			character = chr;
			character.iceSled = this;
		}
		if (character != null)
		{
			character.changePos(pos.addxy(0f, -16f));
		}
		if (character?.iceSled == null)
		{
			character = null;
		}
		if (character == null)
		{
			nonRideTime += Global.spf;
			if (nonRideTime >= 10f)
			{
				destroySelf();
			}
		}
		lastY = pos.y;
		ridden = character != null;
	}

	public override void onDestroy()
	{
		if (Global.level.gameObjects.Contains(character))
		{
			character.iceSled = null;
		}
		breakFreeze(base.owner);
	}
}
