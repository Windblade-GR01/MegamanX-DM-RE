namespace MMXOnline;

public class RekkohaProj : Projectile
{
	private Player player;
	private float len;

	public RekkohaProj(Weapon weapon, Point pos, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "rekkoha_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 108;
		vel.y = 400f;
		maxTime = 1f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (player.character != null && player.character.isBlackZero())
		{
			damager.damage = 4f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		len += Global.spf * 200f;
		if (len > 230f)
		{
			len = 230f;
		}
		globalCollider = new Collider(new Rect(0f, 0f, 16f, 63f + len).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, 0, new Point(0f, 0f));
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
