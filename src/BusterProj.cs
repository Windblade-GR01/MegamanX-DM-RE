namespace MMXOnline;

public class BusterProj : Projectile
{
	public BusterProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 240, 1f, player, "buster1", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster1_fade";
		reflectable = true;
		maxTime = 0.5175f;
		switch (type)
		{
		case 0:
			projId = 0;
			break;
		case 1:
			projId = 91;
			break;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		if (System.MathF.Abs(vel.x) < 360) {
			vel.x += Global.spf * (float)xDir * 900f;
			if (System.MathF.Abs(vel.x) >= 360) {
				vel.x = (float)xDir * 360;
			}
		}
	}
}
