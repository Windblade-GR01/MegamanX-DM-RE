using System;
using System.Linq;
using System.Threading;
using Newtonsoft.Json;
using SFML.Graphics;
using SFML.Window;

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

	public string topMsg = "";

	public float col1Pos = 35f;

	public float col2Pos = 130f;

	public float col3Pos = 170f;

	public float col4Pos = 230f;

	public float headerPos = 60f;

	public float rowHeight = 20f;

	public float rowHeight2 = 12f;

	public int selServerIndex;

	public WaitMenu(IMainMenu prevMenu, Server server, bool isRecreate, SelectCharacterMenu scm)
	{
		previous = prevMenu;
		Global.level = new Level(server.getLevelData(), scm.playerData, server.extraCpuCharData, joinedLate: false);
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
				server.players.Add(player2);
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
		if (Global.serverClient.isHost)
		{
			if ((Global.input.isPressedMenu("menuselectprimary") || Global.quickStartOnline) && recreateWaitTime <= 0f)
			{
				Action onCreate = delegate
				{
					if (server.players.Count > 1)
					{
						Logger.logEvent("host_2ormore", Logger.getMatchLabel(server.region.name, server.level, server.gameMode), server.players.Count);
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
					}, 20u));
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
				}));
			}
			int? playerIdTeamToggle = null;
			if (Global.input.isPressed(Keyboard.Key.Num0))
			{
				playerIdTeamToggle = 0;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num1))
			{
				playerIdTeamToggle = 1;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num2))
			{
				playerIdTeamToggle = 2;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num3))
			{
				playerIdTeamToggle = 3;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num4))
			{
				playerIdTeamToggle = 4;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num5))
			{
				playerIdTeamToggle = 5;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num6))
			{
				playerIdTeamToggle = 6;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num7))
			{
				playerIdTeamToggle = 7;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num8))
			{
				playerIdTeamToggle = 8;
			}
			else if (Global.input.isPressed(Keyboard.Key.Num9))
			{
				playerIdTeamToggle = 9;
			}
			if (playerIdTeamToggle.HasValue)
			{
				ServerPlayer player = server.players.Where((ServerPlayer p) => p.id == playerIdTeamToggle.Value).FirstOrDefault();
				if (player != null)
				{
					if (isTeamMode())
					{
						player.alliance = ((player.alliance == 0) ? 1 : 0);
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
		if (Global.serverClient.isHost)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["waitmenutitle"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["waithostmenutitle"], 0f, 0f);
		}
		DrawWrappers.DrawTextureHUD(Global.textures["border"], 15f, 30f);
		Helpers.drawTextStd("Match Name: " + server.name, col1Pos, headerPos - 20f, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Map: " + server.getMapDisplayName(), col1Pos, headerPos - 10f, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Player", col1Pos, headerPos, Alignment.Left, outline: false);
		Helpers.drawTextStd("Id", col2Pos, headerPos, Alignment.Left, outline: false);
		Helpers.drawTextStd("Host?", col3Pos, headerPos, Alignment.Left, outline: false);
		if (isTeamMode())
		{
			Helpers.drawTextStd("Team", col4Pos, headerPos, Alignment.Left, outline: false);
		}
		else
		{
			Helpers.drawTextStd("Spec?", col4Pos, headerPos, Alignment.Left, outline: false);
		}
		float startServerRow = rowHeight + headerPos;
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
				Helpers.drawTextStd((player.alliance == 1) ? "red" : "blue", col4Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			}
			else
			{
				Helpers.drawTextStd(player.isSpectator ? "yes" : "no", col4Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 24u, color);
			}
		}
		if (!Global.serverClient.isHost)
		{
			Helpers.drawTextStd(Helpers.controlText("[[Z]: Leave, [C]: Refresh]"), Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
			return;
		}
		string helpLegend = "[[X]: Start, [Z]: Leave, [C]: Refresh]";
		if (recreateWaitTime > 0f)
		{
			helpLegend = $"[Can Start in {MathF.Ceiling(recreateWaitTime)}s, [Z]: Leave, [C]: Refresh]";
		}
		Helpers.drawTextStd(Helpers.controlText(helpLegend), Global.halfScreenW, 208f, Alignment.Center, outline: true, 24u);
		if (isTeamMode() && Global.serverClient.isHost)
		{
			Helpers.drawTextStd(Helpers.controlText("[0-9: toggle player id team]"), Global.halfScreenW, 216f, Alignment.Center, outline: true, 24u);
		}
		else if (!isTeamMode() && Global.serverClient.isHost)
		{
			Helpers.drawTextStd(Helpers.controlText("[0-9: toggle player spectator]"), Global.halfScreenW, 216f, Alignment.Center, outline: true, 24u);
		}
	}

	public bool isTeamMode()
	{
		return GameMode.isStringTeamMode(server.gameMode);
	}
}
