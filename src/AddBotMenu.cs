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
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPosY--;
			if (selectArrowPosY < 0)
			{
				selectArrowPosY = 0;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPosY++;
			if (selectArrowPosY > optionPoses.Count - 1)
			{
				selectArrowPosY = optionPoses.Count - 1;
			}
		}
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
				if (botTeamNum > 1)
				{
					botTeamNum = 1;
				}
			}
		}
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (Global.serverClient != null)
			{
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
				if (alliance == -1 && Global.level.gameMode.isTeamMode)
				{
					GameMode.getAllianceCounts(Global.level.players, out var redCount, out var blueCount);
					alliance = ((blueCount > redCount) ? 1 : 0);
				}
				int i;
				for (i = 0; i < 12; i++)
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
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		Global.sprites["cursor"].drawToHUD(0, 15f, optionPoses[selectArrowPosY].y + 5f);
		Helpers.drawTextStd("Add Bot", Global.halfScreenW, 15f, Alignment.Center, outline: true, 48u);
		uint fontSize = 24u;
		string botTeamStr = "(Auto)";
		if (botTeamNum == 0)
		{
			botTeamStr = "Blue";
		}
		else if (botTeamNum == 1)
		{
			botTeamStr = "Red";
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
		Helpers.drawTextStd("Character: " + botCharStr, optionPoses[0].x, optionPoses[0].y, Alignment.Left, outline: true, fontSize);
		Helpers.drawTextStd("Team: " + botTeamStr, optionPoses[1].x, optionPoses[1].y, Alignment.Left, outline: true, fontSize, teamOptionEnabled() ? Color.White : Helpers.Gray);
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change, [X]: Add, [Z]: Back]"), 149f, 200f, Alignment.Center, outline: true, 21u);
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
		if (Global.level?.server != null && Global.level.server.hidden)
		{
			return true;
		}
		return false;
	}
}
