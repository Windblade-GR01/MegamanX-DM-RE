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

	public CrackedWall(Point pos, string crackedWallSprite, string gibSprite, int xDir, int yDir, int flag, int health, string destroyInstanceName, bool ownedByLocalPlayer)
		: base(crackedWallSprite, pos, null, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.health = health;
		maxHealth = health;
		isStatic = true;
		this.flag = flag;
		this.gibSprite = gibSprite;
		base.xDir = xDir;
		base.yDir = yDir;
		id = Global.level.crackedWallAutoIncId;
		if (Global.level.crackedWallAutoIncId == byte.MaxValue)
		{
			throw new Exception("Cannot have more than 255 cracked walls!");
		}
		Global.level.crackedWallAutoIncId++;
		useGravity = false;
		base.collider.flag = 1;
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

	public void move(Point deltaPos)
	{
		incPos(deltaPos);
		Global.level.removeFromGridFast(wall);
		List<Point> rect = base.collider.shape.getRect().getPoints();
		wall.collider._shape.points = new List<Point>
		{
			rect[0].addxy(1f, 1f),
			rect[1].addxy(-1f, 1f),
			rect[2].addxy(-1f, -1f),
			rect[3].addxy(1f, -1f)
		};
		Global.level.addGameObjectToGrid(wall);
	}

	public static float? canDamageCrackedWall(int projId, CrackedWall cw)
	{
		if (cw != null && cw.flag == 3)
		{
			return null;
		}
		switch (projId)
		{
		case 76:
			return 12f;
		case 116:
			return 12f;
		case 117:
			return 12f;
		case 155:
		case 156:
		case 157:
		case 158:
			return null;
		case 159:
			return null;
		case 165:
			return null;
		case 166:
			return null;
		case 8:
			return null;
		case 9:
			return null;
		case 10:
			return null;
		case 41:
			return null;
		case 206:
			return null;
		case 205:
			return null;
		case 203:
			return null;
		case 204:
			return null;
		case 34:
			return 1f;
		case 73:
			return null;
		case 74:
			return null;
		case 75:
			return null;
		case 59:
			return null;
		case 83:
			if (cw != null && cw.flag == 1)
			{
				return 12f;
			}
			break;
		}
		switch (projId)
		{
		case 146:
			return null;
		case 147:
			return null;
		case 148:
			return null;
		case 252:
			return null;
		case 253:
			return null;
		case 183:
			return 12f;
		case 246:
			return 12f;
		case 133:
			return 12f;
		case 134:
			return 12f;
		case 135:
		case 136:
			return null;
		case 141:
			return null;
		case 296:
			return 3f;
		case 295:
			return 3f;
		case 346:
			return null;
		case 347:
			return null;
		case 348:
			return null;
		case 349:
			return null;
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
			Anim.createGibEffect(gibSprite, centerPos, Global.level.mainPlayer, GibPattern.SemiCircle, 200f, 300f);
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return true;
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
