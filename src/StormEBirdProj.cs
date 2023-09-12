namespace MMXOnline;

public class StormEBirdProj : Projectile, IDamagable
{
	public int health = 1;

	private Point afterUnitVel;

	public StormEBirdProj(Weapon weapon, Point pos, int xDir, Point startUnitVel, Point afterUnitVel, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "storme_proj_baby", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 265;
		maxTime = 1.5f;
		fadeSound = "explosion";
		fadeSprite = "explosion";
		vel = startUnitVel.times(50f);
		xDir = MathF.Sign(vel.x);
		this.afterUnitVel = afterUnitVel;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		destroySelf();
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damagerAlliance != base.owner.alliance;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public bool isInvincible(Player attacker, int? projId){
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public override void update()
	{
		base.update();
		if (time > 0.25f)
		{
			vel = afterUnitVel.times(150f);
			xDir = MathF.Sign(vel.x);
		}
	}
}
