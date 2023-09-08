using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using SFML.Graphics;
using SFML.System;

namespace MMXOnline;

public class GameMode
{
	public const string Deathmatch = "deathmatch";

	public const string TeamDeathmatch = "team deathmatch";

	public const string CTF = "ctf";

	public const string ControlPoint = "control point";

	public const string Elimination = "elimination";

	public const string TeamElimination = "team elimination";

	public const string KingOfTheHill = "king of the hill";

	public const string Race = "race";

	public const string RaidBossStr = "raid boss";

	public const string TripleTeamsStr = "triple teams";

	public static List<string> allGameModes = new List<string> {
		"deathmatch",
		"team deathmatch",
		"ctf",
		"king of the hill",
		"control point",
		"elimination",
		"team elimination",
		RaidBossStr,
		//TripleTeamsStr
	};

	public const int blueAlliance = 0;

	public const int redAlliance = 1;

	public const int neutralAlliance = 2;

	public bool isTeamMode;

	public float overTime;

	public float secondsBeforeLeave = 7f;

	public float? setupTime;

	public float? remainingTime;

	public float? startTimeLimit;

	public int playingTo;

	public bool drawingScoreboard;

	public bool noContest;

	public int redPoints;

	public int bluePoints;

	public int team3Points;

	public int team4Points;

	public VoteKick currentVoteKick;

	public float voteKickCooldown;

	public string dpsString;

	public Level level;

	public float eliminationTime;

	public float localElimTimeInc;

	public byte virusStarted;

	public byte safeZoneSpawnIndex;

	public RPCMatchOverResponse matchOverResponse;

	public int lastTimeInt;

	public int lastSetupTimeInt;

	public float periodicHostSyncTime;

	public float syncValueTime;

	private bool changedEndMenuOnce;

	private bool changedEndMenuOnceHost;

	public ChatMenu chatMenu;

	public List<KillFeedEntry> killFeed = new List<KillFeedEntry>();

	public List<string> killFeedHistory = new List<string>();

	private bool removedGates;

	public HostMenu nextMatchHostMenu;

	private float flashTime;

	private float flashCooldown;

	public float hudErrorMsgTime;

	private string hudErrorMsg;

	public Player hudTopLeftPlayer;

	public Player hudTopRightPlayer;

	public Player hudLeftPlayer;

	public Player hudRightPlayer;

	public Player hudBotLeftPlayer;

	public Player hudBotRightPlayer;

	private bool hudPositionsAssigned;

	private const int grayAmmoIndex = 30;

	private int currentLineH;

	private float goTime;

	private bool loggedStatsOnce;

	public Point safeZonePoint => level.spawnPoints[safeZoneSpawnIndex].pos;

	public Rect safeZoneRect
	{
		get
		{
			if (virusStarted == 0)
			{
				return new Rect(0f, 0f, level.width, level.height);
			}
			if (virusStarted == 1)
			{
				float t2 = eliminationTime - startTimeLimit.Value;
				if (t2 < 0f)
				{
					t2 = 0f;
				}
				float timePct2 = t2 / 60f;
				return new Rect(timePct2 * (safeZonePoint.x - 150f), timePct2 * (safeZonePoint.y - 112f), (float)level.width - timePct2 * ((float)level.width - (safeZonePoint.x + 150f)), (float)level.height - timePct2 * ((float)level.height - (safeZonePoint.y + 112f)));
			}
			if (virusStarted == 2)
			{
				float t = eliminationTime - startTimeLimit.Value - 60f;
				if (t < 0f)
				{
					t = 0f;
				}
				float timePct = t / 300f;
				return new Rect(safeZonePoint.x - 150f + timePct * 150f, safeZonePoint.y - 112f + timePct * 112f, safeZonePoint.x + 150f - timePct * 150f, safeZonePoint.y + 112f - timePct * 112f);
			}
			return new Rect(safeZonePoint.x, safeZonePoint.y, safeZonePoint.x, safeZonePoint.y);
		}
	}

	public bool isOver => matchOverResponse != null;

	public Player mainPlayer => level?.mainPlayer;

	public static bool isStringTeamMode(string selectedGameMode, bool isServer = false) {
		// This exists to simulate the server not detecting the new modes.
		//if (isServer && selectedGameMode == RaidBossStr) {
		//	return true;
		//}
		switch (selectedGameMode)
		{
		case "ctf":
		case "team deathmatch":
		case "control point":
		case "team elimination":
		case "king of the hill":
		case RaidBossStr:
		case TripleTeamsStr:
			return true;
		default:
			return false;
		}
	}

	public static string abbreviatedMode(string mode)
	{
		return mode switch
		{
			"team deathmatch" => "tdm", 
			"ctf" => "ctf", 
			"control point" => "cp", 
			"elimination" => "elim", 
			"team elimination" => "t.elim", 
			"king of the hill" => "koth", 
			"race" => "race", 
			GameMode.RaidBossStr => "rboss",
			GameMode.TripleTeamsStr => "3teams",
			_ => "dm", 
		};
	}

	public bool useTeamSpawns()
	{
		if (!(this is CTF) && !(this is ControlPoints))
		{
			return this is KingOfTheHill;
		}
		return true;
	}

	public float getAmmoModifier()
	{
		return 1f;
	}

	public static void getAllianceCounts(List<Player> players, out int redCount, out int blueCount)
	{
		redCount = players.Count((Player p) => p.alliance == 1 && !p.isSpectator);
		blueCount = players.Count((Player p) => p.alliance == 0 && !p.isSpectator);
	}

	public static void getAllianceCounts(List<ServerPlayer> players, out int redCount, out int blueCount)
	{
		redCount = players.Count((ServerPlayer p) => p.alliance == 1 && !p.isSpectator);
		blueCount = players.Count((ServerPlayer p) => p.alliance == 0 && !p.isSpectator);
	}

	public GameMode(Level level, int? timeLimit)
	{
		this.level = level;
		if (timeLimit.HasValue)
		{
			remainingTime = timeLimit.Value * 60;
			startTimeLimit = remainingTime;
		}
		chatMenu = new ChatMenu();
	}

	private static List<ChatEntry> getTestChatHistory()
	{
		List<ChatEntry> test = new List<ChatEntry>();
		for (int i = 0; i < 30; i++)
		{
			test.Add(new ChatEntry("chat entry " + i, "gm19", null, alwaysShow: false));
		}
		return test;
	}

	public void removeAllGates()
	{
		if (removedGates)
		{
			return;
		}
		removedGates = true;
		for (int i = Global.level.gates.Count - 1; i >= 0; i--)
		{
			Global.level.removeGameObject(Global.level.gates[i]);
			Global.level.gates.RemoveAt(i);
		}
		if (!Global.level.isRace())
		{
			return;
		}
		foreach (Player player in Global.level.players)
		{
			if (player.character != null && player.character.ownedByLocalPlayer)
			{
				player.character.invulnTime = 1f;
			}
		}
	}

	public virtual void update()
	{
		Helpers.decrementTime(ref hudErrorMsgTime);
		if (Global.isHost)
		{
			if (level.isNon1v1Elimination() && remainingTime.Value <= 0f && virusStarted < 3)
			{
				virusStarted++;
				if (virusStarted == 1)
				{
					remainingTime = 60f;
				}
				else if (virusStarted == 2)
				{
					remainingTime = 300f;
				}
			}
		}
		else if (level.isNon1v1Elimination())
		{
			if (localElimTimeInc < 1f)
			{
				eliminationTime += Global.spf;
				localElimTimeInc += Global.spf;
			}
			float phase1Time = startTimeLimit.Value;
			float phase2Time = startTimeLimit.Value + 60f;
			if (eliminationTime <= phase1Time)
			{
				virusStarted = 0;
			}
			else if (eliminationTime >= phase1Time && eliminationTime < phase2Time)
			{
				virusStarted = 1;
			}
			else if (eliminationTime >= phase2Time)
			{
				virusStarted = 2;
			}
		}
		if (currentVoteKick != null)
		{
			currentVoteKick.update();
		}
		if (voteKickCooldown > 0f)
		{
			voteKickCooldown -= Global.spf;
			if (voteKickCooldown < 0f)
			{
				voteKickCooldown = 0f;
			}
		}
		if (level.mainPlayer.isSpectator && !Menu.inMenu)
		{
			if (Global.input.isPressedMenu("left"))
			{
				level.specPlayer = level.getNextSpecPlayer(-1);
			}
			else if (Global.input.isPressedMenu("right"))
			{
				level.specPlayer = level.getNextSpecPlayer(1);
			}
		}
		for (int i = this.killFeed.Count - 1; i >= 0; i--)
		{
			KillFeedEntry killFeed = this.killFeed[i];
			killFeed.time += Global.spf;
			if (killFeed.time > 8f)
			{
				this.killFeed.Remove(killFeed);
			}
		}
		checkIfWin();
		if (Global.isHost && Global.serverClient != null)
		{
			periodicHostSyncTime += Global.spf;
			if (periodicHostSyncTime >= 0.5f)
			{
				periodicHostSyncTime = 0f;
				RPC.periodicHostSync.sendRpc();
			}
			if (Global.level.movingPlatforms.Count > 0)
			{
				syncValueTime += Global.spf;
				if (syncValueTime > 0.06f)
				{
					syncValueTime = 0f;
					RPC.syncValue.sendRpc(Global.level.syncValue);
				}
			}
		}
		if ((Global.level.mainPlayer.isAxl || Global.level.mainPlayer.isDisguisedAxl) && Options.main.useMouseAim && overTime < secondsBeforeLeave && !Menu.inMenu && !Global.level.mainPlayer.isSpectator)
		{
			Global.window.SetMouseCursorVisible(visible: false);
			Global.window.SetMouseCursorGrabbed(grabbed: true);
			Global.isMouseLocked = true;
		}
		else
		{
			Global.window.SetMouseCursorVisible(visible: true);
			Global.window.SetMouseCursorGrabbed(grabbed: false);
			Global.isMouseLocked = false;
		}
		if (!isOver)
		{
			if (setupTime == 0f && Global.isHost && Global.frameCount % 30 == 0)
			{
				Global.serverClient?.rpc(RPC.syncSetupTime, default(byte), default(byte));
			}
			if (setupTime > 0f && Global.isHost)
			{
				byte[] timeBytes = BitConverter.GetBytes((ushort)MathF.Round(setupTime.Value));
				if (setupTime > 0f)
				{
					setupTime -= Global.spf;
					if (setupTime <= 0f)
					{
						setupTime = 0f;
						removeAllGates();
					}
				}
				if (setupTime.Value < (float)lastSetupTimeInt)
				{
					Global.serverClient?.rpc(RPC.syncSetupTime, timeBytes);
				}
				lastSetupTimeInt = MathF.Floor(setupTime.Value);
			}
			else if (remainingTime.HasValue && Global.isHost)
			{
				byte[] timeBytes2 = BitConverter.GetBytes((ushort)MathF.Round(remainingTime.Value));
				int elimTime = MathF.Round(eliminationTime);
				byte[] elimTimeBytes = BitConverter.GetBytes((ushort)elimTime);
				if (remainingTime > 0f)
				{
					remainingTime -= Global.spf;
					eliminationTime += Global.spf;
					if (remainingTime <= 0f)
					{
						remainingTime = 0f;
						if (elimTime > 0)
						{
							Global.serverClient?.rpc(RPC.syncGameTime, 0, 0, elimTimeBytes[0], elimTimeBytes[1]);
						}
						else
						{
							Global.serverClient?.rpc(RPC.syncGameTime, default(byte), default(byte));
						}
					}
				}
				if (remainingTime.Value < (float)lastTimeInt)
				{
					if (remainingTime.Value <= 10f)
					{
						Global.playSound("tick");
					}
					if (elimTime > 0)
					{
						Global.serverClient?.rpc(RPC.syncGameTime, timeBytes2[0], timeBytes2[1], elimTimeBytes[0], elimTimeBytes[1]);
					}
					else
					{
						Global.serverClient?.rpc(RPC.syncGameTime, timeBytes2[0], timeBytes2[1]);
					}
				}
				lastTimeInt = MathF.Floor(remainingTime.Value);
			}
			else if (level.isNon1v1Elimination() && !Global.isHost)
			{
				remainingTime -= Global.spf;
			}
		}
		bool isWarpIn = (
			level.mainPlayer.character != null &&
			level.mainPlayer.character.isWarpIn()
		);
		Helpers.decrementTime(ref UpgradeMenu.subtankDelay);
		if (!isOver)
		{
			if (!Menu.inMenu && ((level.mainPlayer.warpedIn && !isWarpIn) || Global.level.mainPlayer.isSpectator) && Global.input.isPressedMenu("menuenter") && !chatMenu.recentlyExited)
			{
				level.mainPlayer.character?.resetToggle();
				Menu.change(new InGameMainMenu());
			}
			else if (Menu.inMenu && Global.input.isPressedMenu("menuenter") && !isBindingControl())
			{
				Menu.exit();
			}
		}
		else
		{
			if (Global.serverClient == null)
			{
				return;
			}
			if (!Global.isHost && !level.is1v1())
			{
				if (!Menu.inMenu && Global.input.isPressedMenu("menuenter") && !chatMenu.recentlyExited)
				{
					level.mainPlayer.character?.resetToggle();
					Menu.change(new InGameMainMenu());
				}
				else if (Menu.inMenu && Global.input.isPressedMenu("menuenter") && !isBindingControl())
				{
					Menu.exit();
				}
			}
			if (overTime <= secondsBeforeLeave)
			{
				return;
			}
			if (Global.isHost)
			{
				if ((Menu.mainMenu is HostMenu || Menu.mainMenu is SelectCharacterMenu) && Global.input.isPressedMenu("menuenter") && !chatMenu.recentlyExited)
				{
					level.mainPlayer.character?.resetToggle();
					Menu.change(new InGameMainMenu());
				}
				else if (Menu.inMenu && Global.input.isPressedMenu("menuenter") && !chatMenu.recentlyExited && nextMatchHostMenu != null)
				{
					Menu.change(nextMatchHostMenu);
				}
				if (!Menu.inMenu && nextMatchHostMenu != null)
				{
					Menu.change(nextMatchHostMenu);
				}
			}
			else if (!Menu.inMenu && level.is1v1())
			{
				Menu.change(new SelectCharacterMenu(null, level.is1v1(), isOffline: false, isInGame: true, isInGameEndSelect: true, level.gameMode.isTeamMode, Global.isHost, delegate
				{
				}));
			}
		}
	}

	private bool isBindingControl()
	{
		if (Menu.mainMenu is ControlMenu cm)
		{
			return cm.isBindingControl();
		}
		return false;
	}

	public void checkIfWin()
	{
		if (!isOver)
		{
			if (Global.isHost)
			{
				checkIfWinLogic();
				if (noContest)
				{
					matchOverResponse = new RPCMatchOverResponse
					{
						winningAlliances = new HashSet<int>(),
						winMessage = "No contest!",
						loseMessage = "No contest!",
						loseMessage2 = "Host ended match."
					};
				}
				if (isOver)
				{
					onMatchOver();
					Global.serverClient?.rpc(RPC.matchOver, JsonConvert.SerializeObject(matchOverResponse));
				}
			}
			return;
		}
		overTime += Global.spf;
		if (!(overTime > secondsBeforeLeave))
		{
			return;
		}
		if (Global.serverClient != null)
		{
			if (Global.isHost)
			{
				if (!changedEndMenuOnceHost)
				{
					changedEndMenuOnceHost = true;
					nextMatchHostMenu = new HostMenu(null, level.server, isOffline: false, level.server.isLAN);
					Menu.change(nextMatchHostMenu);
				}
			}
			else if (!changedEndMenuOnce)
			{
				changedEndMenuOnce = true;
				if (level.is1v1())
				{
					Menu.change(new SelectCharacterMenu(null, level.is1v1(), isOffline: false, isInGame: true, isInGameEndSelect: true, level.gameMode.isTeamMode, Global.isHost, delegate
					{
					}));
				}
			}
		}
		else if (Global.input.isPressedMenu("menuenter"))
		{
			Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.MatchOver, null, null);
		}
	}

	public virtual void checkIfWinLogic()
	{
	}

	public void checkIfWinLogicTeams()
	{
		bool redWins = false;
		bool blueWins = false;
		bool stalemate = false;
		if (remainingTime <= 0f)
		{
			if (this is CTF && ((level.redFlag.pickedUpOnce && (redPoints == bluePoints || redPoints == bluePoints - 1)) || (level.blueFlag.pickedUpOnce && (bluePoints == redPoints || bluePoints == redPoints - 1))))
			{
				return;
			}
			if (redPoints > bluePoints)
			{
				redWins = true;
			}
			else if (redPoints < bluePoints)
			{
				blueWins = true;
			}
			else
			{
				stalemate = true;
			}
		}
		if (redPoints >= playingTo)
		{
			redWins = true;
		}
		else if (bluePoints >= playingTo)
		{
			blueWins = true;
		}
		if (redWins)
		{
			matchOverResponse = new RPCMatchOverResponse
			{
				winningAlliances = new HashSet<int> { 1 },
				winMessage = "Victory!",
				winMessage2 = "Red team wins",
				loseMessage = "You lost!",
				loseMessage2 = "Red team wins"
			};
		}
		else if (blueWins)
		{
			matchOverResponse = new RPCMatchOverResponse
			{
				winningAlliances = new HashSet<int> { 0 },
				winMessage = "Victory!",
				winMessage2 = "Blue team wins",
				loseMessage = "You lost!",
				loseMessage2 = "Blue team wins"
			};
		}
		else if (stalemate)
		{
			matchOverResponse = new RPCMatchOverResponse
			{
				winningAlliances = new HashSet<int>(),
				winMessage = "Stalemate!",
				loseMessage = "Stalemate!"
			};
		}
	}

	public virtual void render()
	{
		if (level.mainPlayer == null)
		{
			return;
		}
		Character c = level.mainPlayer.character;
		Point spawnPos;
		if (c != null)
		{
			Player p = c.player;
			if (c.isZooming() && !c.isZoomOutPhase1Done)
			{
				Point charPos = c.getCenterPos();
				float xOff = p.axlScopeCursorWorldPos.x - level.camCenterX;
				float yOff = p.axlScopeCursorWorldPos.y - level.camCenterY;
				c.getAxlBulletPos();
				Point scopePos = c.getAxlScopePos();
				Point hitPos = c.getCorrectedCursorPos();
				Point hitPos2 = c.getFirstHitPos(p.adjustedZoomRange, 0f, ignoreDamagables: true).hitPos;
				if (hitPos2.distanceTo(charPos) < hitPos.distanceTo(charPos))
				{
					hitPos = hitPos2;
				}
				if (!c.isZoomingOut && !c.isZoomingIn)
				{
					Color laserColor = new Color(byte.MaxValue, 0, 0, 160);
					DrawWrappers.DrawLine(scopePos.x, scopePos.y, hitPos.x, hitPos.y, laserColor, 2f, 1000000L);
					DrawWrappers.DrawCircle(hitPos.x, hitPos.y, 2f, filled: true, laserColor, 1f, 1000000L);
					if (c.ownedByLocalPlayer && Global.level.isSendMessageFrame())
					{
						RPC.syncAxlScopePos.sendRpc(p.id, isZooming: true, scopePos, hitPos);
					}
				}
				Point cursorPos = new Point((float)Global.halfScreenW + xOff / (float)Global.viewSize, (float)Global.halfScreenH + yOff / (float)Global.viewSize);
				string scopeSprite = "scope";
				if (c.hasScopedTarget())
				{
					scopeSprite = "scope2";
				}
				Global.sprites[scopeSprite].drawToHUD(0, cursorPos.x, cursorPos.y);
				float w = 298f;
				float h = 224f;
				float hw = 149f;
				float hh = 112f;
				DrawWrappers.DrawRect(cursorPos.x - w, cursorPos.y - h, cursorPos.x + w, cursorPos.y - hh, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false, Color.Black);
				DrawWrappers.DrawRect(cursorPos.x - w, cursorPos.y + hh, cursorPos.x + w, cursorPos.y + h, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false, Color.Black);
				DrawWrappers.DrawRect(cursorPos.x - w, cursorPos.y - hh, cursorPos.x - hw, cursorPos.y + hh, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false, Color.Black);
				DrawWrappers.DrawRect(cursorPos.x + hw, cursorPos.y - hh, cursorPos.x + w, cursorPos.y + hh, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false, Color.Black);
				DrawWrappers.DrawCircle(charPos.x, charPos.y, p.zoomRange, filled: false, Color.Red, 1f, 1000000L, isWorldPos: true, Color.Red, 250u);
				if (!c.isZoomingIn && !c.isZoomingOut)
				{
					DrawWrappers.DrawText(MathF.Round(c.zoomCharge * 100f) + "%", cursorPos.x + 5f, cursorPos.y + 5f, Alignment.Left, outline: true, 0.75f, Color.White, Color.Black, Text.Styles.Regular, 1f, isWorldPos: false, 1000000L);
				}
				Helpers.decrementTime(ref flashCooldown);
				if (c.renderEffects.ContainsKey(RenderEffectType.Hit) && flashTime == 0f && flashCooldown == 0f)
				{
					flashTime = 0.075f;
				}
				if (flashTime > 0f)
				{
					float th = 2f;
					DrawWrappers.DrawRect(th, th, 298f - th, 224f - th, filled: false, Color.Red, th, 1000000L, isWorldPos: false, Color.Red);
					flashTime -= Global.spf;
					if (flashTime < 0f)
					{
						flashTime = 0f;
						flashCooldown = 0.15f;
					}
				}
			}
			else if (c.isAnyZoom() && Global.level.isSendMessageFrame())
			{
				RPCSyncAxlScopePos syncAxlScopePos = RPC.syncAxlScopePos;
				int id = p.id;
				spawnPos = default(Point);
				syncAxlScopePos.sendRpc(id, isZooming: false, default(Point), spawnPos);
			}
		}
		if (!Global.level.mainPlayer.isSpectator)
		{
			if (Global.level.mainPlayer.darknessTrigger) {
				float multipler = Global.level.mainPlayer.darknessTriggerStacks * 0.75f;
				if (multipler > 4) {
					multipler = 4;
				}
				if (multipler < 1) {
					multipler = 1;
				}
				float transparecy = (Global.level.time * multipler) % 4f / 2;

				if (transparecy > 1) {
					transparecy = 2 - transparecy;
				}
				Global.sprites["hud_darkness_border"].drawToHUD(0, 0, 0, transparecy);
			}

			renderHealthAndWeapons();
			if (!Global.level.is1v1())
			{
				Global.sprites["hud_scrap"].drawToHUD(0, 4f, 138f);
				Helpers.drawTextStd(TCat.HUD, "x" + Global.level.mainPlayer.scrap, 17f, 139f, Alignment.Left, outline: true, 32u);
			}
			if (mainPlayer.character != null && mainPlayer.character.unpoShotCount > 0)
			{
				int x = 10;
				int y = 156;
				int unpoShotCount = mainPlayer.character.unpoShotCount;
				if (unpoShotCount >= 1)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x, y);
				}
				if (unpoShotCount >= 2)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x + 13, y);
				}
				if (unpoShotCount >= 3)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x, y + 11);
				}
				if (unpoShotCount >= 4)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x + 13, y + 11);
				}
			}
			if (mainPlayer.character != null && mainPlayer.character.stockBusterCount > 0)
			{
				int x = 10;
				int y = 156;
				int stockBusterCount = mainPlayer.character.stockBusterCount;
				if (stockBusterCount >= 1)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x, y);
				}
				if (stockBusterCount >= 2)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x + 13, y);
				}
				if (stockBusterCount >= 3)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x, y + 11);
				}
				if (stockBusterCount >= 4)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(180, x + 13, y + 11);
				}
			}
			if (level.mainPlayer.weapons.Count > 1)
			{
				drawWeaponSwitchHUD();
			}
			else if (level.mainPlayer.weapons.Count == 1 && level.mainPlayer.weapons[0] is MechMenuWeapon)
			{
				drawWeaponSwitchHUD();
			}
			if (mainPlayer.character != null && mainPlayer.isAxl && mainPlayer.axlBulletType != 0) {
				Global.sprites["nhud_axl_ammo"].drawToHUD(0, 4f, 151f);
				Helpers.drawTextStd(TCat.HUD, "x" + mainPlayer.axlBulletAmmo[mainPlayer.axlBulletType],
					17f, 152f,
					Alignment.Left, outline: true,
					32u
				);
			}
		}
		if (!Global.level.is1v1())
		{
			drawKillFeed();
		}
		drawTopHUD();
		if (Global.level.isTraining())
		{
			drawDpsIfSet(40);
		}
		if (isOver)
		{
			drawWinScreen();
		}
		else
		{
			int startY = (Options.main.showFPS ? 201 : 208);
			if (!Menu.inMenu && !Global.hideMouse && Options.main.showInGameMenuHUD && !shouldDrawRadar())
			{
				Helpers.drawTextStd(TCat.HUD, Helpers.controlText("[ESC]: Menu"), Global.screenW-8, startY, Alignment.Right, outline: true, 18u);
				Helpers.drawTextStd(TCat.HUD, Helpers.controlText("[TAB]: Score"), Global.screenW-8, startY + 7, Alignment.Right, outline: true, 18u);
			}
			drawRespawnHUD();
		}
		drawingScoreboard = false;
		if (!Menu.inControlMenu && level.mainPlayer.input.isHeldMenu("scoreboard"))
		{
			drawingScoreboard = true;
			drawScoreboard();
		}
		if (level.isAfkWarn())
		{
			Helpers.drawTextStd(TCat.HUD, "Warning: Time before AFK Kick: " + Global.level.afkWarnTimeAmount(), Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
		}
		else if (Global.serverClient != null && Global.serverClient.isLagging() && hudErrorMsgTime == 0f)
		{
			Helpers.drawTextStd(TCat.HUD, Helpers.controlText("Connectivity issues detected."), Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
		}
		else if (mainPlayer?.character?.possessTarget != null)
		{
			Helpers.drawTextStd(TCat.HUD, Helpers.controlText("Hold [JUMP] to possess " + mainPlayer.character.possessTarget.player.name), Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
		}
		else if (hudErrorMsgTime > 0f)
		{
			Helpers.drawTextStd(TCat.HUD, hudErrorMsg, Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
		}
		else
		{
			Player player2 = mainPlayer;
			if (player2 != null && player2.isKaiserViralSigma())
			{
				string msg = "";
				if (mainPlayer.character.canKaiserSpawn(out spawnPos))
				{
					msg += "[JUMP]: Relocate";
				}
				if (msg != "")
				{
					Helpers.drawTextStd(TCat.HUD, Helpers.controlText(msg), Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
				}
			}
			else if (mainPlayer?.character?.charState is ViralSigmaPossess vsp && vsp.target != null)
			{
				Helpers.drawTextStd(TCat.HUD, "Controlling possessed player " + vsp.target.player.name, Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
			}
			else
			{
				Player player3 = mainPlayer;
				if (player3 != null && player3.isPossessed() && mainPlayer.possesser != null)
				{
					Helpers.drawTextStd(TCat.HUD, mainPlayer.possesser.name + " is possessing you!", Global.halfScreenW - 2, 50f, Alignment.Center, outline: true, 24u);
				}
			}
		}
		if (currentVoteKick != null)
		{
			currentVoteKick.render();
		}
		else if (level.mainPlayer.isSpectator && !Menu.inMenu)
		{
			if (level.specPlayer == null)
			{
				Helpers.drawTextStd(TCat.HUD, "Now spectating: (No player to spectate)", Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
			}
			else
			{
				string deadMsg = ((level.specPlayer.character == null) ? " (dead)" : "");
				Helpers.drawTextStd(TCat.HUD, "Now spectating: " + level.specPlayer.name + deadMsg, Global.halfScreenW, 180f, Alignment.Center, outline: true, 24u);
				Helpers.drawTextStd(TCat.HUD, "Left/Right: Change Spectated Player", Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
			}
		}
		else if (level.mainPlayer.aiTakeover)
		{
			Helpers.drawTextStd(TCat.HUD, "AI Takeover active. Press F12 to stop.", Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
		}
		else if (level.mainPlayer.isDisguisedAxl)
		{
			Helpers.drawTextStd(TCat.HUD, "Disguised as " + level.mainPlayer.disguise.targetName, Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
		}
		else if (level.mainPlayer.isPuppeteer() && level.mainPlayer.currentMaverick != null && level.mainPlayer.weapon is MaverickWeapon mw)
		{
			if (level.mainPlayer.currentMaverick.isPuppeteerTooFar())
			{
				Helpers.drawTextStd(TCat.HUD, mw.displayName + " too far to control", Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
			}
			else
			{
				Helpers.drawTextStd(TCat.HUD, "Controlling " + mw.displayName, Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
			}
		}
		else
		{
			Character chara = level.mainPlayer.character;
			if (chara != null && mainPlayer.weapon is MechMenuWeapon && chara.isVileMK5Linked())
			{
				string rideArmorName = level.mainPlayer.character.vileStartRideArmor?.getRaTypeFriendlyName() ?? "Ride Armor";
				Helpers.drawTextStd(TCat.HUD, "Controlling " + rideArmorName, Global.halfScreenW, 190f, Alignment.Center, outline: true, 24u);
			}
		}
		drawDiagnostics();
		if (Global.level.mainPlayer.isAxl)
		{
			_ = Global.level.mainPlayer.character;
		}
		if (level.mainPlayer.isX && (level.mainPlayer.hasHelmetArmor(2) || level.mainPlayer.hasHelmetArmor((int)ArmorId.Xtreme)))
		{
			Player mostRecentlyScanned = null;
			foreach (Player player in level.players)
			{
				if (player.tagged && player.character != null)
				{
					mostRecentlyScanned = player;
					break;
				}
			}
			if (mostRecentlyScanned != null)
			{
				drawObjectiveNavpoint(mostRecentlyScanned.name, mostRecentlyScanned.character.getCenterPos());
			}
		}
		if (level.isNon1v1Elimination() && virusStarted > 0)
		{
			drawObjectiveNavpoint("Safe Zone", safeZonePoint);
		}
		if (shouldDrawRadar() && !Menu.inMenu)
		{
			drawRadar();
		}
		if (!level.mainPlayer.isX || !(level.mainPlayer.character?.charState is XReviveStart xrs))
		{
			return;
		}
		Character character = level.mainPlayer.character;
		float boxHeight = xrs.boxHeight;
		float boxEndY = 219f;
		float boxStartY = boxEndY - boxHeight;
		if (character.pos.y - level.camCenterY > 0f)
		{
			boxStartY = 5f;
			boxEndY = 5f + boxHeight;
			boxStartY += xrs.boxOffset;
			boxEndY += xrs.boxOffset;
		}
		else
		{
			boxStartY -= xrs.boxOffset;
			boxEndY -= xrs.boxOffset;
		}
		DrawWrappers.DrawRect(5f, boxStartY, 293f, boxEndY, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
		Helpers.drawTextStd(TCat.HUD, xrs.dialogLine1, 55f, boxStartY + boxHeight * 0.3f, Alignment.Left, outline: true, 22u);
		Helpers.drawTextStd(TCat.HUD, xrs.dialogLine2, 55f, boxStartY + boxHeight * 0.55f, Alignment.Left, outline: true, 22u);
		if (xrs.dialogLine1.Length > 0)
		{
			int index = 0;
			if (xrs.state == 1 || xrs.state == 3)
			{
				index = (Global.isOnFrameCycle(15) ? 1 : 0);
			}
			Global.sprites["drlight_portrait"].drawToHUD(index, 15f, boxStartY + boxHeight * 0.5f);
		}
	}

	public void setHUDErrorMessage(Player player, string message, bool playSound = true, bool resetCooldown = false)
	{
		if (player != level.mainPlayer)
		{
			return;
		}
		if (resetCooldown)
		{
			hudErrorMsgTime = 0f;
		}
		if (hudErrorMsgTime == 0f)
		{
			hudErrorMsg = message;
			hudErrorMsgTime = 2f;
			if (playSound)
			{
				Global.playSound("error");
			}
		}
	}

	public bool shouldDrawRadar()
	{
		if (Global.level.isRace())
		{
			return true;
		}
		if (level.is1v1())
		{
			return false;
		}
		if (level.mainPlayer == null)
		{
			return false;
		}
		if (this is RaidBoss) {
			return true;
		}
		if (level.mainPlayer.isX && level.mainPlayer.hasHelmetArmor(3))
		{
			return true;
		}
		if (level.mainPlayer.isAxl && level.boundBlasterAltProjs.Any((BoundBlasterAltProj b) => b.state == 1))
		{
			return true;
		}
		if (level.mainPlayer.isSigma && level.mainPlayer.currentMaverick == null && (level.mainPlayer.isPuppeteer() || level.mainPlayer.isSummoner()))
		{
			return level.mainPlayer.mavericks.Count > 0;
		}
		if (level.mainPlayer.isSigma && level.mainPlayer.currentMaverick != null)
		{
			if (level.mainPlayer.isPuppeteer())
			{
				return level.mainPlayer.health > 0f;
			}
			if (level.mainPlayer.isSummoner())
			{
				return level.mainPlayer.mavericks.Count > 1;
			}
		}
		if (level.mainPlayer.isVile && level.mainPlayer.hasModule(VileModuleIds.NightOwl)) {
			return true;
		}
		return false;
	}

	private void drawRadar()
	{
		List<Point> revealedSpots = new List<Point>();
		float revealedRadius = 0;
		if (level.mainPlayer.isX)
		{
			revealedSpots.Add(new Point(level.camX + (float)(Global.viewScreenW / 2u), level.camY + (float)(Global.viewScreenH / 2u)));
			revealedRadius = (float)Global.viewScreenW * 1.5f;
		}
		else if (level.mainPlayer.isSigma)
		{
			foreach (Maverick maverick in level.mainPlayer.mavericks)
			{
				if (maverick != level.mainPlayer.currentMaverick || level.mainPlayer.isAlivePuppeteer())
				{
					revealedSpots.Add(maverick.pos);
				}
			}
			revealedRadius = (float)Global.viewScreenW * 0.5f;
		}
		else if (level.mainPlayer.isAxl)
		{
			foreach (BoundBlasterAltProj bbAltProj in level.boundBlasterAltProjs)
			{
				revealedSpots.Add(bbAltProj.pos);
			}
			revealedRadius = Global.viewScreenW;
		}
		else if (level.mainPlayer.isVile && level.mainPlayer.hasModule(VileModuleIds.NightOwl)) {
			if (level.mainPlayer.character != null) {
				revealedSpots.Add(level.mainPlayer.character.pos);
				if (level.mainPlayer.character?.vileStartRideArmor != null
					&& level.mainPlayer.character.vileStartRideArmor.rideArmorState is not RACalldown
					&& level.mainPlayer.character.vileStartRideArmor.rideArmorState is not RADropIn
				) {
					revealedSpots.Add(level.mainPlayer.character.vileStartRideArmor.pos);
				}
			}
			revealedRadius = (float)Global.viewScreenW * 1.5f;
		}
		if (Global.level.isRace() || Global.level.mainPlayer.isRaidBoss) {
			revealedRadius = (float)Global.viewScreenW;
		}
		float borderThickness = 1f;
		float dotRadius = 0.75f;
		if (Global.level.isRace() || this is RaidBoss)
		{
			revealedSpots.Add(new Point(level.camX, level.camY));
			revealedRadius = float.MaxValue;
			//borderThickness = 0.5f;
			dotRadius = 0.75f;
		}
		Global.radarRenderTexture.Clear(Color.Transparent);
		RenderStates states = new RenderStates(Global.radarRenderTexture.Texture);
		states.BlendMode = new BlendMode(BlendMode.Factor.SrcColor, BlendMode.Factor.Zero, BlendMode.Equation.Add);
		float scaleW = level.scaleW;
		float scaleH = level.scaleH;
		float scaledW = level.scaledW;
		float scaledH = level.scaledH;
		float radarX = 292f - scaledW;
		float radarY = 218f - scaledH;
		RectangleShape rect = new RectangleShape(new Vector2f(scaledW * 4f, scaledH * 4f));
		rect.Position = new Vector2f(0f, 0f);
		rect.FillColor = new Color(0, 0, 0, 224);
		Global.radarRenderTexture.Draw(rect, states);
		float camStartX = level.camX * scaleW;
		float camStartY = level.camY * scaleH;
		float camEndX = (level.camX + (float)Global.viewScreenW) * scaleW;
		float camEndY = (level.camY + (float)Global.viewScreenH) * scaleH;
		foreach (Point item in revealedSpots)
		{
			float pxPos = item.x * scaleW * 4f;
			float pyPos = item.y * scaleH * 4f;
			float radius = revealedRadius * scaleW * 4f;
			CircleShape circle1 = new CircleShape(radius);
			circle1.FillColor = new Color(128, 128, 128, 192);
			circle1.Position = new Vector2f(pxPos - radius, pyPos - radius);
			Global.radarRenderTexture.Draw(circle1, states);
		}
		Global.radarRenderTexture.Display();
		SFML.Graphics.Sprite sprite = new SFML.Graphics.Sprite(Global.radarRenderTexture.Texture);
		sprite.Position = new Vector2f(radarX, radarY);
		sprite.Scale = new Vector2f(0.25f, 0.25f);
		Global.window.SetView(DrawWrappers.hudView);
		Global.window.Draw(sprite);
		if (level.mainPlayer.isSigma)
		{
			foreach (Maverick maverick2 in level.mainPlayer.mavericks)
			{
				if (maverick2 != level.mainPlayer.currentMaverick || level.mainPlayer.isAlivePuppeteer())
				{
					float xPos3 = maverick2.pos.x * scaleW;
					float yPos3 = maverick2.pos.y * scaleH;
					DrawWrappers.DrawCircle(radarX + xPos3, radarY + yPos3, dotRadius, filled: true, new Color(byte.MaxValue, 128, 0), 0f, 1000000L, isWorldPos: false);
				}
			}
		}
		if (level.mainPlayer.isVile
			&& level.mainPlayer.character?.vileStartRideArmor != null
			&& level.mainPlayer.character.vileStartRideArmor.rideArmorState is not RACalldown
			&& level.mainPlayer.character.vileStartRideArmor.rideArmorState is not RADropIn
		) {
			float xPosR = level.mainPlayer.character.vileStartRideArmor.pos.x * scaleW;
			float yPosR = level.mainPlayer.character.vileStartRideArmor.pos.y * scaleH;
			DrawWrappers.DrawCircle(
				radarX + xPosR, radarY + yPosR,
				dotRadius, filled: true,
				new Color(255, 128, 0), 0f, 1000000L,
				isWorldPos: false
			);
		}
		if (level.isRace())
		{
			float xPos2 = level.goal.pos.x * scaleW;
			float yPos2 = level.goal.pos.y * scaleH;
			DrawWrappers.DrawCircle(radarX + xPos2, radarY + yPos2, dotRadius, filled: true, Color.White, 0f, 1000000L, isWorldPos: false);
		}
		foreach (Player player in level.nonSpecPlayers())
		{
			if (player.character == null || player.character.isStealthy(level.mainPlayer.alliance) || (player.isMainPlayer && player.isDead))
			{
				continue;
			}
			float xPos = player.character.pos.x * scaleW;
			float yPos = player.character.pos.y * scaleH;
			Color color = (player.isMainPlayer ? Color.Green : ((player.alliance != level.mainPlayer.alliance) ? Color.Red : Color.Yellow));
			if (xPos < 0f || xPos > scaledW || yPos < 0f || yPos > scaledH)
			{
				continue;
			}
			foreach (Point spot in revealedSpots)
			{
				if (player.isMainPlayer || new Point(xPos, yPos).distanceTo(new Point(spot.x * scaleW, spot.y * scaleH)) < revealedRadius * scaleW)
				{
					DrawWrappers.DrawCircle(radarX + xPos, radarY + yPos, dotRadius, filled: true, color, 0f, 1000000L, isWorldPos: false);
					break;
				}
			}
		}
		DrawWrappers.DrawRect(radarX, radarY, 292f, 218f, filled: true, Color.Transparent, borderThickness, 1000000L, isWorldPos: false, Color.White);
		DrawWrappers.DrawRect(radarX + camStartX, radarY + camStartY, radarX + camEndX, radarY + camEndY, filled: true, new Color(0, 0, 0, 0), borderThickness * 0.5f, 1000000L, isWorldPos: false, new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue));
	}

	public void draw1v1PlayerTopHUD(Player player, HUDHealthPosition position)
	{
		if (player != null)
		{
			Color outlineColor = (isTeamMode ? Helpers.getAllianceColor(player) : Helpers.DarkBlue);
			bool isLeft = position == HUDHealthPosition.Left || position == HUDHealthPosition.TopLeft || position == HUDHealthPosition.BotLeft;
			bool num = position != HUDHealthPosition.BotLeft && position != HUDHealthPosition.BotRight;
			float lifeX = (isLeft ? 10u : 288u);
			float lifeY = (num ? 10u : 214u);
			float nameX = (isLeft ? 20u : 278u);
			float nameY = (num ? 5u : 209u);
			float deathX = (isLeft ? 11u : 289u);
			float deathY = (num ? 18u : 198u);
			Global.sprites["hud_life"].drawToHUD(player.getHudLifeSpriteIndex(), lifeX, lifeY);
			string name = player.name;
			int alignment = ((!isLeft) ? 2 : 0);
			Color? outlineColor2 = outlineColor;
			Helpers.drawTextStd(TCat.HUD, name, nameX, nameY, (Alignment)alignment, outline: true, 24u, null, outlineColor2);
			string deathScore = player.getDeathScore();
			outlineColor2 = outlineColor;
			Helpers.drawTextStd(TCat.HUD, deathScore, deathX, deathY, Alignment.Center, outline: true, 24u, null, outlineColor2);
		}
	}

	public void draw1v1TopHUD()
	{
		draw1v1PlayerTopHUD(hudTopLeftPlayer, HUDHealthPosition.TopLeft);
		draw1v1PlayerTopHUD(hudTopRightPlayer, HUDHealthPosition.TopRight);
		draw1v1PlayerTopHUD(hudLeftPlayer, HUDHealthPosition.Left);
		draw1v1PlayerTopHUD(hudRightPlayer, HUDHealthPosition.Right);
		draw1v1PlayerTopHUD(hudBotLeftPlayer, HUDHealthPosition.BotLeft);
		draw1v1PlayerTopHUD(hudBotRightPlayer, HUDHealthPosition.BotRight);
		if (remainingTime.HasValue)
		{
			string timeStr = new TimeSpan(0, 0, MathF.Ceiling(remainingTime.Value)).ToString("m\\:ss");
			Helpers.drawTextStd(TCat.HUD, timeStr, Global.halfScreenW, 5f, Alignment.Center, outline: true, 32u, getTimeColor());
		}
	}

	public void assignPlayerHUDPositions()
	{
		List<Player> nonSpecPlayers = level.players.FindAll((Player p) => p.is1v1Combatant && p != mainPlayer);
		if (mainPlayer != null)
		{
			nonSpecPlayers.Insert(0, mainPlayer);
		}
		if (nonSpecPlayers.Count <= 2)
		{
			hudLeftPlayer = nonSpecPlayers.ElementAtOrDefault(0);
			hudRightPlayer = nonSpecPlayers.ElementAtOrDefault(1);
			return;
		}
		if (nonSpecPlayers.Count == 3 && mainPlayer != null)
		{
			if (!isTeamMode)
			{
				hudLeftPlayer = nonSpecPlayers[0];
				hudTopRightPlayer = nonSpecPlayers[1];
				hudBotRightPlayer = nonSpecPlayers[2];
				return;
			}
			_ = mainPlayer.alliance;
			List<Player> mainPlayerAllies = nonSpecPlayers.FindAll((Player p) => p != mainPlayer && p.alliance == mainPlayer.alliance);
			if (mainPlayerAllies.Count == 0)
			{
				hudLeftPlayer = nonSpecPlayers[0];
				hudTopRightPlayer = nonSpecPlayers[1];
				hudBotRightPlayer = nonSpecPlayers[2];
				return;
			}
			hudTopLeftPlayer = nonSpecPlayers[0];
			hudBotLeftPlayer = mainPlayerAllies[0];
			hudRightPlayer = nonSpecPlayers.FirstOrDefault((Player p) => p != nonSpecPlayers[0] && p != mainPlayerAllies[0]);
			return;
		}
		if (nonSpecPlayers.Count == 4 && mainPlayer != null && isTeamMode)
		{
			int allyIndex = nonSpecPlayers.FindIndex((Player p) => p != mainPlayer && p.alliance == mainPlayer.alliance);
			if (allyIndex != -1)
			{
				Player temp = nonSpecPlayers[2];
				nonSpecPlayers[2] = nonSpecPlayers[allyIndex];
				nonSpecPlayers[allyIndex] = temp;
			}
		}
		hudTopLeftPlayer = nonSpecPlayers.ElementAtOrDefault(0);
		hudTopRightPlayer = nonSpecPlayers.ElementAtOrDefault(1);
		hudBotLeftPlayer = nonSpecPlayers.ElementAtOrDefault(2);
		hudBotRightPlayer = nonSpecPlayers.ElementAtOrDefault(3);
	}

	public void renderHealthAndWeapons()
	{
		if (!level.is1v1() && !level.levelData.isTraining())
		{
			renderHealthAndWeapon(level.mainPlayer, HUDHealthPosition.Left);
			if (this is RaidBoss) {
				renderRaidBossHealth();
			}
			return;
		}
		if (!hudPositionsAssigned)
		{
			assignPlayerHUDPositions();
			hudPositionsAssigned = true;
		}
		renderHealthAndWeapon(hudTopLeftPlayer, HUDHealthPosition.TopLeft);
		renderHealthAndWeapon(hudTopRightPlayer, HUDHealthPosition.TopRight);
		renderHealthAndWeapon(hudLeftPlayer, HUDHealthPosition.Left);
		renderHealthAndWeapon(hudRightPlayer, HUDHealthPosition.Right);
		renderHealthAndWeapon(hudBotLeftPlayer, HUDHealthPosition.BotLeft);
		renderHealthAndWeapon(hudBotRightPlayer, HUDHealthPosition.BotRight);
	}

	public enum EnergyBarType {
		None,
		Main,
		Second,
		Third,
	}

	public void renderHealthAndWeapon(Player player, HUDHealthPosition position)
	{
		if (player != null && (!level.is1v1() || player.deaths < playingTo))
		{
			renderHealth(player, position, isMech: false);
			if (player.isHunters) {
				return; 
			}
			else {
				int weaponBarType = renderHealth(player, position, isMech: true);
				if (weaponBarType != (int)EnergyBarType.None) {
					renderWeapon(player, position, weaponBarType);
				}
			}
		}
	}

	public void renderRaidBossHealth() {
		if (level.mainPlayer.alliance == 1) {
			return;
		}
		Player raidBoss = null;
		foreach (Player player in level.players) {
			if (player.alliance == 1 && !player.isSpectator)  {
				raidBoss = player;
				break;
			}
		}
		if (raidBoss == null) {
			return;
		}
		renderHealth(raidBoss, HUDHealthPosition.Right, isMech: false);
	}

	public Point getHUDHealthPosition(HUDHealthPosition position, int energyBarType)
	{
		float x = 10f;
		if (position == HUDHealthPosition.Right ||
			position == HUDHealthPosition.TopLeft ||
			position == HUDHealthPosition.BotLeft
		) {
			x = 288;
			if (energyBarType > 1) {
				x -= 15 * (energyBarType - 1);
			}
		} else {
			x = 10f;
			if (energyBarType > 1) {
				x += 15 * (energyBarType - 1);
			}
		}

		float y = 112f;
		switch (position)
		{
		case HUDHealthPosition.TopLeft:
		case HUDHealthPosition.TopRight:
			y -= 27f;
			break;
		case HUDHealthPosition.BotLeft:
		case HUDHealthPosition.BotRight:
			y += 61f;
			break;
		}

		return new Point(x, y);
	}

	public int renderHealth(Player player, HUDHealthPosition position, bool isMech, bool forceThird = false)
	{
		bool renderMech = false;
		int weaponBarType = (int)EnergyBarType.Second;
		string spriteName = "hud_health_base";
		float health = player.health;
		float maxHealth = player.maxHealth;
		float twoLayerHealth = player.shieldHealth;
		bool isMaverick = false;
		Point hUDHealthPosition = getHUDHealthPosition(position, (int)EnergyBarType.Main);
		float baseX = hUDHealthPosition.x;
		float baseY = hUDHealthPosition.y;

		if (player.currentMaverick != null && (isMech || player.isTagTeam() || Global.level.is1v1()))
		{
			health = player.currentMaverick.health;
			maxHealth = player.currentMaverick.maxHealth;
			twoLayerHealth = player.currentMaverick.shieldHealth;
			if (player.isPuppeteer() && !Global.level.is1v1()) {
				baseX = getHUDHealthPosition(position, (int)EnergyBarType.Second).x;
				isMaverick = true;
				weaponBarType = (int)EnergyBarType.Third;
			}
			renderMech = true;
		}
		int frameIndex = player.charNum;
		if (player.isDisguisedAxl)
		{
			frameIndex = 3;
		}

		RideArmor targetRide = null;
		if (isMech && !isMaverick && player.character != null) {
			if (player.character?.rideArmor != null && !forceThird) {
				targetRide = player.character.rideArmor;
				weaponBarType = (int)EnergyBarType.None;
				baseX = getHUDHealthPosition(position, (int)EnergyBarType.Second).x;

				if (player.character.isVileMK5 == true &&
					player.character.vileStartRideArmor != null &&
					player.character.vileStartRideArmor != player.character.rideArmor
				) {
					renderHealth(player, position, true, true);
				}
				if (player.character.isVileMK1 &&
					player.isPilotVile() &&
					player.character.vileStartRideArmor != null &&
					player.character.vileStartRideArmor.isPilotRide &&
					player.character.vileStartRideArmor == player.character.rideArmor
				) {
					weaponBarType = (int)EnergyBarType.Second;
					baseX = getHUDHealthPosition(position, (int)EnergyBarType.Third).x;
				}
			}
			else if (player.character?.isVileMK5 == true && player.character?.vileStartRideArmor != null) {
				targetRide = player.character.vileStartRideArmor;
				if (targetRide.raNum != 5) {
					baseX = getHUDHealthPosition(position, (int)EnergyBarType.Third).x;
				} else {
					targetRide = null;
				}
			}
		}
		if (targetRide != null) {
			spriteName = "hud_health_base_mech";
			health = targetRide.health;
			maxHealth = targetRide.maxHealth;
			twoLayerHealth = targetRide.goliathHealth;
			frameIndex = targetRide.raNum;
			if (targetRide.raNum == 5) {
				frameIndex = 0;
			}
			renderMech = true;
		}
		if (player.isHunters) {
			frameIndex = 0;
			spriteName = "hud_health_hunter";

			if (player.character?.maverickHunters?[player.character.selectedHunter] == null) {
				health = 0;
				maxHealth = 10;
				twoLayerHealth = 0;
			} else {
				health = (float)player.character.maverickHunters[player.character.selectedHunter].health;
				maxHealth = (float)player.character.maverickHunters[player.character.selectedHunter].maxHealth;
				twoLayerHealth = (float)player.character.maverickHunters[player.character.selectedHunter].shieldHealth;
			}
		}
		if (isMech && player.character?.rideChaser != null)
		{
			spriteName = "hud_health_base_bike";
			health = player.character.rideChaser.health;
			maxHealth = player.character.rideChaser.maxHealth;
			frameIndex = 0;
			baseX = getHUDHealthPosition(position, (int)EnergyBarType.Second).x;
			weaponBarType = (int)EnergyBarType.None;
			renderMech = true;
		}
		if (isMech && !renderMech) {
			return weaponBarType;
		}
		maxHealth /= player.getHealthModifier();
		health /= player.getHealthModifier();
		twoLayerHealth /= player.getHealthModifier();
		baseY += 25f;
		string healthBaseSprite = spriteName;
		Global.sprites[healthBaseSprite].drawToHUD(frameIndex, baseX, baseY);
		baseY -= 16f;
		for (int i = 0; i < MathF.Ceiling(maxHealth); i++)
		{
			if (i < MathF.Ceiling(health))
			{
				int barIndex = 0;
				Character character = player.character;
				if (character != null && !renderMech) {
					if (character.isHyperX || character.isLastStand ||
						character.player.isAxl && character.player.darknessTrigger ||
						character.charState is XRevive ||
						character.charState is ResistDeathVile
					) {
						decimal healthPercentage = (decimal)player.health / (decimal)player.maxHealth;
						barIndex = 1;
						if (healthPercentage <= 0.25m) {
							barIndex = 5;
						} else if (healthPercentage <= 0.5m) {
							barIndex = 4;
						} else if (healthPercentage <= 0.75m) {
							barIndex = 3;
						}
					}
				}
				Global.sprites["hud_health_full"].drawToHUD(barIndex, baseX, baseY);
			}
			else
			{
				Global.sprites["hud_health_empty"].drawToHUD(0, baseX, baseY);
			}

			if (twoLayerHealth > 0f) {
				if (i + MathF.Ceiling(maxHealth) * 4 < MathF.Ceiling(twoLayerHealth)) {
					Global.sprites["hud_weapon_full"].drawToHUD(19, baseX, baseY);
				}
				else if (i + MathF.Ceiling(maxHealth) * 3 < MathF.Ceiling(twoLayerHealth)) {
					Global.sprites["hud_weapon_full"].drawToHUD(44, baseX, baseY);
				}
				else if (i + MathF.Ceiling(maxHealth) * 2 < MathF.Ceiling(twoLayerHealth)) {
					Global.sprites["hud_weapon_full"].drawToHUD(11, baseX, baseY);
				}
				else if (i + MathF.Ceiling(maxHealth) < MathF.Ceiling(twoLayerHealth)) {
					Global.sprites["hud_weapon_full"].drawToHUD(60, baseX, baseY);
				}
				else if (i < MathF.Ceiling(twoLayerHealth)) {
					Global.sprites["hud_health_full"].drawToHUD(2, baseX, baseY);
				}
			}
			baseY -= 2f;
		}
		Global.sprites["hud_health_top"].drawToHUD(0, baseX, baseY);
		return weaponBarType;
	}

	public void renderAmmo(Player player, float baseX, ref float baseY,
		int baseIndex, int barIndex, float ammo, float grayAmmo = 0f, float maxAmmo = 32
	) {
		baseY += 25f;
		Global.sprites["hud_weapon_base"].drawToHUD(baseIndex, baseX, baseY);
		baseY -= 16f;

		// Puppeteer energy bars.
		bool forceSmallBarsOff = false;
		if (maxAmmo <= 18 || !Options.main.smallBarsEx) {
			forceSmallBarsOff = true;
		}
		// Small bars option.
		float ammoDisplayMultiplier = 1;
		if (Options.main.smallBars && !forceSmallBarsOff) {
			ammoDisplayMultiplier = 0.5f;
		}

		for (int i = 0; i < MathF.Ceiling(maxAmmo * ammoDisplayMultiplier); i++)
		{
			if ((double)i < Math.Ceiling(ammo * ammoDisplayMultiplier))
			{
				if (ammo < grayAmmo)
				{
					Global.sprites["hud_weapon_full"].drawToHUD(30, baseX, baseY);
				}
				else
				{
					Global.sprites["hud_weapon_full"].drawToHUD(barIndex, baseX, baseY);
				}
			}
			else
			{
				Global.sprites["hud_health_empty"].drawToHUD(0, baseX, baseY);
			}
			baseY -= 2f;
		}
		Global.sprites["hud_health_top"].drawToHUD(0, baseX, baseY);
	}

	public bool shouldDrawWeaponAmmo(Player player, Weapon weapon)
	{
		if (weapon == null)
		{
			return false;
		}
		if (weapon.index == 0 && !(weapon is Buster))
		{
			return false;
		}
		if (weapon is AbsorbWeapon)
		{
			return false;
		}
		if (weapon is DNACore)
		{
			return false;
		}
		if (weapon is AssassinBullet)
		{
			return false;
		}
		if (weapon is UndisguiseWeapon)
		{
			return false;
		}
		if (weapon is NovaStrikeSeraph && level.isHyper1v1())
		{
			return false;
		}
		if (weapon is Buster)
		{
			return false;
		}
		return true;
	}

	public void renderWeapon(Player player, HUDHealthPosition position, int weaponBarType = (int)EnergyBarType.Second)
	{
		Point hUDHealthPosition = getHUDHealthPosition(position, weaponBarType);
		float baseX = hUDHealthPosition.x;
		float baseY = hUDHealthPosition.y;
		bool forceSmallBarsOff = false;

		// Small bars option.
		float ammoDisplayMultiplier = 1 / player.weapon.ammoDisplayScale;
		if (!player.weapon.allowSmallBar) {
			forceSmallBarsOff = true;
		}
		if (Options.main.smallBars && !forceSmallBarsOff) {
			ammoDisplayMultiplier = 1 / player.weapon.ammoDisplayScaleSmall;
		}

		if (player.isSigma)
		{
			if (player.character == null || (player.isSigma3() && player.currentMaverick == null) || (player.isSigma1() && player.character.isHyperSigmaBS.getValue()))
			{
				return;
			}
			if (player.isMainPlayer && player.currentMaverick is StormEagle se && se.ammo < 32f)
			{
				renderAmmo(player, baseX, ref baseY, 44, 38, player.currentMaverick.ammo);
			}
			else if (player.isMainPlayer && player.currentMaverick is MorphMoth && player.currentMaverick.ammo < 32f)
			{
				renderAmmo(player, baseX, ref baseY, 53, 42, player.currentMaverick.ammo);
			}
			else if (player.isMainPlayer && player.currentMaverick is MorphMothCocoon)
			{
				renderAmmo(player, baseX, ref baseY, 52, 41, player.currentMaverick.ammo);
			}
			else if (player.isMainPlayer && player.currentMaverick is CrystalSnail cs && player.currentMaverick.ammo < 32f && !cs.noShell)
			{
				renderAmmo(player, baseX, ref baseY, 54, 43, player.currentMaverick.ammo);
			}
			else if (player.isMainPlayer && player.currentMaverick is ArmoredArmadillo)
			{
				renderAmmo(player, baseX, ref baseY, 56, 45, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is StingChameleon)
			{
				renderAmmo(player, baseX, ref baseY, 57, 46, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is BoomerKuwanger)
			{
				renderAmmo(player, baseX, ref baseY, 58, 47, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is MagnaCentipede)
			{
				renderAmmo(player, baseX, ref baseY, 59, 48, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is FakeZero)
			{
				renderAmmo(player, baseX, ref baseY, 60, 49, player.currentMaverick.ammo, 2f, player.currentMaverick.maxAmmo);
			}
			if (player.isSigma2() && player.character.isHyperSigmaBS.getValue() && player.currentMaverick == null)
			{
				renderAmmo(player, baseX, ref baseY, 61, 50, player.sigmaAmmo, player.weapon.getAmmoUsage(0));
			}
			else if (player.isMainPlayer && player.currentMaverick is BubbleCrab)
			{
				renderAmmo(player, baseX, ref baseY, 62, 51, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is WheelGator wg) {
				float ammoLevel = wg.ammo;
				int ammoColor = 17;
				if (wg.damageEaten > 0) {
					ammoLevel = MathF.Ceiling((wg.damageEaten / 3f) * 12f);
					ammoColor = 5;
				}
				renderAmmo(
					player, baseX, ref baseY,
					3, ammoColor,
					ammoLevel,
					maxAmmo: wg.maxAmmo
				);
			}
			else if (player.isMainPlayer && player.currentMaverick is VoltCatfish)
			{
				renderAmmo(player, baseX, ref baseY, 65, 54, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is DrDoppler)
			{
				renderAmmo(player, baseX, ref baseY, 66, 55, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is ToxicSeahorse)
			{
				renderAmmo(player, baseX, ref baseY, 67, 56, player.currentMaverick.ammo, 8f);
			}
			else if (player.isMainPlayer && player.currentMaverick is BlastHornet bh && bh.ammo < 32f)
			{
				renderAmmo(player, baseX, ref baseY, 68, 57, player.currentMaverick.ammo);
			}
			else if (player.isMainPlayer && player.currentMaverick is LaunchOctopus)
			{
				renderAmmo(player, baseX, ref baseY, 71, 60, player.currentMaverick.ammo);
			}
			else
			{
				if (!player.isMainPlayer || player.currentMaverick != null)
				{
					return;
				}
				int hudWeaponBaseIndex = 50;
				int hudWeaponFullIndex = 39;
				int floorOrCeil = MathF.Ceiling(player.sigmaAmmo * ammoDisplayMultiplier);
				if (player.isSigma1()) {
					floorOrCeil = MathF.Floor(player.sigmaAmmo * ammoDisplayMultiplier);
				}
				if (player.isSigma2())
				{
					hudWeaponBaseIndex = 51;
					hudWeaponFullIndex = ((player.sigmaAmmo < 16f) ? 30 : 40);
					floorOrCeil = MathF.Floor(player.sigmaAmmo * ammoDisplayMultiplier);
				}
				baseY += 25f;
				Global.sprites["hud_weapon_base"].drawToHUD(hudWeaponBaseIndex, baseX, baseY);
				baseY -= 16f;
				for (int k = 0; k < player.sigmaMaxAmmo * ammoDisplayMultiplier; k++)
				{
					if ((double)k < floorOrCeil)
					{
						Global.sprites["hud_weapon_full"].drawToHUD(hudWeaponFullIndex, baseX, baseY);
					}
					else
					{
						Global.sprites["hud_health_empty"].drawToHUD(0, baseX, baseY);
					}
					baseY -= 2f;
				}
				Global.sprites["hud_health_top"].drawToHUD(0, baseX, baseY);
			}
			return;
		}
		if (player.isVile)
		{
			baseY += 25f;
			Global.sprites["hud_weapon_base"].drawToHUD(39, baseX, baseY);
			baseY -= 16f;
			for (int j = 0; j < MathF.Round(player.vileMaxAmmo * ammoDisplayMultiplier); j++)
			{
				if ((double)j < Math.Round(player.vileAmmo * ammoDisplayMultiplier))
				{
					Global.sprites["hud_weapon_full"].drawToHUD(32, baseX, baseY);
				}
				else
				{
					Global.sprites["hud_health_empty"].drawToHUD(0, baseX, baseY);
				}
				baseY -= 2f;
			}
			Global.sprites["hud_health_top"].drawToHUD(0, baseX, baseY);
			return;
		}
		Weapon weapon = player.weapon;
		if (player.isZero && !player.isZBusterZero()) {
			bool shouldDraw = player.isSaberZero() || (
				player.character != null && (
					player.character.isBlackZero() ||
					player.character.isAwakenedZero() ||
					player.character.isNightmareZero
				)
			);
			if (shouldDraw) {
				weapon = player.zeroGigaAttackWeapon;
			}
		}
		if (!shouldDrawWeaponAmmo(player, weapon))
		{
			return;
		}
		baseY += 25f;
		Global.sprites["hud_weapon_base"].drawToHUD(weapon.weaponBarBaseIndex, baseX, baseY);
		baseY -= 16f;
		for (int i = 0; i < MathF.Ceiling(weapon.maxAmmo * ammoDisplayMultiplier); i++)
		{
			double floorOrCeiling = Math.Ceiling(weapon.ammo * ammoDisplayMultiplier);
			if (weapon is RekkohaWeapon || weapon is GigaCrush || weapon is MegaCrush || weapon is NovaStrikeSeraph || weapon is ForceNovaStrike)
			{
				floorOrCeiling = Math.Floor(weapon.ammo * ammoDisplayMultiplier);
			}
			if ((double)i < floorOrCeiling)
			{
				int spriteIndex = weapon.weaponBarIndex;
				if ((weapon is RakuhouhaWeapon && weapon.ammo < 14)
					|| (weapon is RekkohaWeapon && weapon.ammo < 28)
					|| (weapon is CFlasher && weapon.ammo < 7)
					|| (weapon is ShinMessenkou && weapon.ammo < 14)
					|| (weapon is DarkHoldWeapon && weapon.ammo < 14)
					|| (weapon is GigaCrush && !weapon.canShoot(0, player))
					|| (weapon is NovaStrikeSeraph && !weapon.canShoot(0, player))
					|| (weapon is ForceNovaStrike && !weapon.canShoot(0, player))
					|| (weapon is HyperBuster hb && !hb.canShootIncludeCooldown(level.mainPlayer, 0))
					|| (weapon is MegaCrush && weapon.ammo < 14)
				) {
					spriteIndex = 30;
				}

				if (weapon is NovaStrikeSeraph
					&& i >= NovaStrikeSeraph.exAmmo * ammoDisplayMultiplier
					&& weapon.ammo >= NovaStrikeSeraph.exAmmo
				) {
					spriteIndex = 39;
				}
				Global.sprites["hud_weapon_full"].drawToHUD(spriteIndex, baseX, baseY);
			}
			else
			{
				Global.sprites["hud_health_empty"].drawToHUD(0, baseX, baseY);
			}
			baseY -= 2f;
		}
		Global.sprites["hud_health_top"].drawToHUD(0, baseX, baseY);
	}

	public void addKillFeedEntry(KillFeedEntry killFeed, bool sendRpc = false)
	{
		killFeedHistory.Add(killFeed.rawString());
		this.killFeed.Insert(0, killFeed);
		if (this.killFeed.Count > 4)
		{
			this.killFeed.Pop();
		}
		if (sendRpc)
		{
			killFeed.sendRpc();
		}
	}

	public void drawKillFeed()
	{
		uint fromRight = Global.screenW - 10;//288u;
		int fromTop = 10;
		int yDist = 12;
		for (int i = 0; i < this.killFeed.Count; i++)
		{
			KillFeedEntry killFeed = this.killFeed[i];
			string victimName = killFeed.victim?.name ?? "";
			if (killFeed.maverickKillFeedIndex.HasValue)
			{
				victimName = " (" + killFeed.victim.name + ")";
			}
			if (killFeed.specialVictim == 1 && killFeed.victim != null) {
				victimName = killFeed.victim.name + "'s RA";
			}
			string msg = "";
			string killersMsg = "";
			if (killFeed.killer == null)
			{
				msg = ((killFeed.victim == null || killFeed.customMessage != null) ? killFeed.customMessage : ((!killFeed.maverickKillFeedIndex.HasValue) ? (victimName + " died") : (killFeed.victim.name + "'s Maverick died")));
			}
			else
			{
				string killerMessage = "";
				if (killFeed.killer != killFeed.victim)
				{
					killerMessage = killFeed.killer.name;
				}
				string assisterMsg = "";
				if (killFeed.assister != null && killFeed.assister != killFeed.victim)
				{
					assisterMsg = killFeed.assister.name;
				}
				List<string> killerAndAssister = new List<string>();
				if (!string.IsNullOrEmpty(killerMessage))
				{
					killerAndAssister.Add(killerMessage);
				}
				if (!string.IsNullOrEmpty(assisterMsg))
				{
					killerAndAssister.Add(assisterMsg);
				}
				killersMsg = string.Join(" & ", killerAndAssister) + "    ";
				msg = killersMsg + victimName;
			}
			if (killFeed.killer == level.mainPlayer || killFeed.victim == level.mainPlayer || killFeed.assister == level.mainPlayer)
			{
				float msgLen = Helpers.measureTextStd(TCat.HUD, msg, outline: true, 24u).x;
				int msgHeight = 10;
				DrawWrappers.DrawRect((float)fromRight - msgLen - 2f, fromTop - 2 + i * yDist - msgHeight / 2, fromRight + 2, fromTop - 1 + msgHeight / 2 + i * yDist, filled: true, new Color(0, 0, 0, 128), 1f, 1000000L, isWorldPos: false, Color.White);
			}
			bool isKillerRed = killFeed.killer != null && killFeed.killer.alliance == 1 && isTeamMode;
			bool isVictimRed = killFeed.victim != null && killFeed.victim.alliance == 1 && isTeamMode;
			if (killFeed.victim == null)
			{
				isVictimRed = ((killFeed.customMessageAlliance != 0) ? true : false);
			}
			Color? outlineColor;
			if (killFeed.killer != null)
			{
				float nameLen = Helpers.measureTextStd(TCat.HUD, victimName, outline: true, 24u).x;
				string textStr = victimName;
				float x = fromRight;
				float y = fromTop + i * yDist - 5;
				outlineColor = (isVictimRed ? Helpers.DarkRed : Helpers.DarkBlue);
				Helpers.drawTextStd(TCat.HUDColored, textStr, x, y, Alignment.Right, outline: true, 24u, null, outlineColor);
				float victimNameWidth = Helpers.measureTextStd(TCat.Default, victimName, outline: true, 24u).x;
				string textStr2 = killersMsg;
				float x2 = (float)fromRight - victimNameWidth - Helpers.measureTextStd(TCat.Default, killersMsg, outline: true, 24u).x;;
				float y2 = fromTop + i * yDist - 5;
				outlineColor = (isKillerRed ? Helpers.DarkRed : Helpers.DarkBlue);
				Helpers.drawTextStd(TCat.HUDColored, textStr2, x2, y2, Alignment.Left, outline: true, 24u, null, outlineColor);
				if (killFeed.weaponIndex != null) {
					int weaponIndex = killFeed.weaponIndex.Value;
					weaponIndex = ((weaponIndex < Global.sprites["hud_killfeed_weapon"].frames.Count) ? weaponIndex : 0);
					Global.sprites["hud_killfeed_weapon"].drawToHUD(weaponIndex, (float)fromRight - nameLen - 13f, fromTop + i * yDist - 2);
				}
				if (killFeed.maverickKillFeedIndex.HasValue)
				{
					Global.sprites["hud_killfeed_weapon"].drawToHUD(killFeed.maverickKillFeedIndex.Value, (float)fromRight - nameLen + 3f, fromTop + i * yDist - 2);
				}
			}
			else
			{
				string textStr3 = msg;
				float x3 = fromRight;
				float y3 = fromTop + i * yDist - 5;
				outlineColor = ((killFeed.customMessageAlliance == 0) ? Helpers.DarkBlue : Helpers.DarkRed);
				Helpers.drawTextStd(TCat.HUDColored, textStr3, x3, y3, Alignment.Right, outline: true, 24u, null, outlineColor);
			}
		}
	}

	public void drawSpectators()
	{
		IEnumerable<string> spectatorNames = level.players.Where((Player p) => p.isSpectator).Select(delegate(Player p)
		{
			bool flag = p.serverPlayer?.isHost ?? false;
			return p.name + (flag ? " (Host)" : "");
		});
		string spectatorStr = string.Join(",", spectatorNames);
		if (!string.IsNullOrEmpty(spectatorStr))
		{
			Helpers.drawTextStd(TCat.HUD, "Spectators: " + spectatorStr, 15f, 200f, Alignment.Left, outline: true, 20u);
		}
	}

	public void drawDiagnostics()
	{
		if (!Global.showDiagnostics)
		{
			return;
		}
		double? downloadedBytes = 0.0;
		double? uploadedBytes = 0.0;
		if (Global.serverClient?.client?.ServerConnection?.Statistics != null)
		{
			downloadedBytes = Global.serverClient.client.ServerConnection.Statistics.ReceivedBytes;
			uploadedBytes = Global.serverClient.client.ServerConnection.Statistics.SentBytes;
		}
		int topLeftX = 10;
		int topLeftY = 35;
		int w = 120;
		int lineHeight = 4;
		uint fontSize = 12u;
		DrawWrappers.DrawRect(topLeftX - 5, topLeftY - 5, topLeftX + w, topLeftY + 6 + currentLineH, filled: true, Helpers.MenuBgColor, 1f, 999990L, isWorldPos: false);
		currentLineH = -6;
		Color? outlineColor;
		if (Global.debug)
		{
			if (downloadedBytes.HasValue)
			{
				string downloadMb = (downloadedBytes.Value / 1000000.0).ToString("0.00");
				string downloadKb = (downloadedBytes.Value / 1000.0).ToString("0.00");
				string textStr = "Bytes received: " + downloadMb + " mb (" + downloadKb + " kb)";
				float x = topLeftX;
				float y = topLeftY + (currentLineH += lineHeight);
				outlineColor = Color.Black;
				Helpers.drawTextStd(textStr, x, y, Alignment.Left, outline: true, fontSize, null, outlineColor);
			}
			if (uploadedBytes.HasValue)
			{
				string uploadMb = (uploadedBytes.Value / 1000000.0).ToString("0.00");
				string uploadKb = (uploadedBytes.Value / 1000.0).ToString("0.00");
				string textStr2 = "Bytes sent: " + uploadMb + " mb (" + uploadKb + " kb)";
				float x2 = topLeftX;
				float y2 = topLeftY + (currentLineH += lineHeight);
				outlineColor = Color.Black;
				Helpers.drawTextStd(textStr2, x2, y2, Alignment.Left, outline: true, fontSize, null, outlineColor);
			}
			double avgPacketIncrease = ((Global.lastFramePacketIncreases.Count == 0) ? 0.0 : Global.lastFramePacketIncreases.Average());
			string textStr3 = "Packet rate: " + (avgPacketIncrease * 60.0).ToString("0") + " bytes/second";
			float x3 = topLeftX;
			float y3 = topLeftY + (currentLineH += lineHeight);
			outlineColor = Color.Black;
			Helpers.drawTextStd(textStr3, x3, y3, Alignment.Left, outline: true, fontSize, null, outlineColor);
			string textStr4 = "Packet rate: " + avgPacketIncrease.ToString("0") + " bytes/frame";
			float x4 = topLeftX;
			float y4 = topLeftY + (currentLineH += lineHeight);
			outlineColor = Color.Black;
			Helpers.drawTextStd(textStr4, x4, y4, Alignment.Left, outline: true, fontSize, null, outlineColor);
		}
		string textStr5 = "Ping Packets / sec: " + ((Global.last10SecondsPacketsReceived.Count == 0) ? 0.0 : Global.last10SecondsPacketsReceived.Average()).ToString("0.0");
		float x5 = topLeftX;
		float y5 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr5, x5, y5, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr6 = "Start GameObject Count: " + level.startGoCount;
		float x6 = topLeftX;
		float y6 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr6, x6, y6, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr7 = "Current GameObject Count: " + level.gameObjects.Count;
		float x7 = topLeftX;
		float y7 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr7, x7, y7, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr8 = "Start GridItem Count: " + level.startGridCount;
		float x8 = topLeftX;
		float y8 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr8, x8, y8, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr9 = "Current GridItem Count: " + level.getGridCount();
		float x9 = topLeftX;
		float y9 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr9, x9, y9, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr10 = "Sound Count: " + Global.sounds.Count;
		float x10 = topLeftX;
		float y10 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr10, x10, y10, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr11 = "List Counts: " + Global.level.getListCounts();
		float x11 = topLeftX;
		float y11 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr11, x11, y11, Alignment.Left, outline: true, fontSize, null, outlineColor);
		string textStr12 = "Avg frame process time: " + ((Global.lastFrameProcessTimes.Count == 0) ? 0f : Global.lastFrameProcessTimes.Average()).ToString("0.00") + " ms";
		float x12 = topLeftX;
		float y12 = topLeftY + (currentLineH += lineHeight);
		outlineColor = Color.Black;
		Helpers.drawTextStd(textStr12, x12, y12, Alignment.Left, outline: true, fontSize, null, outlineColor);
	}

	public void drawDiagnosticsGraph(List<float> values, float startX, float startY, float yScale)
	{
		for (int i = 1; i < values.Count; i++)
		{
			DrawWrappers.DrawLine(startX + (float)i - 1f, startY + values[i - 1] * yScale, startX + (float)i, startY + values[i] * yScale, Color.Green, 0.5f, 1000000L, isWorldPos: false);
		}
	}

	public void drawWeaponSwitchHUD()
	{
		if (level.mainPlayer.isZero && !level.mainPlayer.isDisguisedAxl)
		{
			return;
		}
		if (level.mainPlayer.isSelectingRA())
		{
			drawRideArmorIcons();
		}
		/*
		if (mainPlayer.isVile && mainPlayer.character != null && mainPlayer.character.rideArmor != null && mainPlayer.character.rideArmor == mainPlayer.character.vileStartRideArmor && mainPlayer.character.rideArmor.raNum == 2)
		{
			int x2 = 10;
			int y2 = 155;
			int napalmNum = mainPlayer.loadout.vileLoadout.napalm;
			if (napalmNum < 0)
			{
				napalmNum = 0;
			}
			if (napalmNum > 2)
			{
				napalmNum = 0;
			}
			Global.sprites["hud_hawk_bombs"].drawToHUD(napalmNum, x2, y2, (mainPlayer.vileNapalmWeapon.shootTime == 0f) ? 1f : 0.5f);
			Helpers.drawTextStd(TCat.HUD, "x" + mainPlayer.character.rideArmor.hawkBombCount, x2 + 10, y2 - 4, Alignment.Left, outline: true, 24u, Color.White);
		}
		*/
		if (level.mainPlayer.character?.rideArmor != null || level.mainPlayer.character?.rideChaser != null)
		{
			return;
		}
		int iconW = 8;
		int iconH = 8;
		int width = 20;
		float startX = getWeaponSlotStartX(ref iconW, ref iconH, ref width);
		uint startY = 212u;
		if (mainPlayer.character != null && mainPlayer.character.hasFgMoveEquipped() && mainPlayer.character.canAffordFgMove()) {
			int x4 = 10;
			int y4 = 159;
			int iconId = 112;
			float currentMoveAmmo = mainPlayer.character.fgMoveAmmo;
			bool canUse = mainPlayer.character.hadoukenCooldownTime <= 0;
			float cooldown = Helpers.progress(currentMoveAmmo, 8f);
			
			for (int i = 0;  i < 2; i++) {
				if (i == 0 && !mainPlayer.character.hasHadoukenEquipped()) {
					continue;
				}
				if (i == 1) {
					if (!mainPlayer.character.hasShoryukenEquipped()) {
						continue;
					}
					if (mainPlayer.character.hasHadoukenEquipped()) {
						x4 += 15;
					}
					iconId = 113;
					canUse = mainPlayer.character.shoryukenCooldownTime <= 0;
					currentMoveAmmo = mainPlayer.character.fgMove2Ammo;
					cooldown = Helpers.progress(currentMoveAmmo, 8f);
				}
				Global.sprites["hud_weapon_icon"].drawToHUD(iconId, x4, y4);

				if (currentMoveAmmo < 8) {
					drawWeaponInactiveState(x4, y4, false);
				} else if (!canUse) {
					drawWeaponInactiveState(x4, y4, true);
				}
				drawWeaponSlotAmmo(x4, y4, 1-cooldown);
			}
		}
		/*if (mainPlayer.isAxl && mainPlayer.weapons[0].type > 0)
		{
			int x5 = 10;
			int y5 = 156;
			int index = 0;
			if (mainPlayer.weapons[0].type == 1)
			{
				index = 0;
			}
			if (mainPlayer.weapons[0].type == 2)
			{
				index = 1;
			}
			if (mainPlayer.weapons[0].type == 3)
			{
				index = 2;
			}
			if (mainPlayer.weapons[0].type == 4)
			{
				index = 3;
			}
			if (mainPlayer.weapons[0].type == 5)
			{
				index = 4;
			}
			if (mainPlayer.weapons[0].type == 6)
			{
				index = 5;
			}
			Global.sprites["hud_axl_ammo"].drawToHUD(index, x5, y5);
			MathF.Ceiling(mainPlayer.weapons[0].ammo);
			Helpers.drawTextStd(TCat.HUD, MathF.Ceiling(mainPlayer.axlBulletTypeAmmo[mainPlayer.weapons[0].type]).ToString(), x5 + 10, y5 - 4, Alignment.Left, outline: true, 24u, Color.White);
		}*/
		if (level.mainPlayer.isGridModeEnabled())
		{
			if (level.mainPlayer.gridModeHeld)
			{
				Point[] gridPoints = level.mainPlayer.gridModePoints();
				for (int k = 0; k < level.mainPlayer.weapons.Count && k < 9; k++)
				{
					Point pos = gridPoints[k];
					Weapon weapon2 = level.mainPlayer.weapons[k];
					float x4 = (float)Global.halfScreenW + pos.x * 20f;
					float y4 = 194f + pos.y * 20f;
					drawWeaponSlot(weapon2, x4, y4);
				}
			}
			return;
		}
		for (int j = 0; j < level.mainPlayer.weapons.Count; j++)
		{
			Weapon weapon3 = level.mainPlayer.weapons[j];
			float x3 = startX + (float)(j * width);
			uint y3 = startY;
			if (weapon3 is HyperBuster hb && level.mainPlayer.hyperChargeSlot < 3)
			{
				Color lineColor = (hb.canShootIncludeCooldown(level.mainPlayer, 0) ? Color.White : Helpers.Gray);
				float slotPosX = startX + (float)(level.mainPlayer.hyperChargeSlot * width);
				int yOff = -1;
				DrawWrappers.DrawRect(slotPosX, y3 - 9 + yOff, x3, y3 - 12 + yOff, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawRect(x3 - 1f, y3 - 7, x3 + 2f, y3 - 12 + yOff, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawRect(x3, y3 - 8, x3 + 1f, y3 - 11 + yOff, filled: true, lineColor, 1f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawRect(slotPosX - 1f, y3 - 7, slotPosX + 2f, y3 - 12 + yOff, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawRect(slotPosX, y3 - 8, slotPosX + 1f, y3 - 11 + yOff, filled: true, lineColor, 1f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawRect(slotPosX, y3 - 10 + yOff, x3, y3 - 11 + yOff, filled: true, lineColor, 1f, 1000000L, isWorldPos: false);
				break;
			}
		}

		Weapon[] weaponArray = level.mainPlayer.weapons.ToArray();

		if (Options.main.tagScroll && level.mainPlayer.isSigma && level.mainPlayer.isTagTeam()) {
			int currentSlot = level.mainPlayer.weaponSlot - 1;
			if (currentSlot < 0) { currentSlot = weaponArray.Length - 1; }
			else if (currentSlot >= weaponArray.Length) { currentSlot = 0; }

			for (int i = 0; i < level.mainPlayer.weapons.Count; i++) {
				if (i + currentSlot < weaponArray.Length) {
					weaponArray[i] = level.mainPlayer.weapons[i + currentSlot];
				} else {
					weaponArray[i] = level.mainPlayer.weapons[i + currentSlot - weaponArray.Length];
				}
			}
		}
		for (int i = 0; i < weaponArray.Length; i++) {
			float x = startX + (float)(i * width);
			uint y = startY;
			drawWeaponSlot(weaponArray[i], x, y);
		}
		if (level.mainPlayer.isSelectingCommand()) {
			drawMaverickCommandIcons();
		}
	}

	public void drawWeaponSlot(Weapon weapon, float x, float y)
	{
		if (weapon is MechMenuWeapon && level.mainPlayer.character?.vileStartRideArmor != null)
		{
			int index = 37 + level.mainPlayer.character.vileStartRideArmor.raNum;
			if (index == 42)
			{
				index = 119;
			}
			Global.sprites["hud_weapon_icon"].drawToHUD(index, x, y);
		}
		else
		{
			if (weapon is MechMenuWeapon && level.mainPlayer.isSelectingRA())
			{
				return;
			}
			if (!(weapon is AbsorbWeapon))
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(weapon.weaponSlotIndex, x, y);
			}
		}

		if (weapon is not Buster
			&& weapon is not MechMenuWeapon
			&& weapon is not UndisguiseWeapon
			&& weapon is not ZSaber
			&& weapon is not SigmaMenuWeapon
		) {
			if (!weapon.canShoot(0, mainPlayer)) {
				drawWeaponInactiveState(x, y, false);
			} else if (weapon.shootTime > 0 && weapon.rateOfFire > 0.175) {
				drawWeaponInactiveState(x, y, true);
			} else if (weapon.sharedCooldown > 0) {
				DrawWrappers.DrawRectWH(
					x - 6f, y - 6f,
					12f, 12f, filled: false,
					new Color(200, 200, 200), 1,
					1000000L, isWorldPos: false
				);
			}
		}
		if (weapon is NovaStrikeSeraph && weapon.shootTime <= 0) {
			if (weapon.ammo < NovaStrikeSeraph.minimumAmmo) {
				drawWeaponInactiveState(x, y, false);
			} else if (weapon.ammo >= NovaStrikeSeraph.exAmmo) {
				drawWeaponExState(x, y);
			}
		}
		if (weapon is ForceNovaStrike && weapon.shootTime <= 0) {
			if (weapon.ammo < ForceNovaStrike.ammoUsage) {
				drawWeaponInactiveState(x, y, false);
			}
		}
		if (weapon.ammo < weapon.maxAmmo && !(weapon is UndisguiseWeapon) && !(weapon is MechMenuWeapon))
		{
			drawWeaponSlotAmmo(x, y, weapon.ammo / weapon.maxAmmo);
		}
		if (weapon is MechaniloidWeapon mew)
		{
			if (mew.mechaniloidType == MechaniloidType.Tank && level.mainPlayer.tankMechaniloidCount() > 0)
			{
				drawWeaponText(x, y, level.mainPlayer.tankMechaniloidCount().ToString());
			}
			else if (mew.mechaniloidType == MechaniloidType.Hopper && level.mainPlayer.hopperMechaniloidCount() > 0)
			{
				drawWeaponText(x, y, level.mainPlayer.hopperMechaniloidCount().ToString());
			}
			else if (mew.mechaniloidType == MechaniloidType.Bird && level.mainPlayer.birdMechaniloidCount() > 0)
			{
				drawWeaponText(x, y, level.mainPlayer.birdMechaniloidCount().ToString());
			}
			else if (mew.mechaniloidType == MechaniloidType.Fish && level.mainPlayer.fishMechaniloidCount() > 0)
			{
				drawWeaponText(x, y, level.mainPlayer.fishMechaniloidCount().ToString());
			}
		}
		if (weapon is MagnetMine && level.mainPlayer.magnetMines.Count > 0)
		{
			drawWeaponText(x, y, level.mainPlayer.magnetMines.Count.ToString());
		}
		if (weapon is RaySplasher)
		{
			_ = level.mainPlayer.turrets.Count;
			_ = 0;
		}
		if (weapon is GLauncher && level.mainPlayer.axlLoadout.blastLauncherAlt == 1 && level.mainPlayer.grenades.Count > 0)
		{
			drawWeaponText(x, y, level.mainPlayer.grenades.Count.ToString());
		}
		if (weapon is DNACore dnaCore && level.mainPlayer.weapon == weapon && level.mainPlayer.input.isHeld("special1", level.mainPlayer))
		{
			drawTransformPreviewInfo(dnaCore, x, y);
		}
		if (weapon is HyperBuster && level.mainPlayer.weapons[level.mainPlayer.hyperChargeSlot].ammo == 0f)
		{
			drawWeaponSlotAmmo(x, y, 0f);
		}
		else if (weapon is HyperBuster hb)
		{
			drawWeaponSlotCooldown(x, y, hb.shootTime / hb.getRateOfFire(level.mainPlayer));
		}
		/*else if (weapon is NovaStrike ns)
		{
			drawWeaponSlotCooldown(x, y, ns.shootTime / ns.rateOfFire);
		
		}*/
		else if (weapon is SigmaMenuWeapon)
		{
			drawWeaponSlotCooldown(x, y, weapon.shootTime / 4f);
		}
		if (Global.debug && Global.quickStart && weapon is AxlWeapon aw2 && !(weapon is DNACore))
		{
			drawWeaponSlotCooldownBar(x, y, aw2.shootTime / aw2.rateOfFire);
			drawWeaponSlotCooldownBar(x, y, aw2.altShootTime / aw2.altFireCooldown, isAlt: true);
		}
		MaverickWeapon mw = weapon as MaverickWeapon;
		if (mw != null)
		{
			float maxHealth = MathF.Ceiling(level.mainPlayer.getMaverickMaxHp(mw.maverickMode));
			if (level.mainPlayer.isSummoner())
			{
				float mHealth4 = mw.maverick?.health ?? mw.lastHealth;
				float mMaxHealth4 = mw.maverick?.maxHealth ?? maxHealth;
				if (!mw.summonedOnce)
				{
					mHealth4 = 0;
				}
				drawWeaponSlotAmmo(x, y, mHealth4 / mMaxHealth4);
				drawWeaponSlotCooldown(x, y, mw.shootTime / 2f);
			}
			else if (level.mainPlayer.isPuppeteer())
			{
				float mHealth3 = mw.maverick?.health ?? mw.lastHealth;
				float mMaxHealth3 = mw.maverick?.maxHealth ?? maxHealth;
				if (!mw.summonedOnce)
				{
					mHealth3 = mMaxHealth3;
				}
				drawWeaponSlotAmmo(x, y, mHealth3 / mMaxHealth3);
			}
			else if (level.mainPlayer.isStriker())
			{
				float mHealth2 = mw.maverick?.health ?? mw.lastHealth;
				float mMaxHealth2 = mw.maverick?.maxHealth ?? maxHealth;
				if (level.mainPlayer.isStriker() && level.mainPlayer.mavericks.Count > 0 && mw.maverick == null)
				{
					mHealth2 = mMaxHealth2;
				}
				//drawWeaponSlotAmmo(x, y, mHealth2 / mMaxHealth2);
				drawWeaponSlotCooldown(x, y, mw.cooldown / 2f);
			}
			else if (level.mainPlayer.isTagTeam())
			{
				/*
				float mHealth = mw.maverick?.health ?? mw.lastHealth;
				float mMaxHealth = mw.maverick?.maxHealth ?? maxHealth;
				if (!mw.summonedOnce) {
					mHealth = mMaxHealth;
				}
				drawWeaponSlotAmmo(x, y, mHealth / mMaxHealth);
				drawWeaponSlotCooldown(x, y, mw.cooldown / 0.5f);
				*/
			}
			if (mw is ChillPenguinWeapon) {
				for (int i = 0; i < mainPlayer.iceStatues.Count; i++) {
					Global.sprites["hud_ice_statue"].drawToHUD(0, x - 3f + (float)(i * 6), y + 10f);
				}
			}
			if (mw is DrDopplerWeapon ddw && ddw.ballType == 1) {
				Global.sprites["hud_doppler_weapon"].drawToHUD(ddw.ballType, x + 4f, y + 4f);
			}
			if (mw is WireSpongeWeapon && level.mainPlayer.seeds.Count > 0) {
				drawWeaponText(x, y, level.mainPlayer.seeds.Count.ToString());
			}
			if (mw is BubbleCrabWeapon && mw.maverick is BubbleCrab bc && bc.crabs.Count > 0) {
				drawWeaponText(x, y, bc.crabs.Count.ToString());
			}
		}
		if (level.mainPlayer.weapon == weapon && !level.mainPlayer.isSelectingCommand()) {
			DrawWrappers.DrawRectWH(
				x - 7, y - 7, 
				14, 14,
				filled: false, new Color(0, 150, 0),
				1, 1000000L,
				isWorldPos: false
			);
		}
		if (weapon is AxlWeapon && Options.main.axlLoadout.altFireArray[Weapon.wiToFi(weapon.index)] == 1)
		{
			Helpers.drawWeaponSlotSymbol(x - 8f, y - 8f, "B");
		}
		if (weapon is SigmaMenuWeapon && (level.mainPlayer.isPuppeteer() || level.mainPlayer.isSummoner()) && level.mainPlayer.currentMaverickCommand == MaverickAIBehavior.Follow)
		{
			Helpers.drawWeaponSlotSymbol(x - 8f, y - 8f, "F");
		}
		if (mw != null && mw.scrapHUDAnimTime > 0f)
		{
			float animProgress = mw.scrapHUDAnimTime / 0.75f;
			float yOff = animProgress * 20f;
			float alpha = Helpers.clamp01(1f - animProgress);
			Global.sprites["hud_scrap"].drawToHUD(0, x - 6f, y - yOff - 10f, alpha);
			Color color = new Color(0, byte.MaxValue, 0, (byte)(int)(alpha * 255f));
			Helpers.drawTextStd(outlineColor: new Color(0, 0, 0, (byte)(int)(alpha * 255f)), textStr: "+1", x: x - 4f, y: y - yOff - 15f, alignment: Alignment.Left, outline: true, fontSize: 18u, color: color);
		}
		if (weapon is AbsorbWeapon aw) {
			Global.sprites["hud_weapon_icon"].draw(
				weapon.weaponSlotIndex, Global.level.camX + x, Global.level.camY + y,
				1, 1, null, 1f, 1f, 1f, 1000000L
			);
			if (Global.level.mainPlayer?.character?.unpoAbsorbedProj != null) {
				Projectile absorbedProj = Global.level.mainPlayer.character.unpoAbsorbedProj;
				Sprite sprite = Global.sprites[absorbedProj.sprite.name];

				float w = sprite.getCurrentFrame().rect.w();
				float h = sprite.getCurrentFrame().rect.h();
				float scaleX = Helpers.clampMax(10f / w, 1f);
				float scaleY = Helpers.clampMax(10f / h, 1f);
				Global.sprites[sprite.name].draw(
					0, Global.level.camX + x,
					Global.level.camY + y,
					1, 1, null, 1f,
					scaleX, scaleY, 1000000L
				);
			} else {
				DrawWrappers.DrawTextureHUD(
					Global.textures["loadout_vile_common"],
					84, 36,
					12, 12,
					x - 6, y - 6
				);
			}
		}
	}

	private void drawWeaponText(float x, float y, string text)
	{
		Helpers.drawTextStd(TCat.Default, text, x + 1f, y + 8f, Alignment.Center, outline: true, 18u);
	}

	private void drawWeaponSlotSelected(float x, float y)
	{
		DrawWrappers.DrawRectWH(x - 7f, y - 7f, 14f, 14f, filled: false, new Color(0, 224, 0), 1, 1000000L, isWorldPos: false);
	}

	private void drawWeaponSlotAmmo(float x, float y, float val)
	{
		DrawWrappers.DrawRectWH(x - 8f, y - 8f, 16f, 16 - MathF.Floor(16f * val), filled: true, new Color(0, 0, 0, 128), 1, 1000000L, isWorldPos: false);
	}

	private void drawWeaponInactiveState(float x, float y, bool onCooldown) {
		Color cooldownColour;
		if (!onCooldown) {
			cooldownColour = new Color(255, 128, 128);
		} else {
			cooldownColour = new Color(255, 234, 128);
		}
		DrawWrappers.DrawRectWH(
			x - 6f, y - 6f,
			12f, 12f, filled: false,
			cooldownColour, 1,
			1000000L, isWorldPos: false
		);
	}

	private void drawWeaponExState(float x, float y) {
		var cooldownColour = new Color(128, 160, 255);
		DrawWrappers.DrawRectWH(
			x - 6f, y - 6f,
			12f, 12f, filled: false,
			cooldownColour, 1,
			1000000L, isWorldPos: false
		);
	}

	public static void drawWeaponSlotCooldownBar(float x, float y, float val, bool isAlt = false)
	{
		if (!(val <= 0f))
		{
			val = Helpers.clamp01(val);
			float yPos = -8.5f;
			if (isAlt)
			{
				yPos = 8.5f;
			}
			DrawWrappers.DrawLine(x - 8f, y + yPos, x + 8f, y + yPos, Color.Black, 1f, 1000000L, isWorldPos: false);
			DrawWrappers.DrawLine(x - 8f, y + yPos, x - 8f + val * 16f, y + yPos, Color.Yellow, 1f, 1000000L, isWorldPos: false);
		}
	}

	public static void drawWeaponSlotCooldown(float x, float y, float val)
	{
		if (val <= 0f)
		{
			return;
		}
		val = Helpers.clamp01(val);
		int sliceStep = 1;
		if (Options.main.particleQuality == 0)
		{
			sliceStep = 4;
		}
		if (Options.main.particleQuality == 1)
		{
			sliceStep = 2;
		}
		int gridLen = 16 / sliceStep;
		List<Point> points = new List<Point>(gridLen * 4);
		int startX = 0;
		int startY = -8;
		int xDir = -1;
		int yDir = 0;
		for (int k = 0; k < gridLen * 4; k++)
		{
			points.Add(new Point(x + (float)startX, y + (float)startY));
			startX += sliceStep * xDir;
			startY += sliceStep * yDir;
			if (xDir == -1 && startX == -8)
			{
				xDir = 0;
				yDir = 1;
			}
			if (yDir == 1 && startY == 8)
			{
				yDir = 0;
				xDir = 1;
			}
			if (xDir == 1 && startX == 8)
			{
				xDir = 0;
				yDir = -1;
			}
			if (yDir == -1 && startY == -8)
			{
				xDir = -1;
				yDir = 0;
			}
		}
		List<List<Point>> slices = new List<List<Point>>(points.Count);
		for (int j = 0; j < points.Count; j++)
		{
			Point nextPoint = ((j + 1 >= points.Count) ? points[0] : points[j + 1]);
			slices.Add(new List<Point>
			{
				new Point(x, y),
				points[j],
				nextPoint
			});
		}
		for (int i = 0; i < (int)(val * (float)slices.Count); i++)
		{
			DrawWrappers.DrawPolygon(slices[i], new Color(0, 0, 0, 164), fill: true, 1000000L, isWorldPos: false);
		}
	}

	public void drawTransformPreviewInfo(DNACore dnaCore, float x, float y)
	{
		float x2 = x - 50f;
		float sy = y - 100f;
		DrawWrappers.DrawRect(x2, sy, x + 50f, y - 18f, filled: true, new Color(0, 0, 0, 224), 1f, 1000000L, isWorldPos: false);
		Global.sprites["cursorchar"].drawToHUD(0, x, y - 13f);
		int sigmaForm = (dnaCore.loadout?.sigmaLoadout?.sigmaForm).GetValueOrDefault();
		sy += 5f;
		Helpers.drawTextStd(dnaCore.name, x, sy, Alignment.Center, outline: true, 24u);
		sy += 30f;
		if (dnaCore.charNum == 0)
		{
			if (dnaCore.ultimateArmor)
			{
				Global.sprites["menu_megaman"].drawToHUD(5, x, sy + 4f);
			}
			else if (dnaCore.armorFlag == ushort.MaxValue)
			{
				Global.sprites["menu_megaman"].drawToHUD(4, x, sy + 4f);
			}
			else
			{
				Global.sprites["menu_megaman_armors"].drawToHUD(0, x, sy + 4f);
				int armorNum = Player.getArmorNum(dnaCore.armorFlag, 0, isChipCheck: true);
				int body = Player.getArmorNum(dnaCore.armorFlag, 1, isChipCheck: true);
				int helmet = Player.getArmorNum(dnaCore.armorFlag, 2, isChipCheck: true);
				int arm = Player.getArmorNum(dnaCore.armorFlag, 3, isChipCheck: true);
				if (helmet == 1)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(1, x, sy + 4f);
				}
				if (helmet == 2)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(2, x, sy + 4f);
				}
				if (helmet >= 3)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(3, x, sy + 4f);
				}
				if (body == 1)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(4, x, sy + 4f);
				}
				if (body == 2)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(5, x, sy + 4f);
				}
				if (body >= 3)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(6, x, sy + 4f);
				}
				if (arm == 1)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(7, x, sy + 4f);
				}
				if (arm == 2)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(8, x, sy + 4f);
				}
				if (arm >= 3)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(9, x, sy + 4f);
				}
				if (armorNum == 1)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(10, x, sy + 4f);
				}
				if (armorNum == 2)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(11, x, sy + 4f);
				}
				if (armorNum >= 3)
				{
					Global.sprites["menu_megaman_armors"].drawToHUD(12, x, sy + 4f);
				}
				if (helmet == 15)
				{
					Global.sprites["menu_chip"].drawToHUD(0, x, sy - 16f + 4f);
				}
				if (body == 15)
				{
					Global.sprites["menu_chip"].drawToHUD(0, x - 2f, sy - 5f + 4f);
				}
				if (arm == 15)
				{
					Global.sprites["menu_chip"].drawToHUD(0, x - 9f, sy - 2f + 4f);
				}
				if (armorNum == 15)
				{
					Global.sprites["menu_chip"].drawToHUD(0, x - 12f, sy + 10f);
				}
			}
		}
		else if (dnaCore.charNum == 1)
		{
			int index2 = 0;
			if (dnaCore.hyperMode == DNACoreHyperMode.BlackZero)
			{
				index2 = 1;
			}
			if (dnaCore.hyperMode == DNACoreHyperMode.AwakenedZero)
			{
				index2 = 2;
			}
			if (dnaCore.hyperMode == DNACoreHyperMode.NightmareZero)
			{
				index2 = 3;
			}
			Global.sprites["menu_zero"].drawToHUD(index2, x, sy + 1f);
		}
		else if (dnaCore.charNum == 2)
		{
			int index = 0;
			if (dnaCore.hyperMode == DNACoreHyperMode.VileMK2)
			{
				index = 1;
			}
			if (dnaCore.hyperMode == DNACoreHyperMode.VileMK5)
			{
				index = 2;
			}
			Global.sprites["menu_vile"].drawToHUD(index, x, sy + 2f);
			if (dnaCore.frozenCastle)
			{
				Helpers.drawTextStd("F", x - 25f, sy, Alignment.Left, outline: true, 24u, new Color(23, 232, byte.MaxValue));
			}
			if (dnaCore.speedDevil)
			{
				Helpers.drawTextStd("S", x + 20f, sy, Alignment.Left, outline: true, 24u, new Color(213, 154, 245));
			}
		}
		else if (dnaCore.charNum == 3)
		{
			Global.sprites["menu_axl"].drawToHUD((dnaCore.hyperMode == DNACoreHyperMode.WhiteAxl) ? 1 : 0, x, sy + 4f);
		}
		else if (dnaCore.charNum == 4)
		{
			Global.sprites["menu_sigma"].drawToHUD(sigmaForm, x, sy + 10f);
		}
		sy += 35f;
		List<Weapon> weapons = new List<Weapon>();
		for (int i = 0; i < dnaCore.weapons.Count && i < 6; i++)
		{
			weapons.Add(dnaCore.weapons[i]);
		}
		if (dnaCore.charNum == 1 && dnaCore.loadout.zeroLoadout.melee != 2)
		{
			if (dnaCore.hyperMode == DNACoreHyperMode.NightmareZero)
			{
				weapons.Add(new DarkHoldWeapon
				{
					ammo = dnaCore.rakuhouhaAmmo
				});
			}
			else
			{
				weapons.Add(RakuhouhaWeapon.getWeaponFromIndex(null, dnaCore.loadout.zeroLoadout.gigaAttack));
			}
		}
		if (dnaCore.charNum == 4)
		{
			if (sigmaForm == 0)
			{
				weapons.Add(new Weapon
				{
					weaponSlotIndex = 111,
					ammo = dnaCore.rakuhouhaAmmo,
					maxAmmo = 32f
				});
			}
			if (sigmaForm == 1)
			{
				weapons.Add(new Weapon
				{
					weaponSlotIndex = 110,
					ammo = dnaCore.rakuhouhaAmmo,
					maxAmmo = 32f
				});
			}
		}
		int counter = 0;
		float wx = 1f + x - (float)((weapons.Count - 1) * 8);
		foreach (Weapon weapon in weapons)
		{
			float slotX = wx + (float)(counter * 15);
			float slotY = sy;
			Global.sprites["hud_weapon_icon"].drawToHUD(weapon.weaponSlotIndex, slotX, slotY);
			float ammo = weapon.ammo;
			if (weapon is RakuhouhaWeapon || weapon is RekkohaWeapon || weapon is CFlasher || weapon is DarkHoldWeapon)
			{
				ammo = dnaCore.rakuhouhaAmmo;
			}
			if (!(weapon is MechMenuWeapon))
			{
				DrawWrappers.DrawRectWH(slotX - 8f, slotY - 8f, 16f, 16 - MathF.Floor(16f * (ammo / weapon.maxAmmo)), filled: true, new Color(0, 0, 0, 128), 1, 1000000L, isWorldPos: false);
			}
			counter++;
		}
	}

	public float getWeaponSlotStartX(ref int iconW, ref int iconH, ref int width)
	{
		int weaponsOver3 = level.mainPlayer.weapons.Count - 3;
		int overboard = 9;
		if (weaponsOver3 > overboard)
		{
			width = ((weaponsOver3 > overboard) ? 10 : 20);
			iconW = 7;
			iconH = 7;
		}
		//return (float)MathF.Round(128.14f) - (float)(weaponsOver3 * width) * 0.5f;
		return (float)(Global.halfScreenW - 20) - ((float)weaponsOver3 * (float)width) * 0.5f;
	}

	public void drawMaverickCommandIcons()
	{
		int mwIndex = level.mainPlayer.weapons.IndexOf(level.mainPlayer.weapon);
		float height = 15f;
		int width = 20;
		int iconW = 8;
		int iconH = 8;
		float startX = getWeaponSlotStartX(ref iconW, ref iconH, ref width) + (float)(mwIndex * 20);
		float startY = 212f;
		for (int j = 0; j < 4; j++)
		{
			float x = startX;
			float y = startY - (float)(j + 1) * height;
			int index = j;
			Global.sprites["hud_maverick_command"].drawToHUD(index, x, y);
		}
		for (int i = 0; i < 5; i++)
		{
			float x2 = startX;
			float y2 = startY - (float)i * height;
			if (level.mainPlayer.maverickWeapon.selCommandIndex == i && level.mainPlayer.maverickWeapon.selCommandIndexX == 1)
			{
				DrawWrappers.DrawRectWH(x2 - (float)iconW, y2 - (float)iconH, iconW * 2, iconH * 2, filled: false, new Color(0, 224, 0), 1, 1000000L, isWorldPos: false);
			}
		}
	}

	public void drawRideArmorIcons()
	{
		int num = mainPlayer.weapons.FindIndex((Weapon w) => w is MechMenuWeapon);
		float startX = 168f;
		if (num == 0)
		{
			startX = 148f;
		}
		if (num == 1)
		{
			startX = 158f;
		}
		float startY = 212f;
		float height = 15f;
		Player player = level.mainPlayer;
		bool num2 = player != null && player.character?.isVileMK2 == true;
		Player player2 = level.mainPlayer;
		bool isMK5 = player2 != null && player2.character?.isVileMK5 == true;
		bool isMK2Or5 = num2 || isMK5;
		int maxIndex = 5; //(isMK2Or5 ? 5 : 4);
		for (int k = 0; k < maxIndex; k++)
		{
			float x = startX;
			float y = startY - (float)k * height;
			int iconIndex = 37 + k;
			if (k == 4 && isMK5)
			{
				iconIndex = 119;
			}
			Global.sprites["hud_weapon_icon"].drawToHUD(iconIndex, x, y);
		}
		for (int j = 0; j < maxIndex; j++)
		{
			float x2 = startX;
			float y2 = startY - (float)j * height;
			if (j == 4 && level.mainPlayer.scrap < 10) {
				DrawWrappers.DrawRectWH(x2 - 8f, y2 - 8f, 16f, 16f, filled: true, new Color(0, 0, 0, 128), 1, 1000000L, isWorldPos: false);
			}
		}
		for (int i = 0; i < maxIndex; i++)
		{
			float x3 = startX;
			float y3 = startY - (float)i * height;
			if (level.mainPlayer.selectedRAIndex == i)
			{
				DrawWrappers.DrawRectWH(x3 - 7f, y3 - 7f, 14f, 14f, filled: false, new Color(0, 224, 0), 1, 1000000L, isWorldPos: false);
			}
		}
	}

	public Color getPingColor(Player player)
	{
		Color pingColor = Helpers.getPingColor(player.getPingOrStartPing(), (level.server.netcodeModel == NetcodeModel.FavorAttacker) ? level.server.netcodeModelPing : Global.defaultThresholdPing);
		if (pingColor == Color.Green)
		{
			pingColor = Color.White;
		}
		return pingColor;
	}

	public void drawNetcodeData()
	{
		int top2 = -3;
		Helpers.drawTextStd(TCat.HUD, Global.level.server.region.name, 286f, top2 + 12, Alignment.Right, outline: true, 24u, null, null, Text.Styles.Italic);
		string netcodePingStr = "";
		int iconXPos = 280;
		if (level.server.netcodeModel == NetcodeModel.FavorAttacker)
		{
			netcodePingStr = "<" + level.server.netcodeModelPing;
			iconXPos = ((level.server.netcodeModelPing >= 100) ? 253 : 260);
		}
		Helpers.drawTextStd(TCat.HUD, netcodePingStr, 286f, top2 + 22, Alignment.Right, outline: true, 24u, null, null, Text.Styles.Italic);
		Global.sprites["hud_netcode"].drawToHUD((int)level.server.netcodeModel, iconXPos, top2 + 26);
		if (Global.level.server.isLAN)
		{
			Helpers.drawTextStd(TCat.HUD, "IP: " + Global.level.server.ip, 286f, top2 + 32, Alignment.Right, outline: true, 24u, null, null, Text.Styles.Italic);
		}
	}

	public virtual void drawScoreboard()
	{
		int padding = 5;
		int top = padding + 2;
		int fontSize = 32;
		int col1x = padding + 10;
		float col2x = 88;
		float col3x = 132;
		float col4x = 194;
		float col5x = 252;
		int lineY = padding + 35;
		int num = lineY - 1;
		int labelTextY = num + 2;
		int line2Y = num + 12;
		int topPlayerY = line2Y + 2;
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(padding, padding, 298L - (long)padding, 224L - (long)padding, filled: true, Helpers.MenuBgColor, 0f, 1000000L, isWorldPos: false);
		if (this is FFADeathMatch)
		{
			Helpers.drawTextStd(TCat.HUD, $"Mode: Deathmatch(to {playingTo.ToString()})", padding + 10, top, Alignment.Left, outline: true, (uint)fontSize);
		}
		else if (this is Elimination)
		{
			Helpers.drawTextStd(TCat.HUD, "Mode: Elimination", padding + 10, top, Alignment.Left, outline: true, (uint)fontSize);
		}
		else if (this is Race)
		{
			Helpers.drawTextStd(TCat.HUD, "Mode: Race", padding + 10, top, Alignment.Left, outline: true, (uint)fontSize);
		}
		drawMapName(padding + 10, top + 10, (uint)fontSize);
		if (Global.serverClient != null)
		{
			Helpers.drawTextStd(TCat.HUD, "Match: " + Global.level.server.name, padding + 10, top + 20, Alignment.Left, outline: true, (uint)fontSize);
			drawNetcodeData();
		}
		DrawWrappers.DrawLine(padding + 10, lineY, 298L - (long)padding - 10, lineY, Color.White, 1f, 1000000L, isWorldPos: false);
		Helpers.drawTextStd(TCat.HUD, "Player", col1x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		Helpers.drawTextStd(TCat.HUD, "Char", col2x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		// KDA Text (teams)
		if (this is FFADeathMatch) {
			Helpers.drawTextStd(TCat.HUD, "S / K / D / A", col3x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		}
		else if (this is Elimination) {
			Helpers.drawTextStd(TCat.HUD, "K / D / A", col3x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		} else {
			Helpers.drawTextStd(TCat.HUD, "K / L / A", col3x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		}
		//Helpers.drawTextStd(TCat.HUD, (this is Elimination) ? "Lives" : "Deaths", col4x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		if (Global.serverClient != null)
		{
			Helpers.drawTextStd(TCat.HUD, "Ping", col5x, labelTextY, Alignment.Left, outline: true, (uint)fontSize);
		}
		DrawWrappers.DrawLine(padding + 10, line2Y, 298L - (long)padding - 10, line2Y, Color.White, 1f, 1000000L, isWorldPos: false);
		int rowH = 10;
		List<Player> players = level.players.Where((Player p) => !p.isSpectator).ToList();
		if (this is Race race)
		{
			players = race.getSortedPlayers();
		}
		for (int i = 0; i < 12; i++)
		{
			if (i < players.Count)
			{
				Player player = players[i];
				Color color = getCharColor(player);
				float alpha = getCharAlpha(player);
				if (Global.serverClient != null && player.serverPlayer.isHost)
				{
					Helpers.drawTextStd(TCat.HUD, "H", col1x - 8, 3 + topPlayerY + i * rowH, Alignment.Left, outline: true, 20u, Color.Yellow, null, Text.Styles.Italic);
				}
				else if (Global.serverClient != null && player.serverPlayer.isBot)
				{
					Helpers.drawTextStd(TCat.HUD, "B", col1x - 8, 3 + topPlayerY + i * rowH, Alignment.Left, outline: true, 20u, Helpers.Gray, null, Text.Styles.Italic);
				}
				string name = player.name;
				float x = col1x;
				float y = topPlayerY + i * rowH;
				Color? color2 = color;
				float alpha2 = alpha;
				Helpers.drawTextStd(TCat.HUD, name, x, y, Alignment.Left, outline: true, (uint)fontSize, color2, null, Text.Styles.Regular, null, alpha2);
				// KDA Text
				string mainScoreText = String.Format("{0,-3}", player.kills);
				string subScoreText = "";
				if (this is FFADeathMatch) {
					subScoreText = (
						"    " +
						String.Format("{0,-3}", player.kills-player.assists) + " " +
						String.Format("{0,-3}", player.getDeathScore()) + " " +
						String.Format("{0,-3}", player.assists) 
					);
				} else {
					subScoreText = (
						"    " +
						String.Format("{0,-3}", player.getDeathScore()) + " " +
						String.Format("{0,-3}", player.assists) 
					);
				}
				float y2 = topPlayerY + i * rowH;
				Color? color3 = color;
				alpha2 = alpha;
				// Kill score
				Helpers.drawTextStd(TCat.Title, mainScoreText, col3x, y2, Alignment.Left, outline: true, (uint)fontSize, color3, null, Text.Styles.Regular, null, alpha2);
				// Marked Score
				Helpers.drawTextStd(TCat.HUD, subScoreText, col3x, y2, Alignment.Left, outline: true, (uint)fontSize, color3, null, Text.Styles.Regular, null, alpha2);
	
				string deathScore = " ";//player.getDeathScore();
				float y3 = topPlayerY + i * rowH;
				Color? color4 = color;
				alpha2 = alpha;
				Helpers.drawTextStd(TCat.HUD, deathScore, col4x, y3, Alignment.Left, outline: true, (uint)fontSize, color4, null, Text.Styles.Regular, null, alpha2);
				if (Global.serverClient != null)
				{
					string displayPing = player.getDisplayPing();
					float y4 = topPlayerY + i * rowH;
					Color? color5 = getPingColor(player);
					alpha2 = alpha;
					Helpers.drawTextStd(TCat.HUD, displayPing, col5x, y4, Alignment.Left, outline: true, (uint)fontSize, color5, null, Text.Styles.Regular, null, alpha2);
				}
				Global.sprites[getCharIcon(player)].drawToHUD(player.realCharNum, col2x + 4f, topPlayerY + i * rowH, alpha);
				player.eliminated();
			}
		}
		drawSpectators();
	}

	public void drawTeamScoreboard()
	{
		int padding = 5;
		int top = padding + 2;
		int hPadding = padding + 5;
		uint fontSize = 32u;
		int col1x = padding + 5;
		int playerNameX = padding + 15;
		float col3x = 83.44f;
		float col4x = 104.299995f;
		float col5x = 125.90501f;
		int teamLabelY = padding + 35;
		int labelY = teamLabelY + 10 + 5;
		int line2Y = labelY + 10;
		int topPlayerY = line2Y + 5;
		uint halfwayX = Global.halfScreenW - 2;
		DrawWrappers.DrawRect(padding, padding, 298L - (long)padding, 224L - (long)padding, filled: true, Helpers.MenuBgColor, 0f, 1000000L, isWorldPos: false);
		if (this is CTF)
		{
			Helpers.drawTextStd(TCat.HUD, $"Mode: CTF(to {playingTo.ToString()})", padding + 5, top, Alignment.Left, outline: true, fontSize);
		}
		else if (this is TeamDeathMatch)
		{
			Helpers.drawTextStd(TCat.HUD, $"Mode: Team Deathmatch(to {playingTo.ToString()})", padding + 5, top, Alignment.Left, outline: true, fontSize);
		}
		else if (this is TeamElimination)
		{
			Helpers.drawTextStd(TCat.HUD, string.Format("Mode: Team Elimination", playingTo.ToString()), padding + 5, top, Alignment.Left, outline: true, fontSize);
		}
		else if (this is RaidBoss)
		{
			Helpers.drawTextStd(TCat.HUD, $"Mode: Raid Boss(to {playingTo.ToString()})", padding + 5, top, Alignment.Left, outline: true, fontSize);
		}
		else if (this is TripleTeams)
		{
			Helpers.drawTextStd(TCat.HUD, $"Mode: TripleTeams(to {playingTo.ToString()})", padding + 5, top, Alignment.Left, outline: true, fontSize);
		}
		else
		{
			Helpers.drawTextStd(TCat.HUD, $"Mode: {Global.level.server.gameMode}", padding + 5, top, Alignment.Left, outline: true, fontSize);
		}
		drawMapName(padding + 5, top + 10, fontSize);
		if (Global.serverClient != null)
		{
			Helpers.drawTextStd(TCat.HUD, "Match: " + Global.level.server.name, padding + 5, top + 20, Alignment.Left, outline: true, fontSize);
			drawNetcodeData();
		}
		int redPlayersStillAlive = 0;
		int bluePlayersStillAlive = 0;
		if (this is TeamElimination)
		{
			redPlayersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo && p.alliance == 1).Count();
			bluePlayersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo && p.alliance == 0).Count();
		}
		bool isTE = this is TeamElimination;
		string blueText = "Blue: " + bluePoints;
		if (this is ControlPoints)
		{
			blueText = "Blue: Attack";
		}
		if (this is KingOfTheHill)
		{
			blueText = "Blue";
		}
		if (isTE)
		{
			blueText = "Alive: " + bluePlayersStillAlive;
		}
		string textStr = blueText;
		float x = col1x;
		float y = teamLabelY;
		Color? outlineColor = Helpers.DarkBlue;
		Helpers.drawTextStd(TCat.HUDColored, textStr, x, y, Alignment.Left, outline: true, 40u, null, outlineColor, Text.Styles.Bold);
		float x2 = col1x;
		float y2 = labelY;
		outlineColor = Helpers.DarkBlue;
		Helpers.drawTextStd(TCat.HUDColored, "Player", x2, y2, Alignment.Left, outline: true, fontSize, null, outlineColor);
		float y3 = labelY;
		outlineColor = Helpers.DarkBlue;
		// KDA Text (teams)
		string kdaTeamText = "K/D/A";
		if (isTE) {
			kdaTeamText = "K/L/A";
		}
		Helpers.drawTextStd(TCat.HUDColored, kdaTeamText, col3x-1, y3, Alignment.Left, outline: true, fontSize, null, outlineColor);
		//string textStr2 = (isTE ? "L" : "D");
		float y4 = labelY;
		outlineColor = Helpers.DarkBlue;
		//Helpers.drawTextStd(TCat.HUDColored, textStr2, col4x, y4, Alignment.Left, outline: true, fontSize, null, outlineColor);
		if (Global.serverClient != null)
		{
			float y5 = labelY;
			outlineColor = Helpers.DarkBlue;
			Helpers.drawTextStd(TCat.HUDColored, "P", col5x, y5, Alignment.Left, outline: true, fontSize, null, outlineColor);
		}
		string redText = "Red: " + redPoints;
		if (this is ControlPoints)
		{
			redText = "Red: Defend";
		}
		if (this is KingOfTheHill)
		{
			redText = "Red";
		}
		if (this is TeamElimination)
		{
			redText = "Alive: " + redPlayersStillAlive;
		}
		string textStr3 = redText;
		float x3 = halfwayX + col1x;
		float y6 = teamLabelY;
		outlineColor = Helpers.DarkRed;
		Helpers.drawTextStd(TCat.HUDColored, textStr3, x3, y6, Alignment.Left, outline: true, 40u, null, outlineColor, Text.Styles.Bold);
		float x4 = halfwayX + col1x;
		float y7 = labelY;
		outlineColor = Helpers.DarkRed;
		Helpers.drawTextStd(TCat.HUDColored, "Player", x4, y7, Alignment.Left, outline: true, fontSize, null, outlineColor);
		float x5 = (float)halfwayX + col3x;
		float y8 = labelY;
		outlineColor = Helpers.DarkRed;
		// KDA team text.
		Helpers.drawTextStd(TCat.HUDColored, kdaTeamText, x5, y8, Alignment.Left, outline: true, fontSize, null, outlineColor);
		//string textStr4 = (isTE ? "L" : "D");
		float x6 = (float)halfwayX + col4x;
		float y9 = labelY;
		outlineColor = Helpers.DarkRed;
		//Helpers.drawTextStd(TCat.HUDColored, textStr4, x6, y9, Alignment.Left, outline: true, fontSize, null, outlineColor);
		if (Global.serverClient != null)
		{
			float x7 = (float)halfwayX + col5x;
			float y10 = labelY;
			outlineColor = Helpers.DarkRed;
			Helpers.drawTextStd(TCat.HUDColored, "P", x7, y10, Alignment.Left, outline: true, fontSize, null, outlineColor);
		}
		DrawWrappers.DrawLine(hPadding, line2Y, 298L - (long)hPadding, line2Y, Color.White, 1f, 1000000L, isWorldPos: false);
		List<Player> redPlayers = level.players.Where((Player p) => p.alliance == 1 && !p.isSpectator).ToList();
		List<Player> bluePlayers = level.players.Where((Player p) => p.alliance == 0 && !p.isSpectator).ToList();
		for (int i = 0; i < 12; i++)
		{
			if (i < bluePlayers.Count)
			{
				Player player2 = bluePlayers[i];
				Color color2 = getCharColor(player2);
				float alpha2 = getCharAlpha(player2);
				if (Global.serverClient != null && player2.serverPlayer.isHost)
				{
					Helpers.drawTextStd(TCat.HUDColored, "H", playerNameX - 19, 1 + topPlayerY + i * 10, Alignment.Left, outline: true, 20u, Color.Yellow, null, Text.Styles.Italic);
				}
				else if (Global.serverClient != null && player2.serverPlayer.isBot)
				{
					Helpers.drawTextStd(TCat.HUDColored, "B", playerNameX - 19, 1 + topPlayerY + i * 10, Alignment.Left, outline: true, 20u, Helpers.Gray, null, Text.Styles.Italic);
				}
				string name = player2.name;
				float x8 = playerNameX;
				float y11 = topPlayerY + i * 10;
				Color? color3 = color2;
				Color? outlineColor2 = Helpers.DarkBlue;
				float alpha3 = alpha2;
				Helpers.drawTextStd(TCat.HUDColored, name, x8, y11, Alignment.Left, outline: true, 24u, color3, outlineColor2, Text.Styles.Regular, null, alpha3);
				// KDA Text (teams)
				string textStr5 = (
					String.Format("{0,-3}", player2.kills) +
					String.Format("{0,-3}", player2.getDeathScore()) +
					String.Format("{0,-3}", player2.assists)
				); 
				float y12 = topPlayerY + i * 10;
				Color? color4 = color2;
				Color? outlineColor3 = Helpers.DarkBlue;
				alpha3 = alpha2;
				Helpers.drawTextStd(TCat.HUDColored, textStr5, col3x, y12+1, Alignment.Left, outline: true, 20u, color4, outlineColor3, Text.Styles.Regular, null, alpha3);
				string deathScore = " ";//player2.getDeathScore();
				float y13 = topPlayerY + i * 10;
				Color? color5 = color2;
				Color? outlineColor4 = Helpers.DarkBlue;
				alpha3 = alpha2;
				Helpers.drawTextStd(TCat.HUDColored, deathScore, col4x, y13, Alignment.Left, outline: true, 24u, color5, outlineColor4, Text.Styles.Regular, null, alpha3);
				if (Global.serverClient != null)
				{
					string displayPing = player2.getDisplayPing();
					float y14 = topPlayerY + i * 10;
					Color? color6 = getPingColor(player2);
					Color? outlineColor5 = Helpers.DarkBlue;
					alpha3 = alpha2;
					Helpers.drawTextStd(TCat.HUDColored, displayPing, col5x, y14, Alignment.Left, outline: true, 24u, color6, outlineColor5, Text.Styles.Regular, null, alpha3);
				}
				Global.sprites[getCharIcon(player2)].drawToHUD(player2.realCharNum, playerNameX - 8, -1 + topPlayerY + i * 10, alpha2);
			}
			if (i < redPlayers.Count)
			{
				Player player = redPlayers[i];
				Color color = getCharColor(player);
				float alpha = getCharAlpha(player);
				if (Global.serverClient != null && player.serverPlayer.isHost)
				{
					Helpers.drawTextStd(TCat.HUDColored, "H", halfwayX + playerNameX - 19, 1 + topPlayerY + i * 10, Alignment.Left, outline: true, 20u, Color.Yellow, null, Text.Styles.Italic);
				}
				else if (Global.serverClient != null && player.serverPlayer.isBot)
				{
					Helpers.drawTextStd(TCat.HUDColored, "B", halfwayX + playerNameX - 19, 1 + topPlayerY + i * 10, Alignment.Left, outline: true, 20u, Helpers.Gray, null, Text.Styles.Italic);
				}
				string name2 = player.name;
				float x9 = halfwayX + playerNameX;
				float y15 = topPlayerY + i * 10;
				Color? color7 = color;
				Color? outlineColor6 = Helpers.DarkRed;
				float alpha3 = alpha;
				Helpers.drawTextStd(TCat.HUDColored, name2, x9, y15, Alignment.Left, outline: true, 24u, color7, outlineColor6, Text.Styles.Regular, null, alpha3);
				// KDA Text (teams)
				string textStr6 = (
					String.Format("{0,-2}", player.kills) + " " +
					String.Format("{0,-2}", player.getDeathScore()) + " " +
					String.Format("{0,-2}", player.assists)
				);
				float x10 = (float)halfwayX + col3x;
				float y16 = topPlayerY + i * 10;
				Color? color8 = color;
				Color? outlineColor7 = Helpers.DarkRed;
				alpha3 = alpha;
				Helpers.drawTextStd(TCat.HUDColored, textStr6, x10, y16+1, Alignment.Left, outline: true, 20u, color8, outlineColor7, Text.Styles.Regular, null, alpha3);
				string deathScore2 = " ";//player.getDeathScore();
				float x11 = (float)halfwayX + col3x;
				float y17 = topPlayerY + i * 10;
				Color? color9 = color;
				Color? outlineColor8 = Helpers.DarkRed;
				alpha3 = alpha;
				Helpers.drawTextStd(TCat.HUDColored, deathScore2, x11, y17, Alignment.Left, outline: true, 24u, color9, outlineColor8, Text.Styles.Regular, null, alpha3);
				if (Global.serverClient != null)
				{
					string displayPing2 = player.getDisplayPing();
					float x12 = (float)halfwayX + col5x;
					float y18 = topPlayerY + i * 10;
					Color? color10 = getPingColor(player);
					Color? outlineColor9 = Helpers.DarkRed;
					alpha3 = alpha;
					Helpers.drawTextStd(TCat.HUDColored, displayPing2, x12, y18, Alignment.Left, outline: true, 24u, color10, outlineColor9, Text.Styles.Regular, null, alpha3);
				}
				Global.sprites[getCharIcon(player)].drawToHUD(player.realCharNum, halfwayX + playerNameX - 8, -1 + topPlayerY + i * 10, alpha);
			}
		}
		drawSpectators();
	}

	private void drawMapName(int x, int y, uint fontSize)
	{
		string displayName = "Map: " + level.levelData.displayName.Replace("_mirrored", "");
		Helpers.drawTextStd(TCat.HUD, displayName, x, y, Alignment.Left, outline: true, fontSize);
		if (level.levelData.isMirrored)
		{
			Point size = Helpers.measureTextStd(TCat.HUD, displayName, outline: true, fontSize);
			Global.sprites["hud_mirror_icon"].drawToHUD(0, (float)x + size.x + 9f, y + 5);
		}
	}

	public Color getCharColor(Player player)
	{
		if (player == level.mainPlayer)
		{
			return Color.Green;
		}
		return Color.White;
	}

	public float getCharAlpha(Player player)
	{
		if (player.isDead && !isOver)
		{
			return 0.5f;
		}
		if (player.eliminated())
		{
			return 0.5f;
		}
		return 1f;
	}

	public string getCharIcon(Player player)
	{
		return "char_icon";
	}

	public static string getTeamName(int alliance)
	{
		if (alliance == 1)
		{
			return "red";
		}
		return "blue";
	}

	public Color getTimeColor()
	{
		if (remainingTime <= 10f)
		{
			return Color.Red;
		}
		return Color.White;
	}

	public void drawTimeIfSet(int yPos)
	{
		if (setupTime > 0f)
		{
			string timeStr = new TimeSpan(0, 0, MathF.Ceiling(setupTime.Value)).ToString("m\\:ss");
			Helpers.drawTextStd(TCat.HUD, timeStr, 5f, yPos, Alignment.Left, outline: true, 32u, getTimeColor());
		}
		else if (setupTime == 0f && goTime < 1f)
		{
			goTime += Global.spf;
			new TimeSpan(0, 0, MathF.Ceiling(setupTime.Value));
			Helpers.drawTextStd(TCat.HUD, "GO!", 5f, yPos, Alignment.Left, outline: true, 32u, getTimeColor());
		}
		else if (remainingTime.HasValue)
		{
			string timeStr2 = new TimeSpan(0, 0, MathF.Ceiling(remainingTime.Value)).ToString("m\\:ss");
			if (!level.isNon1v1Elimination() || virusStarted >= 2)
			{
				timeStr2 += " Left";
			}
			if (isOvertime())
			{
				timeStr2 = "Overtime!";
			}
			Helpers.drawTextStd(TCat.HUD, timeStr2, 5f, yPos, Alignment.Left, outline: true, 32u, getTimeColor());
		}
	}

	public bool isOvertime()
	{
		if ((this is ControlPoints || this is KingOfTheHill || this is CTF) && remainingTime.HasValue && remainingTime.Value == 0f)
		{
			return !isOver;
		}
		return false;
	}

	public void drawDpsIfSet(int yPos)
	{
		if (!string.IsNullOrEmpty(dpsString))
		{
			Helpers.drawTextStd(TCat.HUD, dpsString, 5f, yPos, Alignment.Left, outline: true, 32u, getTimeColor());
		}
	}

	public void drawVirusTime(int yPos)
	{
		string timeStr = "Sigma Virus: " + new TimeSpan(0, 0, MathF.Ceiling(remainingTime.Value)).ToString("m\\:ss");
		Helpers.drawTextStd(TCat.HUD, timeStr, 5f, yPos, Alignment.Left, outline: true, 32u, getTimeColor());
	}

	public void drawWinScreen()
	{
		string text = "";
		string subtitle = "";
		if (playerWon(level.mainPlayer))
		{
			text = matchOverResponse.winMessage;
			subtitle = matchOverResponse.winMessage2;
		}
		else
		{
			text = matchOverResponse.loseMessage;
			subtitle = matchOverResponse.loseMessage2;
		}
		float titleY = Global.halfScreenH;
		float subtitleY = titleY + 20f;
		Point point = Helpers.measureTextStd(TCat.HUD, " " + text.ToUpperInvariant(), outline: true, 64u);
		_ = point.x / 2f;
		float hh = point.y / 2f + 5f;
		float topOffY = 0f;
		Point point2 = Helpers.measureTextStd(TCat.HUD, (subtitle ?? "").ToUpperInvariant(), outline: true, 32u);
		_ = point2.x / 2f;
		float hh2 = point2.y / 2f + 5f;
		if (string.IsNullOrEmpty(subtitle))
		{
			hh2 = hh;
			subtitleY = titleY;
			topOffY = 2f;
		}
		if (Options.main.fontType == 0)
		{
			DrawWrappers.DrawRect(Global.halfScreenW - 149, titleY - hh + topOffY, Global.halfScreenW + 149, subtitleY + hh2, filled: true, new Color(0, 0, 0, 192), 0f, 1000000L, isWorldPos: false, Color.White);
		}
		string textStr = text.ToUpperInvariant();
		float x = Global.halfScreenW;
		float? outlineThickness = 6f;
		Color? outlineColor = Helpers.getAllianceColor();
		Helpers.drawTextStd(TCat.HUD, textStr, x, titleY, Alignment.Center, outline: true, 64u, null, outlineColor, Text.Styles.Regular, outlineThickness, 1f, 2f, VAlignment.Center);
		string textStr2 = subtitle;
		float x2 = Global.halfScreenW;
		float y = subtitleY;
		outlineThickness = 5f;
		outlineColor = Helpers.getAllianceColor();
		Helpers.drawTextStd(TCat.HUD, textStr2, x2, y, Alignment.Center, outline: true, 32u, null, outlineColor, Text.Styles.Regular, outlineThickness, 1f, 2f, VAlignment.Center);
		if (overTime >= secondsBeforeLeave && Global.serverClient == null)
		{
			Helpers.drawTextStd(TCat.HUD, Helpers.controlText("Press [ESC] to return to menu"), Global.halfScreenW, Global.halfScreenH + 50, Alignment.Center, outline: true, 28u);
		}
	}

	public virtual void drawTopHUD()
	{
	}

	public void drawRespawnHUD()
	{
		if (level.mainPlayer.character != null && level.mainPlayer.readyTextOver && level.mainPlayer.canReviveX())
		{
			Helpers.drawTextStd(TCat.HUD, Helpers.controlText("[CMD]: Activate Raging Charge"), Global.halfScreenW, Global.halfScreenH, Alignment.Center, outline: true, 21u);
		}
		if (level.mainPlayer.randomTip == null || level.mainPlayer.isSpectator || level.mainPlayer.character != null || !level.mainPlayer.readyTextOver)
		{
			return;
		}
		string respawnStr = ((level.mainPlayer.respawnTime > 0f) ? ("Respawn in " + Math.Round(level.mainPlayer.respawnTime)) : Helpers.controlText("Press [X] to respawn"));
		Point spawnPoint;
		if (level.mainPlayer.eliminated())
		{
			Helpers.drawTextStd(TCat.HUD, "You were eliminated!", Global.halfScreenW, Global.halfScreenH - 15, Alignment.Center);
			Helpers.drawTextStd(TCat.HUD, "Spectating in " + Math.Round(level.mainPlayer.respawnTime), Global.halfScreenW, Global.halfScreenH, Alignment.Center);
		}
		else if (level.mainPlayer.canReviveVile())
		{
			if (level.mainPlayer.lastDeathWasVileMK2)
			{
				Helpers.drawTextStd(TCat.HUD, respawnStr, Global.halfScreenW, Global.halfScreenH - 20, Alignment.Center);
				string reviveText = Helpers.controlText("[D]: Revive as Vile V (5 scrap)");
				Helpers.drawTextStd(TCat.HUD, reviveText, Global.halfScreenW, Global.halfScreenH, Alignment.Center, outline: true, 24u);
			}
			else
			{
				Helpers.drawTextStd(TCat.HUD, respawnStr, Global.halfScreenW, Global.halfScreenH - 20, Alignment.Center);
				string reviveText2 = Helpers.controlText("[D]: Revive as MK-II (5 scrap)");
				Helpers.drawTextStd(TCat.HUD, reviveText2, Global.halfScreenW, Global.halfScreenH, Alignment.Center, outline: true, 24u);
				string reviveText4 = Helpers.controlText("[C]: Revive as MK-V (5 scrap)");
				Helpers.drawTextStd(TCat.HUD, reviveText4, Global.halfScreenW, Global.halfScreenH + 12, Alignment.Center, outline: true, 24u);
			}
			if (level.mainPlayer.canEnterLastStand())
			{
				Helpers.drawTextStd(TCat.HUD, respawnStr, 149f, 102f, Alignment.Center);
				string reviveText = Helpers.controlText("Press [DASH] to enter last stand (" +
				Character.lastStandCost + " scrap)");
				Helpers.drawTextStd(TCat.HUD, reviveText, 149f, 122f, Alignment.Center, outline: true, 24u);
			}
		}
		else if (level.mainPlayer.canEnterLastStand())
		{
			Helpers.drawTextStd(TCat.HUD, respawnStr, 149f, 102f, Alignment.Center);
			string reviveText = Helpers.controlText("Press [CMD] to enter last stand (" + 
			Character.lastStandCost + " scrap)");
			Helpers.drawTextStd(TCat.HUD, reviveText, 149f, 122f, Alignment.Center, outline: true, 24u);
		}
		else if (level.mainPlayer.canReviveSigma(out spawnPoint))
		{
			Helpers.drawTextStd(TCat.HUD, respawnStr, Global.halfScreenW, Global.halfScreenH - 10, Alignment.Center);
			string hyperType = "Wolf";
			if (level.mainPlayer.isSigma2())
			{
				hyperType = "Viral";
			}
			if (level.mainPlayer.isSigma3())
			{
				hyperType = "Kaiser";
			}
			string reviveText3 = Helpers.controlText("[D]: Revive as " + hyperType + " Sigma (" + 10 + " scrap)");
			Helpers.drawTextStd(TCat.HUD, reviveText3, Global.halfScreenW, Global.halfScreenH, Alignment.Center, outline: true, 24u);
		}
		else
		{
			Helpers.drawTextStd(TCat.HUD, respawnStr, Global.halfScreenW, Global.halfScreenH, Alignment.Center);
		}
		if (Menu.inMenu)
		{
			return;
		}
		DrawWrappers.DrawRect(0f, Global.halfScreenH + 40, 298f, Global.halfScreenH + 40 + 14 * level.mainPlayer.randomTip.Length, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
		for (int i = 0; i < level.mainPlayer.randomTip.Length; i++)
		{
			string line = level.mainPlayer.randomTip[i];
			if (i == 0)
			{
				line = "Tip: " + line;
			}
			Helpers.drawTextStd(TCat.HUD, line, Global.halfScreenW, (Global.halfScreenH + 45L) + (long)(12 * i), Alignment.Center, outline: true, 18u);
		}
	}

	public bool playerWon(Player player)
	{
		if (!isOver)
		{
			return false;
		}
		if (matchOverResponse.winningAlliances == null)
		{
			return false;
		}
		return matchOverResponse.winningAlliances.Contains(player.alliance);
	}

	public void onMatchOver()
	{
		if (level.mainPlayer != null && playerWon(level.mainPlayer))
		{
			// For future character based winThemes only.

			//Global.changeMusic(Global.level.levelData.getWinTheme(isTeamMode, level.mainPlayer));
			Global.changeMusic(Global.level.levelData.getWinTheme());
		}
		else if (level.mainPlayer != null && !playerWon(level.mainPlayer))
		{
			Global.changeMusic("lose");
		}
		if (Menu.inMenu)
		{
			Menu.exit();
		}
		logStats();
	}

	public void matchOverRpc(RPCMatchOverResponse matchOverResponse)
	{
		if (this.matchOverResponse == null)
		{
			this.matchOverResponse = matchOverResponse;
			onMatchOver();
		}
	}

	public void logStats()
	{
		if (loggedStatsOnce)
		{
			return;
		}
		loggedStatsOnce = true;
		if (Global.serverClient == null || level.isTraining())
		{
			return;
		}
		bool is1v1 = level.is1v1();
		List<Player> source = Global.level.nonSpecPlayers();
		int botCount = source.Count((Player p) => p.isBot);
		int nonBotCount = source.Count((Player p) => !p.isBot);
		if (botCount >= nonBotCount)
		{
			return;
		}
		Player mainPlayer = level.mainPlayer;
		string mainPlayerCharName = getLoggingCharNum(mainPlayer, is1v1);
		if (this is FFADeathMatch && !mainPlayer.isSpectator && isFairDeathmatch(mainPlayer))
		{
			long val3 = (playerWon(mainPlayer) ? 100 : 0);
			Logger.logEvent("dm_win_rate", mainPlayerCharName, val3, isServer: false, forceLog: true);
			Logger.logEvent("dm_unique_win_rate_" + mainPlayerCharName, Global.deviceId + "_" + mainPlayer.name, val3, isServer: false, forceLog: true);
		}
		if (is1v1 && !mainPlayer.isSpectator && !isMirrorMatchup())
		{
			long val2 = (playerWon(mainPlayer) ? 100 : 0);
			Logger.logEvent("1v1_win_rate", mainPlayerCharName, val2, isServer: false, forceLog: true);
		}
		if (!is1v1 && (mainPlayer.kills > 0 || mainPlayer.deaths > 0 || mainPlayer.assists > 0))
		{
			Logger.logEvent("kill_stats_v2", mainPlayerCharName + ":kills", mainPlayer.kills, isServer: false, forceLog: true);
			Logger.logEvent("kill_stats_v2", mainPlayerCharName + ":deaths", mainPlayer.deaths, isServer: false, forceLog: true);
			Logger.logEvent("kill_stats_v2", mainPlayerCharName + ":assists", mainPlayer.assists, isServer: false, forceLog: true);
		}
		if (is1v1 || !Global.isHost)
		{
			return;
		}
		RPC.logWeaponKills.sendRpc();
		if (!isTeamMode || level.levelData.isMirrored || (!(this is CTF) && !(this is ControlPoints)))
		{
			return;
		}
		long val;
		if (matchOverResponse.winningAlliances.Contains(0))
		{
			val = 100L;
		}
		else
		{
			if (!matchOverResponse.winningAlliances.Contains(1))
			{
				Logger.logEvent("map_stalemate_rates", level.levelData.name + ":" + level.server.gameMode, 100L, isServer: false, forceLog: true);
				return;
			}
			val = 0L;
		}
		Logger.logEvent("map_win_rates", level.levelData.name + ":" + level.server.gameMode, val, isServer: false, forceLog: true);
		Logger.logEvent("map_stalemate_rates", level.levelData.name + ":" + level.server.gameMode, 0L, isServer: false, forceLog: true);
	}

	public bool isMirrorMatchup()
	{
		List<Player> nonSpecPlayers = Global.level.nonSpecPlayers();
		if (nonSpecPlayers.Count != 2)
		{
			return false;
		}
		if (nonSpecPlayers[0].charNum != nonSpecPlayers[1].charNum)
		{
			return true;
		}
		if (nonSpecPlayers[0].charNum == 0 && nonSpecPlayers[0].armorFlag != nonSpecPlayers[1].armorFlag)
		{
			return true;
		}
		return false;
	}

	public bool isFairDeathmatch(Player mainPlayer)
	{
		int kills = mainPlayer.charNumToKills[mainPlayer.realCharNum];
		if (kills < mainPlayer.kills / 2)
		{
			return false;
		}
		if (kills < 10)
		{
			return false;
		}
		return true;
	}

	public string getLoggingCharNum(Player player, bool is1v1)
	{
		string charName;
		switch (player.realCharNum)
		{
		case 0:
			charName = "X";
			if (is1v1)
			{
				if (player.bootsArmorNum == 1)
				{
					charName += "1";
				}
				else if (player.bootsArmorNum == 2)
				{
					charName += "2";
				}
				else if (player.bootsArmorNum == 3)
				{
					charName += "3";
				}
			}
			break;
		case 1:
			charName = "Zero";
			break;
		case 2:
			charName = "Vile";
			break;
		case 3:
			charName = ((Options.main.axlAimMode != 2) ? ((Options.main.axlAimMode != 1) ? "AxlDirectional" : "AxlAngular") : "AxlCursor");
			break;
		case 4:
			charName = ((Options.main.sigmaLoadout.commandMode != 0) ? ((Options.main.sigmaLoadout.commandMode != 1) ? ((Options.main.sigmaLoadout.commandMode != 2) ? "SigmaTagTeam" : "SigmaStriker") : "SigmaPuppeteer") : "SigmaSummoner");
			break;
		default:
			charName = null;
			break;
		}
		return charName;
	}

	public void drawTeamTopHUD()
	{
		string redText = "Red: " + redPoints;
		string blueText = "Blue: " + bluePoints;
		if (redPoints >= bluePoints)
		{
			Color? outlineColor = Helpers.DarkRed;
			Helpers.drawTextStd(TCat.HUDColored, redText, 5f, 2f, Alignment.Left, outline: true, 32u, null, outlineColor);
			outlineColor = Helpers.DarkBlue;
			Helpers.drawTextStd(TCat.HUDColored, blueText, 5f, 12f, Alignment.Left, outline: true, 32u, null, outlineColor);
		}
		else
		{
			Color? outlineColor = Helpers.DarkBlue;
			Helpers.drawTextStd(TCat.HUDColored, blueText, 5f, 2f, Alignment.Left, outline: true, 32u, null, outlineColor);
			outlineColor = Helpers.DarkRed;
			Helpers.drawTextStd(TCat.HUDColored, redText, 5f, 12f, Alignment.Left, outline: true, 32u, null, outlineColor);
		}
		drawTimeIfSet(27);
	}

	public void drawRaidTopHUD() {
		string livesText = "Lives: " + (playingTo - redPoints);
		Color outlineColor = Helpers.DarkBlue;

		if (Global.level.mainPlayer.isRaidBoss) {
			outlineColor = Helpers.DarkRed;
		}
		Helpers.drawTextStd(TCat.HUDColored, livesText, 5f, 2f, Alignment.Left, outline: true, 32u, null, outlineColor);
		drawTimeIfSet(12);
	}

	public void drawTripleTeamTopHUD() {
		string team1text = "Team1: " + redPoints;
		string team2text = "Team2: " + bluePoints;
		string team3text = "Team3: " + team3Points;

		Helpers.drawTextStd(
			TCat.HUDColored, team1text, 5f, 2f, Alignment.Left,
			outline: true, 32u, null, Helpers.DarkBlue
		);
		Helpers.drawTextStd(
			TCat.HUDColored, team2text, 5f, 12f, Alignment.Left,
			outline: true, 32u, null, Helpers.DarkRed
		);
		Helpers.drawTextStd(
			TCat.HUDColored, team3text, 5f, 22f, Alignment.Left,
			outline: true, 32u, null, Helpers.DarkGreen
		);
		drawTimeIfSet(32);
	}

	public void drawObjectiveNavpoint(string label, Point objPos)
	{
		if (level.mainPlayer.character != null)
		{
			if (!string.IsNullOrEmpty(label))
			{
				label += ":";
			}
			Point playerPos = level.mainPlayer.character.pos;
			Line line = new Line(playerPos, objPos);
			List<CollideData> intersectionPoints = new Rect(level.camX, level.camY, level.camX + (float)Global.viewScreenW, level.camY + (float)Global.viewScreenH).getShape().getLineIntersectCollisions(line);
			if (intersectionPoints.Count > 0)
			{
				Point intersectPoint = intersectionPoints[0].hitData.hitPoint.Value;
				Point dirTo = playerPos.directionTo(objPos).normalize();
				int al = 10 / Global.viewSize;
				int alm1 = 9 / Global.viewSize;
				int alm2 = 8 / Global.viewSize;
				int alm3 = 7 / Global.viewSize;
				int alm4 = 5 / Global.viewSize;
				intersectPoint.inc(dirTo.times(-10f));
				float posX = intersectPoint.x - Global.level.camX;
				float posY = intersectPoint.y - Global.level.camY;
				posX /= (float)Global.viewSize;
				posY /= (float)Global.viewSize;
				DrawWrappers.DrawLine(posX, posY, posX + dirTo.x * (float)al, posY + dirTo.y * (float)al, Helpers.getAllianceColor(), 1f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawLine(posX + dirTo.x * (float)alm4, posY + dirTo.y * (float)alm4, posX + dirTo.x * (float)alm3, posY + dirTo.y * (float)alm3, Helpers.getAllianceColor(), 4f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawLine(posX + dirTo.x * (float)alm3, posY + dirTo.y * (float)alm3, posX + dirTo.x * (float)alm2, posY + dirTo.y * (float)alm2, Helpers.getAllianceColor(), 3f, 1000000L, isWorldPos: false);
				DrawWrappers.DrawLine(posX + dirTo.x * (float)alm2, posY + dirTo.y * (float)alm2, posX + dirTo.x * (float)alm1, posY + dirTo.y * (float)alm1, Helpers.getAllianceColor(), 2f, 1000000L, isWorldPos: false);
				float distInMeters = objPos.distanceTo(playerPos) * 0.044f;
				bool isLeft = posX < (float)(Global.viewScreenW / 2u);
				Helpers.drawTextStd(TCat.HUD, label + MathF.Round(distInMeters) + "m", posX, posY, (!isLeft) ? Alignment.Right : Alignment.Left, outline: true, (uint)MathF.Round(18f / (float)Global.viewSize));
			}
		}
	}

	public void syncTeamScores()
	{
		if (Global.isHost)
		{
			Global.serverClient?.rpc(RPC.syncTeamScores, (byte)redPoints, (byte)bluePoints);
		}
	}
}
