using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class MagnaCTeleportState : MaverickState
{
	private int state;

	private Actor clone;

	private bool inverted;
	private int aiPosOffset;

	public MagnaCTeleportState()
		: base("teleport_out", "")
	{
		enterSound = "magnacTeleportOut";
	}

	public override void update()
	{
		base.update();
		if (state == 0)
		{
			Point dir = new Point(0f, 0f);
			dir.y = maverick.checkYDir();
			dir.x = maverick.checkXDir();

			if (maverick is MagnaCentipede centipede &&
				clone != null &&
				maverick.commandMode == (int)MaverickModeId.Summoner &&
				maverick.target != null
			) {
				float enemyDist = MathF.Abs(maverick.target.pos.x - clone.pos.x);
	
				if ((centipede.aiAproachCooldown <= 0 || enemyDist <= 40) && (
					maverick.health <= maverick.maxHealth - 2 && (
						maverick.target is Character chara && chara.canBeGrabbed(player.id, (int)ProjIds.MagnaCTail) ||
						maverick.target is Maverick mvrk && mvrk.canBeGrabbed(player.id, (int)ProjIds.MagnaCTail)
					)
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
			float moveAmount = dir.x * 200f * Global.spf;
			if (dir.x != 0f)
			{
				clone.xDir = MathF.Round(dir.x);
			}
			if (dir.y == -1f && !inverted)
			{
				CollideData hit4 = Global.level.raycastAllSorted(clone.getCenterPos(), clone.getCenterPos().addxy(0f, -200f), new List<Type> { typeof(Wall) }).FirstOrDefault();
				if (hit4 != null && hit4.gameObject is Wall wall4 && !wall4.topWall)
				{
					clone.visible = true;
					inverted = true;
					clone.yScale = -1f;
					clone.changePos(hit4.getHitPointSafe().addxy(0f, 50f));
				}
			}
			if (dir.y == 1f && inverted)
			{
				CollideData hit3 = Global.level.raycastAllSorted(clone.getCenterPos(), clone.getCenterPos().addxy(0f, 200f), new List<Type> { typeof(Wall) }).FirstOrDefault();
				if (hit3 != null && hit3.gameObject is Wall wall3 && !wall3.topWall)
				{
					clone.visible = true;
					inverted = false;
					clone.yScale = 1f;
					clone.changePos(hit3.getHitPointSafe());
				}
			}
			clone.move(new Point(moveAmount, 0f), useDeltaTime: false);
			if (MathF.Abs(moveAmount) > 0f)
			{
				clone.visible = true;
			}
			if (!canChangePos())
			{
				if (inverted)
				{
					CollideData hit2 = Global.level.raycastAllSorted(clone.getCenterPos(), clone.getCenterPos().addxy(0f, -200f), new List<Type> { typeof(Wall) }).FirstOrDefault();
					if (hit2 != null && hit2.gameObject is Wall wall2 && !wall2.topWall)
					{
						clone.changePos(hit2.getHitPointSafe().addxy(0f, 50f));
					}
				}
				else
				{
					CollideData hit = Global.level.raycastAllSorted(clone.getCenterPos(), clone.getCenterPos().addxy(0f, 200f), new List<Type> { typeof(Wall) }).FirstOrDefault();
					if (hit != null && hit.gameObject is Wall wall && !wall.topWall)
					{
						clone.changePos(hit.getHitPointSafe());
					}
				}
			}
			if (!canChangePos())
			{
				Point redXPos = clone.getCenterPos();
				DrawWrappers.DrawLine(redXPos.x - 10f, redXPos.y - 10f, redXPos.x + 10f, redXPos.y + 10f, Color.Red, 2f, 1000000L);
				DrawWrappers.DrawLine(redXPos.x - 10f, redXPos.y + 10f, redXPos.x + 10f, redXPos.y - 10f, Color.Red, 2f, 1000000L);
			}
			if (!maverick.isAnimOver())
			{
				return;
			}
			state = 1;
			clone.visible = false;
			maverick.changeSpriteFromName("teleport_in", resetFrame: true);
			if (canChangePos() && player.character != null)
			{
				Point prevCamPos = player.character.getCamCenterPos();
				player.character.stopCamUpdate = true;
				maverick.changePos(clone.pos);
				if (player.isTagTeam()) {
					Global.level.snapCamPos(player.character.getCamCenterPos(), prevCamPos);
				}
				maverick.xDir = clone.xDir;
				if ((inverted && !maverick.reversedGravity) || (!inverted && maverick.reversedGravity)) {
					if (inverted) {
						maverick.pos.y += 1;
					} else {
						maverick.pos.y -= 1;
					}
					maverick.reverseGravity();
				}
			}
			maverick.playSound("magnacTeleportIn", forcePlay: false, sendRpc: true);
		}
		else if (state == 1 && maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public bool canChangePos() {
		float yDir = (inverted ? (-5) : 5);
		if (Global.level.checkCollisionActor(clone, 0f, yDir) == null)
		{
			return false;
		}
		if (Global.level.getTriggerList(clone, 0f, yDir, null, typeof(KillZone)).Count > 0)
		{
			return false;
		}
		return true;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		clone = new Actor("empty", maverick.pos, null, ownedByLocalPlayer: true, dontAddToLevel: false);
		Rect rect = new Rect(
			0f, 0f, maverick.width, 50
		);
		clone.spriteToCollider["teleport_out"] = new Collider(
			rect.getPoints(), isTrigger: false, clone, isClimbable: false,
			isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f)
		);
		clone.spriteToCollider["notail_teleport_out"] = new Collider(
			rect.getPoints(), isTrigger: false, clone, isClimbable: false,
			isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f)
		);
		clone.changeSprite((maverick as MagnaCentipede).noTail ? "magnac_notail_teleport_out" : "magnac_teleport_out", resetFrame: false);
		clone.frameSpeed = 0f;
		clone.alpha = 0.5f;
		clone.xDir = maverick.xDir;
		clone.visible = false;
		clone.useGravity = false;
		maverick.useGravity = false;
		maverick.stopMoving();
		if (maverick.reversedGravity)
		{
			inverted = true;
			clone.yScale = -1f;
		}
		aiPosOffset = Helpers.randomRange(0, 65);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		(maverick as MagnaCentipede).teleportCooldown = 0.25f;
		clone.destroySelf();
	}
}
