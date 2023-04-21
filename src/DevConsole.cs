using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public static class DevConsole
{
	public static bool showConsole = false;

	private static bool showLogOnly = false;

	public static List<string> consoleLog = new List<string>();

	public static List<Command> commands = new List<Command>
	{
		new Command("log", delegate
		{
			toggleShowLogOnly();
		}),
		new Command("moth", delegate
		{
			becomeMoth();
		}),
		new Command("airevive", delegate
		{
			aiRevive();
		}),
		new Command("aigiga", delegate
		{
			aiGiga();
		}),
		new Command("rc", delegate
		{
			spawnRideChaser();
		}),
		new Command("aidebug", delegate
		{
			aiDebug(changeToSpec: false);
		}),
		new Command("aispec", delegate
		{
			aiDebug(changeToSpec: true);
		}),
		new Command("hitbox", delegate(string[] args)
		{
			showOrHideHitboxes(args);
		}),
		new Command("dumpnetids", delegate
		{
			Helpers.WriteToFile("netIdDump.txt", Global.level.getNetIdDump());
		}),
		new Command("dumpkillfeed", delegate
		{
			Helpers.WriteToFile("killFeedDump.txt", string.Join(Environment.NewLine, Global.level.gameMode.killFeedHistory));
		}),
		new Command("invuln", delegate
		{
			Global.level.mainPlayer.character.invulnTime = 60f;
		}),
		new Command("ult", delegate
		{
			Global.level.mainPlayer.setUltimateArmor(addOrRemove: true);
		}),
		new Command("health", delegate(string[] args)
		{
			setHealth(args);
		}),
		new Command("freeze", delegate
		{
			Global.level.mainPlayer.character.freeze(2);
		}),
		new Command("hurt", delegate
		{
			Global.level.mainPlayer.character.setHurt(-1, 26, 0f, spiked: false);
		}),
		new Command("trhealth", delegate
		{
			Global.spawnTrainingHealth = !Global.spawnTrainingHealth;
		}),
		new Command("checksum", delegate
		{
			printChecksum();
		}),
		new Command("dna", delegate(string[] args)
		{
			addDnaCore(args);
		}),
		new Command("timeleft", delegate
		{
			Global.level.gameMode.remainingTime = 5f;
		}),
		new Command("subtank", delegate(string[] args)
		{
			fillSubtank(args);
		}),
		new Command("subtest", delegate(string[] args)
		{
			fillSubtank(args);
			setHealth(new string[1] { "1" });
		}),
		new Command("aiattack", delegate
		{
			AI.trainingBehavior = AITrainingBehavior.Attack;
		}),
		new Command("aijump", delegate
		{
			AI.trainingBehavior = AITrainingBehavior.Jump;
		}),
		new Command("aiguard", delegate
		{
			AI.trainingBehavior = AITrainingBehavior.Guard;
		}),
		new Command("aicrouch", delegate
		{
			AI.trainingBehavior = AITrainingBehavior.Crouch;
		}),
		new Command("aistop", delegate
		{
			AI.trainingBehavior = AITrainingBehavior.Idle;
		}),
		new Command("aikill", delegate
		{
			Global.level.otherPlayer?.forceKill();
		}),
		new Command("aiswitch", aiSwitch),
		new Command("aimash", delegate(string[] args)
		{
			aiMash(args);
		}),
		new Command("scrap", scrapCommand),
		new Command("die", delegate
		{
			Global.level.mainPlayer.forceKill();
		}),
		new Command("raflight", delegate
		{
			Global.level.rideArmorFlight = !Global.level.rideArmorFlight;
		}),
		new Command("diagnostics", delegate
		{
			Global.showDiagnostics = !Global.showDiagnostics;
		}, offlineOnly: false),
		new Command("clear", delegate
		{
			consoleLog.Clear();
		}, offlineOnly: false),
		new Command("musicend", delegate
		{
			setMusicNearEnd();
		}),
		new Command("dumpflagdata", delegate
		{
			Helpers.WriteToFile("flagDataDump.txt", Global.level.getFlagDataDump());
		}, offlineOnly: false)
	};

	public static void log(string message, bool showConsole = false)
	{
		if (consoleLog.Count > 16)
		{
			consoleLog.RemoveAt(0);
		}
		string prefix = Global.frameCount + ": ";
		if (!Global.debug)
		{
			prefix = "";
		}
		consoleLog.Add(prefix + message);
		if (showConsole)
		{
			showLogOnly = true;
		}
	}

	public static void toggleShow()
	{
		if (showConsole)
		{
			hide();
		}
		else
		{
			show();
		}
	}

	public static void show()
	{
		showConsole = true;
		Menu.chatMenu.openChat();
	}

	public static void hide()
	{
		showConsole = false;
		showLogOnly = false;
		Menu.chatMenu.closeChat();
	}

	public static void toggleShowLogOnly()
	{
		hide();
		showLogOnly = true;
		consoleLog.Clear();
	}

	public static void drawConsole()
	{
		if (showConsole || showLogOnly)
		{
			DrawWrappers.DrawRect(10f, 10f, 288f, 214f, filled: true, new Color(32, 32, 32, 128), 0f, 1000200L, isWorldPos: false);
			for (int i = 0; i < consoleLog.Count; i++)
			{
				Helpers.drawTextStd(consoleLog[i], 20f, 20 + i * 12, Alignment.Left, outline: true, 24u, Color.White);
			}
		}
	}

	public static void aiSwitch(string[] args)
	{
		int slot = int.Parse(args[0]);
		Global.level.otherPlayer.changeWeaponSlot(slot - 1);
		if (args.Contains("a"))
		{
			AI.trainingBehavior = AITrainingBehavior.Attack;
		}
	}

	public static void scrapCommand(string[] args)
	{
		if (args[0] == "max")
		{
			args[0] = Global.maxScrap.ToString();
		}
		int scrap = int.Parse(args[0]);
		Global.level.mainPlayer.scrap = scrap;
	}

	public static void setHealth(string[] args)
	{
		if (Global.level.mainPlayer.currentMaverick != null)
		{
			Global.level.mainPlayer.currentMaverick.health = int.Parse(args[0]);
		}
		Global.level.mainPlayer.health = int.Parse(args[0]);
	}

	public static void setMusicNearEnd()
	{
		Global.music?.setNearEnd();
	}

	public static void printChecksum()
	{
		Level level = Global.level;
		if (level != null && level.levelData?.isCustomMap == true)
		{
			log(Global.level.levelData.checksum);
		}
	}

	public static void addDnaCore(string[] args)
	{
		int count = 10;
		if (args.Length != 0)
		{
			count = int.Parse(args[0]);
		}
		for (int i = 0; i < count; i++)
		{
			Character chr = Global.level.players.FirstOrDefault((Player p) => p != Global.level.mainPlayer).character;
			if (chr != null)
			{
				Global.level.mainPlayer.weapons.Add(new DNACore(chr));
			}
		}
	}

	public static void fillSubtank(string[] args)
	{
		if (Global.level.mainPlayer.subtanks.Count < 1)
		{
			Global.level.mainPlayer.subtanks.Add(new SubTank());
		}
		Global.level.mainPlayer.fillSubtank(12f);
	}

	public static void showOrHideHitboxes(string[] args)
	{
		Global.showHitboxes = !Global.showHitboxes;
	}

	public static void becomeMoth()
	{
		if (Global.level?.mainPlayer?.currentMaverick is MorphMothCocoon mmc)
		{
			mmc.selfDestructTime = Global.spf;
		}
	}

	public static void win()
	{
		if (Global.level.gameMode is FFADeathMatch)
		{
			Global.level.mainPlayer.kills = Global.level.gameMode.playingTo;
		}
		else if (Global.level.gameMode is TeamDeathMatch)
		{
			Global.level.gameMode.bluePoints = Global.level.gameMode.playingTo;
		}
	}

	public static void lose()
	{
		if (Global.level.gameMode is FFADeathMatch)
		{
			Global.level.otherPlayer.kills = Global.level.gameMode.playingTo;
		}
		else if (Global.level.gameMode is TeamDeathMatch)
		{
			Global.level.gameMode.redPoints = Global.level.gameMode.playingTo;
		}
	}

	public static void aiRevive()
	{
		if (Global.debug)
		{
			Global.shouldAiAutoRevive = true;
			Global.level.otherPlayer.character?.applyDamage(null, null, 2000f, null);
		}
	}

	public static void aiMash(string[] args)
	{
		int mashType = 0;
		if (args.Length != 0)
		{
			mashType = int.Parse(args[0]);
		}
		mashType = Helpers.clamp(mashType, 0, 2);
		Global.level.otherPlayer.character.ai.mashType = mashType;
	}

	public static void spawnRideChaser()
	{
		Player mp = Global.level.mainPlayer;
		if (mp != null)
		{
			new RideChaser(mp, mp.character.pos, 0, null, ownedByLocalPlayer: true);
		}
	}

	public static void toggleFTD()
	{
		if (Global.level.server.netcodeModel == NetcodeModel.FavorAttacker)
		{
			Global.level.server.netcodeModel = NetcodeModel.FavorDefender;
		}
		else
		{
			Global.level.server.netcodeModel = NetcodeModel.FavorAttacker;
		}
	}

	public static void toggleInvulnFrames(int time)
	{
		Global.level.mainPlayer.character.invulnTime = time;
	}

	public static void changeTeam()
	{
		if (Global.level.gameMode.isTeamMode)
		{
			int team = ((Global.level.mainPlayer.alliance != 1) ? 1 : 0);
			Global.serverClient?.rpc(RPC.switchTeam, RPCSwitchTeam.getSendMessage(Global.level.mainPlayer.id, team));
			Global.level.mainPlayer.newAlliance = team;
			Global.level.mainPlayer.forceKill();
			Menu.exit();
		}
	}

	public static void aiDebug(bool changeToSpec)
	{
		Global.showAIDebug = true;
		if (changeToSpec)
		{
			Global.level.setMainPlayerSpectate();
		}
	}

	public static void aiGiga()
	{
		Global.level.otherPlayer.weapons.Add(new GigaCrush());
		Global.level.otherPlayer.character.changeState(new GigaCrushCharState(), forceChange: true);
	}

	public static void runCommand(string commandStr)
	{
		List<string> pieces = commandStr.Split(' ').ToList();
		string command = pieces[0];
		List<string> args = new List<string>();
		try
		{
			args = pieces.GetRange(1, pieces.Count - 1);
		}
		catch
		{
		}
		Command commandObj = commands.FirstOrDefault((Command c) => c.name == command);
		if (commandObj != null)
		{
			if (!commandObj.offlineOnly || Global.serverClient == null || Global.debug)
			{
				try
				{
					log("Ran command \"" + command + "\"");
					commandObj.action(args.ToArray());
					if (args.Contains("q"))
					{
						hide();
					}
					return;
				}
				catch
				{
					log("Command \"" + command + "\" failed");
					return;
				}
			}
			log("Command \"" + command + "\" is only available offline");
		}
		else
		{
			log("Command \"" + command + "\" does not exist.");
		}
	}
}
