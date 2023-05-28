using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCAxlShoot : RPC
{
	public RPCAxlShoot()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		int projId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[3],
			arguments[4]
		}, 0);
		float x = BitConverter.ToSingle(new byte[4]
		{
			arguments[5],
			arguments[6],
			arguments[7],
			arguments[8]
		}, 0);
		float y = BitConverter.ToSingle(new byte[4]
		{
			arguments[9],
			arguments[10],
			arguments[11],
			arguments[12]
		}, 0);
		int xDir = Helpers.byteToDir(arguments[13]);
		float angle = Helpers.byteToAngle(arguments[14]);
		int axlBulletWeaponType = (arguments.InRange(15) ? arguments[16] : 0);
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character == null)
		{
			return;
		}
		switch (projId)
		{
		case 194:
		case 195:
		case 196:
		case 197:
		case 198:
		case 199:
		case (int)NewProjIds.DoubleBullet:
		{
			Point pos = new Point(x, y);
			new Anim(pos, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				frameSpeed = 1f
			};
			switch (projId)
			{
			case 194:
				new AxlBulletProj(new AxlBullet((AxlBulletWeaponType)axlBulletWeaponType), pos, player, Point.createFromAngle(angle), netId);
				player.character.playSound("axlBullet");
				break;
			case 195:
				player.character.playSound("mettaurCrash");
				break;
			case 196:
				player.character.playSound("beastKiller");
				break;
			case 197:
				player.character.playSound("machineBullets");
				break;
			case 198:
				player.character.playSound("revolverBarrel");
				break;
			case 199:
				player.character.playSound("ancientGun3");
				break;
			case (int)NewProjIds.DoubleBullet:
				player.character.playSound("axlBullet");
				break;
			}
			break;
		}
		case (int)ProjIds.CopyShot:
		case (int)NewProjIds.CurseBullet: {
			Point pos6 = new Point(x, y);
			new Anim(pos6, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true) {
				angle = angle,
				frameSpeed = 3f
			};
			player.character.playSound("axlBulletCharged");
			if (projId == (int)ProjIds.CopyShot) {
				new CopyShotProj(new AxlBullet(), pos6, 0, player, Point.createFromAngle(angle), netId);
			}
			break;
		}
		case 203:
		{
			Point pos7 = new Point(x, y);
			new GrenadeProj(new GLauncher(0), pos7, xDir, player, Point.createFromAngle(angle), null, default(Point), 0, netId);
			new Anim(pos7, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				frameSpeed = 1f
			};
			player.character.playSound("grenadeShoot");
			break;
		}
		case 205:
		{
			Point pos8 = new Point(x, y);
			new GrenadeProjCharged(new GLauncher(0), pos8, xDir, player, Point.createFromAngle(angle), null, netId);
			new Anim(pos8, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				frameSpeed = 3f
			};
			player.character.playSound("rocketShoot");
			break;
		}
		case 207:
		case 208:
		{
			Point pos2 = new Point(x, y);
			Point velDir = Point.createFromAngle(angle);
			switch (projId)
			{
			case 207:
				new RayGunProj(new RayGun(0), pos2, xDir, player, velDir, netId);
				player.character.playSound("raygun");
				break;
			case 208:
				if (!(Global.level.getActorByNetId(netId) is RayGunAltProj))
				{
					new RayGunAltProj(new RayGun(0), pos2, pos2, xDir, player, netId);
				}
				break;
			}
			string fs = "axl_raygun_flash";
			if (Global.level.gameMode.isTeamMode && player.alliance == 1)
			{
				fs = "axl_raygun_flash2";
			}
			Anim anim = new Anim(pos2, fs, 1, null, destroyOnEnd: true);
			anim.setzIndex(player.character.zIndex - 100);
			anim.xScale = 0.75f;
			anim.yScale = 0.75f;
			anim.angle = angle;
			anim.frameSpeed = 1f;
			break;
		}
		case 213:
		case 214:
		{
			Point pos3 = new Point(x, y);
			SpiralMagnumProj bullet = new SpiralMagnumProj(new SpiralMagnum(0), pos3, 0f, 0, player, Point.createFromAngle(angle), netId);
			if (projId == 214)
			{
				new AssassinBulletTrailAnim(pos3, bullet);
			}
			new Anim(pos3, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				frameSpeed = 1f
			};
			player.character.playSound("spiralMagnum");
			break;
		}
		case 225:
		case 227:
		{
			Point pos4 = new Point(x, y);
			new IceGattlingProj(new IceGattling(0), pos4, xDir, player, Point.createFromAngle(angle), netId);
			new Anim(pos4, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				frameSpeed = 1f
			};
			player.character.playSound("iceGattling");
			break;
		}
		case 201:
		case 202:
		{
			Point pos5 = new Point(x, y);
			AssassinBulletProj bullet2 = new AssassinBulletProj(new AssassinBullet(), pos5, default(Point), xDir, player, null, null, netId);
			new AssassinBulletTrailAnim(pos5, bullet2);
			new Anim(pos5, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				frameSpeed = 3f
			};
			player.character.playSound("assassinate");
			break;
		}
		}
	}

	public void sendRpc(int playerId, int projId, ushort netId, Point pos, int xDir, float angle)
	{
		byte[] xBytes = BitConverter.GetBytes(pos.x);
		byte[] yBytes = BitConverter.GetBytes(pos.y);
		byte[] netIdBytes = BitConverter.GetBytes(netId);
		byte[] projIdBytes = BitConverter.GetBytes((ushort)projId);
		Global.serverClient?.rpc(this, (byte)playerId, projIdBytes[0], projIdBytes[1], netIdBytes[0], netIdBytes[1], xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], Helpers.dirToByte(xDir), Helpers.angleToByte(angle));
	}
}
