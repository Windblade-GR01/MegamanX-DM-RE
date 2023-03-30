namespace MMXOnline;

public class GaeaShieldProj : Projectile
{
	public Character character;

	public GaeaShieldProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 0f, player, "gaea_shield_proj", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 10f;
		Character obj = player.character;
		if (obj != null && obj.isWhiteAxl())
		{
			maxTime = 10f;
		}
		fadeSound = "explosion";
		fadeSprite = "explosion";
		fadeOnAutoDestroy = true;
		projId = 228;
		destroyOnHit = false;
		shouldVortexSuck = false;
		character = player.character;
		isReflectShield = true;
		isShield = true;
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			if (character == null || character.destroyed)
			{
				destroySelf();
			}
			else if (character.player.input.isPressed("special1", character.player))
			{
				destroySelf();
			}
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (ownedByLocalPlayer && !destroyed)
		{
			Point bulletPos = character.getAxlBulletPos(1);
			base.angle = character.getShootAngle(ignoreXDir: true);
			changePos(bulletPos);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (character != null) {
			character.gaeaShield = null;
		}
	}
}
