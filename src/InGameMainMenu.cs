using SFML.Graphics;

namespace MMXOnline;

public class InGameMainMenu : IMainMenu
{
	public static int selectY;

	public Point optionPos1 = new Point(80f, 50f);

	public Point optionPos2 = new Point(80f, 70f);

	public Point optionPos3 = new Point(80f, 90f);

	public Point optionPos4 = new Point(80f, 110f);

	public Point optionPos5 = new Point(80f, 130f);

	public Point optionPos6 = new Point(80f, 150f);

	public Point optionPos7 = new Point(80f, 170f);

	public const float startX = 92f;

	public void update()
	{
		Helpers.menuUpDown(ref selectY, 0, 6);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectY == 0)
			{
				if (!isSelWepDisabled())
				{
					if (Global.level.mainPlayer.newCharNum == 4)
					{
						Menu.change(new SelectSigmaWeaponMenu(this, inGame: true));
					}
					else if (Global.level.mainPlayer.newCharNum == 3)
					{
						Menu.change(new SelectAxlWeaponMenu(this, inGame: true));
					}
					else if (Global.level.mainPlayer.newCharNum == 2)
					{
						Menu.change(new SelectVileWeaponMenu(this, inGame: true));
					}
					else if (Global.level.mainPlayer.newCharNum == 1)
					{
						Menu.change(new SelectZeroWeaponMenu(this, inGame: true));
					}
					else
					{
						Menu.change(new SelectWeaponMenu(this, inGame: true));
					}
				}
			}
			else if (selectY == 1)
			{
				if (isSelArmorDisabled())
				{
					return;
				}
				if (Global.level.mainPlayer.newCharNum == 0 || Global.level.mainPlayer.newCharNum == 2)
				{
					if (UpgradeMenu.onUpgradeMenu)
					{
						Menu.change(new UpgradeMenu(this));
					}
					else if (Global.level.mainPlayer.newCharNum == 0)
					{
						if (!Global.level.mainPlayer.canUpgradeXArmor())
						{
							UpgradeMenu.onUpgradeMenu = true;
							Menu.change(new UpgradeMenu(this));
						}
						else
						{
							Menu.change(new UpgradeArmorMenu(this));
						}
					}
					else if (Global.level.mainPlayer.newCharNum == 2)
					{
						Menu.change(new SelectVileArmorMenu(this));
					}
				}
				else
				{
					Menu.change(new UpgradeMenu(this));
				}
			}
			else if (selectY == 2)
			{
				if (!isSelCharDisabled())
				{
					Menu.change(new SelectCharacterMenu(this, Global.level.is1v1(), Global.serverClient == null, isInGame: true, isInGameEndSelect: false, Global.level.gameMode.isTeamMode, Global.isHost, delegate
					{
						Menu.exit();
					}));
				}
			}
			else if (selectY == 3)
			{
				if (!isMatchOptionsDisabled())
				{
					Menu.change(new MatchOptionsMenu(this));
				}
			}
			else if (selectY == 4)
			{
				Menu.change(new PreControlMenu(this, inGame: true));
			}
			else if (selectY == 5)
			{
				Menu.change(new PreOptionsMenu(this, inGame: true));
			}
			else if (selectY == 6)
			{
				Menu.change(new ConfirmLeaveMenu(this, "Are you sure you want to leave?", delegate
				{
					Global._quickStart = false;
					Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.LeftManually, null, null);
				},
				true
				));
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.exit();
		}
	}

	public bool isSelWepDisabled()
	{
		return Global.level.is1v1();
	}

	public bool isSelArmorDisabled()
	{
		if (Global.level.is1v1())
		{
			return true;
		}
		return false;
	}

	public bool isSelCharDisabled()
	{
		if (Global.level.isElimination())
		{
			return true;
		}
		Server server = Global.level.server;
		if (server != null && server.customMatchSettings?.redSameCharNum > -1 && Global.level.gameMode.isTeamMode && Global.level.mainPlayer.alliance == 1)
		{
			return true;
		}
		Server server2 = Global.level.server;
		if (server2 != null && server2.customMatchSettings?.sameCharNum > -1 && (!Global.level.gameMode.isTeamMode || Global.level.mainPlayer.alliance == 0))
		{
			return true;
		}
		return false;
	}

	public bool isMatchOptionsDisabled()
	{
		return false;
	}

	public void render()
	{
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		Helpers.drawTextStd(TCat.Title, "Menu", 149f, 20f, Alignment.Center, outline: true, 48u);
		Global.sprites["cursor"].drawToHUD(0, 82f, optionPos1.y + 6f + (float)(selectY * 20));
		float y = optionPos1.y;
		Color? color = ((!isSelWepDisabled()) ? Color.White : Helpers.Gray);
		bool selected = selectY == 0;
		Helpers.drawTextStd(TCat.Option, "Edit Loadout", 92f, y, Alignment.Left, outline: true, 36u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y2 = optionPos2.y;
		Color? color2 = ((!isSelArmorDisabled()) ? Color.White : Helpers.Gray);
		selected = selectY == 1;
		Helpers.drawTextStd(TCat.Option, "Upgrade Menu", 92f, y2, Alignment.Left, outline: true, 36u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y3 = optionPos3.y;
		Color? color3 = ((!isSelCharDisabled()) ? Color.White : Helpers.Gray);
		selected = selectY == 2;
		Helpers.drawTextStd(TCat.Option, "Switch Character", 92f, y3, Alignment.Left, outline: true, 36u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y4 = optionPos4.y;
		Color? color4 = ((!isMatchOptionsDisabled()) ? Color.White : Helpers.Gray);
		selected = selectY == 3;
		Helpers.drawTextStd(TCat.Option, "Match Options", 92f, y4, Alignment.Left, outline: true, 36u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y5 = optionPos5.y;
		selected = selectY == 4;
		Helpers.drawTextStd(TCat.Option, "Controls", 92f, y5, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y6 = optionPos6.y;
		selected = selectY == 5;
		Helpers.drawTextStd(TCat.Option, "Settings", 92f, y6, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y7 = optionPos7.y;
		selected = selectY == 6;
		Helpers.drawTextStd(TCat.Option, "Leave Match", 92f, y7, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Choose, [ESC]: Cancel", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}

	public bool isNonDisguisedX()
	{
		if (Global.level.mainPlayer.isDead || !Global.level.mainPlayer.isX || Global.level.mainPlayer.isDisguisedAxl)
		{
			if (Global.level.mainPlayer.isDead)
			{
				return Global.level.mainPlayer.newCharNum == 0;
			}
			return false;
		}
		return true;
	}

	public bool isNonDisguisedAxl()
	{
		if (Global.level.mainPlayer.isDead || !Global.level.mainPlayer.isAxl || Global.level.mainPlayer.isDisguisedAxl)
		{
			if (Global.level.mainPlayer.isDead)
			{
				return Global.level.mainPlayer.newCharNum == 3;
			}
			return false;
		}
		return true;
	}

	public bool isNonDisguisedVile()
	{
		if (Global.level.mainPlayer.isDead || !Global.level.mainPlayer.isVile || Global.level.mainPlayer.isDisguisedAxl)
		{
			if (Global.level.mainPlayer.isDead)
			{
				return Global.level.mainPlayer.newCharNum == 2;
			}
			return false;
		}
		return true;
	}
}
