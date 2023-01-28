namespace MMXOnline;

public class VileMissileProj : Projectile
{
	public VileMissile missileWeapon;

	private bool split;

	private int type;

	public VileMissileProj(VileMissile weapon, Point pos, int xDir, int type, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 3f, player, weapon.projSprite, 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "explosion";
		fadeSound = "explosion";
		projId = 146;
		maxTime = 0.6f;
		destroyOnHit = true;
		fadeOnAutoDestroy = true;
		missileWeapon = weapon;
		reflectableByFlameBurner = true;
		this.type = type;
		if (weapon.type == 1)
		{
			damager.damage = 3f;
			base.vel.x = xDir * 350;
			maxTime = 0.35f;
		}
		if (weapon.type == 2)
		{
			projId = 147;
			damager.damage = 2f;
		}
		if (type == 1)
		{
			projId = 148;
			base.xDir = 1;
			base.vel = vel.Value.times(speed);
			base.angle = base.vel.angle;
			damager.damage = 2f;
			damager.hitCooldown = 0f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime /= 2f;
		}
		if (type == 0 && vel != null) {
			base.vel.y = vel.Value.y * 500;
			base.angle = this.vel.angle;
			if (base.vel.x < 0) { xScale = -1; }
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && missileWeapon.type == 2 && type == 0 && !split && (time > 0.3f || base.owner.input.isPressed("special1", base.owner)))
		{
			split = true;
			playSound("vileMissile", forcePlay: false, sendRpc: true);
			destroySelfNoEffect();
			new VileMissileProj(missileWeapon, pos, xDir, 1, base.owner, base.owner.getNextActorNetId(), new Point(xDir, -1f).normalize(), rpc: true);
			new VileMissileProj(missileWeapon, pos, xDir, 1, base.owner, base.owner.getNextActorNetId(), new Point(xDir, 0f), rpc: true);
			new VileMissileProj(missileWeapon, pos, xDir, 1, base.owner, base.owner.getNextActorNetId(), new Point(xDir, 1f).normalize(), rpc: true);
		}
	}
}
