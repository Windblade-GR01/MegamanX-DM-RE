using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class SelectZeroWeaponMenu : IMainMenu
{
	public List<WeaponCursor> cursors;

	public int selCursorIndex;

	public bool inGame;

	public string error = "";

	public static List<Weapon> uppercutWeapons = new List<Weapon>
	{
		new RyuenjinWeapon(null),
		new EBladeWeapon(null),
		new RisingWeapon(null)
	};

	public static List<Weapon> downThrustWeapons = new List<Weapon>
	{
		new HyouretsuzanWeapon(null),
		new RakukojinWeapon(null),
		new QuakeBlazerWeapon(null)
	};

	public static List<Weapon> gigaAttackWeapons = new List<Weapon>
	{
		new RakuhouhaWeapon(null),
		new CFlasher(null),
		new RekkohaWeapon(null)
	};

	public static List<Tuple<string, List<Weapon>>> zeroWeaponCategories = new List<Tuple<string, List<Weapon>>>
	{
		Tuple.Create("Uppercut(Spc)", uppercutWeapons),
		Tuple.Create("Uppercut(Atk)", uppercutWeapons),
		Tuple.Create("Down thrust(Spc)", downThrustWeapons),
		Tuple.Create("Down thrust(Atk)", downThrustWeapons),
		Tuple.Create("Giga attack", gigaAttackWeapons)
	};

	public IMainMenu prevMenu;

	public SelectZeroWeaponMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		cursors = new List<WeaponCursor>();
		cursors.Add(new WeaponCursor(zeroWeaponCategories[0].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.uppercutS)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[1].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.uppercutA)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[3].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.downThrustS)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[2].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.downThrustA)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[4].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.gigaAttack)));
		cursors.Add(new WeaponCursor(Options.main.zeroLoadout.hyperMode));
	}

	public void update()
	{
		if (!string.IsNullOrEmpty(error))
		{
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				error = null;
			}
			return;
		}
		int maxCatCount = 2;
		if (selCursorIndex < 5)
		{
			maxCatCount = zeroWeaponCategories[selCursorIndex].Item2.Count;
		}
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
				selCursorIndex = 5;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selCursorIndex++;
			if (selCursorIndex > 5)
			{
				selCursorIndex = 0;
			}
		}
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (duplicateTechniques())
			{
				error = "Cannot select same technique in two slots!";
				return;
			}
			int[] oldArray = new int[6]
			{
				Options.main.zeroLoadout.uppercutS,
				Options.main.zeroLoadout.uppercutA,
				Options.main.zeroLoadout.downThrustS,
				Options.main.zeroLoadout.downThrustA,
				Options.main.zeroLoadout.gigaAttack,
				Options.main.zeroLoadout.hyperMode
			};
			Options.main.zeroLoadout.uppercutS = zeroWeaponCategories[0].Item2[cursors[0].index].type;
			Options.main.zeroLoadout.uppercutA = zeroWeaponCategories[1].Item2[cursors[1].index].type;
			Options.main.zeroLoadout.downThrustS = zeroWeaponCategories[2].Item2[cursors[2].index].type;
			Options.main.zeroLoadout.downThrustA = zeroWeaponCategories[3].Item2[cursors[3].index].type;
			Options.main.zeroLoadout.gigaAttack = zeroWeaponCategories[4].Item2[cursors[4].index].type;
			Options.main.zeroLoadout.hyperMode = cursors[5].index;
			int[] newArray = new int[6]
			{
				Options.main.zeroLoadout.uppercutS,
				Options.main.zeroLoadout.uppercutA,
				Options.main.zeroLoadout.downThrustS,
				Options.main.zeroLoadout.downThrustA,
				Options.main.zeroLoadout.gigaAttack,
				Options.main.zeroLoadout.hyperMode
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

	public bool duplicateTechniques()
	{
		if (zeroWeaponCategories[0].Item2[cursors[0].index].type != zeroWeaponCategories[1].Item2[cursors[1].index].type)
		{
			return zeroWeaponCategories[2].Item2[cursors[2].index].type == zeroWeaponCategories[3].Item2[cursors[3].index].type;
		}
		return true;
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
		Helpers.drawTextStd("Zero Loadout", 149f, 12f, Alignment.Center, outline: true, 48u);
		int startY = 50;
		int startX = 30;
		_ = 120;
		int wepH = 15;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH - 2);
		for (int i = 0; i < 5; i++)
		{
			float yPos = startY - 6 + i * wepH;
			Helpers.drawTextStd(zeroWeaponCategories[i].Item1 + ": ", 40f, yPos, Alignment.Left, outline: true, 24u, Color.White);
			Helpers.drawTextStd(zeroWeaponCategories[i].Item2[cursors[i].index].displayName, 150f, yPos, Alignment.Left, outline: true, 24u, Color.White);
		}
		float hyperModeYPos = startY - 6 + wepH * 5;
		Helpers.drawTextStd("Hyper Mode:", 40f, hyperModeYPos, Alignment.Left, outline: true, 24u, Color.White);
		Helpers.drawTextStd((cursors[5].index == 0) ? "Black Zero" : "Awakened Zero", 150f, hyperModeYPos, Alignment.Left, outline: true, 24u, Color.White);
		int wsy = 150;
		DrawWrappers.DrawRect(25f, wsy, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
		if (selCursorIndex < 5)
		{
			Weapon wep = zeroWeaponCategories[selCursorIndex].Item2[cursors[selCursorIndex].index];
			string[] description = wep.description;
			if (description != null && description.Length == 1)
			{
				Helpers.drawTextStd(wep.description[0], 40f, wsy + 12, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			else
			{
				string[] description2 = wep.description;
				if (description2 != null && description2.Length != 0)
				{
					Helpers.drawTextStd(wep.description[0], 40f, wsy + 7, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				}
			}
			string[] description3 = wep.description;
			if (description3 != null && description3.Length > 1)
			{
				Helpers.drawTextStd(wep.description[1], 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
		}
		else if (cursors[5].index == 0)
		{
			Helpers.drawTextStd("This hyper form increases speed and damage.", 40f, wsy + 7, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("Lasts 12 seconds.", 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		else if (cursors[5].index == 1)
		{
			Helpers.drawTextStd("This hyper form grants powerful ranged attacks.", 40f, wsy + 7, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("Lasts until scrap is depleted.", 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change Technique"), 149f, 200f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[Up/Down: Change Category]"), 149f, 205f, Alignment.Center, outline: true, 18u);
		string helpText = Helpers.controlText("[[Z]: Back, [X]: Confirm]");
		if (!inGame)
		{
			helpText = Helpers.controlText("[[Z]: Save and back]");
		}
		Helpers.drawTextStd(helpText, 149f, 210f, Alignment.Center, outline: true, 18u);
		if (!string.IsNullOrEmpty(error))
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd(error, 149f, top, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd(Helpers.controlText("Press [X] to continue"), 149f, 20f + top, Alignment.Center, outline: true, 24u);
		}
	}
}
