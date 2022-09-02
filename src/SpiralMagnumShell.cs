namespace MMXOnline;

public class SpiralMagnumShell : Anim
{
	public int bounces;

	private float angularVel;

	private bool stopped;

	private float bounceCooldown;

	private float timeNoYVel;

	public SpiralMagnumShell(Point pos, int xDir, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, "spiralmagnum_shell", 1, netId, destroyOnEnd: false, sendRpc, ownedByLocalPlayer)
	{
		vel = new Point(xDir * 75, -150f);
		base.collider.wallOnly = true;
		useGravity = true;
		pixelPerfectRotation = true;
		base.angle = 0f;
		if (xDir == -1)
		{
			angularVel = -300f;
		}
		else
		{
			angularVel = 300f;
		}
		ttl = 4f;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref bounceCooldown);
		if (MathF.Abs(vel.y) < 1f)
		{
			timeNoYVel += Global.spf;
			if (timeNoYVel > 0.15f)
			{
				vel = default(Point);
				stopped = true;
			}
		}
		if (!stopped)
		{
			base.angle += angularVel * Global.spf;
			base.angle = Helpers.to360(base.angle.Value);
		}
		else
		{
			base.angle = 0f;
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!(other.gameObject is Wall) || stopped)
		{
			return;
		}
		if (MathF.Abs(vel.y) < 1f)
		{
			playSound("dingX2", forcePlay: false, sendRpc: true);
			vel = default(Point);
			stopped = true;
		}
		else if (bounces > 0 && !stopped)
		{
			vel = default(Point);
			stopped = true;
		}
		else
		{
			if (bounceCooldown > 0f)
			{
				return;
			}
			bounces++;
			bounceCooldown = 0.5f;
			if ((other.hitData.normal ?? new Point(0f, -1f)).isSideways())
			{
				vel.x *= -0.5f;
				incPos(new Point(5 * MathF.Sign(vel.x), 0f));
			}
			else
			{
				vel.y *= -0.5f;
				if (vel.y < -300f)
				{
					vel.y = -300f;
				}
				incPos(new Point(0f, 5 * MathF.Sign(vel.y)));
			}
			playSound("dingX2", forcePlay: false, sendRpc: true);
		}
	}
}
