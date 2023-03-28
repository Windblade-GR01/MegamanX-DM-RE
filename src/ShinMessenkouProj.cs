namespace MMXOnline;

public class ShinMessenkouProj : Projectile
{
	private int state;

	private Character character;

	public ShinMessenkouProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 5f, player, "shinmessenkou_start", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		character = player?.character;
		if (character?.reversedGravity == true) {
			yDir = -1;
		}
		maxTime = 0.6f;
		destroyOnHit = false;
		projId = 119;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (state == 0 && isAnimOver())
		{
			state = 1;
			changeSprite("shinmessenkou_proj", resetFrame: true);
			character.playSound("ZeroShinMassenkouBullet", forcePlay: false, sendRpc: true);
			vel.y = -300f;
			if (character?.reversedGravity == true) {
				yDir = -1;
				vel.y *= character.getYMod();
			}
		}
	}
}
