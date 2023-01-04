using System;
using System.Collections.Generic;

namespace MMXOnline;

public class CreateNewProj {
	public struct projParameters {
		public int projId;
		public Point pos;
		public int xDir;
		public Player player;
		public ushort netID;
		public byte[] extraData;
	}

	public delegate Projectile projCreate(projParameters arg);

	public static Dictionary<int, projCreate> functs = new Dictionary<int, projCreate>
	{
		{(int)NewProjIds.vileSharpnel,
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
		{(int)NewProjIds.GatorStomp,
		delegate(projParameters arg) {
			return new GatorStomp(0, GatorStompWeapon.obj, arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)ProjIds.SparkMStomp,
		delegate(projParameters arg) {
			return new GatorStomp(1, MandrillLandStompWeapon.obj, arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)ProjIds.FlameMStomp,
		delegate(projParameters arg) {
			return new GatorStomp(2, MammothLandStompWeapon.obj, arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.X3Saber,
		delegate(projParameters arg) {
			return new X3SaberProj(new ZSaber(arg.player), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
		{(int)NewProjIds.BusterXtr2,
		delegate(projParameters arg) {
			return new BusterXtr2Proj(new ZeroBuster(), arg.pos, arg.xDir, arg.player, arg.netID);
		}},
	};
}