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
		case 174:
		case 175:
		case 176:
		case 177:
		case 178:
		case 179:
		{
			Point pos = new Point(x, y);
			new Anim(pos, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			switch (projId)
			{
			case 174:
				new AxlBulletProj(new AxlBullet((AxlBulletWeaponType)axlBulletWeaponType), pos, player, Point.createFromAngle(angle), netId);
				player.character.playSound("axlBullet");
				break;
			case 175:
				player.character.playSound("mettaurCrash");
				break;
			case 176:
				player.character.playSound("beastKiller");
				break;
			case 177:
				player.character.playSound("machineBullets");
				break;
			case 178:
				player.character.playSound("revolverBarrel");
				break;
			case 179:
				player.character.playSound("ancientGun3");
				break;
			}
			break;
		}
		case 180:
		{
			Point pos8 = new Point(x, y);
			new CopyShotProj(new AxlBullet(), pos8, 0, player, Point.createFromAngle(angle), netId);
			new Anim(pos8, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 3f
			};
			player.character.playSound("axlBulletCharged");
			break;
		}
		case 183:
		{
			Point pos7 = new Point(x, y);
			new GrenadeProj(new GLauncher(0), pos7, xDir, player, Point.createFromAngle(angle), null, default(Point), 0, netId);
			new Anim(pos7, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("grenadeShoot");
			break;
		}
		case 185:
		{
			Point pos6 = new Point(x, y);
			new GrenadeProjCharged(new GLauncher(0), pos6, xDir, player, Point.createFromAngle(angle), null, netId);
			new Anim(pos6, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 3f
			};
			player.character.playSound("rocketShoot");
			break;
		}
		case 187:
		case 188:
		{
			Point pos2 = new Point(x, y);
			Point velDir = Point.createFromAngle(angle);
			switch (projId)
			{
			case 187:
				new RayGunProj(new RayGun(0), pos2, xDir, player, velDir, netId);
				player.character.playSound("raygun");
				break;
			case 188:
				if (!(Global.level.getActorByNetId(netId) is RayGunAltProj))
				{
					new RayGunAltProj(new RayGun(0), pos2, pos2, xDir, player, netId);
				}
				break;
			}
			Anim anim = new Anim(pos2, "axl_raygun_flash", 1, null, destroyOnEnd: true);
			anim.setzIndex(player.character.zIndex - 100);
			anim.xScale = 0.75f;
			anim.yScale = 0.75f;
			anim.angle = angle;
			anim.pixelPerfectRotation = true;
			anim.frameSpeed = 1f;
			break;
		}
		case 193:
		case 194:
		{
			Point pos3 = new Point(x, y);
			SpiralMagnumProj bullet = new SpiralMagnumProj(new SpiralMagnum(0), pos3, 0f, 0, player, Point.createFromAngle(angle), null, null, netId);
			if (projId == 194)
			{
				new AssassinBulletTrailAnim(pos3, bullet);
			}
			new Anim(pos3, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("spiralMagnum");
			break;
		}
		case 205:
		case 207:
		{
			Point pos4 = new Point(x, y);
			new IceGattlingProj(new IceGattling(0), pos4, xDir, player, Point.createFromAngle(angle), netId);
			new Anim(pos4, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("iceGattling");
			break;
		}
		case 181:
		case 182:
		{
			Point pos5 = new Point(x, y);
			AssassinBulletProj bullet2 = new AssassinBulletProj(new AssassinBullet(), pos5, default(Point), xDir, player, null, null, netId);
			new AssassinBulletTrailAnim(pos5, bullet2);
			new Anim(pos5, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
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
