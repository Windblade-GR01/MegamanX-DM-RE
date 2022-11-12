using System.Linq;

namespace MMXOnline;

public class MagnetMineProj : Projectile, IDamagable
{
	public bool landed;

	public float health = 2f;

	public Player player;

	public MagnetMineProj(Weapon weapon, Point pos, int xDir, int yDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 2f, player, "magnetmine_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 2f;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		reflectable = false;
		projId = 40;
		this.player = player;
		vel.y = (float)yDir * speed;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			time = 0f;
		}
		updateProjectileCooldown();
		if (!landed || !ownedByLocalPlayer)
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

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && !landed && other.gameObject is Wall)
		{
			landed = true;
			damager.damage *= 2f;
			if (player.isMainPlayer)
			{
				removeRenderEffect(RenderEffectType.BlueShadow);
				removeRenderEffect(RenderEffectType.RedShadow);
				addRenderEffect(RenderEffectType.GreenShadow);
			}
			vel = default(Point);
			changeSprite("magnetmine_landed", resetFrame: true);
			playSound("minePlant");
			maxTime = 300f;
			if (Global.level.getTriggerList(this, 0f, 0f, null).Any((CollideData t) => t.gameObject is MagnetMineProj))
			{
				incPos(new Point(Helpers.randomRange(-2, 2), Helpers.randomRange(-2, 2)));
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
		return player.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId)
	{
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public override void onDestroy()
	{
		player.magnetMines.Remove(this);
	}

	public bool canBeSucked(int alliance)
	{
		if (player.alliance == alliance)
		{
			return false;
		}
		return true;
	}
}
