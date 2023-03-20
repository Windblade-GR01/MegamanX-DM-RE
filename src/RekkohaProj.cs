namespace MMXOnline;

public class RekkohaProj : Projectile
{
	private Player player;
	private float len;
	private float reverseLen;
	private bool updatedDamager = false;
 
	public RekkohaProj(Weapon weapon, Point pos, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 4f, player, "rekkoha_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = (int)ProjIds.Rekkoha;
		vel.y = 400f;
		maxTime = 1.6f;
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
		len += Global.spf * 300;

		if (len >= 200) {
			if (!updatedDamager) {
				updateDamager(0, 0);
				updatedDamager = true;
			}
			len = 200;
			reverseLen += Global.spf * 200 * 2;
			if (reverseLen > 200) {
				reverseLen = 200;
			}
			vel.y = 100;
		}
		base.globalCollider = new Collider(new Rect(0f, 0f, 16f, 63f + len).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
	}

	public override void render(float x, float y)
	{
		float finalLen = len - reverseLen;

		float newAlpha = 1;
		if (reverseLen >= 100) {
			newAlpha = (200 - reverseLen) / 100;
		}

		alpha = newAlpha;

		Global.sprites["rekkoha_proj_mid"].draw(
			sprite.frameIndex,
			pos.x + x,
			pos.y + y - 63f,
			1, 1, null, alpha,
			1f, finalLen / 23f + 0.01f, zIndex
		);

		Global.sprites["rekkoha_proj_top"].draw(
			sprite.frameIndex,
			pos.x + x,
			pos.y + y - 63f - finalLen,
			1, 1, null, alpha,
			1f, 1f, zIndex
		);
		
		base.render(x, y);
	}
}
