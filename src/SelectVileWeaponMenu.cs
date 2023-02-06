using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class SelectVileWeaponMenu : IMainMenu
{
	public List<WeaponCursor> cursors;

	public int selCursorIndex;

	public bool inGame;

	public string error = "";

	public static List<Tuple<string, List<Weapon>>> vileWeaponCategories = new List<Tuple<string, List<Weapon>>>
	{
		Tuple.Create("Cannon", new List<Weapon>
		{
			new VileCannon(VileCannonType.None),
			new VileCannon(VileCannonType.FrontRunner),
			new VileCannon(VileCannonType.LongshotGizmo),
			new VileCannon(VileCannonType.FatBoy)
		}),
		Tuple.Create("Vulcan", new List<Weapon>
		{
			new Vulcan(VulcanType.None),
			new Vulcan(VulcanType.CherryBlast),
			new Vulcan(VulcanType.DistanceNeedler),
			new Vulcan(VulcanType.BuckshotDance)
		}),
		Tuple.Create("Missile", new List<Weapon>
		{
			new VileMissile(VileMissileType.None),
			new VileMissile(VileMissileType.StunShot),
			new VileMissile(VileMissileType.HumerusCrush),
			new VileMissile(VileMissileType.PopcornDemon)
		}),
		Tuple.Create("R.Punch", new List<Weapon>
		{
			new RocketPunch(RocketPunchType.None),
			new RocketPunch(RocketPunchType.GoGetterRight),
			new RocketPunch(RocketPunchType.SpoiledBrat),
			new RocketPunch(RocketPunchType.InfinityGig)
		}),
		Tuple.Create("Napalm", new List<Weapon>
		{
			new Napalm(NapalmType.NoneBall),
			new Napalm(NapalmType.RumblingBang),
			new Napalm(NapalmType.FireGrenade),
			new Napalm(NapalmType.SplashHit),
			new Napalm(NapalmType.NoneFlamethrower)
		}),
		Tuple.Create("Ball", new List<Weapon>
		{
			new VileBall(VileBallType.NoneNapalm),
			new VileBall(VileBallType.AirBombs),
			new VileBall(VileBallType.StunBalls),
			new VileBall(VileBallType.PeaceOutRoller),
			new VileBall(VileBallType.NoneFlamethrower)
		}),
		Tuple.Create("Cutter", new List<Weapon>
		{
			new VileCutter(VileCutterType.None),
			new VileCutter(VileCutterType.QuickHomesick),
			new VileCutter(VileCutterType.ParasiteSword),
			new VileCutter(VileCutterType.MaroonedTomahawk)
		}),
		Tuple.Create("Flamethrower", new List<Weapon>
		{
			new VileFlamethrower(VileFlamethrowerType.NoneNapalm),
			new VileFlamethrower(VileFlamethrowerType.WildHorseKick),
			new VileFlamethrower(VileFlamethrowerType.DragonsWrath),
			new VileFlamethrower(VileFlamethrowerType.SeaDragonRage),
			new VileFlamethrower(VileFlamethrowerType.NoneBall)
		}),
		Tuple.Create("Laser", new List<Weapon>
		{
			new VileLaser(VileLaserType.None),
			new VileLaser(VileLaserType.RisingSpecter),
			new VileLaser(VileLaserType.NecroBurst),
			new VileLaser(VileLaserType.StraightNightmare)
		}),
		Tuple.Create("Body", new List<Weapon>
		{
			new VileBody(0),
			new VileBody(1),
			new VileBody(2),
		}),
		Tuple.Create("Core", new List<Weapon>
		{
			new VileCore(0),
			new VileCore(1),
			new VileCore(2),
		}),
		Tuple.Create("Pilot Ride", new List<Weapon>
		{
			new VileRideCore(0),
			new VileRideCore(1),
			new VileRideCore(2),
			new VileRideCore(3),
		}),
	};

	public IMainMenu prevMenu;

	public SelectVileWeaponMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		cursors = new List<WeaponCursor>();
		/*
		cursors.Add(new WeaponCursor(vileWeaponCategories[0].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.cannon)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[1].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.vulcan)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[2].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.missile)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[3].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.rocketPunch)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[4].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.napalm)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[5].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.ball)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[6].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.cutter)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[7].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.flamethrower)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[8].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.laser)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[9].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.body)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[10].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.core)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[11].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.ride)));
		*/
	}

	public void update()
	{
		if (vileWeaponCategories[9].Item2[cursors[10].index].type == 2) {
			cursors[9].index = 1;
		}

		if (!string.IsNullOrEmpty(error))
		{
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				error = null;
			}
			return;
		}
		int maxCatCount = vileWeaponCategories[selCursorIndex].Item2.Count;
		Helpers.menuLeftRightInc(ref cursors[selCursorIndex].index, 0, maxCatCount - 1, wrap: true, playSound: true);
		Helpers.menuUpDown(ref selCursorIndex, 0, vileWeaponCategories.Count - 1);
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (getWeightSum() > getMaxWeight())
			{
				error = "Cannot exceed maximum loadout weight.";
				return;
			}
			/*if (vileWeaponCategories[0].Item2[cursors[0].index].type == -1 && vileWeaponCategories[1].Item2[cursors[1].index].type == -1)
			{
				error = "Must equip either a Vulcan or Cannon.";
				return;
			}
			int[] oldArray = new int[]
			{
				Options.main.vileLoadout.cannon,
				Options.main.vileLoadout.vulcan,
				Options.main.vileLoadout.missile,
				Options.main.vileLoadout.rocketPunch,
				Options.main.vileLoadout.napalm,
				Options.main.vileLoadout.ball,
				Options.main.vileLoadout.cutter,
				Options.main.vileLoadout.flamethrower,
				Options.main.vileLoadout.laser,
				Options.main.vileLoadout.body,
				Options.main.vileLoadout.core,
				Options.main.vileLoadout.ride
			};
			Options.main.vileLoadout.cannon = vileWeaponCategories[0].Item2[cursors[0].index].type;
			Options.main.vileLoadout.vulcan = vileWeaponCategories[1].Item2[cursors[1].index].type;
			Options.main.vileLoadout.missile = vileWeaponCategories[2].Item2[cursors[2].index].type;
			Options.main.vileLoadout.rocketPunch = vileWeaponCategories[3].Item2[cursors[3].index].type;
			Options.main.vileLoadout.napalm = vileWeaponCategories[4].Item2[cursors[4].index].type;
			Options.main.vileLoadout.ball = vileWeaponCategories[5].Item2[cursors[5].index].type;
			Options.main.vileLoadout.cutter = vileWeaponCategories[6].Item2[cursors[6].index].type;
			Options.main.vileLoadout.flamethrower = vileWeaponCategories[7].Item2[cursors[7].index].type;
			Options.main.vileLoadout.laser = vileWeaponCategories[8].Item2[cursors[8].index].type;
			Options.main.vileLoadout.body = vileWeaponCategories[9].Item2[cursors[9].index].type;
			Options.main.vileLoadout.core = vileWeaponCategories[10].Item2[cursors[10].index].type;
			Options.main.vileLoadout.ride = vileWeaponCategories[11].Item2[cursors[11].index].type;
			int[] newArray = new int[]
			{
				Options.main.vileLoadout.cannon,
				Options.main.vileLoadout.vulcan,
				Options.main.vileLoadout.missile,
				Options.main.vileLoadout.rocketPunch,
				Options.main.vileLoadout.napalm,
				Options.main.vileLoadout.ball,
				Options.main.vileLoadout.cutter,
				Options.main.vileLoadout.flamethrower,
				Options.main.vileLoadout.laser,
				Options.main.vileLoadout.body,
				Options.main.vileLoadout.core,
				Options.main.vileLoadout.ride
			};
			if (!oldArray.SequenceEqual(newArray))
			{
				Options.main.saveToFile();
				if (inGame)
				{
					if (Options.main.killOnLoadoutChange)
					{
						Global.level.mainPlayer.forceKill();
					}
					else if (!Global.level.mainPlayer.isDead)
					{
						Global.level.gameMode.setHUDErrorMessage(Global.level.mainPlayer, "Change will apply on next death", playSound: false);
					}
				}
			}
			*/
			if (inGame)
			{
				Menu.exit();
			}
			else
			{
				Menu.change(prevMenu);
			}
		}
		else if (backPressed)
		{
			Menu.change(prevMenu);
		}
		if (vileWeaponCategories[9].Item2[cursors[10].index].type == 2) {
			cursors[9].index = 1;
		}
	}

	public int getWeightSum()
	{
		int total = (Global.level?.mainPlayer?.getVileWeight(0)).GetValueOrDefault();
		for (int i = 0; i < vileWeaponCategories.Count; i++)
		{
			total += vileWeaponCategories[i].Item2[cursors[i].index].vileWeight;
		}
		return total;
	}

	public int getMaxWeight() {
		return Player.getMaxWeight(
			vileWeaponCategories[9].Item2[cursors[10].index].type,
			vileWeaponCategories[9].Item2[cursors[9].index].type
		);
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["loadoutbackground"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		}
		Helpers.drawTextStd(TCat.Title, "Vile Loadout", 149, 9, Alignment.Center, outline: true, 32u);
		Helpers.drawTextStd("Weight: ", 99, 18, Alignment.Left, outline: true, 32u);
		Helpers.drawTextStd(getWeightSum() + "/" + getMaxWeight(), 159, 18, Alignment.Left, outline: true, 32u, (getWeightSum() > getMaxWeight()) ? Color.Red : Color.White);
		Color outlineColor = (inGame ? Color.White : Helpers.LoadoutBorderColor);
		float botOffY = ((!inGame) ? (-2) : 0);
		int startY = 38;
		int startX = 18;
		int wepH = 11;
		float wepPosX = 120f;
		float wepTextX = 132f;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH - 2);
		for (int i = 0; i < vileWeaponCategories.Count; i++)
		{
			float yPos = startY - 6 + i * wepH;
			string textStr = vileWeaponCategories[i].Item1 + ": ";
			float x = startX + 10;
			Color? color = Color.White;
			bool selected = selCursorIndex == i;
			Helpers.drawTextStd(TCat.Option, textStr, x, yPos, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			Weapon weapon = vileWeaponCategories[i].Item2[cursors[i].index];
			if (weapon.killFeedIndex != 0)
			{
				Global.sprites["hud_killfeed_weapon"].drawToHUD(weapon.killFeedIndex, wepPosX, yPos + 3f);
				string displayName = weapon.displayName;
				Color? color2 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, displayName, wepTextX, yPos, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			else
			{
				string displayName2 = weapon.displayName;
				float x2 = wepPosX - 5f;
				Color? color3 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, displayName2, x2, yPos, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			if (weapon.displayWeight) {
				string textStr2 = "W:" + weapon.vileWeight;
				Color? color4 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, textStr2, 268f, yPos, Alignment.Right, outline: true, 24u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
		}
		Weapon wep = vileWeaponCategories[selCursorIndex].Item2[cursors[selCursorIndex].index];
		int wsy = 167;
		DrawWrappers.DrawRect(25f, wsy + 2, 268f, wsy + 28, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
		string titleText = wep.displayName;
		string inputText = "";
		if (selCursorIndex == 0)
		{
			inputText = "INPUT: Attack";
		}
		if (selCursorIndex == 1)
		{
			inputText = "INPUT: Attack";
		}
		if (selCursorIndex == 2)
		{
			inputText = "INPUT: Special(Ground)";
		}
		if (selCursorIndex == 3)
		{
			inputText = "INPUT: Side Special(Ground)";
		}
		if (selCursorIndex == 4)
		{
			inputText = "INPUT: Down Special (Ground)";
		}
		if (selCursorIndex == 5)
		{
			inputText = "INPUT: Special(Air)";
		}
		if (selCursorIndex == 6)
		{
			inputText = "INPUT: Up Special(Ground)";
		}
		if (selCursorIndex == 7)
		{
			inputText = "INPUT: Down Special(Air)";
		}
		if (selCursorIndex == 8)
		{
			inputText = "INPUT: Charge Special";
		}
		int descLine1 = wsy + 8;
		int descLine2 = wsy + 17;
		descLine1 = wsy + 13;
		descLine2 = wsy + 20;
		Helpers.drawTextStd(TCat.Title, titleText, 40f, wsy + 6, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		Helpers.drawTextStd(TCat.Title, inputText, 258f, wsy + 6, Alignment.Right, outline: true, 18u, null, null, Text.Styles.Italic);
		string[] description = wep.description;
		if (description != null && description.Length != 0)
		{
			Helpers.drawTextStd(wep.description[0], 40f, (wep.description.Length == 1) ? (descLine1 + 3) : descLine1, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		string[] description2 = wep.description;
		if (description2 != null && description2.Length > 1)
		{
			Helpers.drawTextStd(wep.description[1], 40f, descLine2, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change Weapon", 149f, 200f + botOffY, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(TCat.BotHelp, "Up/Down: Change Category", 149f, 205f + botOffY, Alignment.Center, outline: true, 18u);
		string helpText = "[Z]: Back, [X]: Confirm";
		if (!inGame)
		{
			helpText = "[Z]: Save and back";
		}
		Helpers.drawTextStd(TCat.BotHelp, helpText, 149f, 210f + botOffY, Alignment.Center, outline: true, 18u);
		if (!string.IsNullOrEmpty(error))
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd(error, 149f, top, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd(TCat.BotHelp, "Press [X] to continue", 149f, 20f + top, Alignment.Center, outline: true, 24u);
		}
	}
}
