using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class MatchOptionsMenu : IMainMenu
{
	public int selectY;

	public IMainMenu prevMenu;

	public int playerMuteIndex;

	public int playerKickIndex;

	public int playerReportIndex;

	public int removeBotIndex;

	public List<MenuOption> menuOptions;

	public const int startX = 90;

	public const int startY = 60;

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
		int lineNum = 0;
		menuOptions = new List<MenuOption>
		{
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary") && canSuicide())
				{
					Global.level.mainPlayer.forceKill();
					Menu.exit();
				}
			}, delegate(Point pos, int index)
			{
				float x12 = pos.x;
				float y12 = pos.y;
				Color? color12 = (canSuicide() ? Color.White : Helpers.Gray);
				bool selected12 = selectY == index;
				Helpers.drawTextStd(TCat.Option, "Suicide", x12, y12, Alignment.Left, outline: true, 24u, color12, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected12);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary") && canChangeToTeam())
				{
					int num = enemyTeam();
					Global.serverClient?.rpc(RPC.switchTeam, RPCSwitchTeam.getSendMessage(Global.level.mainPlayer.id, num));
					Global.level.mainPlayer.newAlliance = num;
					Global.level.mainPlayer.forceKill();
					Menu.exit();
				}
			}, delegate(Point pos, int index)
			{
				float x11 = pos.x;
				float y11 = pos.y;
				Color? color11 = (canChangeToTeam() ? Color.White : Helpers.Gray);
				bool selected11 = selectY == index;
				Helpers.drawTextStd(TCat.Option, "Change Team", x11, y11, Alignment.Left, outline: true, 24u, color11, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected11);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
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
			}, delegate(Point pos, int index)
			{
				Global.level.spectatablePlayers();
				string textStr8 = (Global.level.mainPlayer.isSpectator ? "Stop spectating" : "Spectate");
				float x10 = pos.x;
				float y10 = pos.y;
				Color? color10 = (canSpectate() ? Color.White : Helpers.Gray);
				bool selected10 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr8, x10, y10, Alignment.Left, outline: true, 24u, color10, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected10);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (canAddBot() && Global.input.isPressedMenu("menuselectprimary"))
				{
					Menu.change(new AddBotMenu(this));
				}
			}, delegate(Point pos, int index)
			{
				float x9 = pos.x;
				float y9 = pos.y;
				Color? color9 = (canAddBot() ? Color.White : Helpers.Gray);
				bool selected9 = selectY == index;
				Helpers.drawTextStd(TCat.Option, "Add Bot", x9, y9, Alignment.Left, outline: true, 24u, color9, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected9);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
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
			}, delegate(Point pos, int index)
			{
				string textStr7 = "Remove Bot: " + (botToRemove?.name ?? "(No bots)");
				float x8 = pos.x;
				float y8 = pos.y;
				Color? color8 = (canRemoveBot() ? Color.White : Helpers.Gray);
				bool selected8 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr7, x8, y8, Alignment.Left, outline: true, 24u, color8, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected8);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary"))
				{
					Menu.change(new ChatHistoryMenu(this));
				}
			}, delegate(Point pos, int index)
			{
				float x7 = pos.x;
				float y7 = pos.y;
				Color? color7 = Color.White;
				bool selected7 = selectY == index;
				Helpers.drawTextStd(TCat.Option, "Chat History", x7, y7, Alignment.Left, outline: true, 24u, color7, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected7);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (Global.input.isPressedMenu("menuselectprimary"))
				{
					Global.level.gameMode.chatMenu.chatEnabled = !Global.level.gameMode.chatMenu.chatEnabled;
				}
			}, delegate(Point pos, int index)
			{
				string textStr6 = (Global.level.gameMode.chatMenu.chatEnabled ? "Disable Chat" : "Enable Chat");
				float x6 = pos.x;
				float y6 = pos.y;
				Color? color6 = Color.White;
				bool selected6 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr6, x6, y6, Alignment.Left, outline: true, 24u, color6, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected6);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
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
						Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(Global.level.mainPlayer.name + text2 + playerToMute.name + ".", null, null, alwaysShow: true));
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr5 = "Mute: " + getPlayerMuteMsg(playerToMute);
				float x5 = pos.x;
				float y5 = pos.y;
				Color? color5 = Color.White;
				bool selected5 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr5, x5, y5, Alignment.Left, outline: true, 24u, color5, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected5);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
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
						}, true));
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr4 = "Report: " + (playerToReport?.name ?? "(No players)");
				float x4 = pos.x;
				float y4 = pos.y;
				Color? color4 = Color.White;
				bool selected4 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr4, x4, y4, Alignment.Left, outline: true, 24u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected4);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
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
			}, delegate(Point pos, int index)
			{
				string text = "";
				if (!KickMenu.hasDirectKickPower())
				{
					text = "Vote ";
				}
				string textStr3 = text + "Kick: " + (playerToKick?.name ?? "(No players)");
				float x3 = pos.x;
				float y3 = pos.y;
				Color? color3 = (canKick() ? Color.White : Helpers.Gray);
				bool selected3 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr3, x3, y3, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected3);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (canResetFlags() && Global.input.isPressedMenu("menuselectprimary"))
				{
					string message2 = "Vote Reset Flags: are you sure?";
					Menu.change(new ConfirmLeaveMenu(this, message2, delegate
					{
						VoteKick.initiate(Global.level.mainPlayer, VoteType.ResetFlags, 0, "");
						Menu.exit();
					}, true));
				}
			}, delegate(Point pos, int index)
			{
				string textStr2 = "Vote Reset Flags";
				float x2 = pos.x;
				float y2 = pos.y;
				Color? color2 = (canResetFlags() ? Color.White : Helpers.Gray);
				bool selected2 = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr2, x2, y2, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected2);
			}),
			new MenuOption(90, 60 + 10 * lineNum++, delegate
			{
				if (canEndMatch() && Global.input.isPressedMenu("menuselectprimary"))
				{
					string message = (canEndMatchWithoutVote() ? "End Match: are you sure?" : "Vote End Match: are you sure?");
					Menu.change(new ConfirmLeaveMenu(this, message, delegate
					{
						if (canEndMatchWithoutVote())
						{
							Global.level.gameMode.noContest = true;
						}
						else
						{
							VoteKick.initiate(Global.level.mainPlayer, VoteType.EndMatch, 0, "");
							Menu.exit();
						}
						Menu.exit();
					}, true));
				}
			}, delegate(Point pos, int index)
			{
				string textStr = (canEndMatchWithoutVote() ? "End Match" : "Vote End Match");
				float x = pos.x;
				float y = pos.y;
				Color? color = (canEndMatch() ? Color.White : Helpers.Gray);
				bool selected = selectY == index;
				Helpers.drawTextStd(TCat.Option, textStr, x, y, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			})
		};
	}

	private bool canResetFlags()
	{
		if (Global.level.gameMode.isOver)
		{
			return false;
		}
		if (Global.level.gameMode.currentVoteKick != null)
		{
			return false;
		}
		if (Global.level.gameMode.voteKickCooldown > 0f)
		{
			return false;
		}
		if (!(Global.level.gameMode is CTF))
		{
			return false;
		}
		return true;
	}

	private bool canEndMatch()
	{
		if (Global.level.gameMode.isOver)
		{
			return false;
		}
		if (Global.level.gameMode.currentVoteKick != null)
		{
			return false;
		}
		if (Global.level.gameMode.voteKickCooldown > 0f)
		{
			return false;
		}
		return true;
	}

	private bool canEndMatchWithoutVote()
	{
		if (!Global.isHost)
		{
			return false;
		}
		if (Global.level.server.hidden)
		{
			return true;
		}
		if (Global.level.time < 45f)
		{
			return true;
		}
		return false;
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
		Helpers.menuUpDown(ref selectY, 0, menuOptions.Count - 1);
		menuOptions[selectY].update();
		if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		Helpers.drawTextStd(TCat.Title, "Match Options", 149f, 20f, Alignment.Center, outline: true, 48u);
		Global.sprites["cursor"].drawToHUD(0, 80f, 63 + selectY * 10);
		int i = 0;
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos, i);
			i++;
		}
		if (selectY == 5 || selectY == 6 || selectY == 7 || selectY == 9)
		{
			Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change", Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
		}
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Select, [Z]: Back", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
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
		if (Global.level.mainPlayer.isSpectator && Global.level.players.Count((Player p) => !p.isSpectator) >= 12)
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
		if (Global.level.isRace() && Global.level.mainPlayer.isSpectator)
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

	public bool canSuicide()
	{
		if (Global.level.mainPlayer.isDead)
		{
			return false;
		}
		return true;
	}

	public bool canChangeToTeam()
	{
		if (Global.level.isTraining())
		{
			return true;
		}
		if (!Global.level.gameMode.isTeamMode)
		{
			return false;
		}
		if (Global.level.mainPlayer.isSpectator)
		{
			return false;
		}
		if (Global.level.isElimination() && Global.level.time > 60)
		{
			return false;
		}
		if (Global.serverClient == null)
		{
			return true;
		}
		// Online switch cases.
		if (Global.level.server != null) {
			// Allow switch on Raid Boss, Triple Teams and Private Matches.
			if (Global.level.server.hidden ||
				Global.level.server.isLAN ||
				Global.level.isTripleTeamMode() ||
				Global.level.isRaidBossMode()
			) {
				return true;
			}
			// Always allow to switch teams if they are unblanaced.
			GameMode.getAllianceCounts(Global.level.nonSpecPlayers(), out var redCount, out var blueCount);
			if (redCount <= blueCount || blueCount <= redCount) {
				return true;
			}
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
