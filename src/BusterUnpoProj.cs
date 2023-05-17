namespace MMXOnline;

public class BusterUnpoProj : Projectile
{
	public BusterUnpoProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 350f, 3f, player, "buster_unpo", 26, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster3_fade";
		reflectable = true;
		nonReflectableByFlameBurner = true;
		forceDeflect = true;
		maxTime = 0.5f;
		projId = 4;
	}
}
