namespace MMXOnline;

public class SigmaElectricBallState : CharState
{
	private bool fired;

	public SigmaElectricBallState(string transitionSprite = "")
		: base("shoot", "", "", transitionSprite)
	{
		enterSound = "sigma2shoot";
		invincible = true;
	}

	public override void update()
	{
		base.update();
		if (character.frameIndex > 0 && !fired)
		{
			fired = true;
			character.playSound("sigma2ball", forcePlay: false, sendRpc: true);
			SigmaElectricBallWeapon weapon = new SigmaElectricBallWeapon();
			Point pos = character.pos.addxy(0f, -20f);
			new SigmaElectricBallProj(weapon, pos, 0f, base.player, base.player.getNextActorNetId(), rpc: true);
			new SigmaElectricBallProj(weapon, pos, -45f, base.player, base.player.getNextActorNetId(), rpc: true);
			new SigmaElectricBallProj(weapon, pos, -90f, base.player, base.player.getNextActorNetId(), rpc: true);
			new SigmaElectricBallProj(weapon, pos, -135f, base.player, base.player.getNextActorNetId(), rpc: true);
			new SigmaElectricBallProj(weapon, pos, -180f, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
