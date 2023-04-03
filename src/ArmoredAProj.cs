namespace MMXOnline;

public class ArmoredAProj : Projectile
{
	public ArmoredAProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, Point? vel = null, Character hitChar = null, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 3f, player, "armoreda_proj", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 249;
		maxTime = 0.7f;
		reflectableByFlameBurner = true;
		fadeSprite = "armoreda_proj_fade";
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
	// people wants to add this projectile a "rolling shield from X" projectile destruction 
}
