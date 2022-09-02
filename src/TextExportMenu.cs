using System.Collections.Generic;
using System.Windows.Forms;
using SFML.Graphics;

namespace MMXOnline;

public class TextExportMenu : IMainMenu
{
	private string textFileName;

	private string text;

	private List<string> lines;

	private IMainMenu prevMenu;

	private bool inGame;

	private uint textSize;

	private string fileError;

	private float fileTime;

	private float clipboardTime;

	private bool canCopyToClipboard = true;

	public TextExportMenu(string[] lines, string textFileName, string text, IMainMenu prevMenu, bool inGame = false, uint textSize = 24u)
	{
		this.lines = new List<string>(lines);
		this.textFileName = textFileName;
		this.text = text;
		this.textSize = textSize;
		this.lines.Add(text);
		this.prevMenu = prevMenu;
		this.inGame = inGame;
	}

	public void update()
	{
		Helpers.decrementTime(ref fileTime);
		Helpers.decrementTime(ref clipboardTime);
		if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
		else if (Global.input.isPressedMenu("menuselectprimary") && canCopyToClipboard && clipboardTime == 0f)
		{
			Clipboard.SetText(text);
			clipboardTime = 2f;
		}
		else if (Global.input.isPressedMenu("menuselectsecondary") && fileTime == 0f)
		{
			fileError = Helpers.WriteToFile(textFileName + ".txt", text);
			fileTime = 2f;
		}
	}

	public void render()
	{
		float top = 89.6f;
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		}
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
		int i;
		for (i = 0; i < lines.Count; i++)
		{
			Helpers.drawTextStd(lines[i], 149f, top + (float)(i * 20), Alignment.Center, outline: true, (i == lines.Count - 1) ? textSize : 24u);
		}
		if (canCopyToClipboard)
		{
			Helpers.drawTextStd(Helpers.controlText((clipboardTime == 0f) ? "[X]: copy to clipboard" : "Copied to clipboard."), 149f, top + (float)(i * 20), Alignment.Center, outline: true, 24u);
		}
		string fileMessage = (string.IsNullOrEmpty(fileError) ? ("Wrote to file " + textFileName + ".txt in game folder") : "Failed to write to file.");
		Helpers.drawTextStd(Helpers.controlText((fileTime == 0f) ? "[C]: export to file" : fileMessage), 149f, top + (float)(i * 20) + 10f, Alignment.Center, outline: true, 24u);
		Helpers.drawTextStd(Helpers.controlText("[Z]: back"), 149f, top + (float)(i * 20) + 20f, Alignment.Center, outline: true, 24u);
	}
}
