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
			case 74:
				proj = new ItemTracerProj(new ItemTracer(), pos, xDir, player, null, netProjByte);
				break;
			case 84:
				proj = new ZSaberProj(new ZSaber(player), pos, xDir, player, netProjByte);
				break;
			case 2:
				proj = new Buster3Proj(new Buster(), pos, xDir, arguments[extraDataIndex], player, netProjByte);
				break;
			case 4:
				proj = new BusterX3Proj2(new Buster(), pos, xDir, 0, player, netProjByte);
				break;
			case 5:
				proj = new BusterPlasmaProj(new Buster(), pos, xDir, player, netProjByte);
				break;
			case 6:
				proj = new BusterPlasmaHitProj(new Buster(), pos, xDir, player, netProjByte);
				break;
			case 111:
				proj = new ZBuster2Proj(new ZeroBuster(), pos, xDir, player, netProjByte);
				break;
			case 112:
				proj = new ZBuster3Proj(new ZeroBuster(), pos, xDir, player, netProjByte);
				break;
			case 113:
				proj = new ZBuster4Proj(new ZeroBuster(), pos, xDir, player, netProjByte);
				break;
			case 10:
			case 11:
				proj = new StingProj(new Sting(), pos, xDir, player, 1, netProjByte);
				break;
			case 16:
				proj = new FireWaveProjCharged(new FireWave(), pos, xDir, player, 0f, netProjByte, 0);
				break;
			case 19:
				proj = new ElectricSparkProj(new ElectricSpark(), pos, xDir, player, 1, netProjByte);
				break;
			case 20:
				proj = new ElectricSparkProjCharged(new ElectricSpark(), pos, xDir, player, netProjByte);
				break;
			case 23:
				proj = new ShotgunIceProj(new ShotgunIce(), pos, xDir, player, 1, netProjByte);
				break;
			case 25:
				proj = new ShotgunIceProjCharged(new ShotgunIce(), pos, xDir, player, 1, isChillP: false, netProjByte);
				break;
			case 223:
				proj = new ShotgunIceProjCharged(new ShotgunIce(), pos, xDir, player, 1, isChillP: true, netProjByte);
				break;
			case 107:
				proj = new RakuhouhaProj(new RakuhouhaWeapon(player), pos, isCFlasher: false, 0f, 0f, player, netProjByte, 0);
				break;
			case 109:
				proj = new RakuhouhaProj(new CFlasher(player), pos, isCFlasher: true, 0f, 0f, player, netProjByte, 0);
				break;
			case 76:
				proj = new HadoukenProj(new HadoukenWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 130:
				proj = new StunShotProj(new VileMissile(VileMissileType.StunShot), pos, xDir, 0, player, netProjByte);
				break;
			case 131:
				proj = new VileMK2StunShotProj(new VileMK2StunShot(), pos, xDir, player, netProjByte);
				break;
			case 152:
				proj = new VileBombProj(new VileBall(VileBallType.AirBombs), pos, xDir, player, 0, netProjByte);
				break;
			case 153:
				proj = new VileBombProj(new VileBall(VileBallType.AirBombs), pos, xDir, player, 1, netProjByte);
				break;
			case 145:
				proj = new VileCannonProj(new VileCannon(VileCannonType.FrontRunner), pos, xDir, 0, player, netProjByte);
				break;
			case 146:
				proj = new VileCannonProj(new VileCannon(VileCannonType.LongshotGizmo), pos, xDir, 0, player, netProjByte);
				break;
			case 147:
				proj = new VileCannonProj(new VileCannon(VileCannonType.FatBoy), pos, xDir, 0, player, netProjByte);
				break;
			case 149:
				proj = new MechMissileProj(new MechMissileWeapon(player), pos, xDir, isDown: false, player, netProjByte);
				break;
			case 9:
				proj = new TorpedoProj(new MechTorpedoWeapon(player), pos, xDir, player, 2, netProjByte);
				break;
			case 148:
				proj = new MechChainProj(new MechChainWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 150:
				proj = new MechBusterProj(new MechBusterWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 151:
				proj = new MechBusterProj2(new MechBusterWeapon(player), pos, xDir, 0, player, netProjByte);
				break;
			case 185:
				proj = new GrenadeExplosionProj(new Weapon(), pos, xDir, player, 0, null, 0, netProjByte);
				break;
			case 187:
				proj = new GrenadeExplosionProjCharged(new Weapon(), pos, xDir, player, 0f, null, 1, netProjByte);
				break;
			case 157:
				proj = new NapalmGrenadeProj(new Weapon(), pos, xDir, player, netProjByte);
				break;
			case 161:
				proj = new NapalmPartProj(new Weapon(), pos, xDir, player, netProjByte, arguments[extraDataIndex] != 0, 0f);
				break;
			case 158:
				proj = new MK2NapalmGrenadeProj(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 162:
				proj = new MK2NapalmProj(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 163:
				proj = new MK2NapalmWallProj(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 164:
				proj = new MK2NapalmFlame(new Napalm(NapalmType.FireGrenade), pos, xDir, player, netProjByte);
				break;
			case 138:
				proj = new RocketPunchProj(new RocketPunch(RocketPunchType.GoGetterRight), pos, xDir, player, netProjByte);
				break;
			case 139:
				proj = new RocketPunchProj(new RocketPunch(RocketPunchType.SpoiledBrat), pos, xDir, player, netProjByte);
				break;
			case 140:
				proj = new RocketPunchProj(new RocketPunch(RocketPunchType.InfinityGig), pos, xDir, player, netProjByte);
				break;
			case 135:
				proj = new VulcanProj(new Vulcan(VulcanType.CherryBlast), pos, xDir, player, netProjByte);
				break;
			case 136:
				proj = new VulcanProj(new Vulcan(VulcanType.DistanceNeedler), pos, xDir, player, netProjByte);
				break;
			case 137:
				proj = new VulcanProj(new Vulcan(VulcanType.BuckshotDance), pos, xDir, player, netProjByte);
				break;
			case 31:
				proj = new SilkShotProjShrapnel(new SilkShot(), pos, xDir, player, 0, default(Point), netProjByte);
				break;
			case 35:
				proj = new SpinWheelProjCharged(new SpinWheel(), pos, xDir, 0, player, netProjByte);
				break;
			case 36:
				proj = new SonicSlicerProj(new SonicSlicer(), pos, xDir, 0, player, netProjByte);
				break;
			case 39:
				proj = new StrikeChainProj(new StrikeChain(), pos, xDir, arguments[extraDataIndex], arguments[extraDataIndex + 1] - 128, player, netProjByte);
				break;
			case 44:
				proj = new SpeedBurnerProjGround(new SpeedBurner(null), pos, xDir, player, netProjByte);
				break;
			case 73:
				proj = new GigaCrushProj(new GigaCrush(), pos, xDir, player, netProjByte);
				break;
			case 108:
				proj = new RekkohaProj(new RekkohaWeapon(player), pos, player, netProjByte);
				break;
			case 48:
				proj = new AcidBurstProjSmall(new AcidBurst(), pos, xDir, default(Point), player, netProjByte);
				break;
			case 53:
				proj = new ParasiticBombProjCharged(new ParasiticBomb(), pos, xDir, player, netProjByte, null);
				break;
			case 56:
				proj = new TriadThunderBeamPiece(new TriadThunder(), pos, xDir, 1, player, 0, netProjByte);
				break;
			case 57:
				proj = new TriadThunderProjCharged(new TriadThunder(), pos, xDir, 0, player, netProjByte);
				break;
			case 229:
				proj = new TriadThunderProjCharged(new TriadThunder(), pos, xDir, 1, player, netProjByte);
				break;
			case 58:
				proj = new TriadThunderQuake(new TriadThunder(), pos, xDir, player, netProjByte);
				break;
			case 61:
			case 62:
				proj = new RaySplasherProj(new RaySplasher(), pos, xDir, 0, 0, isTurret: false, player, netProjByte);
				break;
			case 66:
				proj = new GravityWellProjCharged(new GravityWell(), pos, xDir, 1, player, netProjByte);
				break;
			case 68:
				proj = new FrostShieldProjAir(new FrostShield(), pos, xDir, 0f, player, netProjByte);
				break;
			case 69:
				proj = new FrostShieldProjGround(new FrostShield(), pos, xDir, player, netProjByte);
				break;
			case 70:
			case 71:
				proj = new TunnelFangProj(new TunnelFang(), pos, xDir, 0, player, netProjByte);
				break;
			case 190:
				proj = new SplashLaserProj(new RayGun(0), pos, player, bulletDir, netProjByte);
				break;
			case 192:
				proj = new BlackArrowProj(new BlackArrow(0), pos, player, bulletDir, 0, netProjByte);
				break;
			case 193:
				proj = new WindCutterProj(new BlackArrow(0), pos, player, bulletDir, netProjByte);
				break;
			case 196:
				proj = new SniperMissileProj(new SpiralMagnum(0), pos, player, bulletDir, netProjByte);
				break;
			case 197:
				proj = new SniperMissileExplosionProj(new SpiralMagnum(0), pos, xDir, 1f, player, netProjByte);
				break;
			case 198:
				proj = new BoundBlasterProj(new BoundBlaster(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 199:
				proj = new BoundBlasterAltProj(new BoundBlaster(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 200:
				proj = new MovingWheelProj(new BoundBlaster(0), pos, xDir, player, netProjByte);
				break;
			case 201:
				proj = new PlasmaGunProj(new PlasmaGun(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 202:
			case 203:
				proj = new PlasmaGunAltProj(new PlasmaGun(0), pos, pos, xDir, player, netProjByte);
				break;
			case 204:
			case 205:
				proj = new VoltTornadoProj(new PlasmaGun(0), pos, xDir, player, netProjByte);
				break;
			case 209:
				proj = new GaeaShieldProj(new IceGattling(0), pos, xDir, player, netProjByte);
				break;
			case 210:
			case 212:
				proj = new FlameBurnerProj(new FlameBurner(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 211:
				proj = new FlameBurnerAltProj(new FlameBurner(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 213:
				proj = new CircleBlazeProj(new FlameBurner(0), pos, xDir, player, bulletDir, netProjByte);
				break;
			case 214:
				proj = new CircleBlazeExplosionProj(new FlameBurner(0), pos, xDir, player, netProjByte);
				break;
			case 103:
				proj = new QuakeBlazerExplosionProj(new QuakeBlazerWeapon(null), pos, xDir, player, netProjByte);
				break;
			case 104:
				proj = new QuakeBlazerFlamePart(new QuakeBlazerWeapon(null), pos, xDir, default(Point), player, netProjByte);
				break;
			case 144:
				proj = new MechFrogStompShockwave(new MechFrogStompWeapon(null), pos, xDir, player, netProjByte);
				break;
			case 159:
				proj = new SplashHitGrenadeProj(new Napalm(NapalmType.SplashHit), pos, xDir, player, netProjByte);
				break;
			case 160:
				proj = new SplashHitProj(new Napalm(NapalmType.SplashHit), pos, xDir, player, netProjByte);
				break;
			case 110:
				proj = new ShinMessenkouProj(new ShinMessenkou(null), pos, xDir, player, netProjByte);
				break;
			case 114:
				proj = new ShingetsurinProj(new Shingetsurin(null), pos, xDir, 0f, player, netProjByte);
				break;
			case 132:
				proj = new VileMissileProj(new VileMissile(VileMissileType.HumerusCrush), pos, xDir, 0, player, netProjByte);
				break;
			case 133:
				proj = new VileMissileProj(new VileMissile(VileMissileType.PopcornDemon), pos, xDir, 0, player, netProjByte);
				break;
			case 134:
				proj = new VileMissileProj(new VileMissile(VileMissileType.PopcornDemon), pos, xDir, 1, player, netProjByte, default(Point));
				break;
			case 106:
				proj = new GenmuProj(new Genmu(), pos, xDir, 0, player, netProjByte);
				break;
			case 156:
				proj = new PeaceOutRollerProj(new VileBall(VileBallType.PeaceOutRoller), pos, xDir, player, 0, netProjByte);
				break;
			case 166:
				proj = new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), pos, xDir, player, netProjByte);
				break;
			case 167:
			{
				ushort spriteIndex = BitConverter.ToUInt16(new byte[2]
				{
					arguments[extraDataIndex],
					arguments[extraDataIndex + 1]
				}, 0);
				string spriteName = Global.spriteNames[spriteIndex];
				proj = new RAShrapnelProj(new VileLaser(VileLaserType.NecroBurst), pos, spriteName, xDir, player, netProjByte);
				break;
			}
			case 222:
				proj = new ChillPIceProj(new ChillPIceShotWeapon(), pos, xDir, player, 0, netProjByte);
				break;
			case 224:
				proj = new ChillPIceStatueProj(new ChillPIceStatueWeapon(), pos, xDir, player, netProjByte);
				break;
			case 225:
				proj = new ChillPBlizzardProj(new ChillPBlizzardWeapon(), pos, xDir, player, netProjByte);
				break;
			case 230:
				proj = new ArmoredAProj(new ArmoredAProjWeapon(), pos, xDir, player, netProjByte);
				break;
			case 232:
				proj = new ArmoredAChargeReleaseProj(new ArmoredAChargeReleaseWeapon(), pos, xDir, default(Point), 6f, player, netProjByte);
				break;
			case 233:
				proj = new LaunchOMissile(new LaunchOMissileWeapon(), pos, xDir, player, default(Point), netProjByte);
				break;
			case 235:
				proj = new LaunchOWhirlpoolProj(new LaunchOWhirlpoolWeapon(), pos, xDir, player, netProjByte);
				break;
			case 234:
				proj = new TorpedoProj(new LaunchOHomingTorpedoWeapon(), pos, xDir, player, 3, netProjByte);
				break;
			case 237:
				proj = new BoomerKBoomerangProj(new BoomerKBoomerangWeapon(), pos, xDir, null, 0f, player, netProjByte);
				break;
			case 239:
				proj = new StingCStingProj(new StingCStingWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 241:
				proj = new StingCSpikeProj(new StingCSpikeWeapon(), pos, xDir, player, netProjByte);
				break;
			case 242:
				proj = new StormEEggProj(new StormEEggWeapon(), pos, xDir, player, netProjByte);
				break;
			case 245:
				proj = new StormEGustProj(new StormEGustWeapon(), pos, xDir, player, netProjByte);
				break;
			case 246:
				proj = new StormEBirdProj(new StormEBirdWeapon(), pos, xDir, default(Point), default(Point), player, netProjByte);
				break;
			case 244:
				proj = new TornadoProj(new StormETornadoWeapon(), pos, xDir, isStormE: true, player, netProjByte);
				break;
			case 247:
				proj = new FlameMFireballProj(new FlameMFireballWeapon(), pos, xDir, isShort: false, player, netProjByte);
				break;
			case 250:
				proj = new FlameMOilProj(new FlameMOilWeapon(), pos, xDir, player, netProjByte);
				break;
			case 251:
				proj = new FlameMOilSpillProj(new FlameMOilWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 252:
				proj = new FlameMBigFireProj(new FlameMOilFireWeapon(), pos, xDir, 0f, player, netProjByte);
				break;
			case 249:
				proj = new FlameMStompShockwave(new FlameMStompWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 253:
				proj = new VelGFireProj(new VelGFireWeapon(), pos, xDir, player, netProjByte);
				break;
			case 254:
				proj = new VelGIceProj(new VelGIceWeapon(), pos, xDir, default(Point), player, netProjByte);
				break;
			case 215:
				proj = new SigmaSlashProj(new SigmaSlashWeapon(), pos, xDir, player, netProjByte);
				break;
			case 217:
				proj = new SigmaBallProj(new SigmaBallWeapon(), pos, xDir, player, netProjByte);
				break;
			case 221:
				proj = new WolfSigmaBeam(new WolfSigmaBeamWeapon(), pos, xDir, 1, 0, player, netProjByte);
				break;
			case 275:
				proj = new WolfSigmaBeam(WireSponge.getWeapon(), pos, xDir, 1, 1, player, netProjByte);
				break;
			case 219:
				proj = new WolfSigmaBall(new WolfSigmaHeadWeapon(), pos, default(Point), player, netProjByte);
				break;
			case 218:
				proj = new WolfSigmaFlame(new WolfSigmaHeadWeapon(), pos, default(Point), player, netProjByte);
				break;
			case 116:
				proj = new FSplasherProj(new FSplasherWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 117:
				proj = new HyorogaProj(new HyorogaWeapon(player), pos, new Point(0f, 0f), player, netProjByte);
				break;
			case 120:
				proj = new SuiretsusenProj(new SuiretsusenWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 122:
				proj = new TBreakerProj(new TBreakerWeapon(player), pos, xDir, player, netProjByte);
				break;
			case 169:
				proj = new VileCutterProj(new VileCutter(VileCutterType.QuickHomesick), pos, xDir, player, netProjByte);
				break;
			case 170:
				proj = new VileCutterProj(new VileCutter(VileCutterType.ParasiteSword), pos, xDir, player, netProjByte);
				break;
			case 171:
				proj = new VileCutterProj(new VileCutter(VileCutterType.MaroonedTomahawk), pos, xDir, player, netProjByte);
				break;
			case 172:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.WildHorseKick), pos, xDir, player, netProjByte);
				break;
			case 173:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.SeaDragonRage), pos, xDir, player, netProjByte);
				break;
			case 174:
				proj = new FlamethrowerProj(new VileFlamethrower(VileFlamethrowerType.DragonsWrath), pos, xDir, player, netProjByte);
				break;
			case 168:
				proj = new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), pos, xDir, player, netProjByte);
				break;
			case 176:
				proj = new MettaurCrashProj(new AxlBullet(AxlBulletWeaponType.MetteurCrash), pos, player, Point.zero, netProjByte);
				break;
			case 177:
				proj = new BeastKillerProj(new AxlBullet(AxlBulletWeaponType.BeastKiller), pos, player, Point.zero, netProjByte);
				break;
			case 178:
				proj = new MachineBulletProj(new AxlBullet(AxlBulletWeaponType.MachineBullets), pos, player, Point.zero, netProjByte);
				break;
			case 179:
				proj = new RevolverBarrelProj(new AxlBullet(AxlBulletWeaponType.RevolverBarrel), pos, player, Point.zero, netProjByte);
				break;
			case 180:
				proj = new AncientGunProj(new AxlBullet(AxlBulletWeaponType.AncientGun), pos, player, Point.zero, netProjByte);
				break;
			case 273:
				proj = new WSpongeSideChainProj(WireSponge.getChainWeapon(player), pos, xDir, null, 0f, player, netProjByte);
				break;
			case 274:
				proj = new WSpongeUpChainProj(WireSponge.getChainWeapon(player), pos, xDir, null, 0f, player, netProjByte);
				break;
			case 272:
				proj = new WSpongeChainSpinProj(WireSponge.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 270:
				proj = new WSpongeSeedProj(WireSponge.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 271:
				proj = new WSpongeSpike(WireSponge.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 277:
				proj = new WheelGSpinWheelProj(WheelGator.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 278:
				proj = new WheelGSpitProj(WheelGator.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 285:
				proj = new BCrabBubbleSplashProj(BubbleCrab.getWeapon(), pos, xDir, 0, 0, player, netProjByte);
				break;
			case 286:
				proj = new BCrabShieldProj(BubbleCrab.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 287:
				proj = new BCrabSummonCrabProj(BubbleCrab.getWeapon(), pos, Point.zero, null, player, netProjByte);
				break;
			case 288:
				proj = new BCrabSummonBubbleProj(BubbleCrab.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 292:
				proj = new FStagFireballProj(FlameStag.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 291:
				proj = new FStagTrailProj(FlameStag.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 289:
				proj = new FStagDashChargeProj(FlameStag.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 290:
				proj = new FStagDashProj(FlameStag.getWeapon(), pos, xDir, 0, player, netProjByte);
				break;
			case 300:
				proj = new MorphMCScrapProj(MorphMothCocoon.getWeapon(), pos, xDir, Point.zero, float.MaxValue, isSuck: false, null, player, netProjByte);
				break;
			case 299:
				proj = new MorphMCThreadProj(MorphMothCocoon.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 295:
				proj = new MorphMBeamProj(MorphMoth.getWeapon(), pos, pos, xDir, player, netProjByte);
				break;
			case 296:
				proj = new MorphMPowderProj(MorphMoth.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 302:
				proj = new MagnaCShurikenProj(MagnaCentipede.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 303:
				proj = new MagnaCMagnetMineProj(MagnaCentipede.getWeapon(), pos, Point.zero, 0f, player, netProjByte);
				break;
			case 304:
				proj = new MagnaCMagnetPullProj(MagnaCentipede.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 307:
				proj = new CSnailCrystalHunterProj(CrystalSnail.getWeapon(), pos, xDir, Point.zero, player, netProjByte);
				break;
			case 310:
				proj = new OverdriveOSonicSlicerProj(OverdriveOstrich.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 311:
				proj = new OverdriveOSonicSlicerUpProj(OverdriveOstrich.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 313:
				proj = new FakeZeroBusterProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 314:
				proj = new FakeZeroBuster2Proj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 315:
				proj = new FakeZeroSwordBeamProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 312:
				proj = new FakeZeroMeleeProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 316:
				proj = new FakeZeroRockProj(FakeZero.getWeapon(), pos, xDir, player, netProjByte);
				break;
			case 256:
				proj = new SigmaElectricBallProj(new SigmaElectricBallWeapon(), pos, 0f, player, netProjByte);
				break;
			case 257:
				proj = new SigmaElectricBall2Proj(new SigmaElectricBallWeapon(), pos, 0, player, netProjByte);
				break;
			case 265:
				proj = new ViralSigmaShootProj(null, pos, xDir, player, netProjByte);
				break;
			case 264:
				proj = new ViralSigmaBeamProj(new ViralSigmaBeamWeapon(), pos, player, netProjByte);
				break;
			case 267:
				proj = new BirdMechaniloidProj(new MechaniloidWeapon(player, MechaniloidType.Bird), pos, xDir, player, netProjByte);
				break;
			case 266:
				proj = new TankMechaniloidProj(new MechaniloidWeapon(player, MechaniloidType.Tank), pos, 0, player, netProjByte);
				break;
			}

			if (proj == null) {
				proj = extraProj(projId, new Point(xPos, yPos), xDir, player, netProjByte, arguments[extraDataIndex..]);
			}

			if (proj != null)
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
		} else if (projId == (int)NewProjIds.GatorStomp) {
			return new GatorStomp(0, GatorStompWeapon.obj, pos, xDir, player, netID);
		} else if (projId == (int)ProjIds.SparkMStomp) {
			return new GatorStomp(1, MandrillLandStompWeapon.obj, pos, xDir, player, netID);
		} else if (projId == (int)ProjIds.FlameMStomp) {
			return new GatorStomp(2, MammothLandStompWeapon.obj, pos, xDir, player, netID);
		}
		return null;
	}
}