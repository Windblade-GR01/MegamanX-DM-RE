using System.Collections.Generic;
using SFML.Graphics;
using SFML.Graphics.Glsl;

namespace MMXOnline;

public class RaySplasherTurret : Actor, IDamagable
{
	private int state;

	private Actor target;

	private float health = 6f;

	private float maxHealth = 6f;

	private const float range = 130f;

	private float drainTime;

	private float raySplasherShootTime;

	private int raySplasherMod;

	private float velY;

	private ShaderWrapper replaceColorShader;

	private Player playerOwner;

	public RaySplasherTurret(Point pos, Player player, int xDir, ushort netId, bool ownedByLocalPlayer, bool rpc = false)
		: base("raysplasher_turret_start", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		if (player != null && ownedByLocalPlayer) {
			playerOwner = player;
		}
		useGravity = false;
		velY = -10f;
		base.xDir = xDir;
		removeRenderEffect(RenderEffectType.BlueShadow);
		removeRenderEffect(RenderEffectType.RedShadow);
		replaceColorShader = Helpers.cloneShaderSafe("replacecolor");
		if (replaceColorShader != null)
		{
			Vec4 origColor = new Vec4(0.03137255f, 0.03137255f, 0.03137255f, 0f);
			if (player.isMainPlayer)
			{
				replaceColorShader.SetUniform("origColor", origColor);
				replaceColorShader.SetUniform("replaceColor", new Vec4(0f, 0.75f, 0f, 0.5f));
			}
			else if (Global.level.gameMode.isTeamMode && player.alliance == 1)
			{
				replaceColorShader.SetUniform("origColor", origColor);
				replaceColorShader.SetUniform("replaceColor", new Vec4(0.75f, 0f, 0f, 0.5f));
			}
			else if (Global.level.gameMode.isTeamMode && player.alliance == 0)
			{
				replaceColorShader.SetUniform("origColor", origColor);
				replaceColorShader.SetUniform("replaceColor", new Vec4(0f, 0f, 0.75f, 0.5f));
			}
		}
		netOwner = player;
		netActorCreateId = NetActorCreateId.RaySplasherTurret;
		if (rpc)
		{
			createActorRpc(player.id);
		}
	}

	public override List<ShaderWrapper> getShaders()
	{
		if (replaceColorShader != null)
		{
			return new List<ShaderWrapper> { replaceColorShader };
		}
		return null;
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (state == 1 || state == 2) {
			drainTime += Global.spf;
			if (drainTime >= 10)
			{
				destroySelf();
				return;
			}
			// Follow player code.
			if (playerOwner?.character != null) {
				Character character = playerOwner.character;
				float targetPosX = (30 * -character.xDir + character.pos.x);
				float targetPosY = (-40 + character.pos.y);
				float moveSpeed = 1.5f * 60;

				// X axis follow.
				if (pos.x < targetPosX) {
					move(new Point(moveSpeed, 0));
					if (pos.x > targetPosX) { pos.x = targetPosX; }
				} else if (pos.x > targetPosX) {
					move(new Point(-moveSpeed, 0));
					if (pos.x < targetPosX) { pos.x = targetPosX; }
				}
				// Y axis follow.
				if (pos.y < targetPosY) {
					move(new Point(0, moveSpeed));
					if (pos.y > targetPosY) { pos.y = targetPosY; }
				} else if (pos.y > targetPosY) {
					move(new Point(0, -moveSpeed));
					if (pos.y < targetPosY) { pos.y = targetPosY; }
				}
			}
		}
		if (state == 0)
		{
			if (Global.level.getTriggerList(this, 0f, velY * Global.spf, null, typeof(Wall)).Count == 0)
			{
				move(new Point(0f, velY));
			}
			velY += Global.spf * 75f;
			if (velY >= 0f)
			{
				velY = 0f;
				state = 1;
				changeSprite("raysplasher_turret", resetFrame: true);
			}
		}
		else if (state == 1)
		{
			//isStatic = true;
			Actor closestTarget = Global.level.getClosestTarget(pos, netOwner.alliance, checkWalls: true, 130f);
			if (closestTarget != null)
			{
				target = closestTarget;
				state = 2;
				changeSprite("raysplasher_turret_fire", resetFrame: true);
				playSound("raySplasher");
			}
		}
		else
		{
			if (state != 2)
			{
				return;
			}
			_ = target;
			target = Global.level.getClosestTarget(pos, netOwner.alliance, checkWalls: true);
			if (target == null || pos.distanceTo(target.getCenterPos()) >= 130f)
			{
				state = 1;
				target = null;
				changeSprite("raysplasher_turret", resetFrame: true);
				return;
			}
			raySplasherShootTime += Global.spf;
			if (raySplasherShootTime > 0.6f)
			{
				RaySplasherProj raySplasherProj = new RaySplasherProj(new RaySplasher(), pos, (!(pos.x > target.getCenterPos().x)) ? 1 : (-1), raySplasherMod % 3, 0, isTurret: true, netOwner, netOwner.getNextActorNetId(), rpc: true);
				float ang = pos.directionToNorm(target.getCenterPos()).angle;
				ang += Helpers.randomRange(-22.5f/2, 22.5f/2);
				raySplasherProj.vel = Point.createFromAngle(ang).times(600f);
				raySplasherShootTime = 0f;
				raySplasherMod++;
			}
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (projId == 60)
		{
			damage *= 2f;
		}
		addDamageTextHelper(owner, damage, 4f, sendRpc: false);
		health -= damage;
		if (health <= 0f)
		{
			health = 0f;
			if (ownedByLocalPlayer)
			{
				destroySelf();
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		if (sprite.name == "raysplasher_turret_start")
		{
			return false;
		}
		if (projId != 65)
		{
			return netOwner.alliance != damagerAlliance;
		}
		return true;
	}

	public bool isInvincible(Player attacker, int? projId){
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		if (netOwner.alliance == healerAlliance)
		{
			return health < maxHealth;
		}
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
		health += healAmount;
		if (drawHealText && healer != netOwner && ownedByLocalPlayer)
		{
			addDamageTextHelper(netOwner, 0f - healAmount, 16f, sendRpc: true);
		}
		if (health > maxHealth)
		{
			health = maxHealth;
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		playSound("freezebreak2");
		new Anim(pos, "raysplasher_turret_pieces", 1, null, destroyOnEnd: false)
		{
			ttl = 2f,
			useGravity = true,
			vel = Point.random(-150f, -50f, -100f, -50f),
			frameIndex = 0,
			frameSpeed = 0f
		};
		new Anim(pos, "raysplasher_turret_pieces", -1, null, destroyOnEnd: false)
		{
			ttl = 2f,
			useGravity = true,
			vel = Point.random(50f, 150f, -100f, -50f),
			frameIndex = 0,
			frameSpeed = 0f
		};
		new Anim(pos, "raysplasher_turret_pieces", 1, null, destroyOnEnd: false)
		{
			ttl = 2f,
			useGravity = true,
			vel = Point.random(-150f, -50f, -100f, -50f),
			frameIndex = 1,
			frameSpeed = 0f
		};
		new Anim(pos, "raysplasher_turret_pieces", -1, null, destroyOnEnd: false)
		{
			ttl = 2f,
			useGravity = true,
			vel = Point.random(50f, 150f, -100f, -50f),
			frameIndex = 1,
			frameSpeed = 0f
		};
		netOwner.turrets.Remove(this);
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (netOwner.alliance == Global.level.mainPlayer.alliance)
		{
			float healthBarInnerWidth = 14f;
			Color color = default(Color);
			float healthPct = health / maxHealth;
			float width = Helpers.clampMax(MathF.Ceiling(healthBarInnerWidth * healthPct), healthBarInnerWidth);
			if ((double)healthPct > 0.66)
			{
				color = Color.Green;
			}
			else if ((double)healthPct <= 0.66 && (double)healthPct >= 0.33)
			{
				color = Color.Yellow;
			}
			else if ((double)healthPct < 0.33)
			{
				color = Color.Red;
			}
			float offY = 12f;
			DrawWrappers.DrawRect(pos.x - 8f, pos.y - 3f - offY, pos.x + 8f, pos.y - offY, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
			DrawWrappers.DrawRect(pos.x - 7f, pos.y - 2f - offY, pos.x - 7f + width, pos.y - 1f - offY, filled: true, color, 0f, 999999L);
		}
		if (netOwner.isMainPlayer && replaceColorShader == null)
		{
			Global.sprites["cursorchar"].draw(0, pos.x + x, pos.y + y - 17f, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
		}
		renderDamageText(10f);
	}
}
