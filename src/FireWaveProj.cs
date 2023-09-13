namespace MMXOnline;

public class FireWaveProj : Projectile
{
	public FireWaveProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 400f, 1f, player, "fire_wave", 0, 0.275f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 15;
		fadeSprite = "fire_wave_fade";
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && (double)time > 0.1)
		{
			destroySelf(fadeSprite);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		(damagable as Character)?.unfreezeIfFrozen();
	}
}
