using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCreateProj : RPC
{
	public RPCCreateProj()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort projId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		float xPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[2],
			arguments[3],
			arguments[4],
			arguments[5]
		}, 0);
		float yPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[6],
			arguments[7],
			arguments[8],
			arguments[9]
		}, 0);
		byte playerId = arguments[10];
		ushort netProjByte = BitConverter.ToUInt16(new byte[2]
		{
			arguments[11],
			arguments[12]
		}, 0);
		int xDir = arguments[13] - 128;
		float angle = arguments[13] * 2;
		float damage = BitConverter.ToSingle(new byte[4]
		{
			arguments[14],
			arguments[15],
			arguments[16],
			arguments[17]
		}, 0);
		int flinch = arguments[18];
		int extraDataIndex = 19;
		Point bulletDir = Point.createFromAngle(angle);
		Player player = Global.level.getPlayerById(playerId);
		if (player != null)
		{
			Projectile proj = null;
			switch (projId)
			{
			case 73:
				proj = new ItemTracerProj(new ItemTracer(), new Point(xPos, yPos), xDir, player, null, netProjByte);
				break;
			case 83:
				proj = new ZSaberProj(new ZSaber(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 2:
				proj = new Buster3Proj(new Buster(), new Point(xPos, yPos), xDir, arguments[extraDataIndex], player, netProjByte);
				break;
			case 4:
				proj = new BusterX3Proj2(new Buster(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 5:
				proj = new BusterPlasmaProj(new Buster(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 6:
				proj = new BusterPlasmaHitProj(new Buster(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 110:
				proj = new ZBuster2Proj(new ZeroBuster(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 111:
				proj = new ZBuster3Proj(new ZeroBuster(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 112:
				proj = new ZBuster4Proj(new ZeroBuster(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 10:
			case 11:
				proj = new StingProj(new Sting(), new Point(xPos, yPos), xDir, player, 1, netProjByte);
				break;
			case 16:
				proj = new FireWaveProjCharged(new FireWave(), new Point(xPos, yPos), xDir, player, 0f, netProjByte, 0);
				break;
			case 19:
				proj = new ElectricSparkProj(new ElectricSpark(), new Point(xPos, yPos), xDir, player, 1, netProjByte);
				break;
			case 20:
				proj = new ElectricSparkProjCharged(new ElectricSpark(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 23:
				proj = new ShotgunIceProj(new ShotgunIce(), new Point(xPos, yPos), xDir, player, 1, netProjByte);
				break;
			case 25:
				proj = new ShotgunIceProjCharged(new ShotgunIce(), new Point(xPos, yPos), xDir, player, 1, isChillP: false, netProjByte);
				break;
			case 222:
				proj = new ShotgunIceProjCharged(new ShotgunIce(), new Point(xPos, yPos), xDir, player, 1, isChillP: true, netProjByte);
				break;
			case 106:
				proj = new RakuhouhaProj(new RakuhouhaWeapon(player), new Point(xPos, yPos), isCFlasher: false, 0f, 0f, player, netProjByte, 0);
				break;
			case 108:
				proj = new RakuhouhaProj(new CFlasher(player), new Point(xPos, yPos), isCFlasher: true, 0f, 0f, player, netProjByte, 0);
				break;
			case 75:
				proj = new HadoukenProj(new HadoukenWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 129:
				proj = new StunShotProj(new VileMissile(VileMissileType.StunShot), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 130:
				proj = new VileMK2StunShotProj(new VileMK2StunShot(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 151:
				proj = new VileBombProj(new VileBall(VileBallType.AirBombs), new Point(xPos, yPos), xDir, player, 0, netProjByte);
				break;
			case 152:
				proj = new VileBombProj(new VileBall(VileBallType.AirBombs), new Point(xPos, yPos), xDir, player, 1, netProjByte);
				break;
			case 144:
				proj = new VileCannonProj(new VileCannon(VileCannonType.FrontRunner), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 145:
				proj = new VileCannonProj(new VileCannon(VileCannonType.LongshotGizmo), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 146:
				proj = new VileCannonProj(new VileCannon(VileCannonType.FatBoy), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 148:
				proj = new MechMissileProj(new MechMissileWeapon(player), new Point(xPos, yPos), xDir, isDown: false, player, netProjByte);
				break;
			case 9:
				proj = new TorpedoProj(new MechTorpedoWeapon(player), new Point(xPos, yPos), xDir, player, 2, netProjByte);
				break;
			case 147:
				proj = new MechChainProj(new MechChainWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 149:
				proj = new MechBusterProj(new MechBusterWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 150:
				proj = new MechBusterProj2(new MechBusterWeapon(player), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 184:
				proj = new GrenadeExplosionProj(new Weapon(), new Point(xPos, yPos), xDir, player, 0, null, 0, netProjByte);
				break;
			case 186:
				proj = new GrenadeExplosionProjCharged(new Weapon(), new Point(xPos, yPos), xDir, player, 0f, null, 1, netProjByte);
				break;
			case 156:
				proj = new NapalmGrenadeProj(new Weapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 160:
				proj = new NapalmPartProj(new Weapon(), new Point(xPos, yPos), xDir, player, netProjByte, arguments[extraDataIndex] != 0, 0f);
				break;
			case 157:
				proj = new MK2NapalmGrenadeProj(new Napalm(NapalmType.FireGrenade), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 161:
				proj = new MK2NapalmProj(new Napalm(NapalmType.FireGrenade), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 162:
				proj = new MK2NapalmWallProj(new Napalm(NapalmType.FireGrenade), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 163:
				proj = new MK2NapalmFlame(new Napalm(NapalmType.FireGrenade), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 137:
				proj = new RocketPunchProj(new RocketPunch(RocketPunchType.GoGetterRight), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 138:
				proj = new RocketPunchProj(new RocketPunch(RocketPunchType.SpoiledBrat), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 139:
				proj = new RocketPunchProj(new RocketPunch(RocketPunchType.InfinityGig), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 134:
				proj = new VulcanProj(new Vulcan(VulcanType.CherryBlast), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 135:
				proj = new VulcanProj(new Vulcan(VulcanType.DistanceNeedler), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 136:
				proj = new VulcanProj(new Vulcan(VulcanType.BuckshotDance), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 31:
				proj = new SilkShotProjShrapnel(new SilkShot(), new Point(xPos, yPos), xDir, player, 0, default(Point), netProjByte);
				break;
			case 35:
				proj = new SpinWheelProjCharged(new SpinWheel(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 36:
				proj = new SonicSlicerProj(new SonicSlicer(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 39:
				proj = new StrikeChainProj(new StrikeChain(), new Point(xPos, yPos), xDir, arguments[extraDataIndex], arguments[extraDataIndex + 1] - 128, player, netProjByte);
				break;
			case 44:
				proj = new SpeedBurnerProjGround(new SpeedBurner(null), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 72:
				proj = new GigaCrushProj(new GigaCrush(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 107:
				proj = new RekkohaProj(new RekkohaWeapon(player), new Point(xPos, yPos), player, netProjByte);
				break;
			case 48:
				proj = new AcidBurstProjSmall(new AcidBurst(), new Point(xPos, yPos), xDir, default(Point), player, netProjByte);
				break;
			case 53:
				proj = new ParasiticBombProjCharged(new ParasiticBomb(), new Point(xPos, yPos), xDir, player, netProjByte, null);
				break;
			case 56:
				proj = new TriadThunderBeamPiece(new TriadThunder(), new Point(xPos, yPos), xDir, 1, player, 0, netProjByte);
				break;
			case 57:
				proj = new TriadThunderProjCharged(new TriadThunder(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 228:
				proj = new TriadThunderProjCharged(new TriadThunder(), new Point(xPos, yPos), xDir, 1, player, netProjByte);
				break;
			case 58:
				proj = new TriadThunderQuake(new TriadThunder(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 60:
			case 61:
				proj = new RaySplasherProj(new RaySplasher(), new Point(xPos, yPos), xDir, 0, 0, isTurret: false, player, netProjByte);
				break;
			case 65:
				proj = new GravityWellProjCharged(new GravityWell(), new Point(xPos, yPos), xDir, 1, player, netProjByte);
				break;
			case 67:
				proj = new FrostShieldProjAir(new FrostShield(), new Point(xPos, yPos), xDir, 0f, player, netProjByte);
				break;
			case 68:
				proj = new FrostShieldProjGround(new FrostShield(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 69:
			case 70:
				proj = new TunnelFangProj(new TunnelFang(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 189:
				proj = new SplashLaserProj(new RayGun(0), new Point(xPos, yPos), player, bulletDir, netProjByte);
				break;
			case 191:
				proj = new BlackArrowProj(new BlackArrow(0), new Point(xPos, yPos), player, bulletDir, 0, netProjByte);
				break;
			case 192:
				proj = new WindCutterProj(new BlackArrow(0), new Point(xPos, yPos), player, bulletDir, netProjByte);
				break;
			case 195:
				proj = new SniperMissileProj(new SpiralMagnum(0), new Point(xPos, yPos), player, bulletDir, netProjByte);
				break;
			case 196:
				proj = new SniperMissileExplosionProj(new SpiralMagnum(0), new Point(xPos, yPos), xDir, 1f, player, netProjByte);
				break;
			case 197:
				proj = new BoundBlasterProj(new BoundBlaster(0), new Point(xPos, yPos), xDir, player, bulletDir, netProjByte);
				break;
			case 198:
				proj = new BoundBlasterAltProj(new BoundBlaster(0), new Point(xPos, yPos), xDir, player, bulletDir, netProjByte);
				break;
			case 199:
				proj = new MovingWheelProj(new BoundBlaster(0), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 200:
				proj = new PlasmaGunProj(new PlasmaGun(0), new Point(xPos, yPos), xDir, player, bulletDir, netProjByte);
				break;
			case 201:
			case 202:
				proj = new PlasmaGunAltProj(new PlasmaGun(0), new Point(xPos, yPos), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 203:
			case 204:
				proj = new VoltTornadoProj(new PlasmaGun(0), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 208:
				proj = new GaeaShieldProj(new IceGattling(0), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 209:
			case 211:
				proj = new FlameBurnerProj(new FlameBurner(0), new Point(xPos, yPos), xDir, player, bulletDir, netProjByte);
				break;
			case 210:
				proj = new FlameBurnerAltProj(new FlameBurner(0), new Point(xPos, yPos), xDir, player, bulletDir, netProjByte);
				break;
			case 212:
				proj = new CircleBlazeProj(new FlameBurner(0), new Point(xPos, yPos), xDir, player, bulletDir, netProjByte);
				break;
			case 213:
				proj = new CircleBlazeExplosionProj(new FlameBurner(0), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 102:
				proj = new QuakeBlazerExplosionProj(new QuakeBlazerWeapon(null), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 103:
				proj = new QuakeBlazerFlamePart(new QuakeBlazerWeapon(null), new Point(xPos, yPos), xDir, default(Point), player, netProjByte);
				break;
			case 143:
				proj = new MechFrogStompShockwave(new MechFrogStompWeapon(null), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 158:
				proj = new SplashHitGrenadeProj(new Napalm(NapalmType.SplashHit), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 159:
				proj = new SplashHitProj(new Napalm(NapalmType.SplashHit), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 109:
				proj = new ShinMessenkouProj(new ShinMessenkou(null), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 113:
				proj = new ShingetsurinProj(new Shingetsurin(null), new Point(xPos, yPos), xDir, 0f, player, netProjByte);
				break;
			case 131:
				proj = new VileMissileProj(new VileMissile(VileMissileType.HumerusCrush), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 132:
				proj = new VileMissileProj(new VileMissile(VileMissileType.PopcornDemon), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 133:
				proj = new VileMissileProj(new VileMissile(VileMissileType.PopcornDemon), new Point(xPos, yPos), xDir, 1, player, netProjByte, default(Point));
				break;
			case 105:
				proj = new GenmuProj(new Genmu(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 155:
				proj = new PeaceOutRollerProj(new VileBall(VileBallType.PeaceOutRoller), new Point(xPos, yPos), xDir, player, 0, netProjByte);
				break;
			case 165:
				proj = new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 166:
			{
				ushort spriteIndex = BitConverter.ToUInt16(new byte[2]
				{
					arguments[extraDataIndex],
					arguments[extraDataIndex + 1]
				}, 0);
				string spriteName = Global.spriteNames[spriteIndex];
				proj = new RAShrapnelProj(new VileLaser(VileLaserType.NecroBurst), new Point(xPos, yPos), spriteName, xDir, player, netProjByte);
				break;
			}
			case 221:
				proj = new ChillPIceProj(new ChillPIceShotWeapon(), new Point(xPos, yPos), xDir, player, 0, netProjByte);
				break;
			case 223:
				proj = new ChillPIceStatueProj(new ChillPIceStatueWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 224:
				proj = new ChillPBlizzardProj(new ChillPBlizzardWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 229:
				proj = new ArmoredAProj(new ArmoredAProjWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 231:
				proj = new ArmoredAChargeReleaseProj(new ArmoredAChargeReleaseWeapon(), new Point(xPos, yPos), xDir, default(Point), 6f, player, netProjByte);
				break;
			case 232:
				proj = new LaunchOMissile(new LaunchOMissileWeapon(), new Point(xPos, yPos), xDir, player, default(Point), netProjByte);
				break;
			case 234:
				proj = new LaunchOWhirlpoolProj(new LaunchOWhirlpoolWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 233:
				proj = new TorpedoProj(new LaunchOHomingTorpedoWeapon(), new Point(xPos, yPos), xDir, player, 3, netProjByte);
				break;
			case 236:
				proj = new BoomerKBoomerangProj(new BoomerKBoomerangWeapon(), new Point(xPos, yPos), xDir, null, 0f, player, netProjByte);
				break;
			case 238:
				proj = new StingCStingProj(new StingCStingWeapon(), new Point(xPos, yPos), xDir, 0, player, netProjByte);
				break;
			case 240:
				proj = new StingCSpikeProj(new StingCSpikeWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 241:
				proj = new StormEEggProj(new StormEEggWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 244:
				proj = new StormEGustProj(new StormEGustWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 245:
				proj = new StormEBirdProj(new StormEBirdWeapon(), new Point(xPos, yPos), xDir, default(Point), default(Point), player, netProjByte);
				break;
			case 243:
				proj = new TornadoProj(new StormETornadoWeapon(), new Point(xPos, yPos), xDir, isStormE: true, player, netProjByte);
				break;
			case 246:
				proj = new FlameMFireballProj(new FlameMFireballWeapon(), new Point(xPos, yPos), xDir, isShort: false, player, netProjByte);
				break;
			case 249:
				proj = new FlameMOilProj(new FlameMOilWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 250:
				proj = new FlameMOilSpillProj(new FlameMOilWeapon(), new Point(xPos, yPos), xDir, 0f, player, netProjByte);
				break;
			case 251:
				proj = new FlameMBigFireProj(new FlameMOilFireWeapon(), new Point(xPos, yPos), xDir, 0f, player, netProjByte);
				break;
			case 248:
				proj = new FlameMStompShockwave(new FlameMStompWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 252:
				proj = new VelGFireProj(new VelGFireWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 253:
				proj = new VelGIceProj(new VelGIceWeapon(), new Point(xPos, yPos), xDir, default(Point), player, netProjByte);
				break;
			case 214:
				proj = new SigmaSlashProj(new SigmaSlashWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 216:
				proj = new SigmaBallProj(new SigmaBallWeapon(), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 220:
				proj = new WolfSigmaBeam(new WolfSigmaBeamWeapon(), new Point(xPos, yPos), xDir, 1, player, netProjByte);
				break;
			case 218:
				proj = new WolfSigmaBall(new WolfSigmaHeadWeapon(), new Point(xPos, yPos), default(Point), player, netProjByte);
				break;
			case 217:
				proj = new WolfSigmaFlame(new WolfSigmaHeadWeapon(), new Point(xPos, yPos), default(Point), player, netProjByte);
				break;
			case 115:
				proj = new FSplasherProj(new FSplasherWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 116:
				proj = new HyorogaProj(new HyorogaWeapon(player), new Point(xPos, yPos), new Point(0f, 0f), player, netProjByte);
				break;
			case 119:
				proj = new SuiretsusenProj(new SuiretsusenWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 121:
				proj = new TBreakerProj(new TBreakerWeapon(player), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 168:
				proj = new VileCutterProj(new VileCutter(VileCutterType.QuickHomesick), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 169:
				proj = new VileCutterProj(new VileCutter(VileCutterType.ParasiteSword), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 170:
				proj = new VileCutterProj(new VileCutter(VileCutterType.MaroonedTomahawk), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 171:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.WildHorseKick), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 172:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.SeaDragonRage), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 173:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.DragonsWrath), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 167:
				proj = new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), new Point(xPos, yPos), xDir, player, netProjByte);
				break;
			case 175:
				proj = new MettaurCrashProj(new AxlBullet(AxlBulletWeaponType.MetteurCrash), new Point(xPos, yPos), player, Point.zero, netProjByte);
				break;
			case 176:
				proj = new BeastKillerProj(new AxlBullet(AxlBulletWeaponType.BeastKiller), new Point(xPos, yPos), player, Point.zero, netProjByte);
				break;
			case 177:
				proj = new MachineBulletProj(new AxlBullet(AxlBulletWeaponType.MachineBullets), new Point(xPos, yPos), player, Point.zero, netProjByte);
				break;
			case 178:
				proj = new RevolverBarrelProj(new AxlBullet(AxlBulletWeaponType.RevolverBarrel), new Point(xPos, yPos), player, Point.zero, netProjByte);
				break;
			case 179:
				proj = new AncientGunProj(new AxlBullet(AxlBulletWeaponType.AncientGun), new Point(xPos, yPos), player, Point.zero, netProjByte);
				break;
			}
			
			if (proj == null) {
				proj = extraProj(projId, new Point(xPos, yPos), xDir, player, netProjByte, arguments[extraDataIndex..]);
			}

			if (proj.damager != null)
			{
				proj.damager.damage = damage;
				proj.damager.flinch = flinch;
			}
		}
	}

	public Projectile extraProj(int projId, Point pos, int xDir, Player player, ushort netID, byte[] extraData) {
		if (projId == (int)NewProjIds.vileSharpnel) {
			return new VileSharpnel(pos, extraData[1], extraData[2], player, extraData[0], netID);
		} else if (projId == (int)NewProjIds.MegaCrush) {
			return new MegaCrushProj(false, new MegaCrush(), pos, xDir, player, netID);
		} else if (projId == (int)NewProjIds.MegaCrushOverclock) {
			return new MegaCrushProj(true, new MegaCrush(), pos, xDir, player, netID);
		} else if (projId == 1) { // Level 2 buster
			return new  Buster2Proj(new Buster(), pos, xDir, player, netID);
		} else if (projId == (int)NewProjIds.EnemyTracer) {
			return new EnemyTracerProj(false ,new EnemyTracer(), pos, xDir, player, netID);
		} else if (projId == (int)NewProjIds.EnemyTracerOverclock) {
			return new EnemyTracerProj(false ,new EnemyTracer(), pos, xDir, player, netID);
		} else if (projId == (int)NewProjIds.Gadoken) {
			return new GadokenProj(false , Gadoken.defaultObj, pos, xDir, player, netID);
		} else if (projId == (int)NewProjIds.GadokenOverclock) {
			return new GadokenProj(true , Gadoken.defaultObj, pos, xDir, player, netID);
		} else if (projId == (int)NewProjIds.RideStomp) {
			return new RideStompProj(pos, xDir, extraData[0], player, netID);
		}
		return null;
	}
}