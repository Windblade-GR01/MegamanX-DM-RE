namespace MMXOnline;

public class Buster4Proj : Projectile
{
	public int type;

	public float offsetTime;

	public bool smoothStart;

	public float initY;

	public Buster4Proj(
		Weapon weapon, Point pos, int xDir, Player player, int type, float offsetTime, ushort netProjId,
		bool smoothStart = false
	) : base(
		weapon, pos, xDir, 396, 4f, player, "buster4", 26, 1f, netProjId, player.ownedByLocalPlayer
	) {
		fadeSprite = "buster4_fade";
		this.type = type;
		initY = base.pos.y;
		this.offsetTime = offsetTime;
		this.smoothStart = smoothStart;
		reflectable = true;
		nonReflectableByFlameBurner = true;
		forceDeflect = true;
		maxTime = 0.6f;
		projId = (int)ProjIds.Buster4;
		/*if (weapon is Buster busterWeapon)
		{
			damager.damage = busterWeapon.getDamage(damager.damage);
		}*/
		if (player.isRaidBoss) {
			reflectable = false;
		}
	}

	public override void update()
	{
		base.update();
		base.frameIndex = type;
		if (!ownedByLocalPlayer) {
			return;
		}
		float currentOffsetTime = offsetTime;
		if (smoothStart && time < 5f/60f) {
			currentOffsetTime *= (time / 5f) * 60f;
		}
		float y = initY + (MathF.Sin((time + currentOffsetTime) * (MathF.PI * 6)) * 15f);
		changePos(new Point(pos.x, y));
	}
}
