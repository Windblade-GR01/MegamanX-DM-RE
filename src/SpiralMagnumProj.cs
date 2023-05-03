using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SpiralMagnumProj : Projectile
{
	public Player player;

	public Point destroyPos;

	public float distTraveled;

	public bool isScoped;

	private float dist;

	private float maxDist;

	private bool doubleDamageBonus;

	private bool isHyper;

	private bool playedSoundOnce;

	private int numHits = 0;

	private int maxHits = 3;

	private bool hasHitWall = false;

	public SpiralMagnumProj(Weapon weapon, Point pos, float jumpDist, int type, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, 1, 1000f, 2f, player, "spiralmagnum_proj", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		reflectable = false;
		vel.x = bulletDir.x * 1000f;
		vel.y = bulletDir.y * 1000f;
		base.angle = bulletDir.angle;
		projId = 213;
		this.player = player;
		if (type == 0)
		{
			damager.damage = 2f;
		}
		isHyper = player.character?.isWhiteAxl() ?? false;
		isScoped = type == 1;
		maxTime = float.MaxValue;
		maxDist = 150f;
		if (isScoped) {
			damager.damage = 2f;
			projId = 214;
			maxHits = 2;
			maxDist = pos.distanceTo(player.axlGenericCursorWorldPos) + 40;
			if (maxDist < 100) {
				maxDist = 100;
			}
			damager.damage += (MathF.Floor(4.02f * player.character.zoomCharge) / 2f);
			vel.x = bulletDir.x * 4000f;
			vel.y = bulletDir.y * 4000f;
			speed = 4000f;
		}
		if (isHyper) {
			if (!isScoped) {
				maxDist *= 1.5f;
			}
			maxHits += 1;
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
		if (playZing()) {
			playedSoundOnce = true;
			playSound("zing1");
		}
		if (!ownedByLocalPlayer) {
			base.update();
		}
		else {
			if (destroyed)
			{
				return;
			}
			bool weakness = false;
			Global.level.checkCollisionPoint(pos, new List<GameObject> { player.character });
			IDamagable victim = null;
			Point? hitPoint = null;
			float distPerFrame = speed * Global.spf;
			distTraveled += distPerFrame;
			if (distTraveled <= maxTime * speed) {
				weakness = getHeadshotVictim(player, out victim, out hitPoint);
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
					playSound("spiralMagnumShell");
					Global.serverClient?.rpc(RPC.playerToggle, (byte)damager.owner.id, 1);
					return;
				}
				if (hitChar != null && !hitChar.isInvulnerable())
				{
					if (hitChar.isAlwaysHeadshot())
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
					float overrideDamage = (weakness ? (damager.damage * 1.5f) : damager.damage);
					/*
					if (weapon is AssassinBullet && weakness)
					{
						overrideDamage = 500f;
					}
					*/
					damager.applyDamage(victim, weakness: false, weapon, this, projId, overrideDamage);
					if (hitChar != null && weakness)
					{
						playSound("headShot");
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

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		if (!ownedByLocalPlayer) {
			return;
		}
		if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId)) {
			if (damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) &&
				damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
			) {
				addHit();
			}
		}
	}

	public override void onHitWall(CollideData other) {
		base.onHitWall(other);
		if (!ownedByLocalPlayer) {
			return;
		}
		if (!isHyper && isScoped) {
			destroySelf();
		}
		else if (!hasHitWall && damager.damage > 1) {
			hasHitWall = true;
			updateDamager(1, 0);
			if (numHits == 0) {
				addHit();
			} else {
				numHits = maxHits - 1;
			}
		}
	}

	public void addHit() {
		numHits++;
		if (numHits >= maxHits) {
			destroySelf();
			return;
		}
		if (damager.damage > 1) {
			updateDamager(damager.damage - 1, 0);
		}
	}
}
