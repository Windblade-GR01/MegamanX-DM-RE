using System;
using SFML.Graphics;

namespace MMXOnline;

public class PreLoadoutMenu : IMainMenu
{
	public int selectY;

	public Point optionPos1 = new Point(40f, 70f);

	public Point optionPos2 = new Point(40f, 90f);

	public Point optionPos3 = new Point(40f, 110f);

	public Point optionPos4 = new Point(40f, 130f);

	public Point optionPos5 = new Point(40f, 150f);

	public IMainMenu prevMenu;

	public string message;

	public Action yesAction;

	public bool inGame;

	public bool isAxl;

	public float startX = 108f;

	public PreLoadoutMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
		selectY = Options.main.preferredCharacter;
	}

	public void update()
	{
		Helpers.menuUpDown(ref selectY, 0, 4);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectY == 0)
			{
				Menu.change(new SelectWeaponMenu(this, inGame: false));
			}
			if (selectY == 1)
			{
				Menu.change(new SelectZeroWeaponMenu(this, inGame: false));
			}
			if (selectY == 2)
			{
				Menu.change(new SelectVileWeaponMenu(this, inGame: false));
			}
			if (selectY == 3)
			{
				Menu.change(new SelectAxlWeaponMenu(this, inGame: false));
			}
			if (selectY == 4)
			{
				Menu.change(new SelectSigmaWeaponMenu(this, inGame: false));
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			Global.sprites["cursor"].drawToHUD(0, startX - 10f, 73 + selectY * 20);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, startX - 10f, 73 + selectY * 20);
		}
		Helpers.drawTextStd(TCat.Title, "SELECT CHARACTER LOADOUT", 149f, 20f, Alignment.Center, outline: true, 32u);
		float x = startX;
		float y = optionPos1.y;
		bool selected = selectY == 0;
		Helpers.drawTextStd(TCat.Option, "X LOADOUT", x, y, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x2 = startX;
		float y2 = optionPos2.y;
		selected = selectY == 1;
		Helpers.drawTextStd(TCat.Option, "ZERO LOADOUT", x2, y2, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x3 = startX;
		float y3 = optionPos3.y;
		selected = selectY == 2;
		Helpers.drawTextStd(TCat.Option, "VILE LOADOUT", x3, y3, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x4 = startX;
		float y4 = optionPos4.y;
		selected = selectY == 3;
		Helpers.drawTextStd(TCat.Option, "AXL LOADOUT", x4, y4, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x5 = startX;
		float y5 = optionPos5.y;
		selected = selectY == 4;
		Helpers.drawTextStd(TCat.Option, "SIGMA LOADOUT", x5, y5, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Choose, [Z]: Back", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}
}
