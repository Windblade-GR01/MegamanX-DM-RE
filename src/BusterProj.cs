namespace MMXOnline;

public class BusterProj : Projectile
{
	public BusterProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 350f, 1f, player, "buster1", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster1_fade";
		reflectable = true;
		maxTime = 0.65f;
		projId = 0;
	}
}
