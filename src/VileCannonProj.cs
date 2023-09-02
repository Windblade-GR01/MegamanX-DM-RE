namespace MMXOnline;

public class VileCannonProj : Projectile
{ 
	public VileCannonProj(VileCannon weapon, Point pos, int xDir, int gizmoNum, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 2f, player, weapon.projSprite, 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = weapon.fadeSprite;
		projId = 162;
		maxTime = 0.5f;
		reflectable = true;
		destroyOnHit = true;
		if (weapon.type == (int)VileCannonType.FrontRunner) {
			xScale = 1f * (float)xDir;
			yScale = 1f;
			speed = 250f;
		} else if (weapon.type == (int)VileCannonType.FatBoy) {
			xScale = xDir;
			damager.damage = 2;
			damager.flinch = 13;
			speed = 325f;
			projId = 164;
			maxTime = 0.35f;
			fadeOnAutoDestroy = true;
		} else if (weapon.type == (int)VileCannonType.LongshotGizmo) {
			xScale = 1f * (float)xDir;
			yScale = 1f;
			speed = 275f;
			damager.damage = 2f;
			projId = 163;
		}
		if (vel.HasValue)
		{
			Point norm = vel.Value.normalize();
			base.vel.x = norm.x * speed * (float)xDir;
			base.vel.y = norm.y * speed;
		}
		base.angle = base.vel.angle;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}

		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime /= 2f;
		}
	}

	public override void update()
	{
		base.update();
		base.angle = vel.angle;
	}
}
