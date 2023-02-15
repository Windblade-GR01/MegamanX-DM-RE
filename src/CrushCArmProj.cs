namespace MMXOnline;

public class CrushCArmProj : Projectile
{
	public int state;

	private Point moveDir;
	
	private Point moveOffset;

	private float moveDistance2;

	private float maxDistance2 = 100f;

	private CrushCrawfish cc;

	public CrushCArmProj(Weapon weapon, Point pos, int xDir, Point moveDir, CrushCrawfish cc, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, getSprite(moveDir), 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 361;
		this.moveDir = moveDir.normalize();
		this.cc = cc;
		speed = 3.4f;
		if (cc != null) {
			moveOffset = pos - cc.pos;
		}
		setIndestructableProperties();
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public static string getSprite(Point moveDir)
	{
		if (moveDir.x != 0f && moveDir.y != 0f)
		{
			return "crushc_proj_claw2";
		}
		if (moveDir.x == 0f && moveDir.y != 0f)
		{
			return "crushc_proj_claw3";
		}
		return "crushc_proj_claw";
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (state == 0)
		{
			moveOffset += moveDir * speed;
			if (cc != null) {
				pos = moveOffset + cc.pos;
			} else {
				move(moveDir.times(speed * 60f));
			}
			moveDistance2 += speed * 60f * Global.spf;
			if (moveDistance2 > maxDistance2 || (cc.input.isPressed("shoot", cc.player) && time > 0.25f))
			{
				state = 1;
			}
		}
		else if (state == 1)
		{
			moveOffset += moveDir * -speed;
			if (cc != null) {
				pos = moveOffset.add(cc.pos);
			} else {
				move(moveDir.times(-speed * 60f));
			}
			moveDistance2 += speed * 60f * Global.spf;
			if (moveDistance2 > maxDistance2 * 2f || pos.distanceTo(cc.getFirstPOIOrDefault()) < 10f)
			{
				state = 2;
				destroySelf();
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			state = 1;
		}
	}
}
