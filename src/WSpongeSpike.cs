namespace MMXOnline;

public class WSpongeSpike : Projectile, IDamagable
{
	public float health = 2f;

	public WSpongeSpike(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, getSpriteFromType(type), 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 271;
		destroyOnHit = true;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	private static string getSpriteFromType(int type)
	{
		return type switch
		{
			0 => "wsponge_spike_ground", 
			1 => "wsponge_spike_wall", 
			_ => "wsponge_spike_ceiling", 
		};
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (Global.level?.levelData?.name != "sigma1")
		{
			isStatic = true;
		}
		foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, 1f, null, typeof(Wall)))
		{
			if (trigger?.gameObject is Wall hitWall && hitWall.isMoving)
			{
				move(hitWall.deltaMove, useDeltaTime: false);
				break;
			}
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		health -= damage;
		if (health <= 0f)
		{
			destroySelf();
		}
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

	public bool isInvincible(Player attacker, int? projId)
	{
		return false;
	}

	public override void onDestroy()
	{
		base.onDestroy();
		base.owner.seeds.Remove(this);
	}
}
