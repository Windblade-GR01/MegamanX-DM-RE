namespace MMXOnline;

public class MechMissileProj : Projectile, IDamagable
{
	public Character target;

	public float smokeTime;

	public bool isDown;

	public MechMissileProj(Weapon weapon, Point pos, int xDir, bool isDown, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 1f, player, "hawk_missile", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 166;
		maxTime = 0.5f;
		fadeOnAutoDestroy = true;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		reflectableByFlameBurner = true;
		this.isDown = isDown;
		if (isDown)
		{
			base.xDir = 1;
			base.angle = 90f;
			vel.x = 0f;
			vel.y = 400f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		smokeTime += Global.spf;
		if ((double)smokeTime > 0.2)
		{
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", 1, null, destroyOnEnd: true);
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (damage > 0f)
		{
			destroySelf();
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damager.owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
