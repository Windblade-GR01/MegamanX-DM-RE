namespace MMXOnline;

public class TSeahorseTeleportState : MaverickState
{
	private int state;

	private float shootCooldown;

	public TSeahorseTeleportState()
		: base("teleport", "")
	{
		enterSound = "tseahorseTeleportOut";
	}

	public override void update()
	{
		base.update();
		if (state == 0)
		{
			if (maverick.frameIndex == maverick.sprite.frames.Count - 1)
			{
				state = 1;
				stateTime = 0f;
				maverick.frameIndex = maverick.sprite.frames.Count - 1;
				maverick.frameSpeed = 0f;
			}
		}
		else if (state == 1)
		{
			Helpers.decrementTime(ref shootCooldown);
			maverick.frameSpeed = 0f;
			Point dir = base.input.getInputDir(base.player);
			maverick.turnToInput(base.input, base.player);
			if (dir.x != 0f)
			{
				Point move = new Point(100f * dir.x, 0f);
				if (Global.level.checkCollisionActor(maverick, dir.x * 20f, 20f) != null)
				{
					maverick.move(move);
					maverick.frameSpeed = 1f;
				}
			}
			if (base.input.isPressed("dash", base.player) || maverick.ammo <= 0f || (base.isAI && stateTime > 1f))
			{
				state = 2;
				maverick.changeSpriteFromName("teleport2", resetFrame: true);
				maverick.playSound("tseahorseTeleportIn", forcePlay: false, sendRpc: true);
			}
		}
		else if (state == 2 && maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.angle = 0f;
		(maverick as ToxicSeahorse).teleportCooldown = 0.25f;
	}
}
