using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SpiralMagnumProj : Projectile
{
	public Player player;

	public Character headshotChar;

	public IDamagable target;

	public Point destroyPos;

	public float distTraveled;

	public int passCount;

	public int powerDecrements;

	public bool isScoped;

	private float dist;

	private float maxDist;

	private bool doubleDamageBonus;

	private bool isHyper;

	private bool playedSoundOnce;

	public SpiralMagnumProj(Weapon weapon, Point pos, float jumpDist, int type, Player player, Point bulletDir, IDamagable target, Character headshotChar, ushort netProjId)
		: base(weapon, pos, 1, 1000f, 2f, player, "spiralmagnum_proj", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		this.target = target;
		reflectable = false;
		vel.x = bulletDir.x * 1000f;
		vel.y = bulletDir.y * 1000f;
		pixelPerfectRotation = true;
		base.angle = bulletDir.angle;
		projId = 167;
		this.player = player;
		this.headshotChar = headshotChar;
		isHyper = player.character?.isWhiteAxl() ?? false;
		isScoped = type == 1;
		maxTime = float.MaxValue;
		maxDist = 149f;
		if (isHyper)
		{
			maxDist *= 2f;
		}
		if (isScoped)
		{
			projId = 168;
			maxDist = player.adjustedZoomRange;
			dist = jumpDist;
			damager.damage += MathF.Round(6f * player.character.zoomCharge);
			if (!player.character.hasScopedTarget())
			{
				damager.damage = 0f;
			}
		}
	}

	public bool playZing()
	{
		if (playedSoundOnce)
		{
			return false;
		}
		Point mainCharPos = new Point(Global.level.camCenterX, Global.level.camCenterY);
		Character ownerChar = base.owner?.character;
		if (Global.level.mainPlayer?.character != null && Global.level.mainPlayer.character == ownerChar)
		{
			return false;
		}
		if (ownerChar != null && ownerChar.getCenterPos().distanceTo(mainCharPos) < 149f)
		{
			return false;
		}
		if (mainCharPos.distanceTo(pos) > 149f)
		{
			return false;
		}
		return true;
	}

	public override void update()
	{
		if (playZing())
		{
			playedSoundOnce = true;
			playSound("zing1");
		}
		if (!ownedByLocalPlayer)
		{
			base.update();
		}
		else
		{
			if (destroyed)
			{
				return;
			}
			bool weakness = false;
			if (isScoped && damager.damage > 0f && (target != null || headshotChar != null))
			{
				IDamagable damagable = headshotChar;
				IDamagable hitTarget = damagable ?? target;
				weakness = hitTarget.actor().sprite.name.Contains("_ra_") || headshotChar != null;
				float overrideDamage2 = (weakness ? (damager.damage * 2f) : damager.damage);
				damager.applyDamage(hitTarget, weakness: false, weapon, this, projId, overrideDamage2);
				if (weakness)
				{
					playSound("hurt", forcePlay: false, sendRpc: true);
				}
				damager.damage = 0f;
			}
			Global.level.checkCollisionPoint(pos, new List<GameObject> { player.character });
			float velXDist = vel.x * Global.spf;
			float velYDist = vel.y * Global.spf;
			weakness = false;
			IDamagable victim = null;
			Point? hitPoint = null;
			float distPerFrame = speed * Global.spf;
			distTraveled += distPerFrame;
			if (distTraveled <= maxTime * speed)
			{
				weakness = getHeadshotVictim(player, out victim, out hitPoint);
				if (victim == null)
				{
					CollideData collideData = Global.level.raycast(pos, pos.addxy(velXDist, velYDist), new List<Type> { typeof(Actor) });
					if (collideData?.gameObject is IDamagable hitDamagable && hitDamagable.canBeDamaged(player.alliance, player.id, projId))
					{
						victim = hitDamagable;
					}
					hitPoint = collideData?.hitData?.hitPoint;
					if (collideData?.gameObject is Projectile proj && proj.iceShield)
					{
						destroySelf();
						playSound("ding");
						return;
					}
					Global.level.raycast(pos, pos.addxy(velXDist, velYDist), new List<Type> { typeof(Wall) });
				}
			}
			if (victim != null)
			{
				Character hitChar = victim as Character;
				bool canBlock = reflectable && !weakness && hitChar != null && hitChar.player.isZero && (hitChar.sprite.name == "zero_block" || (hitChar.sprite.name.Contains("zero_attack") && hitChar.sprite.getCurrentFrame().hitboxes.Count > 0));
				if (canBlock && hitChar.sprite.name != "zero_attack_air2")
				{
					canBlock = canBlock && hitChar.xDir == -MathF.Sign(vel.x);
					if (player.character.pos.distanceTo(hitChar.pos) < 50f)
					{
						canBlock = false;
					}
				}
				if (hitChar != null && canBlock)
				{
					player = hitChar.player;
					damager.owner = hitChar.player;
					vel.x *= -1f;
					vel.y *= -1f;
					weakness = false;
					time = 0f;
					playSound("ding");
					Global.serverClient?.rpc(RPC.playerToggle, (byte)damager.owner.id, 1);
					return;
				}
				if (hitChar != null && !hitChar.isInvulnerable())
				{
					if (hitChar.charState is InRideArmor || hitChar.sprite.name.Contains("_ra_"))
					{
						weakness = true;
					}
					if (hitPoint.HasValue)
					{
						changePos(hitPoint.Value);
					}
				}
				if (hitChar?.chargedRollingShieldProj != null)
				{
					float decAmount = damager.damage * 2f;
					hitChar.chargedRollingShieldProj.decAmmo(decAmount);
					byte[] bytes = BitConverter.GetBytes(decAmount);
					Global.serverClient?.rpc(RPC.decShieldAmmo, (byte)hitChar.player.id, bytes[0], bytes[1], bytes[2], bytes[3]);
				}
				else
				{
					float overrideDamage = (weakness ? (damager.damage * 2f) : damager.damage);
					if (weapon is AssassinBullet && weakness)
					{
						overrideDamage = 1000f;
					}
					damager.applyDamage(victim, weakness: false, weapon, this, projId, overrideDamage);
					if (hitChar != null && weakness)
					{
						playSound("hurt");
					}
				}
			}
			dist += deltaPos.magnitude;
			if (dist >= maxDist)
			{
				destroySelf();
			}
			else
			{
				base.update();
			}
		}
	}

	public void increasePassCount(int amount)
	{
		if (!isHyper && ownedByLocalPlayer)
		{
			bool damageChanged = false;
			if (doubleDamageBonus)
			{
				doubleDamageBonus = false;
				damager.damage /= 2f;
				damageChanged = true;
			}
			passCount += amount;
			if (passCount >= 5)
			{
				passCount = 0;
				powerDecrements++;
				damager.damage *= 0.5f;
				damageChanged = true;
				vel = vel.times(0.5f);
			}
			if (damageChanged)
			{
				sendChangeDamageRpc();
			}
			if (powerDecrements > 2)
			{
				destroySelf();
			}
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		increasePassCount(1);
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		increasePassCount(1);
	}
}
