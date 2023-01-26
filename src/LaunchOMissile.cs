namespace MMXOnline;

public class LaunchOMissile : Projectile, IDamagable
{
	public float smokeTime;

	LaunchOctopus octopusOwner;

	public bool reducedCount = false;

	public LaunchOMissile(Weapon weapon, Point pos, int xDir, Player player, Point unitVel, ushort netProjId, bool rpc = false
		, LaunchOctopus octopusOwner = null)
		: base(weapon, pos, xDir, 100f, 3f, player, "launcho_proj_missile", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 252;
		maxTime = 0.75f;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		vel = unitVel.times(speed);
		vel.x *= xDir;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (MathF.Abs(vel.x) < 300f)
		{
			vel.x += Global.spf * 300f * (float)xDir;
		}
		smokeTime += Global.spf;
		if ((double)smokeTime > 0.2)
		{
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", 1, null, destroyOnEnd: true);
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return base.owner.alliance != damagerAlliance;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public bool isInvincible(Player attacker, int? projId)
	{
		return false;
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (damage > 0f)
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		if (octopusOwner != null && !reducedCount) {
			octopusOwner.totalMisiles--;
			reducedCount = true;
		}
		base.onDestroy();
	}
}
