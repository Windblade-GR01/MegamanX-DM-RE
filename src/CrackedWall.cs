using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class CrackedWall : Actor, IDamagable
{
	public Wall wall;

	public float health;

	public float maxHealth;

	public string destroyInstanceName;

	public byte id;

	public bool destroySilently;

	public int flag;

	public string gibSprite;

	public CrackedWall(Point pos, string crackedWallSprite, string gibSprite, int xDir, int flag, int health, string destroyInstanceName, bool ownedByLocalPlayer)
		: base(crackedWallSprite, pos, null, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.health = health;
		maxHealth = health;
		isStatic = true;
		this.flag = flag;
		this.gibSprite = gibSprite;
		base.xDir = xDir;
		id = Global.level.crackedWallAutoIncId;
		if (Global.level.crackedWallAutoIncId == byte.MaxValue)
		{
			throw new Exception("Cannot have more than 255 cracked walls!");
		}
		Global.level.crackedWallAutoIncId++;
		useGravity = false;
		List<Point> rect = base.collider.shape.getRect().getPoints();
		wall = new Wall("crackedwall", new List<Point>
		{
			rect[0].addxy(1f, 1f),
			rect[1].addxy(-1f, 1f),
			rect[2].addxy(-1f, -1f),
			rect[3].addxy(1f, -1f)
		});
		wall.isCracked = true;
		Global.level.addGameObject(wall);
		this.destroyInstanceName = destroyInstanceName;
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
	}

	public static float? canDamageCrackedWall(int projId, CrackedWall cw)
	{
		if (cw != null && cw.flag == 3)
		{
			return null;
		}
		switch (projId)
		{
		case 73:
			return 12f;
		case 107:
			return 12f;
		case 108:
			return 12f;
		case 141:
			return null;
		case 142:
			return null;
		case 148:
			return null;
		case 149:
			return null;
		case 7:
			return null;
		case 8:
			return null;
		case 9:
			return null;
		case 40:
			return null;
		case 187:
			return null;
		case 186:
			return null;
		case 184:
			return null;
		case 185:
			return null;
		case 33:
			return 1f;
		case 70:
			return null;
		case 71:
			return null;
		case 72:
			return null;
		case 58:
			return null;
		case 79:
			if (cw != null && cw.flag == 1)
			{
				return 12f;
			}
			break;
		}
		switch (projId)
		{
		case 132:
			return null;
		case 133:
			return null;
		case 134:
			return null;
		case 233:
			return null;
		case 234:
			return null;
		case 166:
			return 12f;
		case 227:
			return 12f;
		case 121:
			return 12f;
		case 122:
			return 12f;
		case 123:
		case 124:
			return null;
		case 277:
			return 3f;
		case 276:
			return 3f;
		default:
			return 0f;
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (!Global.isHost)
		{
			RPC.actorToggle.sendRpcDamageCw(id, (byte)(int)damage);
			return;
		}
		health -= damage;
		if (health <= 0f)
		{
			health = 0f;
			destroySelf();
			RPC.actorToggle.sendRpcDestroyCw(id);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		Global.level.removeGameObject(wall);
		if (!string.IsNullOrEmpty(destroyInstanceName))
		{
			if (destroyInstanceName.StartsWith("No Scroll"))
			{
				Global.level.noScrolls.RemoveAll((NoScroll ns) => ns.name == destroyInstanceName);
			}
			else
			{
				GameObject toRemove = Global.level.gameObjects.FirstOrDefault((GameObject go) => go.name == destroyInstanceName);
				if (toRemove != null)
				{
					Global.level.removeGameObject(toRemove);
				}
			}
		}
		if (destroySilently)
		{
			return;
		}
		foreach (Point poi in sprite.frames[0].POIs)
		{
			new Anim(pos.addxy(poi.x, poi.y), "explosion", 1, null, destroyOnEnd: true);
		}
		playSound("explosion");
		if (!string.IsNullOrEmpty(gibSprite))
		{
			Point centerPos = pos.add(Point.average(sprite.frames[0].POIs));
			Anim.createGibEffect(gibSprite, centerPos, Global.level.mainPlayer, GibPattern.SemiCircle, 200f, 300f, 0f, 25f, sendRpc: true);
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return true;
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
}
