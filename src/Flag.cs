using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class Flag : Actor
{
	public int alliance;

	public Point pedestalPos;

	public Character chr;

	public float timeDropped;

	public bool pickedUpOnce;

	public FlagPedestal pedestal;

	public float killFeedThrottleTime;

	public float? updraftY;

	public List<UpdraftParticle> particles = new List<UpdraftParticle>();

	public Flag(int alliance, Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base((alliance == 0) ? "blue_flag" : "red_flag", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.alliance = alliance;
		base.collider.wallOnly = true;
		setzIndex(-2000002L);
	}

	public override void onStart()
	{
		CollideData hit = Global.level.raycast(pos.addxy(0f, -10f), pos.addxy(0f, 60f), new List<Type>
		{
			typeof(Wall),
			typeof(Ladder)
		});
		pos = hit.hitData.hitPoint.Value;
		pedestal = new FlagPedestal(alliance, hit.hitData.hitPoint.Value, null, ownedByLocalPlayer);
		pedestalPos = pedestal.pos;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (killFeedThrottleTime > 0f)
		{
			killFeedThrottleTime += Global.spf;
			if (killFeedThrottleTime > 1f)
			{
				killFeedThrottleTime = 0f;
			}
		}
		if (chr != null && !Global.level.gameObjects.Contains(chr))
		{
			dropFlag();
		}
		else if (chr != null && chr.isWarpOut())
		{
			dropFlag();
		}
		if (chr == null)
		{
			timeDropped += Global.spf;
		}
		if (!updraftY.HasValue)
		{
			float? gottenUpdraftY = getUpdraftY();
			if (gottenUpdraftY.HasValue)
			{
				updraftY = gottenUpdraftY;
				vel.y = 0f;
				particles = new List<UpdraftParticle>();
				for (int i = 0; i < 4; i++)
				{
					particles.Add(getRandomParticle((float)i * 0.0625f));
				}
			}
		}
		if (updraftY.HasValue)
		{
			if (grounded)
			{
				removeUpdraft();
			}
			else if (pos.y > updraftY)
			{
				gravityModifier = -1f;
				if (vel.y < -100f)
				{
					vel.y = -100f;
				}
			}
			else
			{
				gravityModifier = 1f;
			}
		}
		if (timeDropped > 30f && pickedUpOnce)
		{
			returnFlag();
		}
	}

	public float? getUpdraftY()
	{
		if (grounded)
		{
			return null;
		}
		if (pos.y > Math.Min(Global.level.killY, Global.level.height))
		{
			return Global.level.killY - 175f;
		}
		List<CollideData> hitKillZones = Global.level.getTriggerList(this, 0f, 0f, null, typeof(KillZone));
		if (hitKillZones.Count > 0 && hitKillZones[0].collider != null && hitKillZones[0].gameObject is KillZone kz && kz.killInvuln)
		{
			return hitKillZones[0].collider.shape.minY - 175f;
		}
		return null;
	}

	public void removeUpdraft()
	{
		gravityModifier = 1f;
		stopMoving();
		updraftY = null;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && this.chr == null && other.gameObject is Character chr && chr.player.alliance != alliance && chr.canPickupFlag())
		{
			pickupFlag(chr);
		}
	}

	public void pickupFlag(Character chr)
	{
		removeUpdraft();
		chr.onFlagPickup(this);
		timeDropped = 0f;
		this.chr = chr;
		useGravity = false;
		pickedUpOnce = true;
		Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(chr.player.name + " took flag", chr.player.alliance, chr.player), sendRpc: true);
		Global.serverClient?.rpc(RPC.changeFlagOwner, (byte)alliance, (byte)chr.player.id);
		if (chr.ai != null && chr.ai.aiState is FindPlayer)
		{
			(chr.ai.aiState as FindPlayer).setDestNodePos();
		}
	}

	public void dropFlag()
	{
		if (chr != null)
		{
			removeUpdraft();
			Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(chr.player.name + " dropped flag", chr.player.alliance, chr.player), sendRpc: true);
			useGravity = true;
			chr = null;
			Global.serverClient?.rpc(RPC.changeFlagOwner, (byte)alliance);
		}
	}

	public void returnFlag()
	{
		removeUpdraft();
		timeDropped = 0f;
		pickedUpOnce = false;
		string team = ((alliance == 0) ? "Blue " : "Red ");
		if (killFeedThrottleTime == 0f)
		{
			killFeedThrottleTime += Global.spf;
			Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(team + "flag returned", alliance), sendRpc: true);
		}
		useGravity = true;
		chr = null;
		pos = pedestalPos.clone();
		Global.serverClient?.rpc(RPC.changeFlagOwner, (byte)alliance);
	}

	public UpdraftParticle getRandomParticle(float time)
	{
		return new UpdraftParticle(new Point(pos.x + (float)Helpers.randomRange(-20, 20), pos.y + (float)Helpers.randomRange(50, 100)), time);
	}

	public override void render(float x, float y)
	{
		if (updraftY.HasValue)
		{
			for (int i = particles.Count - 1; i >= 0; i--)
			{
				particles[i].time += Global.spf;
				if (particles[i].time > 0.25f)
				{
					particles[i] = getRandomParticle(0f);
				}
				else
				{
					particles[i].pos.inc(new Point(0f, (0f - Global.spf) * 200f));
				}
				Point pos = particles[i].pos;
				DrawWrappers.DrawCircle(pos.x, pos.y, 1f, filled: true, new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(255f * (particles[i].time / 0.25f))), 1f, 2000000L);
			}
		}
		if (Global.serverClient != null)
		{
			foreach (Player player in Global.level.players)
			{
				if (player.character != null && player.character.flag == this)
				{
					Point centerPos = player.character.getCenterPos();
					base.render(centerPos.x - base.pos.x, centerPos.y - base.pos.y);
					return;
				}
			}
		}
		base.render(x, y);
	}
}
