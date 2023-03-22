using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class AddBotMenu : IMainMenu
{
	public int selectArrowPosY;

	public IMainMenu previous;

	public static int botCharNum = -1;

	public static int botTeamNum = -1;

	public List<Point> optionPoses = new List<Point>
	{
		new Point(30f, 100f),
		new Point(30f, 120f)
	};

	public int ySep = 10;

	public AddBotMenu(IMainMenu mainMenu)
	{
		previous = mainMenu;
	}

	public void update()
	{
		Helpers.menuUpDown(ref selectArrowPosY, 0, optionPoses.Count - 1);
		if (selectArrowPosY == 0)
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				botCharNum--;
				if (botCharNum < -1)
				{
					botCharNum = -1;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				botCharNum++;
				if (botCharNum > 4)
				{
					botCharNum = 4;
				}
			}
		}
		if (selectArrowPosY == 1 && teamOptionEnabled())
		{
			int maxTeam = 2;
			if (Global.level.isTripleTeamMode()) {
				maxTeam = 3;
			}
			if (Global.input.isPressedMenu("menuleft"))
			{
				botTeamNum--;
				if (botTeamNum < -1)
				{
					botTeamNum = -1;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				botTeamNum++;
				if (botTeamNum > maxTeam)
				{
					botTeamNum = maxTeam;
				}
			}
		}
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (Global.serverClient != null)
			{
				if (Global.level.isRaidBossMode()) {
					int redCount = Global.level.players.Count((Player p) => p.alliance == 1 && !p.isSpectator);
					if (botTeamNum != -1 && redCount >= 1) {
						botTeamNum = 0;
					} else {
						botTeamNum = 1;
					}
				}
				RPC.addBot.sendRpc(botCharNum, botTeamNum);
			}
			else
			{
				int id = 0;
				int charNum = botCharNum;
				int alliance = botTeamNum;
				if (charNum == -1)
				{
					charNum = Helpers.randomRange(0, 4);
				}

				GameMode.getAllianceCounts(Global.level.players, out var redCount, out var blueCount);
				if (alliance == -1 && Global.level.gameMode.isTeamMode) {
					alliance = ((blueCount > redCount) ? 1 : 0);
				}
				if (Global.level.isRaidBossMode()) {
					if (redCount >= 1) {
						alliance = 0;
					}
				}
				if (Global.level.gameMode is not RaidBoss) {
					goto SkipSideAssing;
				}
				for (int i = 0; i < 12; i++)
				{
					if (!Global.level.players.Any((Player p) => p.id == i))
					{
						id = i;
						if (!Global.level.gameMode.isTeamMode)
						{
							alliance = id;
						}
						break;
					}
				}
				SkipSideAssing:

				Player cpu = new Player("CPU" + id, id, charNum, null, isAI: true, ownedByLocalPlayer: true, alliance, new Input(isAI: true), null);
				Global.level.players.Add(cpu);
				Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Added bot " + cpu.name + ".", null, null, alwaysShow: true));
			}
			Menu.change(previous);
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(previous);
		}
	}

	public void render()
	{
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		Global.sprites["cursor"].drawToHUD(0, 15f, optionPoses[selectArrowPosY].y + 5f);
		Helpers.drawTextStd(TCat.Title, "Add Bot", Global.halfScreenW, 15f, Alignment.Center, outline: true, 48u);
		uint fontSize = 24u;
		string botTeamStr = "(Auto)";
		if (botTeamNum == 0) {
			botTeamStr = "Blue";
		} else if (botTeamNum == 1) {
			botTeamStr = "Red";
		} else if (botTeamNum == 2) {
			botTeamStr = "Team 3";
		} else if (botTeamNum == 4) {
			botTeamStr = "Team 3";
		}
		string botCharStr = "(Random)";
		if (botCharNum == 0)
		{
			botCharStr = "Mega Man X";
		}
		else if (botCharNum == 1)
		{
			botCharStr = "Zero";
		}
		else if (botCharNum == 2)
		{
			botCharStr = "Vile";
		}
		else if (botCharNum == 3)
		{
			botCharStr = "Axl";
		}
		else if (botCharNum == 4)
		{
			botCharStr = "Sigma";
		}
		else if (botCharNum == 5)
		{
			botCharStr = "Hunters";
		}
		string textStr = "Character: " + botCharStr;
		float x = optionPoses[0].x;
		float y = optionPoses[0].y;
		bool selected = selectArrowPosY == 0;
		Helpers.drawTextStd(TCat.Option, textStr, x, y, Alignment.Left, outline: true, fontSize, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		string textStr2 = "Team: " + botTeamStr;
		float x2 = optionPoses[1].x;
		float y2 = optionPoses[1].y;
		Color? color = (teamOptionEnabled() ? Color.White : Helpers.Gray);
		selected = selectArrowPosY == 1;
		Helpers.drawTextStd(TCat.Option, textStr2, x2, y2, Alignment.Left, outline: true, fontSize, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change, [X]: Add, [Z]: Back", 149f, 200f, Alignment.Center, outline: true, 21u);
	}

	public bool teamOptionEnabled()
	{
		if (!Global.level.gameMode.isTeamMode)
		{
			return false;
		}
		if (Global.serverClient == null)
		{
			return true;
		}
		if (Global.level?.server != null && (Global.level.server.hidden || Global.level.server.isLAN))
		{
			return true;
		}
		return false;
	}
}
