using System;
using System.Linq;
using System.Threading;
using Newtonsoft.Json;
using SFML.Graphics;

namespace MMXOnline;

public class WaitMenu : IMainMenu
{
	public IMainMenu previous;

	public Server server;

	public float autoRefreshTime;

	public float autoRefreshInterval = 0.5f;

	public int autoRefreshCount;

	public const int maxAutoRefreshCount = 2;

	public float recreateWaitTime;

	public int selCursorY;

	public string topMsg = "";

	public float col1Pos = 35f;

	public float col2Pos = 130f;

	public float col3Pos = 170f;

	public float col4Pos = 230f;

	public float headerPos = 60f;

	public float rowHeight = 20f;

	public float rowHeight2 = 12f;

	public WaitMenu(IMainMenu prevMenu, Server server, bool isRecreate)
	{
		previous = prevMenu;
		Global.level = new Level(server.getLevelData(), SelectCharacterMenu.playerData, server.extraCpuCharData, joinedLate: false);
		this.server = server;
		if (isRecreate)
		{
			recreateWaitTime = 9f;
		}
	}

	public void update()
	{
		recreateWaitTime -= Global.spf;
		if (recreateWaitTime < 0f)
		{
			recreateWaitTime = 0f;
		}
		Global.serverClient.getMessages(out var messages, invokeRpcs: true);
		foreach (string message in messages)
		{
			if (message.StartsWith("joinserverresponse:"))
			{
				ServerPlayer player2 = JsonConvert.DeserializeObject<ServerPlayer>(message.RemovePrefix("joinserverresponse:"));
				if (!server.players.Any((ServerPlayer p) => p.id == player2.id))
				{
					server.players.Add(player2);
				}
				autoRefreshTime = autoRefreshInterval;
				autoRefreshCount--;
				continue;
			}
			if (message.StartsWith("clientdisconnect:"))
			{
				ServerPlayer disconnectedPlayer = JsonConvert.DeserializeObject<ServerPlayer>(message.RemovePrefix("clientdisconnect:"));
				server.players.RemoveAll((ServerPlayer p) => p.id == disconnectedPlayer.id);
				continue;
			}
			if (message.StartsWith("hostdisconnect:"))
			{
				Global.serverClient = null;
				Menu.change(new ErrorMenu("The host cancelled the match.", new JoinMenu(isLAN: false)));
				return;
			}
			if (!message.StartsWith("changeteam:"))
			{
				continue;
			}
			RPCSwitchTeam.getMessageParts(message, out var playerId, out var alliance);
			for (int i = 0; i < server.players.Count; i++)
			{
				if (server.players[i].id == playerId)
				{
					server.players[i].alliance = alliance;
				}
			}
		}
		if (Global.serverClient == null)
		{
			return;
		}
		if (server.players.Count > 10)
		{
			rowHeight2 = 10f;
		}
		else
		{
			rowHeight2 = 12f;
		}
		selCursorY = Helpers.clamp(selCursorY, 0, server.players.Count - 1);
		if (Global.serverClient.isHost)
		{
			if ((Global.input.isPressedMenu("menuselectprimary") || Global.quickStartOnline) && recreateWaitTime <= 0f)
			{
				Action onCreate = delegate
				{
					if (server.players.Count > 1)
					{
						Logger.logEvent("host_2ormore", Logger.getMatchLabel(server.level, server.gameMode), server.players.Count);
					}
					Global.level.startLevel(server, joinedLate: false);
					RPCStartLevelJson value = new RPCStartLevelJson(server);
					Global.serverClient.rpc(RPC.startLevel, JsonConvert.SerializeObject(value));
					Global.serverClient.flush();
				};
				if (Global.level.is1v1() && server.players.Count((ServerPlayer p) => !p.isSpectator) > 4)
				{
					Menu.change(new ConfirmLeaveMenu(this, "More than four combatants. Proceed anyway?", delegate
					{
						onCreate();
					}, false, 20u));
				}
				else if (Global.level.is1v1() && server.players.Count((ServerPlayer p) => !p.isSpectator) < 2)
				{
					Menu.change(new ErrorMenu("Two combatants are required.", this));
				}
				else
				{
					onCreate();
				}
				return;
			}
			if (Global.input.isPressedMenu("menuback"))
			{
				Menu.change(new ConfirmLeaveMenu(this, "Are you sure you want to cancel match?", delegate
				{
					Global.serverClient.disconnect("Host cancelled before starting.");
					Global.serverClient = null;
					Menu.change(previous);
				}, false));
			}
			Helpers.menuUpDown(ref selCursorY, 0, server.players.Count - 1);
			bool isLeft = Global.input.isPressedMenu("menuleft");
			bool isRight = Global.input.isPressedMenu("menuright");
			if (isLeft || isRight)
			{
				ServerPlayer player = server.players[selCursorY];
				if (isTeamMode())
				{
					if (isLeft)
					{
						if (player.isSpectator)
						{
							player.isSpectator = false;
							player.alliance = 1;
						}
						else if (player.alliance == 1)
						{
							player.alliance = 0;
						}
						else if (player.alliance == 0)
						{
							player.isSpectator = true;
						}
					}
					else if (player.isSpectator)
					{
						player.isSpectator = false;
						player.alliance = 0;
					}
					else if (player.alliance == 0)
					{
						player.alliance = 1;
					}
					else if (player.alliance == 1)
					{
						player.isSpectator = true;
					}
					RPC.makeSpectator.sendRpc(player.id, player.isSpectator);
					Global.serverClient.rpc(RPC.switchTeam, RPCSwitchTeam.getSendMessage(player.id, player.alliance));
					Global.serverClient.flush();
				}
				else
				{
					player.isSpectator = !player.isSpectator;
					RPC.makeSpectator.sendRpc(player.id, player.isSpectator);
					Global.serverClient.flush();
				}
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Global.serverClient.disconnect("Client disconnected before starting.");
			Global.serverClient = null;
			Thread.Sleep(200);
			Menu.change(new JoinMenu(isLAN: false));
		}
		autoRefreshTime += Global.spf;
		if (Global.input.isPressedMenu("menuselectsecondary") || (autoRefreshTime > autoRefreshInterval && autoRefreshCount < 2))
		{
			autoRefreshTime = 0f;
			autoRefreshCount++;
			byte[] serverBytes = Global.matchmakingQuerier.send(server.region.ip, "GetServer:" + server.name);
			if (!serverBytes.IsNullOrEmpty())
			{
				server = Helpers.deserialize<Server>(serverBytes);
			}
		}
	}

	public void render()
	{
		DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		string titleText = "Waiting for host...";
		if (Global.serverClient.isHost)
		{
			titleText = "Waiting for players...";
		}
		Helpers.drawTextStd(TCat.Title, titleText, Global.halfScreenW, 10f, Alignment.Center, outline: true, 48u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Center);
		DrawWrappers.DrawTextureHUD(Global.textures["border"], 15f, 30f);
		if (!server.isLAN)
		{
			Helpers.drawTextStd("Match Name: " + server.name, col1Pos, headerPos - 20f, Alignment.Left, outline: false, 24u);
			Helpers.drawTextStd("Map: " + server.getMapDisplayName(), col1Pos, headerPos - 10f, Alignment.Left, outline: false, 24u);
		}
		else
		{
			Helpers.drawTextStd("Match Name: " + server.name, col1Pos, headerPos - 20f, Alignment.Left, outline: false, 24u);
			Helpers.drawTextStd("Match IP: " + server.ip, col1Pos, headerPos - 13f, Alignment.Left, outline: false, 24u);
			Helpers.drawTextStd("Map: " + server.getMapDisplayName(), col1Pos, headerPos - 6f, Alignment.Left, outline: false, 24u);
		}
		Helpers.drawTextStd(TCat.Title, "Player", col1Pos, headerPos, Alignment.Left, outline: false);
		Helpers.drawTextStd(TCat.Title, "Id", col2Pos, headerPos, Alignment.Left, outline: false);
		Helpers.drawTextStd(TCat.Title, "Host?", col3Pos, headerPos, Alignment.Left, outline: false);
		if (isTeamMode())
		{
			Helpers.drawTextStd(TCat.Title, "Team", col4Pos, headerPos, Alignment.Left, outline: false);
		}
		else
		{
			Helpers.drawTextStd(TCat.Title, "Spec?", col4Pos, headerPos, Alignment.Left, outline: false);
		}
		float startServerRow = rowHeight + headerPos - 2f;
		if (Global.serverClient.isHost)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 26f, startServerRow - 1f + (float)selCursorY * rowHeight2);
		}
		for (int i = 0; i < server.players.Count; i++)
		{
			ServerPlayer player = server.players[i];
			Color color = Color.White;
			if (player.id == Global.serverClient.serverPlayer.id)
			{
				color = Color.Green;
			}
			Helpers.drawTextStd(player.name, col1Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			Helpers.drawTextStd(player.id.ToString(), col2Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			Helpers.drawTextStd(player.isHost ? "yes" : "no", col3Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			if (isTeamMode())
			{
				string team = ((player.alliance == 1) ? "red" : "blue");
				if (player.isSpectator)
				{
					team = "spec";
				}
				Helpers.drawTextStd(team, col4Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			}
			else
			{
				Helpers.drawTextStd(player.isSpectator ? "yes" : "no", col4Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			}
		}
		if (!Global.serverClient.isHost)
		{
			Helpers.drawTextStd(Helpers.menuControlText("[Z]: Leave, [C]: Refresh"), Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
			return;
		}
		string helpLegend = "[X]: Start, [Z]: Leave, [C]: Refresh";
		if (recreateWaitTime > 0f)
		{
			helpLegend = $"Can Start in {MathF.Ceiling(recreateWaitTime)}s, [Z]: Leave, [C]: Refresh";
		}
		Helpers.drawTextStd(Helpers.menuControlText(helpLegend), Global.halfScreenW, 208f, Alignment.Center, outline: true, 24u);
		if (isTeamMode() && Global.serverClient.isHost)
		{
			Helpers.drawTextStd(Helpers.controlText("[Left/Right: change player team]"), Global.halfScreenW, 216f, Alignment.Center, outline: true, 24u);
		}
		else if (!isTeamMode() && Global.serverClient.isHost)
		{
			Helpers.drawTextStd(Helpers.controlText("[Left/Right: change player spectator]"), Global.halfScreenW, 216f, Alignment.Center, outline: true, 24u);
		}
	}

	public bool isTeamMode()
	{
		return GameMode.isStringTeamMode(server.gameMode);
	}
}
