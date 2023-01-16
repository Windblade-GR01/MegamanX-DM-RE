namespace MMXOnline;

public class ZSaberProjSwingState : CharState
{
	private bool fired;

	private bool grounded;

	public bool shootProj;

	public ZSaberProjSwingState(bool grounded, bool shootProj, bool isBuster)
		: base(grounded ? (isBuster ? "projswing" : "attack3") : "projswing_air", "", "", "")
	{
		this.grounded = grounded;
		landSprite = (isBuster ? "projswing" : "attack3");
		this.shootProj = shootProj;
		if (shootProj)
		{
			superArmor = true;
		}
	}

	public override void update()
	{
		base.update();
		if (!character.grounded)
		{
			airCode();
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
		}
		if (character.frameIndex >= 4 && !fired)
		{
			fired = true;
			character.playSound("saberShot", forcePlay: false, sendRpc: true);
			if (shootProj)
			{
				new ZSaberProj(new ZSaber(base.player), character.pos.addxy(30 * character.xDir, -20f), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (character.isAnimOver())
		{
			if (character.grounded)
			{
				character.changeState(new Idle(), forceChange: true);
			}
			else
			{
				character.changeState(new Fall(), forceChange: true);
			}
		}
	}
}
