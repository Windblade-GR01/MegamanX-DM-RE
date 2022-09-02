using SFML.Graphics;

namespace MMXOnline;

public class SpinningBladeProjCharged : Projectile
{
	public Character character;

	public float xDist;

	private const float maxXDist = 90f;

	public float spinAngle;

	private bool retracted;

	private bool soundPlayed;

	public SpinningBladeProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "spinningblade_charged", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 59;
		shouldShieldBlock = false;
		destroyOnHit = false;
		character = player.character;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (time > 0.25f && !soundPlayed)
		{
			soundPlayed = true;
			playSound("spinningBlade");
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (character == null || character.destroyed)
		{
			destroySelf();
			return;
		}
		if (time > 2f)
		{
			retracted = true;
		}
		if (!retracted)
		{
			if (xDist < 90f)
			{
				xDist += Global.spf * 240f;
			}
			else
			{
				xDist = 90f;
			}
		}
		else if (xDist > 0f)
		{
			xDist -= Global.spf * 240f;
		}
		else
		{
			xDist = 0f;
			destroySelf();
			character.removeBusterProjs();
		}
		float xOff = Helpers.cosd(spinAngle) * xDist;
		float yOff = Helpers.sind(spinAngle) * xDist;
		changePos(character.getShootPos().addxy((float)xDir * xOff, yOff));
		if (character.player.input.isPressed("shoot", character.player) && xDist >= 90f)
		{
			retracted = true;
		}
		if (character.player.input.isHeld("up", character.player))
		{
			spinAngle -= Global.spf * 360f;
		}
		else if (character.player.input.isHeld("down", character.player))
		{
			spinAngle += Global.spf * 360f;
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Point sPos = character.getShootPos();
		DrawWrappers.DrawLine(sPos.x, sPos.y, pos.x, pos.y, new Color(0, 224, 0), 3f, zIndex - 100);
		DrawWrappers.DrawLine(sPos.x, sPos.y, pos.x, pos.y, new Color(224, 224, 96), 1f, zIndex - 100);
		Global.sprites["spinningblade_base"].draw(MathF.Round((float)Global.frameCount * 0.25f) % 3, sPos.x, sPos.y, 1, 1, null, 1f, 1f, 1f, zIndex);
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer)
		{
			character?.removeBusterProjs();
		}
	}
}
