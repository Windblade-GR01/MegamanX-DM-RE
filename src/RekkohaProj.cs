namespace MMXOnline;

public class RekkohaProj : Projectile
{
	private Player player;
	private float len;

	public RekkohaProj(Weapon weapon, Point pos, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "rekkoha_proj", 26, 0.33f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 117;
		vel.y = 400f;
		maxTime = 1f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		netcodeOverride = NetcodeModel.FavorDefender;
	}

	public override void update()
	{
		base.update();
		len += Global.spf * 200f;
		if (len > 230f)
		{
			len = 230f;
		}
		base.globalCollider = new Collider(new Rect(0f, 0f, 16f, 63f + len).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		int intLen = (int)len / 23;
		int i;
		for (i = 0; i < intLen; i++)
		{
			Global.sprites["rekkoha_proj_mid"].draw(sprite.frameIndex, pos.x + x, pos.y + y - 63f - (float)(i * 23), 1, 1, null, alpha, 1f, 1f, zIndex);
		}
		Global.sprites["rekkoha_proj_top"].draw(sprite.frameIndex, pos.x + x, pos.y + y - 63f - (float)(i * 23), 1, 1, null, alpha, 1f, 1f, zIndex);
	}
}
