using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class ChatHistoryMenu : IMainMenu
{
	private IMainMenu prevMenu;

	private int yOffset;

	private const int lines = 14;

	public int maxYOffset => Math.Max(0, Global.level.gameMode.chatMenu.chatHistory.Count - 14);

	public ChatHistoryMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			yOffset++;
			if (yOffset > maxYOffset)
			{
				yOffset = maxYOffset;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			yOffset--;
			if (yOffset < 0)
			{
				yOffset = 0;
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		Helpers.drawTextStd(TCat.Title, "Chat History", 149f, 10f, Alignment.Center, outline: true, 54u);
		List<ChatEntry> ch = Global.level.gameMode.chatMenu.chatHistory;
		if (ch.Count > 14)
		{
			if (yOffset == maxYOffset)
			{
				Helpers.drawTextStd("[No more]", 20f, 30f, Alignment.Left, outline: true, 24u);
			}
			else
			{
				Helpers.drawTextStd("...", 20f, 30f, Alignment.Left, outline: true, 24u);
			}
		}
		int y = 0;
		for (int i = Math.Max(0, ch.Count - 14 - yOffset); i < ch.Count - yOffset; i++)
		{
			Helpers.drawTextStd(ch[i].getDisplayMessage(), 20f, 40 + y * 12, Alignment.Left, outline: true, 24u, Color.White);
			y++;
		}
		Helpers.drawTextStd(TCat.BotHelp, "Up/Down: Scroll, [Z]: Back", Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
	}
}
