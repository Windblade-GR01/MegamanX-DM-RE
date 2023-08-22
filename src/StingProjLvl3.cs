using System.Collections.Generic;

namespace MMXOnline;

public class StingProjLvl3 : Projectile {

    public int type = 0;
	public Point origVel;
	public StingProjLvl3(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, bool rpc = false) :
		base(weapon, pos, xDir, 300, 2, player, "sting_start", 0, 0.25f, netProjId, player.ownedByLocalPlayer) {
			projId = (int)ProjIds.Sting;
			maxTime = 0.6f;

			if (type == 0) {

				origVel = this.vel.clone();
			
			}

			else if (type == 1) 
			{
				var sprite = "sting_flat";
				changeSprite(sprite, false);
				reflectable = true;
			} 

			else if (type == 2 || type ==3)
			{
				var sprite = "sting_up";

				if (type == 3)
				{
					yDir = -1;
				}

				changeSprite(sprite, false);
				reflectable = true;
				damager.damage = 2;
				projId = (int)ProjIds.StingDiag;
		}

		if (vel != null) this.vel = (Point)vel;
		fadeSprite = "buster1_fade";
		this.type = type;

		if (rpc) 
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
			
	}

	public override void update()
	{
		base.update();

		if (!ownedByLocalPlayer) return;

		if (type == 0 && time > 0.05)
		{
			vel.x = 0;
		}

		if (type == 0)
		{
			if (isAnimOver())
			{
				new StingProjLvl3(weapon, pos.addxy(15 * xDir, -8), xDir, damager.owner, 2, Global.level.mainPlayer.getNextActorNetId(), origVel.addxy(0, -150), rpc: true);
				new StingProjLvl3(weapon, pos.addxy(15 * xDir, 0), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), origVel, rpc: true);
				new StingProjLvl3(weapon, pos.addxy(15 * xDir, 8), xDir, damager.owner, 3, Global.level.mainPlayer.getNextActorNetId(), origVel.addxy(0, 150), rpc: true);
                destroySelfNoEffect();
			}
		}
	}
}