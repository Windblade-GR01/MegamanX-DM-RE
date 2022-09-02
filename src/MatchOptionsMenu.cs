using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class MatchOptionsMenu : IMainMenu
{
	public Point selectArrowPos = new Point(0f, 0f);

	public IMainMenu prevMenu;

	public int playerMuteIndex;

	public int playerKickIndex;

	public int playerReportIndex;

	public int removeBotIndex;

	public List<MenuOption> menuOptions;

	public const int startY = 70;

	public const int lineH = 10;

	public float muteCooldown;

	public List<Player> players => (from p in Global.level.players
		where !p.isBot && p != Global.level.mainPlayer
		orderby p.name
		select p).ToList();

	public List<Player> playersIncludingSelf => (from p in Global.level.players
		where !p.isBot
		orderby p.name
		select p).ToList();

	public List<Player> bots => (from p in Global.level.players
		where p.isBot
		orderby p.name
		select p).ToList();

	public Player playerToMute
	{
		get
		{
			while (playerMuteIndex >= players.Count && playerMuteIndex > 0)
			{
				playerMuteIndex--;
			}
			if (playerMuteIndex >= 0 && playerMuteIndex < players.Count)
			{
				return players[playerMuteIndex];
			}
			return null;
		}
	}

	public Player playerToKick
	{
		get
		{
			while (playerKickIndex >= players.Count && playerKickIndex > 0)
			{
				playerKickIndex--;
			}
			if (playerKickIndex >= 0 && playerKickIndex < players.Count)
			{
				return players[playerKickIndex];
			}
			return null;
		}
	}

	public Player playerToReport
	{
		get
		{
			while (playerReportIndex >= playersIncludingSelf.Count && playerReportIndex > 0)
			{
				playerReportIndex--;
			}
			if (playerReportIndex >= 0 && playerReportIndex < playersIncludingSelf.Count)
			{
				return playersIncludingSelf[playerReportIndex];
			}
			return null;
		}
	}

	public Player botToRemove
	{
		get
		{
			while (removeBotIndex >= bots.Count && removeBotIndex > 0)
			{
				removeBotIndex--;
			}
			if (removeBotIndex >= 0 && removeBotIndex < bots.Count)
			{
				return bots[removeBotIndex];
			}
			return null;
		}
	}

	public MatchOptionsMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
		menuOptions = new List<MenuOption>
		{
			new MenuOption(80, 70, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary") && canChangeToTeam())
				{
					int num = enemyTeam();
					Global.serverClient?.rpc(RPC.switchTeam, RPCSwitchTeam.getSendMessage(Global.level.mainPlayer.id, num));
					Global.level.mainPlayer.newAlliance = num;
					Global.level.mainPlayer.forceKill();
					Menu.exit();
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("Change Team", pos.x, pos.y, Alignment.Left, outline: true, 24u, canChangeToTeam() ? Color.White : Helpers.Gray);
			}),
			new MenuOption(80, 80, delegate
			{
				if (canSpectate())
				{
					Global.level.spectatablePlayers();
					if (Global.input.isPressedMenu("menuselectprimary"))
					{
						Global.level.setMainPlayerSpectate();
						Menu.exit();
					}
				}
			}, delegate(Point pos)
			{
				Global.level.spectatablePlayers();
				Helpers.drawTextStd(Global.level.mainPlayer.isSpectator ? "Stop spectating" : "Spectate", pos.x, pos.y, Alignment.Left, outline: true, 24u, canSpectate() ? Color.White : Helpers.Gray);
			}),
			new MenuOption(80, 90, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary"))
				{
					Menu.change(new ChatHistoryMenu(this));
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("Chat History", pos.x, pos.y, Alignment.Left, outline: true, 24u, Color.White);
			}),
			new MenuOption(80, 100, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary"))
				{
					Global.level.gameMode.chatMenu.chatEnabled = !Global.level.gameMode.chatMenu.chatEnabled;
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd(Global.level.gameMode.chatMenu.chatEnabled ? "Disable Chat" : "Enable Chat", pos.x, pos.y, Alignment.Left, outline: true, 24u, Color.White);
			}),
			new MenuOption(80, 110, delegate
			{
				if (playerToMute != null)
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						playerMuteIndex--;
						if (playerMuteIndex < 0)
						{
							playerMuteIndex = players.Count - 1;
						}
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						playerMuteIndex++;
						if (playerMuteIndex >= players.Count)
						{
							playerMuteIndex = 0;
						}
					}
					if (Global.input.isPressedMenu("menuselectprimary") && muteCooldown == 0f)
					{
						muteCooldown += Global.spf;
						string text2 = " muted ";
						if (!playerToMute.isMuted)
						{
							playerToMute.isMuted = true;
						}
						else
						{
							playerToMute.isMuted = false;
							text2 = " unmuted ";
						}
						Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(Global.level.mainPlayer.name + text2 + playerToMute.name + ".", null, null, alwaysShow: true), sendRpc: true);
					}
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("Mute: " + getPlayerMuteMsg(playerToMute), pos.x, pos.y, Alignment.Left, outline: true, 24u, Color.White);
			}),
			new MenuOption(80, 120, delegate
			{
				if (playerToReport != null)
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						playerReportIndex--;
						if (playerReportIndex < 0)
						{
							playerReportIndex = playersIncludingSelf.Count - 1;
						}
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						playerReportIndex++;
						if (playerReportIndex >= playersIncludingSelf.Count)
						{
							playerReportIndex = 0;
						}
					}
					if (Global.input.isPressedMenu("menuselectprimary"))
					{
						Menu.change(new ConfirmLeaveMenu(this, "Report player " + playerToReport.name + "?\nThis will generate a report_[name].txt\nfile in your game folder;\nreport it in the Discord server.", delegate
						{
							Global.serverClient?.rpc(RPC.reportPlayerRequest, playerToReport.name);
							Menu.change(this);
						}));
					}
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("Report: " + (playerToReport?.name ?? "(No players)"), pos.x, pos.y, Alignment.Left, outline: true, 24u, Color.White);
			}),
			new MenuOption(80, 130, delegate
			{
				if (playerToKick != null && canKick())
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						playerKickIndex--;
						if (playerKickIndex < 0)
						{
							playerKickIndex = players.Count - 1;
						}
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						playerKickIndex++;
						if (playerKickIndex >= players.Count)
						{
							playerKickIndex = 0;
						}
					}
					if (Global.input.isPressedMenu("menuselectprimary"))
					{
						Menu.change(new KickMenu(this, playerToKick));
					}
				}
			}, delegate(Point pos)
			{
				string text = "";
				if (!KickMenu.hasDirectKickPower())
				{
					text = "Vote ";
				}
				Helpers.drawTextStd(text + "Kick: " + (playerToKick?.name ?? "(No players)"), pos.x, pos.y, Alignment.Left, outline: true, 24u, canKick() ? Color.White : Helpers.Gray);
			}),
			new MenuOption(80, 140, delegate
			{
				if (canAddBot() && Global.input.isPressedMenu("menuselectprimary"))
				{
					Menu.change(new AddBotMenu(this));
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("Add Bot", pos.x, pos.y, Alignment.Left, outline: true, 24u, canAddBot() ? Color.White : Helpers.Gray);
			}),
			new MenuOption(80, 150, delegate
			{
				if (canRemoveBot() && botToRemove != null)
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						removeBotIndex--;
						if (removeBotIndex < 0)
						{
							removeBotIndex = bots.Count - 1;
						}
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						removeBotIndex++;
						if (removeBotIndex >= bots.Count)
						{
							removeBotIndex = 0;
						}
					}
					else if (Global.input.isPressedMenu("menuselectprimary"))
					{
						if (isPublicMatch() && Global.level.gameMode.isTeamMode)
						{
							GameMode.getAllianceCounts(Global.level.nonSpecPlayers(), out var redCount, out var blueCount);
							if ((botToRemove.alliance == 1 && redCount < blueCount) || (botToRemove.alliance == 0 && blueCount < redCount))
							{
								Menu.change(new ErrorMenu("This would unbalance the teams.", this, inGame: true));
								return;
							}
						}
						if (Global.serverClient != null)
						{
							RPC.removeBot.sendRpc(botToRemove.id);
						}
						else
						{
							Global.level.removePlayer(botToRemove);
						}
					}
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("Remove Bot: " + (botToRemove?.name ?? "(No bots)"), pos.x, pos.y, Alignment.Left, outline: true, 24u, canRemoveBot() ? Color.White : Helpers.Gray);
			}),
			new MenuOption(80, 160, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary") && Global.isHost)
				{
					Menu.change(new ConfirmLeaveMenu(this, "End match: are you sure?", delegate
					{
						Global.level.gameMode.noContest = true;
						Menu.exit();
					}));
				}
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("End Match", pos.x, pos.y, Alignment.Left, outline: true, 24u, Global.isHost ? Color.White : Helpers.Gray);
			})
		};
	}

	private bool canRemoveBot()
	{
		if (Global.isHost)
		{
			return !Global.level.isElimination();
		}
		return false;
	}

	public void update()
	{
		if (muteCooldown > 0f)
		{
			muteCooldown += Global.spf;
			if (muteCooldown > 2f)
			{
				muteCooldown = 0f;
			}
		}
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPos.y -= 1f;
			if (selectArrowPos.y < 0f)
			{
				selectArrowPos.y = menuOptions.Count - 1;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPos.y += 1f;
			if (selectArrowPos.y > (float)(menuOptions.Count - 1))
			{
				selectArrowPos.y = 0f;
			}
		}
		menuOptions[(int)selectArrowPos.y].update();
		if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		Helpers.drawTextStd("Match Options", 149f, 20f, Alignment.Center, outline: true, 54u);
		Global.sprites["cursor"].drawToHUD(0, 70f + selectArrowPos.x, 74f + selectArrowPos.y * 10f);
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos);
		}
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, Left/Right: Change, [Z]: Back]"), Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}

	private string getPlayerMuteMsg(Player playerToMute)
	{
		if (playerToMute == null)
		{
			return "(No players)";
		}
		return playerToMute.name + (playerToMute.isMuted ? " (muted)" : " (not muted)");
	}

	public int enemyTeam()
	{
		if (Global.level.mainPlayer.alliance != 1)
		{
			return 1;
		}
		return 0;
	}

	private bool canAddBot()
	{
		if (Global.isHost && Global.level.players.Count < Global.level.levelData.maxPlayers)
		{
			return !Global.level.isElimination();
		}
		return false;
	}

	private bool canSpectate()
	{
		if (Global.level.mainPlayer.isSpectator && Global.level.players.Count((Player p) => !p.isSpectator) >= Global.level.server.maxPlayers)
		{
			return false;
		}
		if (Global.level.is1v1())
		{
			return false;
		}
		if (!Global.level.isElimination() && Global.level.mainPlayer.isSpectator)
		{
			return true;
		}
		if (Global.level.isElimination() && Global.level.mainPlayer.isSpectator)
		{
			return false;
		}
		if (Global.isHost)
		{
			return true;
		}
		if (Global.serverClient == null)
		{
			return true;
		}
		if (Global.level.server != null && Global.level.server.hidden)
		{
			return true;
		}
		if (Global.level.gameMode.isTeamMode)
		{
			GameMode.getAllianceCounts(Global.level.nonSpecPlayers(), out var redCount, out var blueCount);
			if (Global.level.mainPlayer.alliance == 1 && redCount < blueCount)
			{
				return false;
			}
			if (Global.level.mainPlayer.alliance == 0 && blueCount < redCount)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private bool canKick()
	{
		if (Global.level.gameMode.currentVoteKick == null && Global.level.gameMode.voteKickCooldown == 0f)
		{
			return !Global.isChatBanned;
		}
		return false;
	}

	public bool canChangeToTeam()
	{
		if (!Global.level.gameMode.isTeamMode)
		{
			return false;
		}
		if (Global.level.mainPlayer.isSpectator)
		{
			return false;
		}
		if (Global.level.isElimination())
		{
			return false;
		}
		if (Global.serverClient == null)
		{
			return true;
		}
		if (Global.level.server != null && Global.level.server.hidden)
		{
			return true;
		}
		return false;
	}

	private bool isPublicMatch()
	{
		if (Global.serverClient != null && Global.level.server != null)
		{
			return !Global.level.server.hidden;
		}
		return false;
	}
}
