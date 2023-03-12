namespace MMXOnline;

public class ZBuster4Proj : Projectile
{
	private float partTime;

	public ZBuster4Proj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 6f, player, "zbuster4", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster4_fade";
		reflectable = true;
		maxTime = 0.5f;
		if (type == 0)
		{
			projId = 122;
		}
		else
		{
			projId = 125;
			damager.damage = 3f;
			damager.flinch = 13;
		}
		Character character = player.character;
		if (character.isBlackZero2())
				{
					damager.damage = 4f;
				}
		ZBuster2Proj.hyorogaCode(this, player);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		partTime += Global.spf;
		if (partTime > 0.075f)
		{
			partTime = 0f;
			new Anim(pos.addxy(-20 * xDir, 0f).addRand(0, 12), "zbuster4_part", 1, null, destroyOnEnd: true)
			{
				vel = vel,
				acc = new Point((0f - vel.x) * 2f, 0f)
			};
		}
	}
}
