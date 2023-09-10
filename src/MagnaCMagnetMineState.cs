namespace MMXOnline;

public class MagnaCMagnetMineState : MaverickState
{
	private bool shotOnce;

	public MagnaCentipede magnac;

	public SoundWrapper sound;

	public MagnaCMagnetMineState()
		: base("telekinesis", "")
	{
	}

	public override void update()
	{
		base.update();
		airControl();
		Point? shootPos = maverick.getFirstPOI();
		bool aiOnly = (
			maverick.commandMode == (int)MaverickModeId.Summoner ||
			maverick.commandMode == (int)MaverickModeId.Striker
		);

		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			magnac.magnetMineParent = new MagnaCMagnetMineParent(shootPos.Value, magnac, ownedByLocalPlayer: true);
			sound = maverick.playSound("magnacMagnetMine", forcePlay: false, sendRpc: true);
		}
		if (magnac.magnetMineParent != null) {
			magnac.magnetMineParent.controlled = false;
			Point inputDir = base.input.getInputDir(base.player);

			if (aiOnly && maverick.target != null) {
				inputDir = (maverick.target.pos - magnac.magnetMineParent.pos);
				if (System.MathF.Abs(inputDir.x) > 1) {
					if (inputDir.x > 0) { inputDir.x = 1; }
					else { inputDir.x -= 1; }
				} else {
					inputDir.x = 0;
				}
				if (System.MathF.Abs(inputDir.y) > 1) {
					if (inputDir.y > 0) { inputDir.y = 1; }
					else { inputDir.y -= 1; }
				} else {
					inputDir.y = 0;
				}
			}
			if (!inputDir.isZero()) {
				magnac.magnetMineParent.moveMaxDist(inputDir.times(200f), magnac.getCenterPos(), 150f);
				magnac.magnetMineParent.controlled = true;
			}
		}
		if (!aiOnly) {
			if (!input.isHeld("shoot", player) && stateTime > 0.25f) {
				maverick.changeToIdleOrFall();
			}
			else if (stateTime > 4f) {
				maverick.changeToIdleOrFall();
			}
		} else {
			if (stateTime > 1.5f || maverick.target == null) {
				maverick.changeToIdleOrFall();
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		magnac = maverick as MagnaCentipede;
	}

	public override bool canEnter(Maverick maverick)
	{
		if (maverick is MagnaCentipede ms && ms.noTail)
		{
			return false;
		}
		return base.canEnter(maverick);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (sound != null && !sound.deleted)
		{
			sound.sound?.Stop();
		}
		RPC.stopSound.sendRpc("magnacMagnetMine", maverick.netId);
		if (magnac.magnetMineParent != null && !magnac.magnetMineParent.destroyed)
		{
			magnac.noTail = true;
			magnac.changeSpriteFromName(newState.sprite, resetFrame: false);
		}
	}
}
