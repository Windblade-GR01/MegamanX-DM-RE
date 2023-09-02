using System.Collections.Generic;

namespace MMXOnline;

public class RocketPunchProj : Projectile
{
	public bool reversed;

	public bool returned;
 
	private Character shooter;

	private Player player;

	public float maxReverseTime;

	public float minTime;

	public float smokeTime;

	public Actor target;

	public RocketPunch rocketPunchWeapon;

	public static float getSpeed(int type)
	{
		if (1 == type)
		{
			return 550f;
		}
		_ = 2;
		return 500f;
	}

	public RocketPunchProj(RocketPunch weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, getSpeed(weapon.type), 2, player, weapon.projSprite, 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = (int)ProjIds.RocketPunch;
		this.player = player;
		shooter = player.character;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (player.character != null)
		{
			setzIndex(player.character.zIndex - 100);
		}
		minTime = 0.27f;
		maxReverseTime = 0.4f;
		if (weapon.type == 0)
		{
			maxTime = 0.5f;
			maxReverseTime = 0.3f;
		}
		rocketPunchWeapon = weapon;
		damager.flinch = 13;
		if (weapon.type == 1)
		{
			damager.damage = 2;
			damager.flinch = 4;
			//damager.hitCooldown = 0.1f;
			maxTime = 0.25f;
			maxReverseTime = 0.175f;
			projId = (int)ProjIds.SpoiledBrat;
		}
		else if (weapon.type == 2)
		{
			damager.damage = 1;
			damager.flinch = 0;
			maxTime = 0.45f;
			maxReverseTime = 0.45f;
		    destroyOnHit = false;
			projId = (int)ProjIds.InfinityGig;
		}
		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			if (weapon.type == 2) {
				maxReverseTime *= 0.7f;
			} else {
				maxReverseTime *= 0.4f;
			}
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (shooter == null || shooter.destroyed)
		{
			destroySelf("explosion", "explosion", disableRpc: true);
			return;
		}
		smokeTime += Global.spf;
		if (smokeTime > 0.08f)
		{
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", xDir, null, destroyOnEnd: true).setzIndex(zIndex - 100);
		}
		if (rocketPunchWeapon.type == 2 && target == null)
		{
			if (weapon.type == 2)
			{
				foreach (Actor t in Global.level.getTargets(shooter.pos, player.alliance, checkWalls: true))
				{
					if (shooter.isFacing(t) && MathF.Abs(t.pos.y - shooter.pos.y) < 120f)
					{
						target = t;
						break;
					}
				}
			}
			maxReverseTime = 0.4f;
			if (player?.character != null && player.isVile && player.isGrapplerVile()) {
				maxReverseTime *= 0.4f;
			}
		}
		if (!reversed && target != null)
		{
			vel = new Point(0f, 0f);
			if (pos.x > target.pos.x)
			{
				xDir = -1;
			}
			else
			{
				xDir = 1;
			}
			Point targetPos = target.getCenterPos();
			move(pos.directionToNorm(targetPos).times(speed));
			if (pos.distanceTo(targetPos) < 5f)
			{
				reversed = true;
			}
		}
		if (!reversed && rocketPunchWeapon.type == 0)
		{
			if (player.input.isHeld("up", player))
			{
				incPos(new Point(0f, -300f * Global.spf));
			}
			else if (player.input.isHeld("down", player))
			{
				incPos(new Point(0f, 300f * Global.spf));
			}
		}
		if (!reversed && time > maxReverseTime)
		{
			reversed = true;
		}
		if (!reversed)
		{
			return;
		}
		vel = new Point(0f, 0f);
		if (pos.x > shooter.pos.x)
		{
			xDir = -1;
		}
		else
		{
			xDir = 1;
		}
		Point returnPos = shooter.getCenterPos();
		if (shooter.sprite.name == "vile_rocket_punch")
		{
			Point poi = shooter.pos;
			List<Point> pois = shooter.sprite.getCurrentFrame()?.POIs;
			if (pois != null && pois.Count > 0)
			{
				poi = pois[0];
			}
			returnPos = shooter.pos.addxy(poi.x * (float)shooter.xDir, poi.y);
		}
		move(pos.directionToNorm(returnPos).times(speed));
		if (pos.distanceTo(returnPos) < 10f)
		{
			returned = true;
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (isRunByLocalPlayer())
		{
			reversed = true;
			RPC.actorToggle.sendRpc(netId, RPCActorToggleType.ReverseRocketPunch);
		}
	}
}

