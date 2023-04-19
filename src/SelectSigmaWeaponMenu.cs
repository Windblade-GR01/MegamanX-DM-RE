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
		cursors.Add(new SigmaWeaponCursor(Options.main.sigmaLoadout.sigmaForm));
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
					cursors[selCursorIndex].index = 26;
				}
				else if (cursors[selCursorIndex].index == 8)
				{
					cursors[selCursorIndex].index = 8;
				}
				else if (cursors[selCursorIndex].index == 17)
				{
					cursors[selCursorIndex].index = 17;
				}
				Global.playSound("menuX2");
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				cursors[selCursorIndex].index++;
				if (cursors[selCursorIndex].index == 9)
				{
					cursors[selCursorIndex].index = 9;
				}
				else if (cursors[selCursorIndex].index == 18)
				{
					cursors[selCursorIndex].index = 18;
				}
				else if (cursors[selCursorIndex].index == 27)
				{
					cursors[selCursorIndex].index = 0;
				}
				Global.playSound("menuX2");
			}
			if (Global.input.isPressedMenu("weaponleft"))
			{
				cursors[selCursorIndex].cycleLeft();
			}
			else if (Global.input.isPressedMenu("weaponright"))
			{
				cursors[selCursorIndex].cycleRight();
			}
		}
		else if (selCursorIndex == 2)
		{
			Helpers.menuLeftRightInc(ref cursors[2].index, 0, 2, wrap: false, playSound: true);
		}
		else if (selCursorIndex == 3)
		{
			Helpers.menuLeftRightInc(ref cursors[3].index, 0, 3, wrap: false, playSound: true);
		}
		Helpers.menuUpDown(ref selCursorIndex, 0, 3);
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (cursors[0].index == cursors[1].index)
			{
				error = "Cannot select same maverick more than once!";
				return;
			}
			if (cursors[0].index != Options.main.sigmaLoadout.maverick1 || cursors[1].index != Options.main.sigmaLoadout.maverick2 || cursors[2].index != Options.main.sigmaLoadout.sigmaForm || cursors[3].index != Options.main.sigmaLoadout.commandMode)
			{
				Options.main.sigmaLoadout.maverick1 = cursors[0].index;
				Options.main.sigmaLoadout.maverick2 = cursors[1].index;
				Options.main.sigmaLoadout.sigmaForm = cursors[2].index;
				Options.main.sigmaLoadout.commandMode = cursors[3].index;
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
		Helpers.drawTextStd(TCat.Title, "Sigma Loadout", 149f, 12f, Alignment.Center, outline: true, 48u);
		Color outlineColor = (inGame ? Color.White : Helpers.LoadoutBorderColor);
		float botOffY = ((!inGame) ? (-2) : 0);
		int startY = 50;
		int startX = 30;
		int startX2 = 120;
		int wepW = 18;
		int wepH = 20;
		float rightArrowPos = 278f;
		float leftArrowPos = startX2 - 12;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH);
		for (int i = 0; i < 4; i++)
		{
			float yPos = startY - 4 + i * wepH;
			bool selected;
			switch (i)
			{
			case 2:
			{
				Color? color3 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, "Sigma Form: ", 40f, yPos, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				string form = "Commander Sigma (X1)";
				if (cursors[i].index == 1)
				{
					form = "Neo Sigma (X2)";
				}
				if (cursors[i].index == 2)
				{
					form = "Doppler Sigma (X3)";
				}
				string textStr2 = form;
				float x2 = startX2 - 6;
				Color? color4 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, textStr2, x2, yPos, Alignment.Left, outline: true, 24u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				continue;
			}
			case 3:
			{
				Color? color = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, "Command Mode: ", 40f, yPos, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				string commandModeStr = "Summoner";
				if (cursors[i].index == 1)
				{
					commandModeStr = "Puppeteer";
				}
				if (cursors[i].index == 2)
				{
					commandModeStr = "Striker";
				}
				if (cursors[i].index == 3)
				{
					commandModeStr = "Tag Team";
				}
				string textStr = commandModeStr;
				float x = startX2 + 8;
				Color? color2 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, textStr, x, yPos, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				continue;
			}
			}
			string textStr3 = "Maverick " + (i + 1);
			selected = selCursorIndex == i;
			Helpers.drawTextStd(TCat.Option, textStr3, 40f, yPos, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			if (Global.frameCount % 60 < 30)
			{
				float y = yPos - 2f;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, ">", rightArrowPos, y, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				float y2 = yPos - 2f;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, "<", leftArrowPos, y2, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			for (int l = 0; l < cursors[i].numWeapons(); l++)
			{
				int jIndex = l + cursors[i].startOffset();
				Global.sprites["hud_weapon_icon"].drawToHUD(66 + jIndex, startX2 + l * wepW, startY + i * wepH);
				if (cursors[i].index == jIndex)
				{
					DrawWrappers.DrawRectWH(startX2 + l * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: false, Helpers.DarkGreen, 1, 1000000L, isWorldPos: false);
				}
				else
				{
					DrawWrappers.DrawRectWH(startX2 + l * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: true, Helpers.FadedIconColor, 1, 1000000L, isWorldPos: false);
				}
			}
		}
		int wsy = 160;
		if (selCursorIndex < 2)
		{
			wsy = 150;
			int wi = cursors[selCursorIndex].index;
			int[] strongAgainstIndices = getStrongAgainstFrameIndices(wi);
			int[] weakAgainstIndices = getWeakAgainstFrameIndices(wi);
			DrawWrappers.DrawRect(25f, wsy - 22, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
			Helpers.drawTextStd(TCat.Title, getMaverickName(wi), startX + 56, wsy - 17);
			Helpers.drawTextStd("Strong against: ", 199f, wsy, Alignment.Right, outline: true, 30u, null, null, Text.Styles.Italic);
			Global.sprites["hud_maverick"].drawToHUD(wi, startX - 1, wsy - 18);
			for (int j = 0; j < strongAgainstIndices.Length; j++)
			{
				if (strongAgainstIndices[j] != 0)
				{
					Global.sprites["hud_weapon_icon"].drawToHUD(strongAgainstIndices[j], 210 + j * 18, wsy + 5);
				}
			}
			Helpers.drawTextStd("Weak against: ", 185f, wsy + 15, Alignment.Right, outline: true, 30u, null, null, Text.Styles.Italic);
			for (int k = 0; k < weakAgainstIndices.Length; k++)
			{
				if (weakAgainstIndices[k] != 0)
				{
					Global.sprites["hud_weapon_icon"].drawToHUD(weakAgainstIndices[k], 210 + k * 18, wsy + 20);
				}
			}
		}
		else if (selCursorIndex == 2)
		{
			DrawWrappers.DrawRect(25f, wsy - 5 - 17, 268f, wsy + 30 - 17, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
			if (cursors[2].index == 0)
			{
				Helpers.drawTextStd("Balanced in melee/range and offense/defense.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Hyper Mode: Wolf Sigma", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[2].index == 1)
			{
				Helpers.drawTextStd("Highly offensive with short range.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Hyper Mode: Viral Sigma", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[2].index == 2)
			{
				Helpers.drawTextStd("Highly defensive with ranged attacks.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Hyper Mode: Kaiser Sigma", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
		}
		else if (selCursorIndex == 3)
		{
			DrawWrappers.DrawRect(25f, wsy - 5 - 17, 268f, wsy + 30 - 17, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
			if (cursors[3].index == 0)
			{
				Helpers.drawTextStd("Once purchased, Mavericks will attack on their own.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks cost 3 scrap in this mode.", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[3].index == 1)
			{
				Helpers.drawTextStd("Once purchased, Mavericks can be controlled directly.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks cost 3 scrap in this mode.", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[3].index == 2)
			{
				Helpers.drawTextStd("Mavericks will come in, do one attack, then leave.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks don't cost scrap in this mode.", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
			if (cursors[3].index == 3)
			{
				Helpers.drawTextStd("Once purchased, the Maverick will swap out with Sigma.", 40f, wsy + 5 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mavericks cost 5 scrap in this mode.", 40f, wsy + 15 - 17, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			}
		}
		Helpers.drawTextStd(Helpers.menuControlText("Left/Right: Change Weapon/Mode"), 149f, 200f + botOffY, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.menuControlText("Up/Down: Change Slot"), 149f, 205f + botOffY, Alignment.Center, outline: true, 18u);
		string helpText = Helpers.menuControlText("[Z]: Back, [X]: Confirm");
		if (!inGame)
		{
			helpText = Helpers.menuControlText("[Z]: Save and back");
		}
		Helpers.drawTextStd(helpText, 149f, 210f + botOffY, Alignment.Center, outline: true, 18u);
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
			9 => "Wire Sponge", 
			10 => "Wheel Gator", 
			11 => "Bubble Crab", 
			12 => "Flame Stag", 
			13 => "Morph Moth", 
			14 => "Magna Centipede", 
			15 => "Crystal Snail", 
			16 => "Overdrive Ostrich", 
			17 => "Fake Zero", 
			18 => "Blizzard Buffalo", 
			19 => "Toxic Seahorse", 
			20 => "Tunnel Rhino", 
			21 => "Volt Catfish", 
			22 => "Crush Crawfish", 
			23 => "Neon Tiger", 
			24 => "Gravity Beetle", 
			25 => "Blast Hornet", 
			26 => "Dr. Doppler", 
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
			9 => new int[2]
			{
				new OverdriveOstrichWeapon(null).weaponSlotIndex,
				new SonicSlicer().weaponSlotIndex
			}, 
			10 => new int[2]
			{
				new WireSpongeWeapon(null).weaponSlotIndex,
				new StrikeChain().weaponSlotIndex
			}, 
			11 => new int[2]
			{
				new WheelGatorWeapon(null).weaponSlotIndex,
				new SpinWheel().weaponSlotIndex
			}, 
			12 => new int[2]
			{
				new BubbleCrabWeapon(null).weaponSlotIndex,
				new BubbleSplash().weaponSlotIndex
			}, 
			13 => new int[2]
			{
				new FlameStagWeapon(null).weaponSlotIndex,
				new SpeedBurner(null).weaponSlotIndex
			}, 
			14 => new int[2]
			{
				new MorphMothWeapon(null).weaponSlotIndex,
				new SilkShot().weaponSlotIndex
			}, 
			15 => new int[2]
			{
				new MagnaCentipedeWeapon(null).weaponSlotIndex,
				new MagnetMine().weaponSlotIndex
			}, 
			16 => new int[2]
			{
				new CrystalSnailWeapon(null).weaponSlotIndex,
				new CrystalHunter().weaponSlotIndex
			}, 
			17 => new int[2]
			{
				new FlameStagWeapon(null).weaponSlotIndex,
				new SpeedBurner(null).weaponSlotIndex
			}, 
			18 => new int[2]
			{
				new BlastHornetWeapon(null).weaponSlotIndex,
				new ParasiticBomb().weaponSlotIndex
			}, 
			19 => new int[2]
			{
				new BlizzardBuffaloWeapon(null).weaponSlotIndex,
				new FrostShield().weaponSlotIndex
			}, 
			20 => new int[2]
			{
				new ToxicSeahorseWeapon(null).weaponSlotIndex,
				new AcidBurst().weaponSlotIndex
			}, 
			21 => new int[2]
			{
				new TunnelRhinoWeapon(null).weaponSlotIndex,
				new TunnelFang().weaponSlotIndex
			}, 
			22 => new int[2]
			{
				new VoltCatfishWeapon(null).weaponSlotIndex,
				new TriadThunder().weaponSlotIndex
			}, 
			23 => new int[2]
			{
				new CrushCrawfishWeapon(null).weaponSlotIndex,
				new SpinningBlade().weaponSlotIndex
			}, 
			24 => new int[2]
			{
				new NeonTigerWeapon(null).weaponSlotIndex,
				new RaySplasher().weaponSlotIndex
			}, 
			25 => new int[2]
			{
				new GravityBeetleWeapon(null).weaponSlotIndex,
				new GravityWell().weaponSlotIndex
			}, 
			26 => new int[2]
			{
				new ToxicSeahorseWeapon(null).weaponSlotIndex,
				new AcidBurst().weaponSlotIndex
			}, 
			_ => new int[1], 
		};
	}

	private int[] getStrongAgainstFrameIndices(int wi)
	{
		return wi switch
		{
			0 => new int[3]
			{
				new SparkMandrillWeapon(null).weaponSlotIndex,
				new ElectricSpark().weaponSlotIndex,
				new VelguarderWeapon(null).weaponSlotIndex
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
			9 => new int[2]
			{
				new WheelGatorWeapon(null).weaponSlotIndex,
				new SpinWheel().weaponSlotIndex
			}, 
			10 => new int[2]
			{
				new BubbleCrabWeapon(null).weaponSlotIndex,
				new BubbleSplash().weaponSlotIndex
			}, 
			11 => new int[2]
			{
				new FlameStagWeapon(null).weaponSlotIndex,
				new SpeedBurner(null).weaponSlotIndex
			}, 
			12 => new int[3]
			{
				new MorphMothWeapon(null).weaponSlotIndex,
				new SilkShot().weaponSlotIndex,
				new FakeZeroWeapon(null).weaponSlotIndex
			}, 
			13 => new int[2]
			{
				new MagnaCentipedeWeapon(null).weaponSlotIndex,
				new MagnetMine().weaponSlotIndex
			}, 
			14 => new int[2]
			{
				new CrystalSnailWeapon(null).weaponSlotIndex,
				new CrystalHunter().weaponSlotIndex
			}, 
			15 => new int[2]
			{
				new OverdriveOstrichWeapon(null).weaponSlotIndex,
				new SonicSlicer().weaponSlotIndex
			}, 
			16 => new int[2]
			{
				new WireSpongeWeapon(null).weaponSlotIndex,
				new StrikeChain().weaponSlotIndex
			}, 
			18 => new int[2]
			{
				new ToxicSeahorseWeapon(null).weaponSlotIndex,
				new AcidBurst().weaponSlotIndex
			}, 
			19 => new int[3]
			{
				new TunnelRhinoWeapon(null).weaponSlotIndex,
				new TunnelFang().weaponSlotIndex,
				new DrDopplerWeapon(null).weaponSlotIndex
			}, 
			20 => new int[2]
			{
				new VoltCatfishWeapon(null).weaponSlotIndex,
				new TriadThunder().weaponSlotIndex
			}, 
			21 => new int[2]
			{
				new CrushCrawfishWeapon(null).weaponSlotIndex,
				new SpinningBlade().weaponSlotIndex
			}, 
			22 => new int[2]
			{
				new NeonTigerWeapon(null).weaponSlotIndex,
				new RaySplasher().weaponSlotIndex
			}, 
			23 => new int[2]
			{
				new GravityBeetleWeapon(null).weaponSlotIndex,
				new GravityWell().weaponSlotIndex
			}, 
			24 => new int[2]
			{
				new BlastHornetWeapon(null).weaponSlotIndex,
				new ParasiticBomb().weaponSlotIndex
			}, 
			25 => new int[2]
			{
				new BlizzardBuffaloWeapon(null).weaponSlotIndex,
				new FrostShield().weaponSlotIndex
			}, 
			_ => new int[1], 
		};
	}
}
