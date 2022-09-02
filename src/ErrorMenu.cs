using SFML.Graphics;

namespace MMXOnline;

public class ErrorMenu : IMainMenu
{
	private string[] error;

	private IMainMenu prevMenu;

	private bool inGame;

	public ErrorMenu(string error, IMainMenu prevMenu, bool inGame = false)
	{
		this.error = new string[1] { error };
		this.prevMenu = prevMenu;
		this.inGame = inGame;
	}

	public ErrorMenu(string[] error, IMainMenu prevMenu, bool inGame = false)
	{
		this.error = error;
		this.prevMenu = prevMenu;
		this.inGame = inGame;
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			Menu.change(prevMenu);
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
		for (i = 0; i < error.Length; i++)
		{
			Helpers.drawTextStd(error[i], 149f, top + (float)(i * 20), Alignment.Center, outline: true, 24u);
		}
		Helpers.drawTextStd(Helpers.controlText("Press [X] to continue"), 149f, top + (float)(i * 20), Alignment.Center, outline: true, 24u);
	}
}
