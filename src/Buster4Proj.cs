namespace MMXOnline;

public class Buster4Proj : Projectile
{
	public int type;

	public float num;

	public float offsetTime;

	public float initY;

	public Buster4Proj(Weapon weapon, Point pos, int xDir, Player player, int type, float num, float offsetTime, ushort netProjId)
		: base(weapon, pos, xDir, 400f, 4f, player, "buster4", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster4_fade";
		this.type = type;
		initY = base.pos.y;
		this.offsetTime = offsetTime;
		this.num = num;
		reflectable = true;
		maxTime = 0.5f;
		projId = 3;
		if (weapon is Buster busterWeapon)
		{
			damager.damage = busterWeapon.getDamage(damager.damage);
		}
	}

	public override void update()
	{
		base.update();
		base.frameIndex = type;
		float y = initY + MathF.Sin(Global.level.time * 18f - num * 0.5f + offsetTime * 2.09f) * 15f;
		changePos(new Point(pos.x, y));
	}
}
