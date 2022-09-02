using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class SelectSigmaWeaponMenu : IMainMenu
{
	public bool inGame;

	public List<SigmaWeaponCursor> cursors;

	public int selCursorIndex;

	public List<Point> weaponPositions = new List<Point>();

	public string error = "";

	public int maxRows = 1;

	public int maxCols = 9;

	public IMainMenu prevMenu;

	public SelectSigmaWeaponMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		for (int i = 0; i < 9; i++)
		{
			weaponPositions.Add(new Point(80f, 42 + i * 18));
		}
		this.inGame = inGame;
		cursors = new List<SigmaWeaponCursor>();
		cursors.Add(new SigmaWeaponCursor(Options.main.sigmaLoadout.maverick1));
		cursors.Add(new SigmaWeaponCursor(Options.main.sigmaLoadout.maverick2));
		cursors.Add(new SigmaWeaponCursor(Options.main.sigmaLoadout.commandMode));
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
		if (selCursorIndex < 2)
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				cursors[selCursorIndex].index--;
				if (cursors[selCursorIndex].index == -1)
				{
					cursors[selCursorIndex].index = 0;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				cursors[selCursorIndex].index++;
				if (cursors[selCursorIndex].index == 9)
				{
					cursors[selCursorIndex].index = 8;
				}
			}
		}
		else if (selCursorIndex == 2)
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				cursors[2].index--;
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				cursors[2].index++;
			}
			cursors[2].index = Helpers.clamp(cursors[2].index, 0, 3);
		}
		if (Global.input.isPressedMenu("menuup"))
		{
			selCursorIndex--;
			if (selCursorIndex < 0)
			{
				selCursorIndex = 1;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selCursorIndex++;
			if (selCursorIndex > 2)
			{
				selCursorIndex = 0;
			}
		}
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (cursors[0].index == cursors[1].index)
			{
				error = "Cannot select same maverick more than once!";
				return;
			}
			if (cursors[0].index != Options.main.sigmaLoadout.maverick1 || cursors[1].index != Options.main.sigmaLoadout.maverick2 || cursors[2].index != Options.main.sigmaLoadout.commandMode)
			{
				Options.main.sigmaLoadout.maverick1 = cursors[0].index;
				Options.main.sigmaLoadout.maverick2 = cursors[1].index;
				Options.main.sigmaLoadout.commandMode = cursors[2].index;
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
		Helpers.drawTextStd("Sigma Loadout", 149f, 12f, Alignment.Center, outline: true, 54u);
		int startY = 50;
		int startX = 30;
		int startX2 = 120;
		int wepW = 18;
		int wepH = 20;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH);
		for (int i = 0; i < 3; i++)
		{
			float yPos = startY - 4 + i * wepH;
			if (i == 2)
			{
				Helpers.drawTextStd("Command Mode: ", 40f, yPos, Alignment.Left, outline: true, 24u, Color.White);
				string commandModeStr = "Summoner";
				if (cursors[2].index == 1)
				{
					commandModeStr = "Puppeteer";
				}
				if (cursors[2].index == 2)
				{
					commandModeStr = "Striker";
				}
				if (cursors[2].index == 3)
				{
					commandModeStr = "Tag Team";
				}
				Helpers.drawTextStd(commandModeStr, startX2 + 8, yPos, Alignment.Left, outline: true, 24u, Color.White);
				break;
			}
			Helpers.drawTextStd("Maverick " + (i + 1), 40f, yPos, Alignment.Left, outline: true, 24u);
			for (int l = 0; l < cursors[i].numWeapons(); l++)
			{
				int jIndex = l + cursors[i].startOffset();
				Global.sprites["hud_weapon_icon"].drawToHUD(66 + jIndex, startX2 + l * wepW, startY + i * wepH);
				if (cursors[i].index == jIndex)
				{
					DrawWrappers.DrawRectWH(startX2 + l * wepW - 8, startY + i * wepH - 8, 16f, 16f, filled: false, Color.Green, 1, 1000000L, isWorldPos: false);
				}
			}
		}
		int wsy = 135;
		if (selCursorIndex < 2)
		{
			int wi = cursors[selCursorIndex].index;
			int[] strongAgainstIndices = getStrongAgainstFrameIndices(wi);
			int[] weakAgainstIndices = getWeakAgainstFrameIndices(wi);
			Helpers.drawTextStd(getMaverickName(wi), Global.halfScreenW, wsy - 25, Alignment.Center);
			DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Strong against: ", 200f, wsy, Alignment.Right, outline: true, 30u, null, null, Text.Styles.Italic);
			for (int j = 0; j < strongAgainstIndices.Length; j++)
			{
				if (strongAgainstIndices[j] != 0)
				{
					Global.sprites["hud_weapon_icon"].drawToHUD(strongAgainstIndices[j], 210 + j * 18, wsy + 5);
				}
			}
			Helpers.drawTextStd("Weak against: ", 200f, wsy + 15, Alignment.Right, outline: true, 30u, null, null, Text.Styles.Italic);
			for (int k = 0; k < weakAgainstIndices.Length; k++)
			{
				if (weakAgainstIndices[k] != 0)
				{
					Global.sprites["hud_weapon_icon"].drawToHUD(weakAgainstIndices[k], 210 + k * 18, wsy + 20);
				}
			}
		}
		else
		{
			if (cursors[2].index == 0)
			{
				DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
				Helpers.drawTextStd("Once purchased, Mavericks will attack on their own.", 40f, wsy + 5, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks cost 3 scrap in this mode.", 40f, wsy + 15, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[2].index == 1)
			{
				DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
				Helpers.drawTextStd("Once purchased, Mavericks can be controlled directly.", 40f, wsy + 5, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks cost 3 scrap in this mode.", 40f, wsy + 15, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[2].index == 2)
			{
				DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
				Helpers.drawTextStd("Mavericks will come in, do one attack, then leave.", 40f, wsy + 5, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks don't cost scrap in this mode.", 40f, wsy + 15, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[2].index == 3)
			{
				DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
				Helpers.drawTextStd("Once purchased, the Maverick will swap out with Sigma.", 40f, wsy + 5, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks cost 3 scrap in this mode.", 40f, wsy + 15, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change Weapon"), 149f, 200f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[Up/Down: Change Slot]"), 149f, 205f, Alignment.Center, outline: true, 18u);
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

	private string getMaverickName(int wi)
	{
		return wi switch
		{
			0 => "Chill Penguin", 
			1 => "Spark Mandrill", 
			2 => "Armored Armadillo", 
			3 => "Launch Octopus", 
			4 => "Boomer Kuwanger", 
			5 => "Sting Chameleon", 
			6 => "Storm Eagle", 
			7 => "Flame Mammoth", 
			8 => "Velguarder", 
			_ => "", 
		};
	}

	private int[] getWeakAgainstFrameIndices(int wi)
	{
		return wi switch
		{
			0 => new int[2]
			{
				new FlameMammothWeapon(null).weaponSlotIndex,
				new FireWave().weaponSlotIndex
			}, 
			1 => new int[2]
			{
				new ChillPenguinWeapon(null).weaponSlotIndex,
				new ShotgunIce().weaponSlotIndex
			}, 
			2 => new int[2]
			{
				new SparkMandrillWeapon(null).weaponSlotIndex,
				new ElectricSpark().weaponSlotIndex
			}, 
			3 => new int[2]
			{
				new ArmoredArmadilloWeapon(null).weaponSlotIndex,
				new RollingShield().weaponSlotIndex
			}, 
			4 => new int[2]
			{
				new LaunchOctopusWeapon(null).weaponSlotIndex,
				new Torpedo().weaponSlotIndex
			}, 
			5 => new int[2]
			{
				new BoomerKuwangerWeapon(null).weaponSlotIndex,
				new Boomerang().weaponSlotIndex
			}, 
			6 => new int[2]
			{
				new StingChameleonWeapon(null).weaponSlotIndex,
				new Sting().weaponSlotIndex
			}, 
			7 => new int[2]
			{
				new StormEagleWeapon(null).weaponSlotIndex,
				new Tornado().weaponSlotIndex
			}, 
			8 => new int[2]
			{
				new ChillPenguinWeapon(null).weaponSlotIndex,
				new ShotgunIce().weaponSlotIndex
			}, 
			_ => new int[1], 
		};
	}

	private int[] getStrongAgainstFrameIndices(int wi)
	{
		return wi switch
		{
			0 => new int[2]
			{
				new SparkMandrillWeapon(null).weaponSlotIndex,
				new ElectricSpark().weaponSlotIndex
			}, 
			1 => new int[2]
			{
				new ArmoredArmadilloWeapon(null).weaponSlotIndex,
				new RollingShield().weaponSlotIndex
			}, 
			2 => new int[2]
			{
				new LaunchOctopusWeapon(null).weaponSlotIndex,
				new Torpedo().weaponSlotIndex
			}, 
			3 => new int[2]
			{
				new BoomerKuwangerWeapon(null).weaponSlotIndex,
				new Boomerang().weaponSlotIndex
			}, 
			4 => new int[2]
			{
				new StingChameleonWeapon(null).weaponSlotIndex,
				new Sting().weaponSlotIndex
			}, 
			5 => new int[2]
			{
				new StormEagleWeapon(null).weaponSlotIndex,
				new Tornado().weaponSlotIndex
			}, 
			6 => new int[2]
			{
				new FlameMammothWeapon(null).weaponSlotIndex,
				new FireWave().weaponSlotIndex
			}, 
			7 => new int[2]
			{
				new ChillPenguinWeapon(null).weaponSlotIndex,
				new ShotgunIce().weaponSlotIndex
			}, 
			_ => new int[1], 
		};
	}
}
