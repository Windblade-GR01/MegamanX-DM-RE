namespace MMXOnline;

public class VelGDeathAnim : Anim
{
	private Player player;

	public VelGDeathAnim(Point pos, int xDir, Player player, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, "velg_anim_die", xDir, netId, destroyOnEnd: false, sendRpc, ownedByLocalPlayer)
	{
		vel = new Point(-xDir * 150, -150f);
		ttl = 0.5f;
		useGravity = true;
		base.collider.wallOnly = true;
		this.player = player;
	}

	public override void update()
	{
		base.update();
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is Wall && time > 0.1f)
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		ExplodeDieEffect dieEffect = new ExplodeDieEffect(player, getCenterPos(), getCenterPos(), "empty", 1, zIndex, isExploderVisible: false, 25, 0.75f, isMaverick: false);
		Global.level.addEffect(dieEffect);
		Anim.createGibEffect("velg_pieces", getCenterPos(), player, GibPattern.SemiCircle, 150f, 200f, 0f, 25f, sendRpc: true);
	}
}
