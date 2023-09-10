namespace MMXOnline;

public class BBuffaloShootBeamState : MaverickState
{
	private bool shotOnce;

	public Anim muzzle;

	public BBuffaloBeamProj proj;

	public BBuffaloShootBeamState() : base("shoot_beam", "shoot_beam_start") {
	}

	public override void update()
	{
		base.update();
		airControl();
		if (inTransition()) {
			return;
		}
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			muzzle = new Anim(shootPos.Value, "bbuffalo_beam_muzzle", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer: true, maverick);
			maverick.playSound("bbuffaloBeam", forcePlay: false, sendRpc: true);
		}
		if (proj != null && !proj.destroyed && base.input.isPressed("special1", base.player))
		{
			proj.release();
		}
		Anim anim = muzzle;
		if (anim != null && anim.destroyed && proj == null)
		{
			proj = new BBuffaloBeamProj(maverick.weapon, shootPos.Value.addxy(maverick.xDir * 20, 0f), maverick.xDir, maverick as BlizzardBuffalo, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		BBuffaloBeamProj bBuffaloBeamProj = proj;
		if (bBuffaloBeamProj == null || !bBuffaloBeamProj.released)
		{
			BBuffaloBeamProj bBuffaloBeamProj2 = proj;
			if (bBuffaloBeamProj2 == null || !bBuffaloBeamProj2.destroyed)
			{
				return;
			}
		}
		maverick.changeToIdleOrFall();
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		muzzle?.destroySelf();
		proj?.release();
	}
}
