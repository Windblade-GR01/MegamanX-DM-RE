namespace MMXOnline;

public class XUPPunchState : CharState
{
	private float slideVelX;

	private bool isGrounded;

	public XUPPunchState(bool isGrounded)
		: base(isGrounded ? "unpo_punch" : "unpo_air_punch", "", "", "")
	{
		this.isGrounded = isGrounded;
	}

	public override void update()
	{
		base.update();
		character.move(new Point(slideVelX, 0f));
		slideVelX = Helpers.lerp(slideVelX, 0f, Global.spf * 5f);
		if (!character.grounded)
		{
			airCode();
		}
		if (character.isAnimOver() || (!isGrounded && character.grounded))
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (oldState is Dash)
		{
			slideVelX = character.xDir * 250;
		}
	}
}
