using System;
using SFML.Graphics;

namespace MMXOnline;

public class PreLoadoutMenu : IMainMenu
{
	public Point selectArrowPos = new Point(0f, 0f);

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

	public PreLoadoutMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
		selectArrowPos.y = Options.main.preferredCharacter;
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPos.y -= 1f;
			if (selectArrowPos.y < 0f)
			{
				selectArrowPos.y = 4f;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPos.y += 1f;
			if (selectArrowPos.y > 4f)
			{
				selectArrowPos.y = 0f;
			}
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectArrowPos.y == 0f)
			{
				Menu.change(new SelectWeaponMenu(this, inGame: false));
			}
			if (selectArrowPos.y == 1f)
			{
				Menu.change(new SelectZeroWeaponMenu(this, inGame: false));
			}
			if (selectArrowPos.y == 2f)
			{
				Menu.change(new SelectVileWeaponMenu(this, inGame: false));
			}
			if (selectArrowPos.y == 3f)
			{
				Menu.change(new SelectAxlWeaponMenu(this, inGame: false));
			}
			if (selectArrowPos.y == 4f)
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
			Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73f + selectArrowPos.y * 20f);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73f + selectArrowPos.y * 20f);
		}
		Helpers.drawTextStd("Select character loadout", 149f, 20f, Alignment.Center, outline: true, 30u);
		Helpers.drawTextStd("X Loadout", optionPos1.x, optionPos1.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Zero Loadout", optionPos2.x, optionPos2.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Vile Loadout", optionPos3.x, optionPos3.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Axl Loadout", optionPos4.x, optionPos4.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Sigma Loadout", optionPos5.x, optionPos5.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, [Z]: Back]"), Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}
}
