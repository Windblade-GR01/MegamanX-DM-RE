namespace MMXOnline;

public class SigmaSlashState : CharState
{
	private CharState prevCharState;

	private int attackFrame = 2;

	private bool fired;

	public SigmaSlashState(CharState prevCharState)
		: base(prevCharState.attackSprite, "", "", "")
	{
		this.prevCharState = prevCharState;
		if (prevCharState is Dash || prevCharState is AirDash)
		{
			attackFrame = 1;
		}
	}

	public override void update()
	{
		base.update();
		if (!character.grounded)
		{
			airCode();
			landSprite = "attack";
		}
		if (prevCharState is Dash && character.frameIndex < attackFrame)
		{
			character.move(new Point(character.getDashSpeed() * character.getRunSpeed() * (float)character.xDir, 0f));
		}
		if (character.frameIndex >= attackFrame && !fired)
		{
			fired = true;
			character.playSound("SigmaSaber", forcePlay: false, sendRpc: true);
			Point off = new Point(30f, -20f);
			if (character.sprite.name == "sigma_attack_air")
			{
				off = new Point(20f, -30f);
			}
			float damage = (character.grounded ? 4 : 3);
			int flinch = (character.grounded ? 26 : 13);
			new SigmaSlashProj(base.player.sigmaSlashWeapon, character.pos.addxy(off.x * (float)character.xDir, off.y), character.xDir, base.player, base.player.getNextActorNetId(), damage, flinch, rpc: true);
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
