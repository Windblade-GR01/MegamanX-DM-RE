using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class RayGunAltProj : Projectile
{
	private Player player;

	private const float range = 150f;

	private float soundCooldown;

	private float chargeTime;

	private float chargeDecreaseCooldown;

	public RayGunAltProj(Weapon weapon, Point pos, Point cursorPos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 1f, player, "axl_raygun_laser", 0, 0.33f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 208;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		this.player = player;
		netcodeOverride = NetcodeModel.FavorAttacker;
		base.angle = 0f;
		/*
		if (player.character != null && player.character.isWhiteAxl())
		{
			damager.damage = 4f;
			damager.hitCooldown = 0.125f;
		}
		*/
		if (!ownedByLocalPlayer)
		{
			player.character.nonOwnerAxlBulletPos = pos;
		}
	}

	public int getChargeLevel()
	{
		if (!ownedByLocalPlayer)
		{
			if (base.angle == 0f)
			{
				return 0;
			}
			return 1;
		}
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			return 1;
		}
		if (chargeTime >= 1.5f && chargeTime < 3.5f)
		{
			return 1;
		}
		if (chargeTime >= 3.5f)
		{
			return 2;
		}
		return 0;
	}

	public override void postUpdate()
	{
		base.postUpdate();
		Character chr = player?.character;
		if (ownedByLocalPlayer && (chr == null || chr.destroyed))
		{
			destroySelf();
			return;
		}
		Helpers.decrementTime(ref soundCooldown);
		if (soundCooldown == 0f)
		{
			string laserSound = "laser";
			soundCooldown = 0.217f;
			switch (getChargeLevel())
			{
			case 1:
				laserSound = "laser2";
				soundCooldown = 0.18f;
				break;
			case 2:
				laserSound = "laser3";
				soundCooldown = 0.14f;
				break;
			}
			chr?.playSound(laserSound);
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Point bulletPos = chr.getAxlBulletPos();
		Point destPos = chr.getAxlHitscanPoint(150f);
		List<CollideData> list = Global.level.raycastAll(bulletPos, destPos, new List<Type>
		{
			typeof(Actor),
			typeof(Wall)
		}, isChargeBeam: true);
		CollideData closestHit = null;
		float bestDist = float.MaxValue;
		foreach (CollideData hit in list)
		{
			if (hit.gameObject is IDamagable damagable && damagable.canBeDamaged(base.owner.alliance, player.id, null))
			{
				float dist2 = bulletPos.distanceTo(hit.hitData.hitPoint.Value);
				if (dist2 < bestDist)
				{
					bestDist = dist2;
					closestHit = hit;
				}
			}
			if (hit.gameObject is Wall)
			{
				float dist = bulletPos.distanceTo(hit.hitData.hitPoint.Value);
				if (dist < bestDist)
				{
					bestDist = dist;
					closestHit = hit;
				}
			}
		}
		Helpers.decrementTime(ref chargeDecreaseCooldown);
		bool chargeIncrease = false;
		if (closestHit != null)
		{
			destPos = closestHit.hitData.hitPoint.Value;
			if (closestHit.gameObject is IDamagable)
			{
				chargeIncrease = true;
				chargeTime += Global.spf;
				chargeDecreaseCooldown = 0.1f;
			}
		}
		if (!chargeIncrease && chargeDecreaseCooldown == 0f)
		{
			Helpers.decrementTime(ref chargeTime);
		}
		if (getChargeLevel() == 0)
		{
			damager.damage = 1;
			damager.hitCooldown = 0.33f;
			base.angle = 0;
		}
		else if (getChargeLevel() == 1)
		{
			damager.damage = 2;
			damager.hitCooldown = 0.33f;
			base.angle = 90;
		}
		else if (getChargeLevel() == 2)
		{
			damager.damage = 2;
			damager.hitCooldown = 0.15f;
			base.angle = 135;
		}
		changePos(destPos);
		if (Global.level.isSendMessageFrame())
		{
			RPC.syncAxlBulletPos.sendRpc(player.id, bulletPos);
		}
	}

	public override void render(float x, float y)
	{
		if (player?.character != null)
		{
			vel.normalize();
			Color col1 = new Color(74, 78, 221);
			Color col2 = new Color(61, 113, byte.MaxValue);
			Color col3 = new Color(215, 244, byte.MaxValue);
			if (Global.level.gameMode.isTeamMode && damager.owner.alliance == 1)
			{
				col1 = new Color(221, 78, 74);
				col2 = new Color(byte.MaxValue, 113, 61);
				col3 = new Color(byte.MaxValue, 244, 215);
			}
			float sin = MathF.Sin(Global.time * 30f);
			Point origin = ((!ownedByLocalPlayer) ? player.character.nonOwnerAxlBulletPos : player.character.getAxlBulletPos());
			int chargeFactor = 0;
			if (getChargeLevel() == 1)
			{
				chargeFactor = 1;
			}
			else if (getChargeLevel() == 2)
			{
				chargeFactor = 2;
			}
			if (!Options.main.lowQualityParticles())
			{
				DrawWrappers.DrawLine(origin.x, origin.y, pos.x, pos.y, col1, 3f + sin + (float)chargeFactor, 0L);
				DrawWrappers.DrawLine(origin.x, origin.y, pos.x, pos.y, col2, 2f + sin + (float)chargeFactor, 0L);
				DrawWrappers.DrawLine(origin.x, origin.y, pos.x, pos.y, col3, 1f + sin + (float)chargeFactor, 0L);
			}
			else
			{
				DrawWrappers.DrawLine(origin.x, origin.y, pos.x, pos.y, col3, 2f + sin + (float)chargeFactor, 0L);
			}
		}
	}
}
