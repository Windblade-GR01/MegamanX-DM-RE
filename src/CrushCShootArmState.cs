namespace MMXOnline;

public class CrushCShootArmState : MaverickState
{
	private CrushCArmProj proj;

	public CrushCShootArmState()
		: base("attack_claw", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		Point? shootPos = maverick.getFirstPOI();
		if (!once && shootPos.HasValue)
		{
			once = true;
			maverick.playSound("crushcClaw", forcePlay: false, sendRpc: true);
			Point inputDir = input.getInputDir(base.player);
			if (inputDir.y > 0f)
			{
				inputDir.y = 0f;
			}
			if (inputDir.isZero())
			{
				inputDir = new Point(maverick.xDir, 0f);
			}
			proj = new CrushCArmProj(maverick.weapon, shootPos.Value, maverick.xDir, inputDir, maverick as CrushCrawfish, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (proj != null && proj.destroyed)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
	}
}
