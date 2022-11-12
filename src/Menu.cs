namespace MMXOnline;

public class Menu
{
	public static IMainMenu mainMenu;

	public static bool inMenu => mainMenu != null;

	public static bool inChat
	{
		get
		{
			if (chatMenu != null)
			{
				return chatMenu.typingChat;
			}
			return false;
		}
	}

	public static bool inControlMenu => mainMenu is ControlMenu;

	public static ChatMenu chatMenu => Global.level?.gameMode?.chatMenu;

	public static void change(IMainMenu newMenu)
	{
		Level level = Global.level;
		if (level == null || level.mainPlayer?.isUsingSubTank() != true)
		{
			mainMenu = newMenu;
		}
	}

	public static void exit()
	{
		mainMenu = null;
	}

	public static void update()
	{
		if (chatMenu != null)
		{
			chatMenu.update();
			if (chatMenu.typingChat || chatMenu.recentlyExited)
			{
				return;
			}
		}
		if (mainMenu != null)
		{
			Level level = Global.level;
			if (level == null || level.gameMode?.drawingScoreboard != true)
			{
				mainMenu.update();
			}
		}
	}

	public static void render()
	{
		if (mainMenu != null)
		{
			Level level = Global.level;
			if (level == null || level.gameMode?.drawingScoreboard != true)
			{
				mainMenu.render();
			}
		}
		if (chatMenu != null)
		{
			chatMenu.render();
		}
	}

	public static bool isHostEndMenu()
	{
		if (!(mainMenu is HostMenu))
		{
			return mainMenu is ConfirmLeaveMenu;
		}
		return true;
	}
}
