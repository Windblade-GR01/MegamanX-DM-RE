namespace MMXOnline;

public class StormEGustProj : Projectile
{
	private float maxSpeed = 250f;

	public StormEGustProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 0f, player, "storme_proj_gust", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 244;
		maxTime = 0.75f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		vel.y -= Global.spf * 100f;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (!(damagable is Character character) || character.charState.invincible || character.charState.immuneToWind || character.isCCImmuneHyperMode())
		{
			return;
		}
		if (character.isClimbingLadder())
		{
			character.setFall();
		}
		else if (!character.pushedByTornadoInFrame)
		{
			float modifier = 1f;
			if (character.grounded)
			{
				modifier = 0.5f;
			}
			if (character.charState is Crouch)
			{
				modifier = 0.25f;
			}
			character.move(new Point(maxSpeed * 0.9f * (float)xDir * modifier, 0f));
			character.pushedByTornadoInFrame = true;
		}
	}
}
