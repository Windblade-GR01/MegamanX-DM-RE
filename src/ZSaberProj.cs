namespace MMXOnline;

public class ZSaberProj : Projectile
{
	public ZSaberProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 3f, player, "zsaber_shot", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = true;
		projId = 96;
		Character character = player.character;
		if (character != null && character.isBlackZero2())
		{
			damager.damage = 4f;
			genericShader = player.character.zeroPaletteShader;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if ((double)time > 0.5)
		{
			destroySelf(fadeSprite);
		}
	}
}
