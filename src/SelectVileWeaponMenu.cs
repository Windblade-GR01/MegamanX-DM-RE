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

	public static List<Tuple<string, List<Weapon>>> vileWeaponCategories = new List<Tuple<string, List<Weapon>>>
	{
		Tuple.Create("Cannon", new List<Weapon>
		{
			new VileCannon(VileCannonType.FrontRunner),
			new VileCannon(VileCannonType.LongshotGizmo),
			new VileCannon(VileCannonType.FatBoy)
		}),
		Tuple.Create("Vulcan", new List<Weapon>
		{
			new Vulcan(VulcanType.CherryBlast),
			new Vulcan(VulcanType.DistanceNeedler),
			new Vulcan(VulcanType.BuckshotDance)
		}),
		Tuple.Create("Missile", new List<Weapon>
		{
			new VileMissile(VileMissileType.StunShot),
			new VileMissile(VileMissileType.HumerusCrush),
			new VileMissile(VileMissileType.PopcornDemon)
		}),
		Tuple.Create("R.Punch", new List<Weapon>
		{
			new RocketPunch(RocketPunchType.GoGetterRight),
			new RocketPunch(RocketPunchType.SpoiledBrat),
			new RocketPunch(RocketPunchType.InfinityGig)
		}),
		Tuple.Create("Napalm", new List<Weapon>
		{
			new Napalm(NapalmType.RumblingBang),
			new Napalm(NapalmType.FireGrenade),
			new Napalm(NapalmType.SplashHit)
		}),
		Tuple.Create("Ball", new List<Weapon>
		{
			new VileBall(VileBallType.AirBombs),
			new VileBall(VileBallType.StunBalls),
			new VileBall(VileBallType.PeaceOutRoller)
		})
	};

	public IMainMenu prevMenu;

	public SelectVileWeaponMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		cursors = new List<WeaponCursor>();
		cursors.Add(new WeaponCursor(vileWeaponCategories[0].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.cannon)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[1].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.vulcan)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[2].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.missile)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[3].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.rocketPunch)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[4].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.napalm)));
		cursors.Add(new WeaponCursor(vileWeaponCategories[5].Item2.FindIndex((Weapon w) => w.type == Options.main.vileLoadout.ball)));
	}

	public void update()
	{
		int maxCatCount = vileWeaponCategories[selCursorIndex].Item2.Count;
		if (Global.input.isPressedMenu("menuleft"))
		{
			cursors[selCursorIndex].index--;
			if (cursors[selCursorIndex].index < 0)
			{
				cursors[selCursorIndex].index = 0;
			}
		}
		else if (Global.input.isPressedMenu("menuright"))
		{
			cursors[selCursorIndex].index++;
			if (cursors[selCursorIndex].index > maxCatCount - 1)
			{
				cursors[selCursorIndex].index = maxCatCount - 1;
			}
		}
		if (Global.input.isPressedMenu("menuup"))
		{
			selCursorIndex--;
			if (selCursorIndex < 0)
			{
				selCursorIndex = vileWeaponCategories.Count - 1;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selCursorIndex++;
			if (selCursorIndex > vileWeaponCategories.Count - 1)
			{
				selCursorIndex = 0;
			}
		}
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			int[] oldArray = new int[6]
			{
				Options.main.vileLoadout.cannon,
				Options.main.vileLoadout.vulcan,
				Options.main.vileLoadout.missile,
				Options.main.vileLoadout.rocketPunch,
				Options.main.vileLoadout.napalm,
				Options.main.vileLoadout.ball
			};
			Options.main.vileLoadout.cannon = vileWeaponCategories[0].Item2[cursors[0].index].type;
			Options.main.vileLoadout.vulcan = vileWeaponCategories[1].Item2[cursors[1].index].type;
			Options.main.vileLoadout.missile = vileWeaponCategories[2].Item2[cursors[2].index].type;
			Options.main.vileLoadout.rocketPunch = vileWeaponCategories[3].Item2[cursors[3].index].type;
			Options.main.vileLoadout.napalm = vileWeaponCategories[4].Item2[cursors[4].index].type;
			Options.main.vileLoadout.ball = vileWeaponCategories[5].Item2[cursors[5].index].type;
			int[] newArray = new int[6]
			{
				Options.main.vileLoadout.cannon,
				Options.main.vileLoadout.vulcan,
				Options.main.vileLoadout.missile,
				Options.main.vileLoadout.rocketPunch,
				Options.main.vileLoadout.napalm,
				Options.main.vileLoadout.ball
			};
			if (!oldArray.SequenceEqual(newArray))
			{
				Options.main.saveToFile();
				if (inGame && Options.main.killOnLoadoutChange)
				{
					Global.level.mainPlayer.forceKill();
				}
			}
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
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		}
		Helpers.drawTextStd("Vile Loadout", 149f, 12f, Alignment.Center, outline: true, 48u);
		int startY = 50;
		int startX = 30;
		_ = 120;
		int wepH = 15;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH - 2);
		for (int i = 0; i < 6; i++)
		{
			float yPos = startY - 6 + i * wepH;
			Helpers.drawTextStd(vileWeaponCategories[i].Item1 + ": ", 40f, yPos, Alignment.Left, outline: true, 24u, Color.White);
			Helpers.drawTextStd(vileWeaponCategories[i].Item2[cursors[i].index].displayName, 100f, yPos, Alignment.Left, outline: true, 24u, Color.White);
		}
		Weapon wep = vileWeaponCategories[selCursorIndex].Item2[cursors[selCursorIndex].index];
		int wsy = 150;
		DrawWrappers.DrawRect(25f, wsy, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
		string[] description = wep.description;
		if (description != null && description.Length != 0)
		{
			Helpers.drawTextStd(wep.description[0], 40f, wsy + 7, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		string[] description2 = wep.description;
		if (description2 != null && description2.Length > 1)
		{
			Helpers.drawTextStd(wep.description[1], 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change Weapon"), 149f, 200f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[Up/Down: Change Category]"), 149f, 205f, Alignment.Center, outline: true, 18u);
		string helpText = Helpers.controlText("[[Z]: Back, [X]: Confirm]");
		if (!inGame)
		{
			helpText = Helpers.controlText("[[Z]: Save and back]");
		}
		Helpers.drawTextStd(helpText, 149f, 210f, Alignment.Center, outline: true, 18u);
	}
}
