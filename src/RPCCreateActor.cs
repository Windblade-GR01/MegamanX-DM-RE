using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCreateActor : RPC
{
	public RPCCreateActor()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int createId = arguments[0];
		float xPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[1],
			arguments[2],
			arguments[3],
			arguments[4]
		}, 0);
		float yPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[5],
			arguments[6],
			arguments[7],
			arguments[8]
		}, 0);
		byte playerId = arguments[9];
		ushort netProjByte = BitConverter.ToUInt16(new byte[2]
		{
			arguments[10],
			arguments[11]
		}, 0);
		int xDir = arguments[12] - 128;
		int commandModeArg = arguments[13];
		Player player = Global.level.getPlayerById(playerId);
		if (player == null)
		{
			return;
		}
		Actor actor = Global.level.getActorByNetId(netProjByte);
		
		if ((actor == null || actor.netActorCreateId != (NetActorCreateId)createId) && !Global.level.recentlyDestroyedNetActors.ContainsKey(netProjByte))
		{
			Point pos = new Point(xPos, yPos);
			switch (createId)
			{
			case 2:
				new RaySplasherTurret(pos, player, 1, netProjByte, ownedByLocalPlayer: false);
				break;
			case 1:
				new RideArmor(
					player, pos, 0, 0, netProjByte,
					ownedByLocalPlayer: false,
					isPilotRide: commandModeArg == 1 ? true : false
				);
				break;
			case 3:
				new ChillPenguin(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 4:
				new SparkMandrill(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 5:
				new ArmoredArmadillo(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 6:
				new LaunchOctopus(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 7:
				new BoomerKuwanger(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 8:
				new StingChameleon(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 9:
				new StormEagle(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 10:
				new FlameMammoth(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 11:
				new Velguarder(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 12:
				new WolfSigmaHead(pos, player, netProjByte, ownedByLocalPlayer: false);
				break;
			case 13:
				new WolfSigmaHand(pos, player, isLeft: false, netProjByte, ownedByLocalPlayer: false);
				break;
			case 14:
				new LargeHealthPickup(player, pos, netProjByte, ownedByLocalPlayer: false);
				break;
			case 15:
				new SmallHealthPickup(player, pos, netProjByte, ownedByLocalPlayer: false);
				break;
			case 16:
				new LargeAmmoPickup(player, pos, netProjByte, ownedByLocalPlayer: false);
				break;
			case 17:
				new SmallAmmoPickup(player, pos, netProjByte, ownedByLocalPlayer: false);
				break;
			case 21:
				new WireSponge(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 22:
				new WheelGator(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 23:
				new BubbleCrab(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 24:
				new FlameStag(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 25:
				new MorphMoth(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, isHatch: false, commandModeArg, null);
				break;
			case 26:
				new MorphMothCocoon(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg, null);
				break;
			case 27:
				new MagnaCentipede(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 28:
				new CrystalSnail(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 29:
				new OverdriveOstrich(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 30:
				new FakeZero(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 32:
				new CrystalSnailShell(pos, xDir, null, player, netProjByte, sendRpc: false, ownedByLocalPlayer: false);
				break;
			case 31:
				new CrystalHunterCharged(pos, player, netProjByte, ownedByLocalPlayer: false, 2f);
				break;
			case 18:
				new Mechaniloid(pos, player, xDir, new MechaniloidWeapon(player, MechaniloidType.Tank), MechaniloidType.Tank, netProjByte, ownedByLocalPlayer: false);
				break;
			case 20:
				new Mechaniloid(pos, player, xDir, new MechaniloidWeapon(player, MechaniloidType.Hopper), MechaniloidType.Hopper, netProjByte, ownedByLocalPlayer: false);
				break;
			case 19:
				new Mechaniloid(pos, player, xDir, new MechaniloidWeapon(player, MechaniloidType.Fish), MechaniloidType.Fish, netProjByte, ownedByLocalPlayer: false);
				break;
			case 33:
				new BlizzardBuffalo(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 34:
				new ToxicSeahorse(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 35:
				new TunnelRhino(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 36:
				new VoltCatfish(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 37:
				new CrushCrawfish(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 38:
				new NeonTiger(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 39:
				new GravityBeetle(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 40:
				new BlastHornet(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 41:
				new DrDoppler(player, pos, pos, xDir, netProjByte, ownedByLocalPlayer: false, commandModeArg);
				break;
			case 42:
				new RideChaser(player, pos, 0, netProjByte, ownedByLocalPlayer: false);
				break;

			// ------------
			case (int)NetActorCreateId.Hoganmer:
				new Hoganmer(player, pos, netProjByte, false);
				break;
			case (int)NetActorCreateId.SnowRider:
				new SnowRider(player, pos, netProjByte, false);
				break;
			case (int)NetActorCreateId.HeadGunner:
				new HeadGunner(player, pos, netProjByte, false);
				break;
			case (int)NetActorCreateId.HangedReploid:
				new HangedReploid(player, pos, netProjByte, false);
				break;
			}
		}
	}
}
