using SFML.Graphics;

namespace MMXOnline;

public class InGameMainMenu : IMainMenu
{
	public static Point selectArrowPos = new Point(0f, 0f);

	public Point optionPos1 = new Point(80f, 50f);

	public Point optionPos2 = new Point(80f, 70f);

	public Point optionPos3 = new Point(80f, 90f);

	public Point optionPos4 = new Point(80f, 110f);

	public Point optionPos5 = new Point(80f, 130f);

	public Point optionPos6 = new Point(80f, 150f);

	public Point optionPos7 = new Point(80f, 170f);

	public void update()
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPos.y -= 1f;
			if (selectArrowPos.y < 0f)
			{
				selectArrowPos.y = 6f;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPos.y += 1f;
			if (selectArrowPos.y > 6f)
			{
				selectArrowPos.y = 0f;
			}
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectArrowPos.y == 0f)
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
			else if (selectArrowPos.y == 1f)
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
			else if (selectArrowPos.y == 2f)
			{
				if (!isSelCharDisabled())
				{
					Menu.change(new SelectCharacterMenu(this, Global.level.is1v1(), Global.serverClient == null, isInGame: true, isInGameEndSelect: false, Global.level.gameMode.isTeamMode, Global.isHost, delegate
					{
						Menu.exit();
					}));
				}
			}
			else if (selectArrowPos.y == 3f)
			{
				if (!isMatchOptionsDisabled())
				{
					Menu.change(new MatchOptionsMenu(this));
				}
			}
			else if (selectArrowPos.y == 4f)
			{
				Menu.change(new PreControlMenu(this, inGame: true));
			}
			else if (selectArrowPos.y == 5f)
			{
				Menu.change(new PreOptionsMenu(this, inGame: true));
			}
			else if (selectArrowPos.y == 6f)
			{
				Menu.change(new ConfirmLeaveMenu(this, "Are you sure you want to leave?", delegate
				{
					Global._quickStart = false;
					Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.LeftManually, null, null, null);
				}));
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
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		Helpers.drawTextStd("Menu", 149f, 20f, Alignment.Center, outline: true, 54u);
		Global.sprites["cursor"].drawToHUD(0, 70f + selectArrowPos.x, optionPos1.y + 6f + selectArrowPos.y * 20f);
		Helpers.drawTextStd("Edit Loadout", optionPos1.x, optionPos1.y, Alignment.Left, outline: true, 36u, (!isSelWepDisabled()) ? Color.White : Helpers.Gray);
		Helpers.drawTextStd("Upgrade Menu", optionPos2.x, optionPos2.y, Alignment.Left, outline: true, 36u, (!isSelArmorDisabled()) ? Color.White : Helpers.Gray);
		Helpers.drawTextStd("Switch Character", optionPos3.x, optionPos3.y, Alignment.Left, outline: true, 36u, (!isSelCharDisabled()) ? Color.White : Helpers.Gray);
		Helpers.drawTextStd("Match Options", optionPos4.x, optionPos4.y, Alignment.Left, outline: true, 36u, (!isMatchOptionsDisabled()) ? Color.White : Helpers.Gray);
		Helpers.drawTextStd("Controls", optionPos5.x, optionPos5.y);
		Helpers.drawTextStd("Settings", optionPos6.x, optionPos6.y);
		Helpers.drawTextStd("Leave Match", optionPos7.x, optionPos7.y);
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, [ESC]: Cancel]"), Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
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
