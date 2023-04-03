namespace MMXOnline;

public class MagnaCShurikenProj : Projectile
{
	public float angleDist;

	public float turnDir = -1f;

	public Pickup pickup;

	public float maxSpeed = 250f;

	public MagnaCShurikenProj(Weapon weapon, Point pos, int xDir, Point velDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "magnac_shuriken", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 321;
		maxTime = 1f;
		reflectableByFlameBurner = true;
		vel = velDir.times(maxSpeed);
		base.angle = velDir.angle;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && time > 0.15f)
		{
			float angInc = (float)(-xDir) * turnDir * Global.spf * 200f;
			base.angle += angInc;
			angleDist += MathF.Abs(angInc);
			vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
			vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
		}
	}
}
