namespace MMXOnline;

public class BoomerKTeleportState : MaverickState
{
	private bool onceTeleportInSound;

	private bool isInvisible;

	private bool onceMoved;

	private bool phasedThruWall;

	private Actor clone;

	public BoomerKTeleportState()
		: base("teleport")
	{
	}

	public override void update()
	{
		base.update();
		if (!isInvisible && stateTime < 0.2f)
		{
			isInvisible = true;
			clone = new Actor("empty", maverick.pos, null, ownedByLocalPlayer: true, dontAddToLevel: false);
			Rect rect = new Rect(0f, 0f, maverick.width, maverick.height);
			clone.spriteToCollider["teleport"] = new Collider(rect.getPoints(), isTrigger: false, clone, isClimbable: false, isStatic: false, 0, new Point(0f, 0f));
			clone.changeSprite("boomerk_teleport", resetFrame: false);
			clone.visible = false;
		}
		if (isInvisible && stateTime > 0.4f)
		{
			isInvisible = false;
			maverick.changePos(clone.pos);
			clone.destroySelf();
			clone = null;
		}
		if (isInvisible && !phasedThruWall)
		{
			Point inputDir = base.input.getInputDir(base.player);
			float moveAmount = inputDir.x * 300f * Global.spf;
			float wallClipAmount = inputDir.x * 75f;
			if (Global.level.checkCollisionActor(clone, moveAmount, 0f) != null && Global.level.checkCollisionActor(clone, wallClipAmount, 0f) == null && clone.pos.x + wallClipAmount > 0f && clone.pos.x + wallClipAmount < (float)Global.level.width)
			{
				clone.incPos(new Point(wallClipAmount, 0f));
				phasedThruWall = true;
			}
			else
			{
				clone.move(new Point(moveAmount, 0f), useDeltaTime: false);
			}
		}
		if (stateTime < 0.25f)
		{
			maverick.visible = Global.isOnFrameCycle(5);
		}
		else if (stateTime >= 0.2f && stateTime < 0.4f)
		{
			maverick.visible = false;
			if (stateTime >= 0.3f && onceMoved)
			{
			}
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
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.visible = true;
		if (maverick is BoomerKuwanger bk)
		{
			bk.setTeleportCooldown();
		}
		if (clone != null)
		{
			clone.destroySelf();
		}
	}
}
