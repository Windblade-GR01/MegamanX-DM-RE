using System.Collections.Generic;

namespace MMXOnline;

public class VoltTornadoProj : Projectile
{ 
	private Player player;

	public float speedCounter = 10;

	public VoltTornadoProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 0, player, "volt_tornado_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "volt_tornado_fade";
		fadeOnAutoDestroy = true;
		fadeSpriteOffset = new Point(0, 0);
		//projId = (int)ProjIds.VoltTornado;
		Character character = player.character;
		/*
		if (character != null && character.isWhiteAxl())
		{
			projId = (int)ProjIds.VoltTornadoHyper);
		}
		*/
		projId = (int)NewProjIds.VoltTornadoMK2;

		shouldShieldBlock = false;
		shouldVortexSuck = false;
		destroyOnHit = false;
		maxTime = 1.7f;
		this.player = player;
		xScale = 0.5f;
		yScale = 0.4f;
		isPlatform = true;
		platformAllianceOnly = true;
		isNonClimbablePlatform = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		netcodeOverride = NetcodeModel.FavorDefender;
	}

	public override void onStart()
	{
		base.onStart();
		playSound("voltTornado");
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		if (Global.level.checkCollisionPoint(pos, new List<GameObject>()) != null) {
			useGravity = false;
			vel.y = 0;

			if (Global.level.checkCollisionPoint(pos.addxy(xDir, -3), new List<GameObject>()) != null)  {
				move(new Point(0, -3), false);
			} else if (Global.level.checkCollisionPoint(pos.addxy(xDir, -1), new List<GameObject>()) != null) {
				move(new Point(0, -1), false);
			}
		} else {
			useGravity = true;
		}
		if (time >= 0.3f) {
			vel.x = xDir * speedCounter;
			if (speedCounter < 200) {
				speedCounter += Global.spf * 200;
				if (speedCounter > 200) {
					speedCounter = 200;
				}
			}
		} else {
			vel.x = xDir * 10;
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		if (damagable is Actor actor) {
			if (!actor.ownedByLocalPlayer) {
				return;
			}
		} else {
			return;
		}
		if (damagable is Character chr) {
			if (!chr.isImmuneToKnockback()) {
				float dist = (chr.pos.x - pos.x) * xDir;
				float frontPosDist = 15 * xDir + pos.x - chr.pos.x;
				if (dist <= 15 && dist >= -15) {
					if (frontPosDist * xDir < 8) {
						chr.move(new Point(frontPosDist, 0), false);
					} else {
						chr.move(new Point(xDir * 480f, 0));
					}
				}
			}
		}
		else if (damagable is Maverick maverick) {
			if (maverick.commandMode != (int)MaverickModeId.TagTeam) {
				return;
			}
			float dist = (maverick.pos.x - pos.x) * xDir;
			float frontPosDist = 15 * xDir + pos.x - maverick.pos.x;
			if (dist <= 15 && dist >= -15) {
				if (frontPosDist < 8) {
					maverick.move(new Point(frontPosDist, 0), false);
				} else {
					maverick.move(new Point(xDir * 480f, 0));
				}
			}
		}
		else if (damagable is RideArmor rideArmor) {
			if (rideArmor.raNum >= 4) {
				return;
			}
			float dist = (rideArmor.pos.x - pos.x) * xDir;
			float frontPosDist = 15 * xDir + pos.x - rideArmor.pos.x;
			if (dist <= 15 && dist >= -15) {
				if (frontPosDist < 8) {
					rideArmor.move(new Point(frontPosDist, 0), false);
				} else {
					rideArmor.move(new Point(xDir * 480f, 0));
				}
			}
		}
	}
}
