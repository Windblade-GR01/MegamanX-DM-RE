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
			Point pos = new Point(xPos, yPos);
			Projectile proj = null;
			switch (projId)
			{
			case 77:
				proj = new ItemTracerProj(new ItemTracer(), pos, xDir, player, null, netProjByte);
				break;
			case 96:
				proj = new ZSaberProj(new ZSaber(player), pos, xDir, player, netProjByte);
				break;
			case 82:
				proj = new XSaberProj(new XSaber(player), pos, xDir, player, netProjByte);
				break;
			case 2:
				proj = new Buster3Proj(new Buster(), pos, xDir, arguments[extraDataIndex], player, netProjByte);
				break;
			case 5:
				proj = new BusterX3Proj2(new Buster(), pos, xDir, 0, player, netProjByte);
				break;
			case 6:
				proj = new BusterPlasmaProj(new Buster(), pos, xDir, player, netProjByte);
				break;
			case 7:
				proj = new BusterPlasmaHitProj(new Buster(), pos, xDir, player, netProjByte);
				break;
			case 91:
				proj = new BusterProj(new ZeroBuster(), pos, xDir, 1, player, netProjByte);
				break;
			case 120:
				proj = new ZBuster2Proj(new ZeroBuster(), pos, xDir, 0, player, netProjByte);
				break;
			case 121:
				proj = new ZBuster3Proj(new ZeroBuster(), pos, xDir, 0, player, netProjByte);
				break;
			case 122:
				proj = new ZBuster4Proj(new ZeroBuster(), pos, xDir, 0, player, netProjByte);
				break;
			case 123:
				proj = new ZBuster2Proj(new ZeroBuster(), pos, xDir, 1, player, netProjByte);
				break;
			case 124:
				proj = new ZBuster3Proj(new ZeroBuster(), pos, xDir, 1, player, netProjByte);
				break;
			case 125:
				proj = new ZBuster4Proj(new ZeroBuster(), pos, xDir, 1, player, netProjByte);
				break;
			case 6969:
				proj = new AZBusterProj(new ZeroBuster(), pos, xDir, 0, player, netProjByte);
				break;
			case 11:
			case 12:
				proj = new StingProj(new Sting(), pos, xDir, player, 1, netProjByte);
				break;
			case 17:
				proj = new FireWaveProjCharged(new FireWave(), pos, xDir, player, 0f, netProjByte, 0);
				break;
			case 20:
				proj = new ElectricSparkProj(new ElectricSpark(), pos, xDir, player, 1, netProjByte);
				break;
			case 21:
				proj = new ElectricSparkProjCharged(new ElectricSpark(), pos, xDir, player, netProjByte);
				break;
			case 24:
				proj = new ShotgunIceProj(new ShotgunIce(), pos, xDir, player, 1, netProjByte);
				break;
			case 26:
				proj = new ShotgunIceProjCharged(new ShotgunIce(), pos, xDir, player, 1, isChillP: false, netProjByte);
				break;
			case 242:
				proj = new ShotgunIceProjCharged(new ShotgunIce(), pos, xDir, player, 1, isChillP: true, netProjByte);
				break;
			case 116:
				proj = new RakuhouhaProj(new RakuhouhaWeapon(player), pos, isCFlasher: false, 0f, 0f, player, netProjByte, 0);
				break;
			case 118:
				proj = new RakuhouhaProj(new CFlasher(player), pos, isCFlasher: true, 0f, 0f, player, netProjByte, 0);
				break;
			case 79:
				proj = new HadoukenProj(new HadoukenWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 144:
				proj = new StunShotProj(new VileMissile(VileMissileType.StunShot), pos, xDir, 0, player, netProjByte);
				break;
			case 145:
				proj = new VileMK2StunShotProj(new VileMK2StunShot(), pos, xDir, player, netProjByte);
				break;
			case 169:
				proj = new VileBombProj(new VileBall(VileBallType.AirBombs), pos, xDir, player, 0, netProjByte);
				break;
			case 170:
				proj = new VileBombProj(new VileBall(VileBallType.AirBombs), pos, xDir, player, 1, netProjByte);
				break;
			case 162:
				proj = new VileCannonProj(new VileCannon(VileCannonType.FrontRunner), pos, xDir, 0, player, netProjByte);
				break;
			case 163:
				proj = new VileCannonProj(new VileCannon(VileCannonType.LongshotGizmo), pos, xDir, 0, player, netProjByte);
				break;
			case 164:
				proj = new VileCannonProj(new VileCannon(VileCannonType.FatBoy), pos, xDir, 0, player, netProjByte);
				break;
			case 166:
				proj = new MechMissileProj(new MechMissileWeapon(player), pos, xDir, isDown: false, player, netProjByte);
				break;
			case 10:
				proj = new TorpedoProj(new MechTorpedoWeapon(player), pos, xDir, player, 2, netProjByte);
				break;
			case 165:
				proj = new MechChainProj(new MechChainWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 167:
				proj = new MechBusterProj(new MechBusterWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 168:
				proj = new MechBusterProj2(new MechBusterWeapon(player), pos, xDir, 0, player, netProjByte);
				break;
			case (int)ProjIds.GLauncherSplash:
				ushort altIdBytes = BitConverter.ToUInt16(arguments[(extraDataIndex+1)..], 0);
				proj = new GrenadeExplosionProj(
					new Weapon(), pos, xDir, player,
					arguments[extraDataIndex], null, 0,
					netProjByte, altIdBytes
				);
				break;
			case 206:
				proj = new GrenadeExplosionProjCharged(new Weapon(), pos, xDir, player, 0f, null, 1, netProjByte);
				break;
			case 174:
				proj = new NapalmGrenadeProj(new Weapon(), pos, xDir, player, netProjByte);
				break;
			case 178:
				proj = new NapalmPartProj(new Weapon(), pos, xDir, player, netProjByte, arguments[extraDataIndex] != 0, 0f);
				break;
			case 175:
				proj = new MK2NapalmGrenadeProj(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 179:
				proj = new MK2NapalmProj(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 180:
				proj = new MK2NapalmWallProj(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 181:
				proj = new MK2NapalmFlame(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case (int)ProjIds.RocketPunch:
				proj = new RocketPunchProj(
					new RocketPunch(RocketPunchType.GoGetterRight),
					pos, xDir, player, netProjByte,
					grapplerRPC: arguments[extraDataIndex] == 1
				);
				break;
			case (int)ProjIds.SpoiledBrat:
				proj = new RocketPunchProj(
					new RocketPunch(RocketPunchType.SpoiledBrat),
					pos, xDir, player, netProjByte,
					grapplerRPC: arguments[extraDataIndex] == 1
				);
				break;
			case (int)ProjIds.InfinityGig:
				proj = new RocketPunchProj(
					new RocketPunch(RocketPunchType.InfinityGig),
					pos, xDir, player, netProjByte,
					grapplerRPC: arguments[extraDataIndex] == 1
				);
				break;
			case 149:
				proj = new VulcanProj(new Vulcan(VulcanType.CherryBlast), pos, xDir, player, netProjByte);
				break;
			case 150:
				proj = new VulcanProj(new Vulcan(VulcanType.DistanceNeedler), pos, xDir, player, netProjByte);
				break;
			case 151:
				proj = new VulcanProj(new Vulcan(VulcanType.BuckshotDance), pos, xDir, player, netProjByte);
				break;
			case 32:
				proj = new SilkShotProjShrapnel(new SilkShot(), pos, xDir, player, 0, default(Point), netProjByte);
				break;
			case 36:
				proj = new SpinWheelProjCharged(new SpinWheel(), pos, xDir, 0, player, netProjByte);
				break;
			case 37:
				proj = new SonicSlicerProj(new SonicSlicer(), pos, xDir, 0, player, netProjByte);
				break;
			case 40:
				proj = new StrikeChainProj(new StrikeChain(), pos, xDir, arguments[extraDataIndex], arguments[extraDataIndex + 1] - 128, player, netProjByte);
				break;
			case 45:
				proj = new SpeedBurnerProjGround(new SpeedBurner(null), pos, xDir, player, netProjByte);
				break;
			case 76:
				proj = new GigaCrushProj(new GigaCrush(), pos, xDir, player, netProjByte);
				break;
			case 117:
				proj = new RekkohaProj(new RekkohaWeapon(player), pos, player, netProjByte);
				break;
			case 49:
				proj = new AcidBurstProjSmall(new AcidBurst(), pos, xDir, default(Point), (ProjIds)projId, player, netProjByte);
				break;
			case 54:
				proj = new ParasiticBombProjCharged(new ParasiticBomb(), pos, xDir, player, netProjByte, null);
				break;
			case 57:
				proj = new TriadThunderBeamPiece(new TriadThunder(), pos, xDir, 1, player, 0, netProjByte);
				break;
			case 58:
				proj = new TriadThunderProjCharged(new TriadThunder(), pos, xDir, 0, player, netProjByte);
				break;
			case 248:
				proj = new TriadThunderProjCharged(new TriadThunder(), pos, xDir, 1, player, netProjByte);
				break;
			case 59:
				proj = new TriadThunderQuake(new TriadThunder(), pos, xDir, player, netProjByte);
				break;
			case 62:
			case 63:
				proj = new RaySplasherProj(new RaySplasher(), pos, xDir, 0, 0, isTurret: false, player, netProjByte);
				break;
			case 67:
				proj = new GravityWellProjCharged(new GravityWell(), pos, xDir, 1, player, netProjByte);
				break;
			case 69:
				proj = new FrostShieldProjAir(new FrostShield(), pos, xDir, 0f, player, netProjByte);
				break;
			case 70:
				proj = new FrostShieldProjGround(new FrostShield(), pos, xDir, player, netProjByte);
				break;
			case 71:
				proj = new FrostShieldProjChargedGround(new FrostShield(), pos, xDir, player, netProjByte);
				break;
			case 72:
				proj = new FrostShieldProjPlatform(new FrostShield(), pos, xDir, player, netProjByte);
				break;
			case 73:
			case 74:
				proj = new TunnelFangProj(new TunnelFang(), pos, xDir, 0, player, netProjByte);
				break;
			case 209:
				proj = new SplashLaserProj(new RayGun(0), pos, player, bulletDir, netProjByte);
				break;
			/*
			case 211:
				proj = new BlackArrowProj(new BlackArrow(0), pos, player, bulletDir, 0, netProjByte);
				break;
			*/
			case 212:
				proj = new WindCutterProj(new BlackArrow(0), pos, player, bulletDir, netProjByte);
				break;
			case 215:
				proj = new SniperMissileProj(new SpiralMagnum(0), pos, player, bulletDir, netProjByte);
				break;
			case 216:
				proj = new SniperMissileExplosionProj(new SpiralMagnum(0), pos, xDir, 1f, player, netProjByte);
				break;
			case 217:
				proj = new BoundBlasterProj(new BoundBlaster(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 218:
				proj = new BoundBlasterAltProj(new BoundBlaster(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 219:
				proj = new MovingWheelProj(new BoundBlaster(0), pos, xDir, player, netProjByte);
				break;
			case 220:
				proj = new PlasmaGunProj(new PlasmaGun(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 221:
			case 222:
				proj = new PlasmaGunAltProj(new PlasmaGun(0), pos, pos, xDir, player, netProjByte);
				break;
			case 223:
			case 224:
				proj = new VoltTornadoProj(new PlasmaGun(0), pos, xDir, player, netProjByte);
				break;
			case 228:
				proj = new GaeaShieldProj(new IceGattling(0), pos, xDir, player, netProjByte);
				break;
			case 229:
			case 231:
				proj = new FlameBurnerProj(new FlameBurner(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 230:
				proj = new FlameBurnerAltProj(new FlameBurner(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 232:
				proj = new CircleBlazeProj(new FlameBurner(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 233:
				proj = new CircleBlazeExplosionProj(new FlameBurner(0), pos, xDir, player, netProjByte);
				break;
			case 112:
				proj = new QuakeBlazerExplosionProj(new QuakeBlazerWeapon(null), pos, xDir, player, netProjByte);
				break;
			case 113:
				proj = new QuakeBlazerFlamePart(new QuakeBlazerWeapon(null), pos, xDir, default(Point), player, netProjByte);
				break;
			case 161:
				proj = new MechFrogStompShockwave(new MechFrogStompWeapon(null), pos, xDir, player, netProjByte);
				break;
			case 176:
				proj = new SplashHitGrenadeProj(new Napalm(NapalmType.SplashHit), pos, xDir, player, netProjByte);
				break;
			case 177:
				proj = new SplashHitProj(new Napalm(NapalmType.SplashHit), pos, xDir, player, netProjByte);
				break;
			case 119:
				proj = new ShinMessenkouProj(new ShinMessenkou(null), pos, xDir, player, netProjByte);
				break;
			case 126:
				proj = new ShingetsurinProj(new Shingetsurin(null), pos, xDir, 0f, player, netProjByte);
				break;
			case 146:
				proj = new VileMissileProj(new VileMissile(VileMissileType.HumerusCrush), pos, xDir, 0, player, netProjByte);
				break;
			case 147:
				proj = new VileMissileProj(new VileMissile(VileMissileType.PopcornDemon), pos, xDir, 0, player, netProjByte);
				break;
			case 148:
				proj = new VileMissileProj(new VileMissile(VileMissileType.PopcornDemon), pos, xDir, 1, player, netProjByte, default(Point));
				break;
			case 115:
				proj = new GenmuProj(new Genmu(), pos, xDir, 0, player, netProjByte);
				break;
			case 173:
				proj = new PeaceOutRollerProj(new VileBall(VileBallType.PeaceOutRoller), pos, xDir, player, 0, netProjByte);
				break;
			case 183:
				proj = new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), pos, xDir, player, netProjByte);
				break;
			case 184:
			{
				ushort spriteIndex = BitConverter.ToUInt16(new byte[2]
				{
					arguments[extraDataIndex],
					arguments[extraDataIndex + 1]
				}, 0);
				string spriteName = Global.spriteNames[spriteIndex];
				byte hasRaColorShaderByte = arguments[extraDataIndex + 2];
				proj = new RAShrapnelProj(new VileLaser(VileLaserType.NecroBurst), pos, spriteName, xDir, hasRaColorShaderByte == 1, player, netProjByte);
				break;
			}
			case 241:
				proj = new ChillPIceProj(new ChillPIceShotWeapon(), pos, xDir, player, 0, netProjByte);
				break;
			case 243:
				proj = new ChillPIceStatueProj(new ChillPIceStatueWeapon(), pos, xDir, player, netProjByte);
				break;
			case 244:
				proj = new ChillPBlizzardProj(new ChillPBlizzardWeapon(), pos, xDir, player, netProjByte);
				break;
			case 249:
				proj = new ArmoredAProj(new ArmoredAProjWeapon(), pos, xDir, player, netProjByte);
				break;
			case 251:
				proj = new ArmoredAChargeReleaseProj(new ArmoredAChargeReleaseWeapon(), pos, xDir, default(Point), 6f, player, netProjByte);
				break;
			case 252:
				proj = new LaunchOMissile(new LaunchOMissileWeapon(), pos, xDir, player, default(Point), netProjByte);
				break;
			case 254:
				proj = new LaunchOWhirlpoolProj(new LaunchOWhirlpoolWeapon(), pos, xDir, player, netProjByte);
				break;
			case 253:
				proj = new TorpedoProj(new LaunchOHomingTorpedoWeapon(), pos, xDir, player, 3, netProjByte);
				break;
			case 256:
				proj = new BoomerKBoomerangProj(new BoomerKBoomerangWeapon(), pos, xDir, null, 0f, player, netProjByte);
				break;
			case 258:
				proj = new StingCStingProj(new StingCStingWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 260:
				proj = new StingCSpikeProj(new StingCSpikeWeapon(), pos, xDir, player, netProjByte);
				break;
			case 261:
				proj = new StormEEggProj(new StormEEggWeapon(), pos, xDir, player, netProjByte);
				break;
			case 264:
				proj = new StormEGustProj(new StormEGustWeapon(), pos, xDir, player, netProjByte);
				break;
			case 265:
				proj = new StormEBirdProj(new StormEBirdWeapon(), pos, xDir, default(Point), default(Point), player, netProjByte);
				break;
			case 263:
				proj = new TornadoProj(new StormETornadoWeapon(), pos, xDir, isStormE: true, player, netProjByte);
				break;
			case 266:
				proj = new FlameMFireballProj(new FlameMFireballWeapon(), pos, xDir, isShort: false, player, netProjByte);
				break;
			case 269:
				proj = new FlameMOilProj(new FlameMOilWeapon(), pos, xDir, player, netProjByte);
				break;
			case 270:
				proj = new FlameMOilSpillProj(new FlameMOilWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 271:
				proj = new FlameMBigFireProj(new FlameMOilFireWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 268:
				proj = new FlameMStompShockwave(new FlameMStompWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 272:
				proj = new VelGFireProj(new VelGFireWeapon(), pos, xDir, player, netProjByte);
				break;
			case 273:
				proj = new VelGIceProj(new VelGIceWeapon(), pos, xDir, default(Point), player, netProjByte);
				break;
			case (int)ProjIds.SigmaSlash:
				proj = new SigmaSlashProj(
					new SigmaSlashWeapon(), pos, xDir, player, netProjByte,
					arguments[extraDataIndex], arguments[extraDataIndex + 1]
				);
				break;
			case 236:
				proj = new SigmaBallProj(new SigmaBallWeapon(), pos, xDir, player, netProjByte);
				break;
			case 240:
				proj = new WolfSigmaBeam(new WolfSigmaBeamWeapon(), pos, xDir, 1, 0, player, netProjByte);
				break;
			case 294:
				proj = new WolfSigmaBeam(WireSponge.getWeapon(), pos, xDir, 1, 1, player, netProjByte);
				break;
			case 238:
				proj = new WolfSigmaBall(new WolfSigmaHeadWeapon(), pos, default(Point), player, netProjByte);
				break;
			case 237:
				proj = new WolfSigmaFlame(new WolfSigmaHeadWeapon(), pos, default(Point), player, netProjByte);
				break;
			case 128:
				proj = new FSplasherProj(new FSplasherWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 129:
				proj = new HyorogaProj(new HyorogaWeapon(player), pos, new Point(0f, 0f), player, netProjByte);
				break;
			case 132:
				proj = new SuiretsusenProj(new SuiretsusenWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 134:
				proj = new TBreakerProj(new TBreakerWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 188:
				proj = new VileCutterProj(new VileCutter(VileCutterType.QuickHomesick), pos, xDir, player, netProjByte);
				break;
			case 189:
				proj = new VileCutterProj(new VileCutter(VileCutterType.ParasiteSword), pos, xDir, player, netProjByte);
				break;
			case 190:
				proj = new VileCutterProj(new VileCutter(VileCutterType.MaroonedTomahawk), pos, xDir, player, netProjByte);
				break;
			case 191:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.WildHorseKick), pos, xDir, napalmInput: false, player, netProjByte);
				break;
			case 192:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.SeaDragonRage), pos, xDir, napalmInput: false, player, netProjByte);
				break;
			case 193:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.DragonsWrath), pos, xDir, napalmInput: false, player, netProjByte);
				break;
			case 185:
				proj = new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), pos, xDir, player, netProjByte);
				break;
			case 186:
				proj = new StraightNightmareProj(new VileLaser(VileLaserType.StraightNightmare), pos, xDir, player, netProjByte);
				break;
			case 195:
				proj = new MettaurCrashProj(new AxlBullet(AxlBulletWeaponType.MetteurCrash), pos, player, Point.zero, netProjByte);
				break;
			case 196:
				proj = new BeastKillerProj(new AxlBullet(AxlBulletWeaponType.BeastKiller), pos, player, Point.zero, netProjByte);
				break;
			case 197:
				proj = new MachineBulletProj(new AxlBullet(AxlBulletWeaponType.MachineBullets), pos, player, Point.zero, netProjByte);
				break;
			case 198:
				proj = new RevolverBarrelProj(new AxlBullet(AxlBulletWeaponType.RevolverBarrel), pos, player, Point.zero, netProjByte);
				break;
			case 199:
				proj = new AncientGunProj(new AxlBullet(AxlBulletWeaponType.AncientGun), pos, player, Point.zero, netProjByte);
				break;
			case 292:
				proj = new WSpongeSideChainProj(WireSponge.getChainWeapon(player), pos, xDir, null, 0f, player, netProjByte);
				break;
			case 293:
				proj = new WSpongeUpChainProj(WireSponge.getChainWeapon(player), pos, xDir, null, 0f, player, netProjByte);
				break;
			case 291:
				proj = new WSpongeChainSpinProj(WireSponge.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 289:
				proj = new WSpongeSeedProj(WireSponge.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 290:
				proj = new WSpongeSpike(WireSponge.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 296:
				proj = new WheelGSpinWheelProj(WheelGator.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 297:
				proj = new WheelGSpitProj(WheelGator.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 304:
				proj = new BCrabBubbleSplashProj(BubbleCrab.getWeapon(), pos, xDir, 0, 0, player, netProjByte);
				break;
			case 305:
				proj = new BCrabShieldProj(BubbleCrab.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 306:
				proj = new BCrabSummonCrabProj(BubbleCrab.getWeapon(), pos, Point.zero, null, player, netProjByte);
				break;
			case 307:
				proj = new BCrabSummonBubbleProj(BubbleCrab.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 311:
				proj = new FStagFireballProj(FlameStag.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 310:
				proj = new FStagTrailProj(FlameStag.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 308:
				proj = new FStagDashChargeProj(FlameStag.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 309:
				proj = new FStagDashProj(FlameStag.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 319:
				proj = new MorphMCScrapProj(MorphMothCocoon.getWeapon(), pos, xDir, Point.zero, float.MaxValue, isSuck: false, null, player, netProjByte);
				break;
			case 318:
				proj = new MorphMCThreadProj(MorphMothCocoon.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case (int)ProjIds.MorphMBeam:
				proj = new MorphMBeamProj(MorphMoth.getWeapon(), null, pos, pos, xDir, player, netProjByte);
				break;
			case 315:
				proj = new MorphMPowderProj(MorphMoth.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 321:
				proj = new MagnaCShurikenProj(MagnaCentipede.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 322:
				proj = new MagnaCMagnetMineProj(MagnaCentipede.getWeapon(), pos, Point.zero, 0f, player, netProjByte);
				break;
			case 323:
				proj = new MagnaCMagnetPullProj(MagnaCentipede.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 326:
				proj = new CSnailCrystalHunterProj(CrystalSnail.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 329:
				proj = new OverdriveOSonicSlicerProj(OverdriveOstrich.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 330:
				proj = new OverdriveOSonicSlicerUpProj(OverdriveOstrich.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 332:
				proj = new FakeZeroBusterProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 333:
				proj = new FakeZeroBuster2Proj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 334:
				proj = new FakeZeroSwordBeamProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 331:
				proj = new FakeZeroMeleeProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 335:
				proj = new FakeZeroRockProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 275:
				proj = new SigmaElectricBallProj(new SigmaElectricBallWeapon(), pos, 0f, player, netProjByte);
				break;
			case 276:
				proj = new SigmaElectricBall2Proj(new SigmaElectricBallWeapon(), pos, 0, player, netProjByte);
				break;
			case 284:
				proj = new ViralSigmaShootProj(null, pos, xDir, player, netProjByte);
				break;
			case 283:
				proj = new ViralSigmaBeamProj(new ViralSigmaBeamWeapon(), pos, player, netProjByte);
				break;
			case 286:
				proj = new BirdMechaniloidProj(new MechaniloidWeapon(player, MechaniloidType.Bird), pos, xDir, player, netProjByte);
				break;
			case 285:
				proj = new TankMechaniloidProj(new MechaniloidWeapon(player, MechaniloidType.Tank), pos, 0, player, netProjByte);
				break;
			case 385:
				proj = new SigmaShieldProj(player.sigmaShieldWeapon, pos, xDir, player, netProjByte);
				break;
			case 387:
				proj = new Sigma3FireProj(player.sigmaFireWeapon, pos, 0f, 0, player, netProjByte);
				break;
			case 389:
				proj = new KaiserSigmaMineProj(new KaiserMineWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 388:
				proj = new KaiserSigmaMissileProj(new KaiserMissileWeapon(), pos, player, netProjByte);
				break;
			case 390:
				proj = new KaiserSigmaBeamProj(new KaiserBeamWeapon(), pos, xDir, isUp: false, player, netProjByte);
				break;
			case 342:
				proj = new TSeahorseAcidProj(ToxicSeahorse.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 343:
				proj = new TSeahorseAcid2Proj(ToxicSeahorse.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 346:
				proj = new TunnelRTornadoFang(ToxicSeahorse.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 347:
				proj = new TunnelRTornadoFang(TunnelRhino.getWeapon(), pos, xDir, 1, player, netProjByte);
				break;
			case 348:
				proj = new TunnelRTornadoFangDiag(TunnelRhino.getWeapon(), pos, xDir * -1, player, netProjByte);
				break;
			case 351:
				proj = new TriadThunderProjCharged(new TriadThunder(), pos, xDir, 2, player, netProjByte);
				break;
			case 357:
				proj = new VoltCBarrierProj(VoltCatfish.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 356:
				proj = new VoltCChargeProj(VoltCatfish.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 358:
				proj = new VoltCSparkleProj(VoltCatfish.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 353:
				proj = new VoltCSuckProj(VoltCatfish.getWeapon(), pos, xDir, null, player, netProjByte);
				break;
			case 352:
				proj = new VoltCTriadThunderProj(VoltCatfish.getWeapon(), pos, xDir, 0, new Point(xDir, 0.5f), null, player, netProjByte);
				break;
			case 354:
				proj = new VoltCUpBeamProj(VoltCatfish.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 355:
				proj = new VoltCUpBeamProj(VoltCatfish.getWeapon(), pos, xDir, 1, player, netProjByte);
				break;
			case 360:
				proj = new CrushCProj(CrushCrawfish.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 361:
				proj = new CrushCArmProj(CrushCrawfish.getWeapon(), pos, xDir, Point.zero, null, player, netProjByte);
				break;
			case 364:
				proj = new NeonTRaySplasherProj(NeonTiger.getWeapon(), pos, xDir, 0, isHanging: false, player, netProjByte);
				break;
			case 371:
				proj = new GBeetleBallProj(GravityBeetle.getWeapon(), pos, xDir, isSecond: false, player, netProjByte);
				break;
			case 372:
				proj = new GBeetleGravityWellProj(GravityBeetle.getWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 380:
				proj = new DrDopplerBallProj(DrDoppler.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 381:
				proj = new DrDopplerBallProj(DrDoppler.getWeapon(), pos, xDir, 1, player, netProjByte);
				break;
			case 396:
				proj = new RCProj(RideChaser.getGunWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 0:
				proj = new RCProj(RideChaser.getGunWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 87:
				proj = new UPParryMeleeProj(new XUPParry(), pos, xDir, damage, player, netProjByte);
				break;
			case 88:
			{
				float hitCooldown = (int)BitConverter.ToUInt16(new byte[4]
				{
					arguments[extraDataIndex],
					arguments[extraDataIndex + 1],
					arguments[extraDataIndex + 2],
					arguments[extraDataIndex + 3]
				}, 0);
				proj = new UPParryRangedProj(new XUPParry(), pos, xDir, "empty", damage, flinch, hitCooldown, player, netProjByte);
				break;
			}
			case 340:
				proj = new BBuffaloCrashProj(BlizzardBuffalo.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 336:
				proj = new BBuffaloIceProj(BlizzardBuffalo.getWeapon(), pos, xDir, Point.zero, 0f, player, netProjByte);
				break;
			case 337:
				proj = new BBuffaloIceProjGround(BlizzardBuffalo.getWeapon(), pos, 0f, player, netProjByte);
				break;
			case 338:
			{
				ushort bbNetIdBytes = BitConverter.ToUInt16(new byte[2]
				{
					arguments[extraDataIndex],
					arguments[extraDataIndex + 1]
				}, 0);
				BlizzardBuffalo bb = Global.level.getActorByNetId(bbNetIdBytes) as BlizzardBuffalo;
				proj = new BBuffaloBeamProj(BlizzardBuffalo.getWeapon(), pos, xDir, bb, player, netProjByte);
				break;
			}
			case 376:
				proj = new BHornetBeeProj(BlastHornet.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 377:
				proj = new BHornetHomingBeeProj(BlastHornet.getWeapon(), pos, xDir, null, player, netProjByte);
				break;
			case 379:
				proj = new BHornetCursorProj(BlastHornet.getWeapon(), pos, xDir, Point.zero, null, player, netProjByte);
				break;
			case 399:
				proj = new DarkHoldProj(new DarkHoldWeapon(), pos, xDir, player, netProjByte);
				break;
			case 187:
				proj = new HexaInvoluteProj(new HexaInvoluteWeapon(), pos, xDir, player, netProjByte);
				break;
			}

			if (proj == null) {
				proj = extraProj(
					projId, new Point(xPos, yPos), xDir, angle,
					player, netProjByte, arguments[extraDataIndex..]
				);
			}

			if (proj != null)
			{
				proj.damager.damage = damage;
				proj.damager.flinch = flinch;
			}
		}
	}

	public Projectile extraProj(
		int projId, Point pos, int xDir, float angle,
		Player player, ushort netID, byte[] extraData
	) {
		if (CreateNewProj.functs[projId] == null) {
			return null;
		}

		var args = new CreateNewProj.projParameters();
		args.projId = projId;
		args.pos = pos;
		args.xDir = xDir;
		args.player = player;
		args.netID = netID;
		args.angle = angle;
		args.extraData = extraData;

		return CreateNewProj.functs[projId](args);
	}
}
