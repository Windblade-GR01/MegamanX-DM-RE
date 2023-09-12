using System.Linq;

namespace MMXOnline;

public class MagnetMineProj : Projectile, IDamagable
{
	public bool landed;

	public float health = 2f;

	public Player player;

	private float maxSpeed = 150f;

	public MagnetMineProj(Weapon weapon, Point pos, int xDir, int yDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 75f, 2f, player, "magnetmine_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxDistance = 224f;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		reflectable = false;
		projId = 41;
		this.player = player;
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
		if (landed && ownedByLocalPlayer)
		{
			moveWithMovingPlatform();
		}
		if (!ownedByLocalPlayer || base.owner == null || landed)
		{
			return;
		}
		vel.x += (float)(xDir * 600) * Global.spf;
		if (vel.x > maxSpeed)
		{
			vel.x = maxSpeed;
		}
		if (vel.x < 0f - maxSpeed)
		{
			vel.x = 0f - maxSpeed;
		}
		if (!base.owner.isDead)
		{
			if (base.owner.input.isHeld("up", base.owner))
			{
				vel.y = Helpers.clampMin(vel.y - Global.spf * 2000f, -300f);
			}
			if (base.owner.input.isHeld("down", base.owner))
			{
				vel.y = Helpers.clampMax(vel.y + Global.spf * 2000f, 300f);
			}
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && !landed && other.gameObject is Wall)
		{
			landed = true;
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
