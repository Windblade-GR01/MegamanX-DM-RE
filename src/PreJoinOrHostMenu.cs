using System;
using System.Globalization;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SFML.Graphics;

namespace MMXOnline;

public class PreJoinOrHostMenu : IMainMenu
{
	public int selectY;

	public Point optionPos1;

	public Point optionPos2;

	public const int lineH = 15;

	public MainMenu prevMenu;

	public bool isJoin;

	public const float startX = 120f;

	public int state;

	public float state1Time;

	public PreJoinOrHostMenu(MainMenu prevMenu, bool isJoin)
	{
		this.prevMenu = prevMenu;
		this.isJoin = isJoin;
		optionPos1 = new Point(40f, 70f);
		optionPos2 = new Point(40f, 85f);
	}

	public void update()
	{
		if (state == 0)
		{
			Helpers.menuUpDown(ref selectY, 0, 1);
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				if (selectY == 0)
				{
					state = 1;
					return;
				}
				IMainMenu nextMenu2 = null;
				nextMenu2 = ((!isJoin) ? ((IMainMenu)new HostMenu(prevMenu, null, isOffline: false, isLAN: true)) : ((IMainMenu)new JoinMenu(isLAN: true)));
				Menu.change(nextMenu2);
			}
			else if (Global.input.isPressedMenu("menuback"))
			{
				Menu.change(prevMenu);
			}
		}
		else
		{
			if (state != 1)
			{
				return;
			}
			Task mainStartupNetworkTask = Global.mainStartupNetworkTask;
			if (mainStartupNetworkTask == null || !mainStartupNetworkTask.IsCompleted)
			{
				state1Time += Global.spf;
				if (state1Time > 5f)
				{
					state1Time = 0f;
					state = 0;
					Menu.change(new ErrorMenu("Could not load server data. Try again later.", this));
				}
				return;
			}
			state1Time = 0f;
			state = 0;
			IMainMenu nextMenu = null;
			nextMenu = ((!isJoin) ? ((IMainMenu)new HostMenu(prevMenu, null, isOffline: false, isLAN: false)) : ((IMainMenu)new JoinMenu(isLAN: false)));
			if (canPlayOnline(out var warningMessage))
			{
				if (!Options.main.cheatWarningShown)
				{
					showCheatWarning(nextMenu);
				}
				else if (warningMessage != null)
				{
					Menu.change(new ErrorMenu(warningMessage, nextMenu));
				}
				else
				{
					Menu.change(nextMenu);
				}
			}
		}
	}

	private void showCheatWarning(IMainMenu menu)
	{
		Options.main.cheatWarningShown = true;
		Options.main.saveToFile();
		string[] tos = new string[4] { "ONLINE TERMS OF SERVICE", "Cheating or toxicity in public matches", "will result in a permanent ban.", "Please be respectful of other players." };
		try
		{
			CultureInfo ci = CultureInfo.InstalledUICulture;
			if (string.Equals(ci.TwoLetterISOLanguageName, "es", StringComparison.OrdinalIgnoreCase))
			{
				tos = new string[4] { "TERMINOS DE SERVICIO EN LINEA", "Las trampas o el mal comportamiento en partidos", "publicos resultaran en una prohibicion permanente.", "Sea respetuoso con los demas jugadores." };
			}
			else if (string.Equals(ci.TwoLetterISOLanguageName, "pt", StringComparison.OrdinalIgnoreCase))
			{
				tos = new string[4] { "Termos de servico online", "Trapaca ou mau comportamento em partidas publicas", "resultara em banimento permanente. Por favor,", "seja respeitoso com os outros jogadores." };
			}
		}
		catch
		{
		}
		Menu.change(new ErrorMenu(tos, menu));
	}

	private string[] getOutdatedClientMessage(decimal version, decimal serverVersion)
	{
		if (!(serverVersion == decimal.MaxValue))
		{
			return new string[3]
			{
				string.Format(CultureInfo.InvariantCulture, "Your version of the game (v{0}) is outdated.", version),
				string.Format(CultureInfo.InvariantCulture, "Please update to the new version (v{0})", serverVersion),
				"for online play."
			};
		}
		return new string[3] { "Could not connect to server.", "The region may be down.", "Try changing your region in Settings." };
	}

	private string[] getOutdatedClientMessage2(decimal version, decimal serverVersion)
	{
		if (!(serverVersion == decimal.MaxValue))
		{
			return new string[3]
			{
				string.Format(CultureInfo.InvariantCulture, "Your version of the game (v{0}) is too new.", version),
				string.Format(CultureInfo.InvariantCulture, "Please revert to the version (v{0})", serverVersion),
				"for online play."
			};
		}
		return new string[3] { "Could not connect to server.", "The region may be down.", "Try changing your region in Settings." };
	}

	public bool canPlayOnline(out string[] warningMessage)
	{
		warningMessage = null;
		if (Global.serverVersion == decimal.MaxValue)
		{
			Menu.change(new ErrorMenu(new string[2] { "Could not fetch server version.", "Close and re-open game to try again." }, new MainMenu()));
			return false;
		}
		if (Helpers.compareVersions(Global.version, Global.serverVersion) == -1)
		{
			Menu.change(new ErrorMenu(getOutdatedClientMessage(Global.version, Global.serverVersion), new MainMenu()));
			return false;
		}
		if (Helpers.compareVersions(Global.version, Global.serverVersion) == 1)
		{
			Menu.change(new ErrorMenu(getOutdatedClientMessage2(Global.version, Global.serverVersion), new MainMenu()));
			return false;
		}
		string deviceId = Global.deviceId;
		if (string.IsNullOrEmpty(deviceId))
		{
			Menu.change(new ErrorMenu(new string[2] { "Error in fetching id.", "You cannot play online." }, new MainMenu()));
			return false;
		}
		if (!Global.checkBan)
		{
			string response = Global.matchmakingQuerier.send(Options.main.getRegion().ip, "CheckBan:" + deviceId, "CheckBan");
			if (response != null)
			{
				Global.checkBan = true;
				if (response != "")
				{
					Global.banEntry = JsonConvert.DeserializeObject<BanEntry>(response);
				}
			}
		}
		if (!Global.checkBan)
		{
			Menu.change(new ErrorMenu(new string[3] { "Unable to fetch online config from network.", "You cannot play online.", "Try changing region in Settings." }, new MainMenu()));
			return false;
		}
		if (Global.banEntry != null)
		{
			string banEndDateStr = "Never";
			if (Global.banEntry.bannedUntil.HasValue)
			{
				banEndDateStr = Global.banEntry.bannedUntil.ToString();
			}
			if (Global.banEntry.banType == 0)
			{
				Menu.change(new ErrorMenu(new string[4]
				{
					"You are currently banned from online play!",
					"Reason: " + Global.banEntry.reason,
					"Ban end date: " + banEndDateStr,
					"Appeal at https://discord.gg/kP9XtVU"
				}, new MainMenu()));
				return false;
			}
			if (Global.banEntry.banType == 1)
			{
				string[] banLines2 = new string[4]
				{
					"ALERT: Currently banned from chat/voting.",
					"Reason: " + Global.banEntry.reason,
					"Ban end date: " + banEndDateStr,
					"Appeal at https://discord.gg/kP9XtVU"
				};
				warningMessage = banLines2;
			}
			else if (Global.banEntry.banType == 2)
			{
				string[] banLines = new string[4]
				{
					"You are warned for bad online conduct.",
					"Reason: " + Global.banEntry.reason,
					"Further misconduct will result in a ban.",
					"Appeal at https://discord.gg/kP9XtVU"
				};
				warningMessage = banLines;
			}
		}
		return true;
	}

	public void render()
	{
		DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		Global.sprites["cursor"].drawToHUD(0, 110f, 73 + selectY * 15);
		Helpers.drawTextStd(TCat.Title, "SELECT OPTION", 149f, 20f, Alignment.Center, outline: true, 40u);
		bool selected;
		if (state == 0)
		{
			float y = optionPos1.y;
			selected = selectY == 0;
			Helpers.drawTextStd(TCat.Option, "INTERNET", 120f, y, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		}
		else
		{
			float y2 = optionPos1.y;
			selected = selectY == 0;
			Helpers.drawTextStd(TCat.Option, "LOADING...", 120f, y2, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		}
		int msgPos = 140;
		DrawWrappers.DrawLine(10f, msgPos - 20, 288f, msgPos - 20, Color.White, 0.5f, 1000000L, isWorldPos: false);
		Helpers.drawTextStd(TCat.Default, "NOTICE", Global.halfScreenW, msgPos - 14, Alignment.Center, outline: true, 24u);
		Helpers.drawTextStd(TCat.Default, "Official servers will be taken down May 28th, 2023.", Global.halfScreenW, msgPos, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(TCat.Default, "See link below for ways to keep playing online:", Global.halfScreenW, msgPos + 10, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(TCat.Default, "https://gamemaker19.github.io/MMXOnlineDesktop/decom.html", Global.halfScreenW, msgPos + 20, Alignment.Center, outline: true, 18u);
		DrawWrappers.DrawLine(10f, msgPos + 32, 288f, msgPos + 32, Color.White, 0.5f, 1000000L, isWorldPos: false);
		float y3 = optionPos2.y;
		selected = selectY == 1;
		Helpers.drawTextStd(TCat.Option, "LAN", 120f, y3, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Choose, [Z]: Back", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}
}
