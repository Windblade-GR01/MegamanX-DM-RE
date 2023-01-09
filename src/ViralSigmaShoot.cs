namespace MMXOnline;

public class ViralSigmaShoot : CharState
{
	private int xDir;

	private ViralSigmaShootProj proj;

	public ViralSigmaShoot(float xDir)
		: base("viral_spit")
	{
		immuneToWind = true;
		this.xDir = MathF.Sign(xDir);
		if (this.xDir == 0)
		{
			this.xDir = 1;
		}
	}

	public override void update()
	{
		base.update();
		MechaniloidWeapon mechaniloidWeapon = base.player.weapon as MechaniloidWeapon;
		Point? poi = character.getFirstPOI();
		if (poi.HasValue && !once)
		{
			base.player.sigmaAmmo -= mechaniloidWeapon.getAmmoUsage(0);
			once = true;
			character.playSound("viralSigmaShoot", forcePlay: false, sendRpc: true);
			proj = new ViralSigmaShootProj(mechaniloidWeapon, poi.Value, xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (base.player.input.isPressed("shoot", base.player) && proj != null && proj.time > 0.05f && (mechaniloidWeapon.mechaniloidType == MechaniloidType.Bird || mechaniloidWeapon.mechaniloidType == MechaniloidType.Fish))
		{
			proj.destroySelf();
		}
		if (character.isAnimOver())
		{
			character.changeState(new ViralSigmaIdle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.xDir = xDir;
		character.angle = null;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.xDir = 1;
	}
}
