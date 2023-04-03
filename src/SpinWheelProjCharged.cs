namespace MMXOnline;

public class SpinWheelProjCharged : Projectile
{
	public SpinWheelProjCharged(Weapon weapon, Point pos, int xDir, int yDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 1f, player, "spinwheel_charged", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 36;
		maxTime = 0.75f;
		reflectableByFlameBurner = true;
		base.xDir = ((xDir == 0) ? 1 : xDir);
		base.yDir = ((yDir == 0) ? 1 : yDir);
		if (xDir == 0)
		{
			changeSprite("spinwheel_charged_up", resetFrame: true);
		}
		else if (yDir != 0)
		{
			changeSprite("spinwheel_charged_diag", resetFrame: true);
		}
		if (xDir != 0 && yDir != 0)
		{
			speed *= 0.71f;
		}
		vel.x = speed * (float)MathF.Sign(xDir);
		vel.y = speed * (float)MathF.Sign(-yDir);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
