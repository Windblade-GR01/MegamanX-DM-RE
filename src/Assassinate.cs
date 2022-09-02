namespace MMXOnline;

public class Assassinate : CharState
{
	public float time;

	private bool fired;

	public Assassinate(bool isGrounded)
		: base(isGrounded ? "idle" : "fall", "shoot", "attack", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		time += Global.spf;
		if (!Options.main.useMouseAim && Options.main.lockOnSound && base.player.assassinCursorPos.HasValue)
		{
			base.player.axlCursorPos = base.player.assassinCursorPos.Value;
		}
		if (!fired)
		{
			fired = true;
			new AssassinBullet().axlShoot(base.player, AxlBulletType.Assassin);
		}
		if (time > 0.5f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel = default(Point);
		character.xDir = ((!(character.pos.x > base.player.axlGenericCursorWorldPos.x)) ? 1 : (-1));
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
