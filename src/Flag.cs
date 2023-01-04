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

	public bool nonOwnerHasUpdraft;

	public List<UpdraftParticle> particles = new List<UpdraftParticle>();

	public float pickupCooldown;

	public Flag(int alliance, Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base((alliance == 0) ? "blue_flag" : "red_flag", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.alliance = alliance;
		base.collider.wallOnly = true;
		setzIndex(-2000002L);
		for (int i = 0; i < 4; i++)
		{
			particles.Add(getRandomParticle((float)i * 0.0625f));
		}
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
		Helpers.decrementTime(ref pickupCooldown);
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
			if (Global.level.gameMode.isOvertime())
			{
				timeDropped += Global.spf * 5f;
			}
			else
			{
				timeDropped += Global.spf;
			}
		}
		if (!updraftY.HasValue)
		{
			float? gottenUpdraftY = getUpdraftY();
			if (gottenUpdraftY.HasValue)
			{
				updraftY = gottenUpdraftY;
				vel.y = 0f;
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
		if (hitKillZones.Count > 0 && hitKillZones[0].otherCollider != null && hitKillZones[0].gameObject is KillZone kz && kz.killInvuln)
		{
			return hitKillZones[0].otherCollider.shape.minY - 175f;
		}
		return null;
	}

	public void removeUpdraft()
	{
		gravityModifier = 1f;
		stopMoving();
		updraftY = null;
	}

	public bool canTakeFlag(Character taker, Character holder) {
		if (taker == null) {
			return false;
		}
		if (taker != null && (holder == null || !holder.canPickupFlag())) {
			return true;
		}
		return false;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Collider otherCollider = other.otherCollider;
		if ((otherCollider == null || otherCollider.flag != 0) && !(pickupCooldown > 0f))
		{
			Character taker = other.gameObject as Character;
			if (taker != null && canTakeFlag(taker, chr) && taker.player.alliance != alliance && taker.canPickupFlag())
			{
				pickupFlag(taker);
			}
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
		if (chr != null)
		{
			chr.flag = null;
		}
		chr = null;
		pos = pedestalPos.clone();
	}

	public UpdraftParticle getRandomParticle(float time)
	{
		return new UpdraftParticle(new Point(pos.x + (float)Helpers.randomRange(-20, 20), pos.y + (float)Helpers.randomRange(50, 100)), time);
	}

	public bool hasUpdraft()
	{
		if (ownedByLocalPlayer)
		{
			return updraftY.HasValue;
		}
		return nonOwnerHasUpdraft;
	}

	public override void render(float x, float y)
	{
		if (hasUpdraft())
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
		if (pickedUpOnce && timeDropped > 0f && chr == null)
		{
			drawSpinner(1f - timeDropped / 30f);
		}
		base.render(x, y);
	}

	public void drawSpinner(float progress)
	{
		float cx = pos.x + 8f;
		float cy = pos.y - 40f;
		float ang = -90f;
		float radius = 3f;
		float thickness = 1.25f;
		int count = 40;
		for (int j = 0; j < count; j++)
		{
			float angCopy2 = ang;
			DrawWrappers.deferredTextDraws.Add(delegate
			{
				DrawWrappers.DrawCircle((0f - Global.level.camX + cx + Helpers.cosd(angCopy2) * radius) / (float)Global.viewSize, (0f - Global.level.camY + cy + Helpers.sind(angCopy2) * radius) / (float)Global.viewSize, thickness / (float)Global.viewSize, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false);
			});
			ang += 360f / (float)count;
		}
		for (int i = 0; (float)i < (float)count * progress; i++)
		{
			float angCopy = ang;
			DrawWrappers.deferredTextDraws.Add(delegate
			{
				DrawWrappers.DrawCircle((0f - Global.level.camX + cx + Helpers.cosd(angCopy) * radius) / (float)Global.viewSize, (0f - Global.level.camY + cy + Helpers.sind(angCopy) * radius) / (float)Global.viewSize, (thickness - 0.5f) / (float)Global.viewSize, filled: true, (alliance == 1) ? Color.Red : Color.Blue, 1f, 1000000L, isWorldPos: false);
			});
			ang += 360f / (float)count;
		}
	}
}
