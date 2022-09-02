using System;
using System.Globalization;
using Newtonsoft.Json;

namespace MMXOnline;

public class PreJoinOrHostMenu : IMainMenu
{
	public Point selectArrowPos = new Point(0f, 0f);

	public Point optionPos1;

	public Point optionPos2;

	public const int lineH = 15;

	public MainMenu prevMenu;

	public bool isJoin;

	public PreJoinOrHostMenu(MainMenu prevMenu, bool isJoin)
	{
		this.prevMenu = prevMenu;
		this.isJoin = isJoin;
		optionPos1 = new Point(40f, 70f);
		optionPos2 = new Point(40f, 85f);
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPos.y -= 1f;
			if (selectArrowPos.y < 0f)
			{
				selectArrowPos.y = 0f;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPos.y += 1f;
			if (selectArrowPos.y > 1f)
			{
				selectArrowPos.y = 1f;
			}
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectArrowPos.y == 0f)
			{
				IMainMenu nextMenu2 = null;
				nextMenu2 = ((!isJoin) ? ((IMainMenu)new HostMenu(prevMenu, null, isOffline: false, isLAN: false)) : ((IMainMenu)new JoinMenu(isLAN: false)));
				if (canPlayOnline(out var warningMessage))
				{
					if (!Options.main.cheatWarningShown)
					{
						showCheatWarning(nextMenu2);
					}
					else if (warningMessage != null)
					{
						Menu.change(new ErrorMenu(warningMessage, nextMenu2));
					}
					else
					{
						Menu.change(nextMenu2);
					}
				}
			}
			else
			{
				IMainMenu nextMenu = null;
				nextMenu = ((!isJoin) ? ((IMainMenu)new HostMenu(prevMenu, null, isOffline: false, isLAN: true)) : ((IMainMenu)new JoinMenu(isLAN: true)));
				Menu.change(nextMenu);
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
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
			Global.fetchServerVersion();
		}
		if (Global.version < Global.serverVersion)
		{
			Menu.change(new ErrorMenu(getOutdatedClientMessage(Global.version, Global.serverVersion), new MainMenu()));
			return false;
		}
		if (Global.version > Global.serverVersion)
		{
			Menu.change(new ErrorMenu(getOutdatedClientMessage2(Global.version, Global.serverVersion), new MainMenu()));
			return false;
		}
		if (Options.main.startAllowFullSpriteMods)
		{
			Menu.change(new ErrorMenu(new string[2] { "Full sprite modes must be disabled.", "for online play." }, new MainMenu()));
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
		Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73f + selectArrowPos.y * 15f);
		Helpers.drawTextStd("Select Option", 149f, 20f, Alignment.Center, outline: true, 30u);
		Helpers.drawTextStd("Internet", optionPos1.x, optionPos1.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("LAN", optionPos2.x, optionPos2.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, [Z]: Back]"), Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}
}
