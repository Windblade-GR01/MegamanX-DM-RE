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
			bool isSummoner = (maverick.commandMode == (int)MaverickModeId.Summoner);
			bool isStriker = (maverick.commandMode == (int)MaverickModeId.Striker);
			bool isAiOnly = (isSummoner || isStriker);
			float enemyDist = 0;

			Helpers.decrementTime(ref shootCooldown);
			maverick.frameSpeed = 0f;
			Point dir = base.input.getInputDir(base.player);
			maverick.turnToInput(base.input, base.player);
			

			if (isSummoner) {
				if (maverick.target == null) {
					enemyDist = 300;
				} else {
					enemyDist = MathF.Abs(maverick.target.pos.x - maverick.pos.x);
					if (enemyDist >= 120) {
						dir.x = 0;
					} else if (maverick.target.pos.x > maverick.pos.x) {
						dir.x = -1;
					} else {
						dir.x = 1;
					}
				}
			}

			if (dir.x != 0f) {
				Point move = new Point(100f * dir.x, 0f);
				if (Global.level.checkCollisionActor(maverick, dir.x * 20f, 20f) != null) {
					maverick.move(move);
					maverick.frameSpeed = 1f;
				}
			}
			if (!isAiOnly && !isAI && input.isPressed("dash", base.player)
				|| maverick.ammo <= 0f
				|| isSummoner && stateTime > 1f
				|| isStriker && stateTime > 1f
			) {
				state = 2;
				maverick.changeSpriteFromName("teleport2", resetFrame: true);
				maverick.playSound("tseahorseTeleportIn", forcePlay: false, sendRpc: true);
			}

			if (isSummoner && enemyDist >= 110) {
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
