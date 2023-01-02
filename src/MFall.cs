namespace MMXOnline;

public class MFall : MaverickState
{
	public MFall(string transitionSprite = "")
		: base("fall", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			airCode();
		}
	}
}
