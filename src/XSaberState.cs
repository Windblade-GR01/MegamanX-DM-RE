namespace MMXOnline;

public class XSaberState : CharState
{
	private bool fired;

	private bool grounded;

	public XSaberState(bool grounded)
		: base(grounded ? "beam_saber" : "beam_saber_air", "", "", "")
	{
		this.grounded = grounded;
		landSprite = "beam_saber";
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
		if (character.frameIndex >= 6 && !fired)
		{
			fired = true;
			if (player.hasAllArmor(ArmorId.Max)){
				character.playSound("ZeroSaberX3", sendRpc: true);
			}
			if (player.hasGoldenArmor()) {
				new X3SaberProj(new ZSaber(base.player), character.pos.addxy(20 * character.xDir, -20f), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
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
