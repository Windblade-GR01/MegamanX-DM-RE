namespace MMXOnline;

public class ZSaberProjSwingState : CharState
{
	private bool fired;

	private bool grounded;

	private bool shootProj;

	public ZSaberProjSwingState(bool grounded, bool shootProj)
		: base(grounded ? "projswing" : "projswing_air", "", "", "")
	{
		this.grounded = grounded;
		landSprite = "projswing";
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
			if (!shootProj)
			{
			character.playSound("ZeroSaberX3", forcePlay: false, sendRpc: true);	
			}
			if (shootProj)
			{
				if(!character.isNightmareZeroBS.getValue()){
				new ZSaberProj(new ZSaber(base.player), character.pos.addxy(30 * character.xDir, -20f), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				character.playSound("ZeroSaberX3", forcePlay: false, sendRpc: true);
				}
			    else {
				character.playSound("NZSaber", forcePlay: false, sendRpc: true);
				new ZSaberProj(new ZSaber(base.player), character.pos.addxy(30 * character.xDir, -20f), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);	
				}		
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