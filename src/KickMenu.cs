using System.Collections.Generic;
using Newtonsoft.Json;
using SFML.Graphics;

namespace MMXOnline;

public class KickMenu : IMainMenu
{
	public int selectArrowPosY;

	public IMainMenu previous;

	public bool listenForKey;

	public int kickReasonIndex;

	public List<string> kickReasons = new List<string> { "(None specified)", "AFK player", "Toxicity", "Buggy/laggy player", "Cheater/exploiter", "Reserved match" };

	public int kickDuration = 1;

	private Player player;

	public List<Point> optionPoses = new List<Point>
	{
		new Point(30f, 100f),
		new Point(30f, 120f)
	};

	public int ySep = 10;

	public KickMenu(IMainMenu mainMenu, Player player)
	{
		previous = mainMenu;
		this.player = player;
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
				kickReasonIndex--;
				if (kickReasonIndex < 0)
				{
					kickReasonIndex = kickReasons.Count - 1;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				kickReasonIndex++;
				if (kickReasonIndex > kickReasons.Count - 1)
				{
					kickReasonIndex = 0;
				}
			}
		}
		if (selectArrowPosY == 1)
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				kickDuration--;
				if (kickDuration < 0)
				{
					kickDuration = 1000;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				kickDuration++;
				if (kickDuration > 1000)
				{
					kickDuration = 0;
				}
			}
		}
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			string voteKickPrefix = "";
			if (!hasDirectKickPower())
			{
				voteKickPrefix = "Start Vote ";
			}
			string kickMsg = string.Format(voteKickPrefix + "Kick player {0}\nfor {1} minutes?", player.name, kickDuration);
			Menu.change(new ConfirmLeaveMenu(this, kickMsg, delegate
			{
				if (hasDirectKickPower())
				{
					RPCKickPlayerJson value = new RPCKickPlayerJson(player.name, player.serverPlayer.deviceId, kickDuration, kickReasons[kickReasonIndex]);
					Global.serverClient?.rpc(RPC.kickPlayerRequest, JsonConvert.SerializeObject(value));
					Menu.exit();
				}
				else
				{
					VoteKick.initiate(player, kickDuration, kickReasons[kickReasonIndex]);
					Menu.exit();
				}
			}));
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
		string voteKickPrefix = "";
		if (!hasDirectKickPower())
		{
			voteKickPrefix = "Vote ";
		}
		Helpers.drawTextStd(voteKickPrefix + "Kick Player " + player.name, Global.halfScreenW, 15f, Alignment.Center, outline: true, 24u);
		uint fontSize = 24u;
		Helpers.drawTextStd("Kick reason: " + kickReasons[kickReasonIndex], optionPoses[0].x, optionPoses[0].y, Alignment.Left, outline: true, fontSize, Color.White);
		Helpers.drawTextStd("Kick duration: " + kickDuration + " min", optionPoses[1].x, optionPoses[1].y, Alignment.Left, outline: true, fontSize);
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change, [X]: Kick, [Z]: Back]"), 149f, 200f, Alignment.Center, outline: true, 21u);
	}

	public static bool hasDirectKickPower()
	{
		if (Global.isHost)
		{
			return Global.level.server.hidden;
		}
		return false;
	}
}
