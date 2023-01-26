namespace MMXOnline;

public class Jump : CharState
{
	public Jump()
		: base("jump", "jump_shoot", Options.main.getAirAttack())
	{
		accuracy = 5;
		enterSound = "jump";
	}

	public override void update()
	{
		base.update();
		character.iceSled = null;
		airCode();
		if (character.vel.y * character.getYMod() > 0f)
		{
			Sprite obj = character.sprite;
			if (obj != null && obj.name?.EndsWith("cannon_air") == false)
			{
				character.changeState(new Fall());
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
