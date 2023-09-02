namespace MMXOnline;

public class ZSaberProj : Projectile
{
	public ZSaberProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 3f, player, "zsaber_shot", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = true;
		fadeSprite = "zsaber_shot_fade";
		fadeOnAutoDestroy = true;
		projId = (int)ProjIds.ZSaberProj;
		if (player?.character != null && player.character.isBlackZero2()) {
			genericShader = player.zeroPaletteShader;
			damager.flinch = 4;
			if (player.character.isNightshadeZero()) {
				destroyOnHit = false;
			}
		}
		if (player?.character != null && player.character.isNightmareZeroBS.getValue()) {
			genericShader = player.zeroPaletteShader;
			damager.damage =2;
			
		}
		if (rpc) {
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
