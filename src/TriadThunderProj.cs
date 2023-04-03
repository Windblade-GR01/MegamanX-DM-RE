using System.Collections.Generic;

namespace MMXOnline;

public class TriadThunderProj : Projectile
{
	private int state;

	private Character character;

	public List<TriadThunderBall> balls;

	public TriadThunderProj(Weapon weapon, Point pos, int xDir, int yDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "triadthunder_proj", 4, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 55;
		character = player.character;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		reflectableByFlameBurner = true;
		base.yDir = yDir;
		visible = false;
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
			if (!(time > 0.125f))
			{
				return;
			}
			foreach (TriadThunderBall ball in balls)
			{
				ball.visible = false;
			}
			visible = true;
			return;
		}
		Point incAmount = pos.directionTo(character.getCenterPos());
		incPos(incAmount);
		foreach (TriadThunderBall ball2 in balls)
		{
			ball2.incPos(incAmount);
		}
		if (state == 0)
		{
			if (yDir == 1)
			{
				balls[0].move(new Point(0f, -300f));
				balls[1].move(new Point(250f, 200f));
				balls[2].move(new Point(-250f, 200f));
			}
			else
			{
				balls[0].move(new Point(0f, 300f));
				balls[1].move(new Point(250f, -200f));
				balls[2].move(new Point(-250f, -200f));
			}
			if (!(time > 0.125f))
			{
				return;
			}
			state = 1;
			time = 0f;
			foreach (TriadThunderBall ball3 in balls)
			{
				ball3.visible = false;
			}
			visible = true;
		}
		else
		{
			if (state != 1 || !(time > 1.33f))
			{
				return;
			}
			foreach (TriadThunderBall ball4 in balls)
			{
				ball4.visible = true;
				ball4.time = 0f;
				ball4.maxTime = 1f;
				ball4.startDropTime = Global.spf;
				ball4.changeSprite("triadthunder_ball_drop", resetFrame: true);
			}
			if (yDir == 1)
			{
				new TriadThunderBeam(balls[0].pos.addxy(0f, 15f), 0, 1, 1, base.owner, ownedByLocalPlayer);
				new TriadThunderBeam(balls[1].pos.addxy(-5f, 0f), 1, 1, 1, base.owner, ownedByLocalPlayer);
				new TriadThunderBeam(balls[2].pos.addxy(5f, 0f), 1, -1, 1, base.owner, ownedByLocalPlayer);
			}
			else
			{
				new TriadThunderBeam(balls[0].pos.addxy(0f, -15f), 0, 1, -1, base.owner, ownedByLocalPlayer);
				new TriadThunderBeam(balls[1].pos.addxy(-5f, 0f), 1, 1, -1, base.owner, ownedByLocalPlayer);
				new TriadThunderBeam(balls[2].pos.addxy(5f, 0f), 1, -1, -1, base.owner, ownedByLocalPlayer);
			}
			destroySelf();
		}
	}
}
