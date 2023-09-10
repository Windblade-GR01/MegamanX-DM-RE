using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class BoomerKTeleportState : MaverickState
{
	public bool onceTeleportInSound;

	private bool isInvisible;

	private Actor clone;

	private float aiPosOffset;

	public BoomerKTeleportState() : base("teleport") {
		usesDefaultLand = true;
	}

	public override void update()
	{
		base.update();
		if (!isInvisible && stateTime < 0.2f)
		{
			isInvisible = true;
			clone = new Actor("empty", maverick.pos, null, ownedByLocalPlayer: true, dontAddToLevel: false);
			Rect rect = new Rect(0f, 0f, maverick.width, maverick.height);
			clone.spriteToCollider["teleport"] = new Collider(rect.getPoints(), isTrigger: false, clone, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
			clone.changeSprite("boomerk_teleport", resetFrame: false);
			clone.alpha = 0.5f;
			clone.xDir = maverick.xDir;
			clone.visible = false;
			clone.useGravity = false;
			maverick.useGravity = false;
			maverick.stopMoving();
		}
		if (isInvisible && stateTime > 0.4f)
		{
			isInvisible = false;
			if (canChangePos())
			{
				Point prevCamPos = base.player.character.getCamCenterPos();
				base.player.character.stopCamUpdate = true;
				maverick.changePos(clone.pos);
				if (base.player.isTagTeam())
				{
					Global.level.snapCamPos(base.player.character.getCamCenterPos(), prevCamPos);
				}
			}
			clone.destroySelf();
			clone = null;
		}
		if (isInvisible)
		{
			Point dir = base.input.getInputDir(base.player);
			if (maverick is BoomerKuwanger kuwanger &&
				clone != null &&
				maverick.commandMode == (int)MaverickModeId.Summoner &&
				maverick.target != null
			) {
				float enemyDist = MathF.Abs(maverick.target.pos.x - clone.pos.x);
	
				if ((kuwanger.aiAproachCooldown <= 0 || enemyDist <= 40) && (
					maverick.target is Character chara &&
					chara.canBeGrabbed(player.id, (int)ProjIds.BoomerKDeadLift) ||
					maverick.target is Maverick mvrk &&
					mvrk.canBeGrabbed(player.id, (int)ProjIds.BoomerKDeadLift)
				)) {
					if (maverick.target.pos.x > clone.pos.x + 20) {
						dir.x = 1;
					} else if (maverick.target.pos.x < clone.pos.x - 20) {
						dir.x = -1;
					} else {
						dir.x = 0;
					}
				} else if (enemyDist <= 120 - aiPosOffset) {
					if (maverick.target.pos.x >= clone.pos.x) {
						dir.x = -1;
					} else {
						dir.x = 1;
					}
				} else if (enemyDist >= 125 - aiPosOffset) {
					if (maverick.target.pos.x >= clone.pos.x) {
						dir.x = 1;
					} else {
						dir.x = -1;
					}
				} else {
					dir.x = 0;
				}
			}
			float moveAmount = dir.x * 300f * Global.spf;
			CollideData hitWall = Global.level.checkCollisionActor(clone, moveAmount, -2f);
			if (hitWall != null && hitWall.getNormalSafe().y == 0f)
			{
				float rectW = hitWall.otherCollider.shape.getRect().w();
				if (rectW < 75f)
				{
					float wallClipAmount = moveAmount + dir.x * (rectW + maverick.width);
					if (Global.level.checkCollisionActor(clone, wallClipAmount, -2f) == null && clone.pos.x + wallClipAmount > 0f && clone.pos.x + wallClipAmount < (float)Global.level.width)
					{
						clone.incPos(new Point(wallClipAmount, 0f));
						clone.visible = true;
					}
				}
			}
			else
			{
				if (MathF.Abs(moveAmount) > 0f)
				{
					clone.visible = true;
				}
				clone.move(new Point(moveAmount, 0f), useDeltaTime: false);
			}
			if (!canChangePos())
			{
				CollideData hit = Global.level.raycastAllSorted(clone.getCenterPos(), clone.getCenterPos().addxy(0f, 200f), new List<Type> { typeof(Wall) }).FirstOrDefault();
				if (hit != null)
				{
					clone.visible = true;
					clone.changePos(hit.getHitPointSafe());
				}
			}
			if (!canChangePos())
			{
				Point redXPos = clone.getCenterPos();
				DrawWrappers.DrawLine(redXPos.x - 10f, redXPos.y - 10f, redXPos.x + 10f, redXPos.y + 10f, Color.Red, 2f, 1000000L);
				DrawWrappers.DrawLine(redXPos.x - 10f, redXPos.y + 10f, redXPos.x + 10f, redXPos.y - 10f, Color.Red, 2f, 1000000L);
			}
		}
		if (stateTime < 0.25f)
		{
			maverick.visible = Global.isOnFrameCycle(5);
		}
		else if (stateTime >= 0.2f && stateTime < 0.4f)
		{
			maverick.visible = false;
		}
		else if (stateTime > 0.6f)
		{
			if (!onceTeleportInSound)
			{
				onceTeleportInSound = true;
				maverick.playSound("boomerkTeleport", forcePlay: false, sendRpc: true);
			}
			maverick.visible = Global.isOnFrameCycle(5);
		}
		if (stateTime > 0.8f)
		{
			maverick.changeState(new MIdle());
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.playSound("boomerkTeleport", forcePlay: false, sendRpc: true);
		aiPosOffset = Helpers.randomRange(0, 65);
		if (maverick is BoomerKuwanger kuwanger) {
			if (kuwanger.boomerangProj != null) {
				kuwanger.boomerangProj.destroySelf();
				kuwanger.boomerangProj = null;
			}
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.visible = true;
		maverick.useGravity = true;
		if (maverick is BoomerKuwanger bk)
		{
			bk.setTeleportCooldown();
		}
		if (clone != null)
		{
			clone.destroySelf();
		}
	}

	public bool canChangePos()
	{
		if (Global.level.checkCollisionActor(clone, 0f, 5f) == null)
		{
			return false;
		}
		if (Global.level.getTriggerList(clone, 0f, 5f, null, typeof(KillZone)).Count > 0)
		{
			return false;
		}
		return true;
	}
}
