namespace MMXOnline;

public class OverdriveOCrystalizedState : MaverickState
{
	public OverdriveOCrystalizedState()
		: base("hurt_weakness")
	{
		enterSound = "crystalizeX2";
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
	}

	public override void update()
	{
		base.update();
		if (maverick.isAnimOver())
		{
			Anim.createGibEffect("overdriveo_weakness_glass", maverick.getCenterPos(), base.player, GibPattern.Radial, 100f, 200f, 0f, 25f, sendRpc: true);
			maverick.playSound("freezebreak2", forcePlay: false, sendRpc: true);
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		(maverick as OverdriveOstrich).crystalizeCooldown = 1f;
	}
}
