using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class PlasmaGunAltProj : Projectile
{
	private Player player;

	private const float range = 100f;

	private float soundCooldown;

	private bool hasTarget;

	private SoundWrapper sound;

	public PlasmaGunAltProj(Weapon weapon, Point pos, Point cursorPos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "plasmagun_alt_proj", 1, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 221;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = 222;
		}
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		this.player = player;
		if (player.character != null)
		{
			player.character.nonOwnerAxlBulletPos = pos;
		}
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		Helpers.decrementTime(ref soundCooldown);
		if (soundCooldown == 0f)
		{
			sound = player.character?.playSound("plasmaGunAlt");
			soundCooldown = 2.259f;
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Character chr = player?.character;
		if (chr == null || chr.destroyed)
		{
			destroySelf();
			return;
		}
		Point bulletDir = chr.getAxlBulletDir();
		Point bulletPos = chr.getAxlBulletPos();
		float closestAngle = float.MaxValue;
		Character closestEnemy = null;
		foreach (Player player in Global.level.players)
		{
			Character enemy = player.character;
			if (enemy != null &&
				enemy.canBeDamaged(base.owner.alliance, base.owner.id, projId) &&
				//!enemy.isStealthy(base.owner.alliance) &&
				bulletPos.distanceTo(enemy.getCenterPos()) <= 100f
			) {
				Point dirToEnemy = bulletPos.directionToNorm(enemy.getCenterPos());
				float ang = bulletDir.angleWith(dirToEnemy);
				if (!(ang > 45f) && Global.level.noWallsInBetween(bulletPos, enemy.getCenterPos()) && ang < closestAngle)
				{
					closestAngle = ang;
					closestEnemy = enemy;
				}
			}
		}
		if (closestEnemy == null)
		{
			Point destPos = chr.getAxlHitscanPoint(100f);
			List<CollideData> list = Global.level.raycastAll(bulletPos, destPos, new List<Type>
			{
				typeof(Actor),
				typeof(Wall)
			});
			CollideData closestHit = null;
			float bestDist = float.MaxValue;
			foreach (CollideData hit in list)
			{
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
			if (closestHit != null)
			{
				hasTarget = true;
				destPos = closestHit.hitData.hitPoint.Value;
			}
			else
			{
				hasTarget = false;
			}
			changePos(destPos);
		}
		else
		{
			hasTarget = true;
			changePos(closestEnemy.getCenterPos());
		}
		if (Global.level.isSendMessageFrame())
		{
			RPC.syncAxlBulletPos.sendRpc(this.player.id, bulletPos);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (Global.sounds.Contains(sound))
		{
			sound.sound.Stop();
			sound.sound.Dispose();
			Global.sounds.Remove(sound);
			sound = null;
		}
	}

	public List<Point> getNodes()
	{
		List<Point> nodes = new List<Point>();
		int nodeCount = 8;
		Point origin = (ownedByLocalPlayer ? player.character.getAxlBulletPos() : player.character.nonOwnerAxlBulletPos);
		Point dirTo = origin.directionTo(pos).normalize();
		float len = origin.distanceTo(pos);
		Point lastNode = origin;
		for (int i = 0; i <= nodeCount; i++)
		{
			Point node = ((i == 0) ? lastNode : lastNode.add(dirTo.times(len / 8f)));
			Point randNode = node;
			if (i > 0 && (i < nodeCount || !hasTarget))
			{
				randNode = node.addRand(10, 10);
			}
			nodes.Add(randNode);
			lastNode = node;
		}
		return nodes;
	}

	public override void render(float x, float y)
	{
		if (player?.character == null)
		{
			return;
		}
		Color col1 = new Color(74, 78, 221);
		Color col2 = new Color(61, 113, byte.MaxValue);
		Color col3 = new Color(245, 252, byte.MaxValue);
		if (Global.level.gameMode.isTeamMode && damager.owner.alliance == 1)
		{
			col1 = new Color(221, 78, 74);
			col2 = new Color(byte.MaxValue, 113, 61);
			col3 = new Color(byte.MaxValue, 245, 240);
		}
		float sin = MathF.Sin(Global.time * 30f);
		List<Point> nodes = getNodes();
		for (int i = 1; i < nodes.Count; i++)
		{
			Point startPos = nodes[i - 1];
			Point endPos = nodes[i];
			if (Options.main.lowQualityParticles())
			{
				DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col3, 2f + sin, 0L);
				continue;
			}
			DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col1, 4f + sin, 0L);
			DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col2, 3f + sin, 0L);
			DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col3, 2f + sin, 0L);
		}
	}
}
