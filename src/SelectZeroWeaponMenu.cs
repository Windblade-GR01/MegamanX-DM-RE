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

	public static List<Weapon> meleeWeapons = new List<Weapon>
	{
		new ZSaber(null),
		new KKnuckleWeapon(null),
		new ZeroBuster()
	};

	public static List<Weapon> groundSpecialWeapons = new List<Weapon>
	{
		new RaijingekiWeapon(null),
		new SuiretsusenWeapon(null),
		new TBreakerWeapon(null)
	};

	public static List<Weapon> airSpecialWeapons = new List<Weapon>
	{
		new KuuenbuWeapon(null),
		new FSplasherWeapon(null),
		new HyorogaWeapon(null)
	};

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
		Tuple.Create("Ground Atk", meleeWeapons),
		Tuple.Create("Ground Spc", groundSpecialWeapons),
		Tuple.Create("Air Spc", airSpecialWeapons),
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
		cursors.Add(new WeaponCursor(zeroWeaponCategories[0].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.melee)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[1].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.groundSpecial)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[2].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.airSpecial)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[3].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.uppercutS)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[4].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.uppercutA)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[5].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.downThrustS)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[6].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.downThrustA)));
		cursors.Add(new WeaponCursor(zeroWeaponCategories[7].Item2.FindIndex((Weapon w) => w.type == Options.main.zeroLoadout.gigaAttack)));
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
		int maxCatCount = 3;
		if (selCursorIndex < 8)
		{
			maxCatCount = zeroWeaponCategories[selCursorIndex].Item2.Count;
		}
		if (!isIndexDisabled(selCursorIndex))
		{
			Helpers.menuLeftRightInc(ref cursors[selCursorIndex].index, 0, maxCatCount - 1, wrap: true, playSound: true);
		}
		Helpers.menuUpDown(ref selCursorIndex, 0, 8);
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (duplicateTechniques())
			{
				error = "Cannot select same technique in two slots!";
				return;
			}
			int[] oldArray = new int[9]
			{
				Options.main.zeroLoadout.uppercutS,
				Options.main.zeroLoadout.uppercutA,
				Options.main.zeroLoadout.downThrustS,
				Options.main.zeroLoadout.downThrustA,
				Options.main.zeroLoadout.gigaAttack,
				Options.main.zeroLoadout.hyperMode,
				Options.main.zeroLoadout.melee,
				Options.main.zeroLoadout.groundSpecial,
				Options.main.zeroLoadout.airSpecial
			};
			Options.main.zeroLoadout.melee = zeroWeaponCategories[0].Item2[cursors[0].index].type;
			Options.main.zeroLoadout.groundSpecial = zeroWeaponCategories[1].Item2[cursors[1].index].type;
			Options.main.zeroLoadout.airSpecial = zeroWeaponCategories[2].Item2[cursors[2].index].type;
			Options.main.zeroLoadout.uppercutS = zeroWeaponCategories[3].Item2[cursors[3].index].type;
			Options.main.zeroLoadout.uppercutA = zeroWeaponCategories[4].Item2[cursors[4].index].type;
			Options.main.zeroLoadout.downThrustS = zeroWeaponCategories[5].Item2[cursors[5].index].type;
			Options.main.zeroLoadout.downThrustA = zeroWeaponCategories[6].Item2[cursors[6].index].type;
			Options.main.zeroLoadout.gigaAttack = zeroWeaponCategories[7].Item2[cursors[7].index].type;
			Options.main.zeroLoadout.hyperMode = cursors[8].index;
			int[] newArray = new int[9]
			{
				Options.main.zeroLoadout.uppercutS,
				Options.main.zeroLoadout.uppercutA,
				Options.main.zeroLoadout.downThrustS,
				Options.main.zeroLoadout.downThrustA,
				Options.main.zeroLoadout.gigaAttack,
				Options.main.zeroLoadout.hyperMode,
				Options.main.zeroLoadout.melee,
				Options.main.zeroLoadout.groundSpecial,
				Options.main.zeroLoadout.airSpecial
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
		if (zeroWeaponCategories[3].Item2[cursors[3].index].type != zeroWeaponCategories[4].Item2[cursors[4].index].type)
		{
			return zeroWeaponCategories[5].Item2[cursors[5].index].type == zeroWeaponCategories[6].Item2[cursors[6].index].type;
		}
		return true;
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
		Helpers.drawTextStd(TCat.Title, "Zero Loadout", 149f, 12f, Alignment.Center, outline: true, 48u);
		Color outlineColor = (inGame ? Color.White : Helpers.LoadoutBorderColor);
		float botOffY = ((!inGame) ? (-2) : 0);
		int startY = 40;
		int startX = 30;
		int wepH = 15;
		float wepPosX = 155f;
		float wepTextX = 167f;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH - 2);
		Color color;
		float alpha;
		bool selected;
		for (int i = 0; i < 8; i++)
		{
			color = (isIndexDisabled(i) ? Helpers.Gray : Color.White);
			alpha = (isIndexDisabled(i) ? 0.5f : 1f);
			float yPos = startY - 6 + i * wepH;
			string textStr = zeroWeaponCategories[i].Item1 + ": ";
			Color? color2 = color;
			selected = selCursorIndex == i;
			Helpers.drawTextStd(TCat.Option, textStr, 40f, yPos, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			Weapon weapon = zeroWeaponCategories[i].Item2[cursors[i].index];
			string displayName = weapon.displayName;
			Color? color3 = color;
			selected = selCursorIndex == i;
			Helpers.drawTextStd(TCat.Option, displayName, wepTextX, yPos, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			Global.sprites["hud_killfeed_weapon"].drawToHUD(weapon.killFeedIndex, wepPosX, yPos + 3f, alpha);
		}
		color = (isIndexDisabled(8) ? Helpers.Gray : Color.White);
		alpha = (isIndexDisabled(8) ? 0.5f : 1f);
		float hyperModeYPos = startY - 6 + wepH * 8;
		Color? color4 = color;
		selected = selCursorIndex == 8;
		Helpers.drawTextStd(TCat.Option, "Hyper Mode:", 40f, hyperModeYPos, Alignment.Left, outline: true, 24u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		if (cursors[8].index == 0)
		{
			Color? color5 = color;
			selected = selCursorIndex == 8;
			Helpers.drawTextStd(TCat.Option, "Black Zero", wepTextX, hyperModeYPos, Alignment.Left, outline: true, 24u, color5, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			Global.sprites["hud_killfeed_weapon"].drawToHUD(122, wepPosX, hyperModeYPos + 3f, alpha);
		}
		else if (cursors[8].index == 1)
		{
			Color? color6 = color;
			selected = selCursorIndex == 8;
			Helpers.drawTextStd(TCat.Option, "Awakened Zero", wepTextX, hyperModeYPos, Alignment.Left, outline: true, 24u, color6, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			Global.sprites["hud_killfeed_weapon"].drawToHUD(87, wepPosX, hyperModeYPos + 3f, alpha);
		}
		else if (cursors[8].index == 2)
		{
			Color? color7 = color;
			selected = selCursorIndex == 8;
			Helpers.drawTextStd(TCat.Option, "Nightmare Zero", wepTextX, hyperModeYPos, Alignment.Left, outline: true, 24u, color7, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			Global.sprites["hud_killfeed_weapon"].drawToHUD(173, wepPosX, hyperModeYPos + 3f, alpha);
		}
		int wsy = 167;
		DrawWrappers.DrawRect(25f, wsy + 2, 268f, wsy + 28, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
		if (selCursorIndex < 8)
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
					Helpers.drawTextStd(wep.description[0], 40f, wsy + 8, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				}
			}
			string[] description3 = wep.description;
			if (description3 != null && description3.Length > 1)
			{
				Helpers.drawTextStd(wep.description[1], 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
		}
		else if (cursors[8].index == 0)
		{
			Helpers.drawTextStd("This hyper form increases speed and damage.", 40f, wsy + 8, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("Lasts 12 seconds.", 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		else if (cursors[8].index == 1)
		{
			Helpers.drawTextStd("This hyper form grants powerful ranged attacks.", 40f, wsy + 8, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("Lasts until scrap is depleted.", 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		else if (cursors[8].index == 2)
		{
			Helpers.drawTextStd("This hyper form infects and disrupts foes on each hit.", 40f, wsy + 8, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("Lasts until death.", 40f, wsy + 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change Technique", 149f, 200f + botOffY, Alignment.Center, outline: true, 18u);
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

	public bool isIndexDisabled(int index)
	{
		if (cursors[0].index == 1)
		{
			if (index >= 1)
			{
				return index < 7;
			}
			return false;
		}
		if (cursors[0].index == 2)
		{
			if (index >= 1)
			{
				return index < 9;
			}
			return false;
		}
		return false;
	}
}
