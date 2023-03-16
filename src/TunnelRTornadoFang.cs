namespace MMXOnline;

public class TunnelRTornadoFang : Projectile
{
	private int state;

	private float stateTime;

	private int type;

	private float sparksCooldown;

	private float offsetFrames;
	
	public bool offsetMainDrill;

	public TunnelRTornadoFang(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 100f, 1f, player, "tunnelr_proj_drillbig", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1.5f;
		projId = 346;
		destroyOnHit = false;
		this.type = type;
		if (type == 1 || type == 2) {
			vel.x = 0f;
			vel.y = ((type == 1) ? (-70) : 130);
			projId = 347;
		} 
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref sparksCooldown);
		if (!ownedByLocalPlayer) {
			return;
		}
		if (type == 3 && offsetMainDrill) {
			vel.y = 30;
			if (offsetFrames >= 10) {
				offsetMainDrill = false;
				offsetFrames = 0;
				vel.y = 0;
			} else {
				offsetFrames += Global.spf * 60f;
			}
		}
		if (state == 0) {
			if (type == 0 || type == 3) {
				if (stateTime >= 9) {
					vel.x = 0f;
				}
			}
			else if (type == 1 || type == 2) {
				if (stateTime >= 10) {
					vel.y = 0f;
				}
				if (stateTime >= 9 && stateTime < 18) {
					vel.x = 100 * xDir;
				} else {
					vel.x = 0f;
				}
			}
			stateTime += Global.spf * 60f;
			if (stateTime >= 45) {
				state = 1;
			}
		}
		else if (state == 1)
		{
			vel.x += Global.spf * 500f * (float)xDir;
			if (MathF.Abs(vel.x) > 350f)
			{
				vel.x = 350 * xDir;
			}
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer)
		{
			vel.x = 4 * xDir;
		}
		if (!(damagable is CrackedWall))
		{
			time -= Global.spf;
			if (time < 0f)
			{
				time = 0f;
			}
		}
		if (sparksCooldown == 0f)
		{
			playSound("tunnelrDrill");
			new Anim(pos, "tunnelfang_sparks", xDir, null, destroyOnEnd: true).setzIndex(zIndex + 100);
			sparksCooldown = 0.25f;
		}
		if (damagable is Character chr && chr.ownedByLocalPlayer && !chr.isImmuneToKnockback())
		{
			chr.vel = Point.lerp(chr.vel, Point.zero, Global.spf * 10f);
			chr.slowdownTime = 0.25f;
		}
	}
}
