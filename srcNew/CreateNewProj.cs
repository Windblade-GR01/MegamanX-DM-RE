using System;
using System.Collections.Generic;

namespace MMXOnline;

public static class CreateNewProj {
	public struct projParameters {
		public int projId;
		public Point pos;
		public int xDir;
		public Player player;
		public ushort netID;
		public byte[] extraData;
		public float angle;
	}

	public delegate Projectile projCreate(projParameters arg);

	public static Dictionary<int, projCreate> functs = new Dictionary<int, projCreate>
	{
		{(int)NewProjIds.VileSharpnel,
		delegate(projParameters arg) {
			return new VileSharpnel(arg.pos, arg.extraData[1], arg.extraData[2], arg.player, arg.extraData[0], arg.netID);
		}},
		{(int)NewProjIds.MegaCrush,
		delegate(projParameters arg) {
			return new MegaCrushProj(false, new MegaCrush(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.MegaCrushOverclock,
		delegate(projParameters arg) {
			return new MegaCrushProj(true, new MegaCrush(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)ProjIds.Buster2,
		delegate(projParameters arg) { // Level 2 buster
			return new Buster2Proj(new Buster(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.EnemyTracer,
		delegate(projParameters arg) {
			return new EnemyTracerProj(false ,new EnemyTracer(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.EnemyTracerOverclock,
		delegate(projParameters arg) {
			return new EnemyTracerProj(false ,new EnemyTracer(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.Gadoken,
		delegate(projParameters arg) {
			return new GadokenProj(false , Gadoken.defaultObj, arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.GadokenOverclock,
		delegate(projParameters arg) {
			return new GadokenProj(true , Gadoken.defaultObj, arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.RideStomp,
		delegate(projParameters arg) {
			return new RideStompProj(arg.pos, arg.xDir, arg.extraData[0], arg.player, arg.netID);
		}},
		// ----------------------------------------
		{(int)ProjIds.WheelGStomp,
		delegate(projParameters arg) {
			return new GatorStomp(
				(arg.extraData[0] == 1),
				MvrkStompWpId.Gator, new WheelGatorWeapon(arg.player),
				arg.pos, arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)ProjIds.SparkMStomp,
		delegate(projParameters arg) {
			return new GatorStomp(
				(arg.extraData[0] == 1),
				MvrkStompWpId.Mandrill, new SparkMandrillWeapon(arg.player),
				arg.pos, arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)ProjIds.FlameMStomp,
		delegate(projParameters arg) {
			return new GatorStomp(
				(arg.extraData[0] == 1),
				MvrkStompWpId.Mammoth, new FlameMammothWeapon(arg.player),
				arg.pos, arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)ProjIds.BBuffaloStomp,
		delegate(projParameters arg) {
			return new GatorStomp(
				(arg.extraData[0] == 1),
				MvrkStompWpId.Buffalo, new BlizzardBuffaloWeapon(arg.player),
				arg.pos, arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)ProjIds.TunnelRStomp,
		delegate(projParameters arg) {
			return new GatorStomp(
				(arg.extraData[0] == 1),
				MvrkStompWpId.Rhino, new TunnelRhinoWeapon(arg.player),
				arg.pos, arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)ProjIds.GBeetleStomp,
		delegate(projParameters arg) {
			return new GatorStomp(
				(arg.extraData[0] == 1),
				MvrkStompWpId.Beetle, new GravityBeetleWeapon(arg.player),
				arg.pos, arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.X3Saber,
		delegate(projParameters arg) {
			return new X3SaberProj(new ZSaber(arg.player), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		// ----------------------------------------
		{(int)NewProjIds.BusterXtr2,
		delegate(projParameters arg) {
			return new BusterXtr2Proj(new ZeroBuster(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		// ----------------------------------------
		{(int)NewProjIds.AwakenedZeroSaber,
		delegate(projParameters arg) {
			return new AwakenedSaberProj(
				arg.extraData[0], arg.extraData[1]/60f,
				new ZSaber(arg.player), arg.pos,
				arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.VoltTornadoMK2,
		delegate(projParameters arg) {
			return new VoltTornadoProj(
				new PlasmaGun(0), arg.pos, arg.xDir,
				arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)ProjIds.FrostShield,
		delegate(projParameters arg) {
			if (arg.extraData[0] == 1) {
				new FrostShieldProjCharged(
					new FrostShield(), arg.pos, arg.xDir,
					arg.player, arg.netID
				);
			} else {
				// Uncharged ones are created locally.
				return null;
			}
			return null;
		}},
		// ----------------------------------------
		{(int)ProjIds.BlackArrow,
		delegate(projParameters arg) {
			return new BlackArrowProj(
				new BlackArrow(0), arg.pos,
				arg.player, Point.createFromAngle(arg.angle),
				arg.extraData[0], arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.ZBuster1k,
		delegate(projParameters arg) {
			return new ZBuster1KProj(
				new ZeroBuster(), arg.pos,
				arg.xDir, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.ZBuster2k,
		delegate(projParameters arg) {
			return new ZBuster2Proj(
				new ZeroBuster(), arg.pos,
				arg.xDir, 3, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.ZBuster3k,
		delegate(projParameters arg) {
			return new ZBuster3Proj(
				new ZeroBuster(), arg.pos,
				arg.xDir, 3, arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.CurseBullet,
		delegate(projParameters arg) {
			return new CurseBulletProj(
				new AxlBullet(AxlBulletWeaponType.AncientGun),
				arg.pos, arg.extraData[0],
				arg.player, Point.createFromAngle(arg.angle),
				arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.SpreadShot,
		delegate(projParameters arg) {
			return new StunShotProj(
				new VileBall(VileBallType.StunBalls),
				arg.pos, arg.xDir, 1,
				arg.player, arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.DoubleBullet,
		delegate(projParameters arg) {
			return new DoubleBulletProj(
				new DoubleBullet(),
				arg.pos, arg.player,
				Point.createFromAngle(arg.angle), arg.netID
			);
		}},
		// ----------------------------------------
		{(int)NewProjIds.MaverickZeroRock,
		delegate(projParameters arg) {
			return new MaverickZeroRockProj(
				0, new ZSaber(arg.player), arg.pos,
				arg.xDir, arg.player, arg.netID
			);
		}},
		{(int)NewProjIds.BusterForcePlasmaProj,
		delegate(projParameters arg) {
			return new BusterForcePlasmaProj(
				new Buster(), arg.pos,
				arg.xDir, arg.player, arg.netID
			);
		}},
		{(int)NewProjIds.BusterForcePlasmaHit,
		delegate(projParameters arg) {
			return new BusterForcePlasmaHit(
				arg.extraData[0],
				new Buster(), arg.pos,
				arg.xDir, arg.player, arg.netID
			);
		}},
	};
}
