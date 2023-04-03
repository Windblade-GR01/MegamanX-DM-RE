using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class BlackArrowProj : Projectile
{
	private int type;

	public Actor target;

	public Character ownerChar;

	public List<Point> lastPoses = new List<Point>();

	public BlackArrowProj(Weapon weapon, Point pos, Player player, Point bulletDir, int type, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 450f, 2f, player, "blackarrow_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.75f;
		reflectableByFlameBurner = true;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		this.type = type;
		projId = (int)ProjIds.BlackArrow;
		useGravity = true;
		updateAngle();
		if (type == 1) {
			damager.damage = 1;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, new byte[] { (byte)type });
		}
		if (ownedByLocalPlayer) {
			ownerChar = player?.character;
			if ((type == 0 || type == 1) && ownerChar != null && ownerChar.isWhiteAxl()) {
				maxTime = 0.6f;
			}
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public override void update()
	{
		lastPoses.Add(pos);
		if (lastPoses.Count > 5)
		{
			lastPoses.RemoveAt(0);
		}
		if (!ownedByLocalPlayer) {
			return;
		}
		if ((type == 0 || type == 1) && ownerChar != null && ownerChar.isWhiteAxl()) {
			target = Global.level.getClosestTarget(pos, damager.owner.alliance, checkWalls: true);
			if (!Global.level.gameObjects.Contains(target)) {
				target = null;
			}
			if (target != null) {
				useGravity = false;
				Point dTo = pos.directionTo(target.getCenterPos()).normalize();
				float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
				destAngle = Helpers.to360(destAngle);
				float distFactor = pos.distanceTo(target.getCenterPos()) / 100f;
				base.angle = Helpers.moveAngle(base.angle.Value, destAngle, Global.spf * 200f * distFactor);
				vel.x = Helpers.cosd(base.angle.Value) * speed;
				vel.y = Helpers.sind(base.angle.Value) * speed;
			} else {
				useGravity = true;
				updateAngle();
			}
		} else if (type == 0 || type == 1) {
			updateAngle();
			useGravity = true;
		}
		/*if (getHeadshotVictim(base.owner, out var victim, out var _)) {
			damager.applyDamage(victim, weakness: false, weapon, this, projId, damager.damage * 2);
			damager.damage = 0f;
			playSound("hurt");
			destroySelf();
			return;
		}*/
		base.update();
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer && type != 2)
		{
			useGravity = false;
			maxTime = 4f;
			Character character = base.owner.character;
			if (character != null && character.isWhiteAxl())
			{
				maxTime = 10f;
			}
			time = 0f;
			type = 2;
			changeSprite("blackarrow_stuck_proj", resetFrame: true);
			vel = default(Point);
			updateDamager(damage: 1);
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (Options.main.lowQualityParticles())
		{
			return;
		}
		for (int i = lastPoses.Count - 1; i >= 1; i--)
		{
			Point head = lastPoses[i];
			Point outerTail = lastPoses[i - 1];
			Point innerTail = lastPoses[i - 1];
			if (i == 1)
			{
				innerTail = innerTail.add(head.directionToNorm(innerTail).times(5f));
			}
			DrawWrappers.DrawLine(head.x, head.y, outerTail.x, outerTail.y, new Color(80, 59, 145, 64), 4f, 0L);
			DrawWrappers.DrawLine(head.x, head.y, innerTail.x, innerTail.y, new Color(24, 24, 32, 128), 2f, 0L);
		}
	}
}
