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
		int projId = arguments[1];
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		float x = BitConverter.ToSingle(new byte[4]
		{
			arguments[4],
			arguments[5],
			arguments[6],
			arguments[7]
		}, 0);
		float y = BitConverter.ToSingle(new byte[4]
		{
			arguments[8],
			arguments[9],
			arguments[10],
			arguments[11]
		}, 0);
		int xDir = Helpers.byteToDir(arguments[12]);
		float angle = Helpers.byteToAngle(arguments[13]);
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character == null)
		{
			return;
		}
		switch (projId)
		{
		case 153:
		{
			Point pos8 = new Point(x, y);
			new AxlBulletProj(new AxlBullet(), pos8, player, Point.createFromAngle(angle), netId);
			new Anim(pos8, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("axlBullet");
			break;
		}
		case 154:
		{
			Point pos7 = new Point(x, y);
			new CopyShotProj(new AxlBullet(), pos7, 0, player, Point.createFromAngle(angle), netId);
			new Anim(pos7, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 3f
			};
			player.character.playSound("axlBulletCharged");
			break;
		}
		case 157:
		{
			Point pos6 = new Point(x, y);
			new GrenadeProj(new GLauncher(0), pos6, xDir, player, Point.createFromAngle(angle), null, default(Point), 0, netId);
			new Anim(pos6, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("grenadeShoot");
			break;
		}
		case 159:
		{
			Point pos5 = new Point(x, y);
			new GrenadeProjCharged(new GLauncher(0), pos5, xDir, player, Point.createFromAngle(angle), null, netId);
			new Anim(pos5, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 3f
			};
			player.character.playSound("rocketShoot");
			break;
		}
		case 161:
		case 162:
		{
			Point pos = new Point(x, y);
			Point velDir = Point.createFromAngle(angle);
			switch (projId)
			{
			case 161:
				new RayGunProj(new RayGun(0), pos, xDir, player, velDir, netId);
				player.character.playSound("raygun");
				break;
			case 162:
				if (!(Global.level.getActorByNetId(netId) is RayGunAltProj))
				{
					new RayGunAltProj(new RayGun(0), pos, pos, xDir, player, netId);
				}
				break;
			}
			Anim anim = new Anim(pos, "axl_raygun_flash", 1, null, destroyOnEnd: true);
			anim.setzIndex(player.character.zIndex - 100);
			anim.xScale = 0.75f;
			anim.yScale = 0.75f;
			anim.angle = angle;
			anim.pixelPerfectRotation = true;
			anim.frameSpeed = 1f;
			break;
		}
		case 167:
		case 168:
		{
			Point pos2 = new Point(x, y);
			SpiralMagnumProj bullet = new SpiralMagnumProj(new SpiralMagnum(0), pos2, 0f, 0, player, Point.createFromAngle(angle), null, null, netId);
			if (projId == 168)
			{
				new AssassinBulletTrailAnim(pos2, bullet);
			}
			new Anim(pos2, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("spiralMagnum");
			break;
		}
		case 179:
		case 180:
		{
			Point pos3 = new Point(x, y);
			new IceGattlingProj(new IceGattling(0), pos3, xDir, player, Point.createFromAngle(angle), netId);
			new Anim(pos3, "axl_pistol_flash", 1, null, destroyOnEnd: true)
			{
				angle = angle,
				pixelPerfectRotation = true,
				frameSpeed = 1f
			};
			player.character.playSound("iceGattling");
			break;
		}
		case 155:
		case 156:
		{
			Point pos4 = new Point(x, y);
			AssassinBulletProj bullet2 = new AssassinBulletProj(new AssassinBullet(), pos4, default(Point), xDir, player, Point.createFromAngle(angle), angle, null, null, netId);
			new AssassinBulletTrailAnim(pos4, bullet2);
			new Anim(pos4, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true)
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
}
