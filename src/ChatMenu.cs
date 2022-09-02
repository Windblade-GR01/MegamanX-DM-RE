using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class ChatMenu : IMainMenu
{
	public bool chatEnabled;

	private bool _typingChat;

	public bool isTeamChat;

	public string currentTypedChat = "";

	public float chatBlinkTime;

	public List<int> lastNChatFrames = new List<int>();

	public const int chatLines = 7;

	public int exitedChatFrames;

	public List<ChatEntry> chatHistory = new List<ChatEntry>();

	public List<ChatEntry> chatFeed = new List<ChatEntry>();

	public bool typingChat
	{
		get
		{
			return _typingChat;
		}
		private set
		{
			_typingChat = value;
		}
	}

	public bool recentlyExited => exitedChatFrames > 0;

	public ChatMenu()
	{
		if (Global.serverClient != null)
		{
			chatEnabled = true;
		}
		if (Global.debug)
		{
			chatEnabled = true;
		}
	}

	public bool isChatEnabled()
	{
		if (DevConsole.showConsole)
		{
			return true;
		}
		if (chatEnabled && !Options.main.disableChat)
		{
			return !Global.isChatBanned;
		}
		return false;
	}

	public void update()
	{
		exitedChatFrames--;
		if (exitedChatFrames < 0)
		{
			exitedChatFrames = 0;
		}
		for (int i = this.chatFeed.Count - 1; i >= 0; i--)
		{
			ChatEntry chatFeed = this.chatFeed[i];
			chatFeed.time += Global.spf;
			if (chatFeed.time > 20f)
			{
				this.chatFeed.Remove(chatFeed);
			}
		}
		if (!isChatEnabled())
		{
			return;
		}
		if (typingChat)
		{
			chatBlinkTime += Global.spf;
			if (chatBlinkTime >= 1f)
			{
				chatBlinkTime = 0f;
			}
			currentTypedChat = Helpers.getTypedString(currentTypedChat, 35);
			if (Global.input.isPressed(Keyboard.Key.Enter) && !string.IsNullOrWhiteSpace(currentTypedChat))
			{
				currentTypedChat = Helpers.censor(currentTypedChat);
				typingChat = false;
				exitedChatFrames = 3;
				addChatEntry();
				lastNChatFrames.Add(Global.frameCount);
				if (lastNChatFrames.Count > 5)
				{
					lastNChatFrames.PopFirst();
				}
			}
			if (Global.input.isPressedMenu("menuenter") || (Global.input.isPressed(Keyboard.Key.Enter) && string.IsNullOrWhiteSpace(currentTypedChat)))
			{
				typingChat = false;
				exitedChatFrames = 3;
			}
		}
		else if (!Menu.inControlMenu)
		{
			bool throttleChat = lastNChatFrames.Count == 5 && Global.frameCount - lastNChatFrames[0] < Global.normalizeFrames(600);
			if (Global.debug)
			{
				throttleChat = false;
			}
			if (!throttleChat)
			{
				if (Global.input.isPressedMenu("menuallchat"))
				{
					typingChat = true;
					isTeamChat = false;
					currentTypedChat = "";
				}
				else if (Global.input.isPressedMenu("menuteamchat"))
				{
					Level level = Global.level;
					if (level != null && level.gameMode?.isTeamMode == true)
					{
						typingChat = true;
						isTeamChat = true;
						currentTypedChat = "";
					}
				}
			}
		}
		if (DevConsole.showConsole && !typingChat)
		{
			currentTypedChat = "";
			typingChat = true;
			exitedChatFrames = 0;
		}
	}

	public void openChat()
	{
		typingChat = true;
		currentTypedChat = "";
	}

	public void closeChat()
	{
		typingChat = false;
		currentTypedChat = "";
	}

	public void addChatEntry()
	{
		ChatEntry chatEntry = new ChatEntry(currentTypedChat, Global.level.mainPlayer.name, isTeamChat ? new int?(Global.level.mainPlayer.alliance) : null, alwaysShow: false, Global.level.mainPlayer.isSpectator);
		addChatEntry(chatEntry, sendRpc: true);
	}

	public void addChatEntry(ChatEntry chatEntry, bool sendRpc = false)
	{
		if (DevConsole.showConsole && chatEntry.sender == Global.level.mainPlayer.name)
		{
			DevConsole.runCommand(chatEntry.message);
		}
		else if ((!Global.level.gameMode.isTeamMode || !chatEntry.alliance.HasValue || chatEntry.alliance.Value == Global.level.mainPlayer.alliance) && !Global.level.players.Any((Player p) => p.isMuted && p.name == chatEntry.sender) && (chatEntry.alwaysShow || (!Options.main.disableChat && chatEnabled)))
		{
			chatFeed.Add(chatEntry);
			chatHistory.Add(chatEntry);
			if (chatFeed.Count > 7)
			{
				chatFeed.PopFirst();
			}
			if (sendRpc)
			{
				chatEntry.sendRpc();
			}
		}
	}

	public void render()
	{
		int topLeftX = 5;
		int chatLineHeight = 5;
		int topLeftY = 216 - chatLineHeight * 7;
		uint chatFontSize = 12u;
		uint lqChatFontSize = 24u;
		for (int i = 0; i < chatFeed.Count; i++)
		{
			ChatEntry chat = chatFeed[i];
			Color outlineColor = Color.Black;
			if (chat.alliance.HasValue)
			{
				outlineColor = ((chat.alliance == 1) ? Helpers.DarkRed : Helpers.DarkBlue);
			}
			string displayMessage = chat.getDisplayMessage();
			float x = topLeftX;
			float y = topLeftY + i * chatLineHeight;
			Color? outlineColor3 = outlineColor;
			uint? lowQualityFontSize = lqChatFontSize;
			Helpers.drawTextStd(displayMessage, x, y, Alignment.Left, outline: true, chatFontSize, null, outlineColor3, Text.Styles.Regular, null, matchAlliance: false, lowQualityFontSize);
		}
		if (typingChat)
		{
			string chatDisplay = (isTeamChat ? "Team:" : "All:") + currentTypedChat;
			Color outlineColor2 = (isTeamChat ? Helpers.getAllianceColor() : Color.Black);
			if (DevConsole.showConsole)
			{
				chatDisplay = "Console:" + currentTypedChat;
				outlineColor2 = Color.Black;
			}
			int typedChatY = topLeftY + 7 * chatLineHeight + 2;
			float width = Helpers.measureTextStd(chatDisplay, outline: true, chatFontSize, lqChatFontSize).x;
			DrawWrappers.DrawRect(topLeftX - 2, typedChatY - 2, topLeftX + 125, typedChatY + chatLineHeight, filled: true, new Color(0, 0, 0, 128), 1f, 1000000L, isWorldPos: false);
			string textStr = chatDisplay;
			float x2 = topLeftX;
			float y2 = typedChatY;
			Color? outlineColor3 = outlineColor2;
			uint? lowQualityFontSize = lqChatFontSize;
			Helpers.drawTextStd(textStr, x2, y2, Alignment.Left, outline: true, chatFontSize, null, outlineColor3, Text.Styles.Regular, null, matchAlliance: false, lowQualityFontSize);
			if (chatBlinkTime >= 0.5f)
			{
				float x3 = (float)topLeftX + width;
				float y3 = typedChatY;
				outlineColor3 = outlineColor2;
				lowQualityFontSize = lqChatFontSize;
				Helpers.drawTextStd("<", x3, y3, Alignment.Left, outline: true, chatFontSize, null, outlineColor3, Text.Styles.Regular, null, matchAlliance: false, lowQualityFontSize);
			}
		}
	}
}
