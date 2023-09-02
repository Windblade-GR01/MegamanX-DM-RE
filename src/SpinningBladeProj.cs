using SFML.Audio;

namespace MMXOnline;

public class SpinningBladeProj : Projectile
{
	private Sound spinSound;

	private bool once;

	public SpinningBladeProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 1f, player, "spinningblade_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1.375f;
		projId = 60;
		fadeSprite = "explosion";
		fadeSound = "crush";
		spinSound = new Sound(Global.soundBuffers["spinningBlade"].soundBuffer);
		spinSound.Volume = 50f;
		vel.y = ((type == 0) ? (-37) : 37);
		if (type == 0)
		{
			yDir *= -1;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (!once && time > 0.1f && spinSound != null)
		{
			spinSound.Play();
			once = true;
			
		}
		if (spinSound != null)
		{
			spinSound.Volume = getSoundVolume() * 0.5f;
		}
		if (ownedByLocalPlayer && MathF.Abs(vel.x) < 400f)
		{
			vel.x -= Global.spf * 450f * (float)xDir;
		}

		if ((xDir == 1 && vel.x < 0f) || (xDir == -1 && vel.x > 0)) damager.damage = 2;
		if (time >= 1) damager.damage = 3;
		
	}

	public override void onDestroy()
	{
		base.onDestroy();
		spinSound.Stop();
		spinSound.Dispose();
		spinSound = null;
		float randFlipX = Helpers.randomRange(0.75f, 1.5f);
		new Anim(pos, "spinningblade_piece1", xDir, null, destroyOnEnd: false)
		{
			useGravity = true,
			vel = new Point((float)(-100 * xDir) * randFlipX, Helpers.randomRange(-100, -50)),
			ttl = 2f
		};
		new Anim(pos, "spinningblade_piece2", xDir, null, destroyOnEnd: false)
		{
			useGravity = true,
			vel = new Point((float)(100 * xDir) * randFlipX, Helpers.randomRange(-100, -50)),
			ttl = 2f
		};
	}
}
