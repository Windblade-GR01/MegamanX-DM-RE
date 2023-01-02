namespace MMXOnline;

public class VoltTornadoProj : Projectile
{
	private Player player;

	public VoltTornadoProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "volt_tornado_proj", 1, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "volt_tornado_fade";
		projId = 222;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = 223;
		}
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		destroyOnHit = false;
		maxTime = 1.5f;
		this.player = player;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		playSound("voltTornado");
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && time > 1f)
		{
			vel.x = xDir * 300;
		}
	}
}
