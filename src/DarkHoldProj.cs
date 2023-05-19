using SFML.Graphics;

namespace MMXOnline;

public class DarkHoldProj : Projectile
{
	public float radius = 10f;

	public ShaderWrapper screenShader;

	public float attackRadius => radius + 15f;

	public DarkHoldProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 6f, player, "empty", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.5f;
		vel = default(Point);
		projId = (int)ProjIds.DarkHold;
		setIndestructableProperties();
		Global.level.darkHoldProjs.Add(this);
		if (Options.main.enablePostProcessing)
		{
			screenShader = Helpers.cloneShaderSafe("darkHoldScreen");
			updateShader();
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateShader();
		if (isRunByLocalPlayer())
		{
			foreach (GameObject item in Global.level.getGameObjectArray())
			{
				Actor actor = item as Actor;
				IDamagable damagable = item as IDamagable;
				if (actor != null && damagable != null && damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, null) && inRange(actor))
				{
					damager.applyDamage(damagable, weakness: false, weapon, this, projId, 0f, 0);
				}
			}
		}
		radius += Global.spf * 400f;
	}

	public bool inRange(Actor actor)
	{
		if (actor.getCenterPos().distanceTo(pos) > attackRadius)
		{
			return false;
		}
		return true;
	}

	public void updateShader()
	{
		if (screenShader != null)
		{
			Point screenCoords = new Point(pos.x - Global.level.camX, pos.y - Global.level.camY);
			Point normalizedCoords = new Point(screenCoords.x / (float)Global.viewScreenW, 1f - screenCoords.y / (float)Global.viewScreenH);
			float normalizedRadius = radius / 261f;
			screenShader.SetUniform("x", normalizedCoords.x);
			screenShader.SetUniform("y", normalizedCoords.y);
			if (Global.viewSize == 2)
			{
				screenShader.SetUniform("r", normalizedRadius * 0.5f);
			}
			else
			{
				screenShader.SetUniform("r", normalizedRadius);
			}
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (screenShader == null)
		{
			Color col = new Color(byte.MaxValue, 251, 239, (byte)(164f - 164f * (time / maxTime)));
			Color col2 = new Color(byte.MaxValue, 219, 74, (byte)(224f - 224f * (time / maxTime)));
			DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: true, col, 1f, zIndex + 1);
			DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: false, col2, 3f, zIndex + 1, isWorldPos: true, col2);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		Global.level.darkHoldProjs.Remove(this);
	}
}
