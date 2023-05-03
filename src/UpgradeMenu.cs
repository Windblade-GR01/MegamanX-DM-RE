using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class UpgradeMenu : IMainMenu
{
	public static int selectArrowPosY;

	public IMainMenu prevMenu;

	public static bool onUpgradeMenu = true;

	public int subtankScrapCost = 4;

	public List<Weapon> subtankTargets = new List<Weapon>();

	public static int subtankTargetIndex;

	public int startX = 25;

	public bool isFillingSubtank;

	public static float subtankDelay = 0f;

	public const float maxSubtankDelay = 2f;

	public List<Point> optionPositions = new List<Point>();

	public Player mainPlayer => Global.level.mainPlayer;

	public UpgradeMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
		optionPositions.Add(new Point(startX, 60f));
		optionPositions.Add(new Point(startX, 80f));
		optionPositions.Add(new Point(startX, 100f));
		optionPositions.Add(new Point(startX, 120f));
		optionPositions.Add(new Point(startX, 140f));
		if (selectArrowPosY >= Global.level.mainPlayer.subtanks.Count + 1)
		{
			selectArrowPosY = Global.level.mainPlayer.subtanks.Count;
		}
	}

	public int getMaxIndex()
	{
		Player mainPlayer = Global.level.mainPlayer;
		return MathF.Clamp(2 + mainPlayer.subtanks.Count, 1, getMaxSubTanks() + 1);
	}

	public int getHeartTankCost()
	{
		Server server = Global.level.server;
		if (server != null && server.customMatchSettings?.heartTankHp == 2)
		{
			return 4;
		}
		return 2;
	}

	public static int getMaxHeartTanks()
	{
		return Global.level.server?.customMatchSettings?.maxHeartTanks ?? Player.maxHeartTanks;
	}

	public static int getMaxSubTanks()
	{
		return Global.level.server?.customMatchSettings?.maxSubTanks ?? Player.maxSubTanks;
	}

	public bool canUseSubtankInMenu(bool canUseSubtank)
	{
		if (!canUseSubtank)
		{
			return false;
		}
		return true;
	}

	public void update()
	{
		if (UpgradeArmorMenu.updateHyperArmorUpgrades(mainPlayer)) {
			return;
		}
		subtankTargets.Clear();
		if (mainPlayer.isSigma)
		{
			if (mainPlayer.isTagTeam())
			{
				if (mainPlayer.currentMaverick != null)
				{
					Weapon currentMaverickWeapon = mainPlayer.weapons.FirstOrDefault((Weapon w) => w is MaverickWeapon maverickWeapon2 && maverickWeapon2.maverick == mainPlayer.currentMaverick);
					if (currentMaverickWeapon != null)
					{
						subtankTargets.Add(currentMaverickWeapon);
					}
				}
			}
			else if (!mainPlayer.isStriker())
			{
				subtankTargets = mainPlayer.weapons.FindAll(
					(Weapon w) => (
						(w is MaverickWeapon maverickWeapon && maverickWeapon.maverick != null) ||
						w is SigmaMenuWeapon
					)
				).ToList();
			}
		}
		if (subtankTargets.Count > 0 && selectArrowPosY >= 1)
		{
			Helpers.menuLeftRightInc(ref subtankTargetIndex, 0, subtankTargets.Count - 1);
		}
		if (!subtankTargets.InRange(subtankTargetIndex))
		{
			subtankTargetIndex = 0;
		}
		if (Global.input.isPressedMenu("menuleft") && mainPlayer.realCharNum == 0 && mainPlayer.canUpgradeXArmor())
		{
			UpgradeArmorMenu.xGame = 14;
			Menu.change(new UpgradeArmorMenu(prevMenu));
			onUpgradeMenu = false;
			return;
		}
		if (Global.input.isPressedMenu("menuright"))
		{
			if (mainPlayer.realCharNum == 0)
			{
				if (mainPlayer.canUpgradeXArmor())
				{
					UpgradeArmorMenu.xGame = 1;
					Menu.change(new UpgradeArmorMenu(prevMenu));
					onUpgradeMenu = false;
					return;
				}
			}
			else if (mainPlayer.realCharNum == 2)
			{
				Menu.change(new VileModuleMenu(prevMenu));
				onUpgradeMenu = false;
				return;
			}
		}
		Helpers.menuUpDown(ref selectArrowPosY, 0, getMaxIndex() - 1);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectArrowPosY == 0)
			{
				if (mainPlayer.heartTanks < getMaxHeartTanks() && mainPlayer.scrap >= getHeartTankCost())
				{
					mainPlayer.scrap -= getHeartTankCost();
					mainPlayer.heartTanks++;
					Global.playSound("hearthX1");
					if (mainPlayer.isSigma && mainPlayer.isTagTeam()) {
						addMaxHp();
					} else {
						addBlueHp();
					}
				}
			}
			else
			{
				if (selectArrowPosY < 1)
				{
					return;
				}
				if (mainPlayer.subtanks.Count < selectArrowPosY && mainPlayer.scrap >= subtankScrapCost)
				{
					mainPlayer.scrap -= subtankScrapCost;
					mainPlayer.subtanks.Add(new SubTank());
					Global.playSound("upgrade");
				}
				else if (mainPlayer.subtanks.InRange(selectArrowPosY - 1))
				{
					bool maverickUsed = false;
					if (subtankTargets.Count > 0 && subtankTargets[subtankTargetIndex] is MaverickWeapon mw
						&& canUseSubtankInMenu(mw.canUseSubtank(mainPlayer.subtanks[selectArrowPosY - 1]))
					) {
						mainPlayer.subtanks[selectArrowPosY - 1].use(mw.maverick);
						maverickUsed = true;
					}
					if (!maverickUsed && canUseSubtankInMenu(mainPlayer.canUseSubtank(mainPlayer.subtanks[selectArrowPosY - 1])))
					{
						mainPlayer.subtanks[selectArrowPosY - 1].use(mainPlayer.character, true);
					}
				}
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	} 

	public void render()
	{
		Player mainPlayer = Global.level.mainPlayer;
		_ = Global.level.gameMode;
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		Global.sprites["cursor"].drawToHUD(0, optionPositions[0].x - 8f, optionPositions[selectArrowPosY].y + 4f);
		Helpers.drawTextStd(TCat.Title, "Upgrade Menu", 149f, 8f, Alignment.Center, outline: true, 48u);
		Helpers.drawTextStd("Scrap: " + mainPlayer.scrap, 149f, 25f, Alignment.Center, outline: true, 24u);
		int maxHeartTanks = getMaxHeartTanks();
		for (int i = 0; i < maxHeartTanks; i++)
		{
			bool isBought = mainPlayer.heartTanks > i;
			Global.sprites["menu_hearttank"].drawToHUD((!isBought) ? 2 : 0, 71 + i * 20 + (8 - maxHeartTanks) * 10, 37f);
		}
		if (Global.frameCount % 60 < 30 && mainPlayer.realCharNum == 2)
		{
			Helpers.drawTextStd(TCat.Option, ">", 284f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, "Armor" + " ", 284f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
		}
		else if (Global.frameCount % 60 < 30 && mainPlayer.canUpgradeXArmor())
		{
			Helpers.drawTextStd(TCat.Option, "<", 14f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, "XTR", 14f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
			Helpers.drawTextStd(TCat.Option, ">", 284f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, "X1", 284f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
		}
		bool soldOut = false;
		if (mainPlayer.heartTanks >= getMaxHeartTanks())
		{
			soldOut = true;
		}
		string heartTanksStr = (soldOut ? "SOLD OUT" : "Buy Heart Tank");
		Global.sprites["menu_hearttank"].drawToHUD((heartTanksStr == "SOLD OUT") ? 1 : 0, optionPositions[0].x, optionPositions[0].y - 4f);
		Point size = Helpers.measureTextStd(TCat.Option, heartTanksStr, outline: true, 24u);
		float x = optionPositions[0].x + 20f;
		float y = optionPositions[0].y;
		Color? color = (soldOut ? Helpers.Gray : Color.White);
		bool selected = selectArrowPosY == 0;
		Helpers.drawTextStd(TCat.Option, heartTanksStr, x, y, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		if (!soldOut)
		{
			Helpers.drawTextStd($" ({getHeartTankCost()} scrap)", optionPositions[0].x + 20f + size.x, optionPositions[0].y, Alignment.Left, outline: true, 24u, soldOut ? Helpers.Gray : ((mainPlayer.scrap < getHeartTankCost()) ? Color.Red : Color.Green));
		}
		for (int j = 0; j < getMaxSubTanks(); j++)
		{
			if (j > mainPlayer.subtanks.Count)
			{
				continue;
			}
			bool canUseSubtank = true;
			bool num = mainPlayer.subtanks.Count < j + 1;
			string buyOrUseStr = (num ? "Buy Sub Tank" : "Use Sub Tank");
			Point optionPos = optionPositions[j + 1];
			if (!num)
			{
				SubTank subtank = mainPlayer.subtanks[j];
				canUseSubtank = mainPlayer.canUseSubtank(subtank);
				float localSubtankCooldown = 0;
				if (mainPlayer.character != null) {
					localSubtankCooldown = mainPlayer.character.subTankCooldown / Character.subTankCooldownMax;
				}
				if (mainPlayer.currentMaverick != null && mainPlayer.isTagTeam())
				{
					canUseSubtank = mainPlayer.currentMaverickWeapon.canUseSubtank(subtank);
					localSubtankCooldown = mainPlayer.currentMaverick.subTankCooldown / Maverick.subTankCooldownMax;
				}
				Global.sprites["menu_subtank"].drawToHUD(1, optionPos.x - 1f, optionPos.y - 4f);
				Global.sprites["menu_subtank_bar"].drawToHUD(0, optionPos.x + 5f, optionPos.y - 3f);
				float yPos = 14f * (subtank.health / 16f);
				DrawWrappers.DrawRect(optionPos.x + 5f, optionPos.y - 3f, optionPos.x + 9f, optionPos.y + 11f - yPos, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false);
				if (!canUseSubtankInMenu(canUseSubtank))
				{
					if (canUseSubtank)
					{
						GameMode.drawWeaponSlotCooldown(optionPos.x + 7f, optionPos.y + 4f, subtankDelay / 2f);
						if (subtankTargets.Count == 0)
						{
							buyOrUseStr = "Cannot Use Sub Tank In Battle";
						}
					}
					else
					{
						Global.sprites["menu_subtank"].drawToHUD(2, optionPos.x - 1f, optionPos.y - 4f, 0.5f);
					}
				}
				if (selectArrowPosY == j + 1 && subtankTargets.Count > 0)
				{
					if (!subtankTargets.InRange(subtankTargetIndex))
					{
						subtankTargetIndex = 0;
					}
					Weapon currentTarget = subtankTargets[subtankTargetIndex];
					if (currentTarget is MaverickWeapon mw)
					{
						canUseSubtank = mw.canUseSubtank(subtank);
						if (mw.maverick != null) {
							localSubtankCooldown = mw.maverick.subTankCooldown / Maverick.subTankCooldownMax;
						} else {
							localSubtankCooldown = mw.subTankCooldown;
						}
					}
					float targetXPos = 113f;
					if (subtankTargets.Count > 1)
					{
						Global.sprites["hud_weapon_icon"].drawToHUD(currentTarget.weaponSlotIndex, optionPos.x + targetXPos, optionPos.y + 4f);
						if (Global.frameCount % 60 < 30)
						{
							Helpers.drawTextStd("<", optionPos.x + targetXPos - 12f, optionPos.y - 2f, Alignment.Center, outline: true, 32u);
							Helpers.drawTextStd(">", optionPos.x + targetXPos + 12f, optionPos.y - 2f, Alignment.Center, outline: true, 32u);
						}
					}
				}
				if (!canUseSubtank) {
					if (localSubtankCooldown > 0) {
						GameMode.drawWeaponSlotCooldown(optionPos.x + 7f, optionPos.y + 4f, localSubtankCooldown);
					} else {
						Global.sprites["menu_subtank"].drawToHUD(2, optionPos.x - 1f, optionPos.y - 4f, 0.5f);
					}
				}
			}
			else
			{
				Global.sprites["menu_subtank"].drawToHUD(0, optionPos.x - 1f, optionPos.y - 4f);
			}
			Point size2 = Helpers.measureTextStd(TCat.Default, buyOrUseStr, outline: true, 24u);
			if (!num)
			{
				if (!canUseSubtank && subtankTargets.Count == 0)
				{
					buyOrUseStr = "Cannot use Sub Tank Now";
				}
				string textStr = buyOrUseStr;
				float x2 = optionPos.x + 20f;
				float y2 = optionPos.y;
				Color? color2 = (canUseSubtankInMenu(canUseSubtank) ? Color.White : Helpers.Gray);
				selected = selectArrowPosY == j + 1;
				Helpers.drawTextStd(TCat.Option, textStr, x2, y2, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			else
			{
				string textStr2 = buyOrUseStr;
				float x3 = optionPos.x + 20f;
				float y3 = optionPos.y;
				Color? color3 = (canUseSubtank ? Color.White : Helpers.Gray);
				selected = selectArrowPosY == j + 1;
				Helpers.drawTextStd(TCat.Option, textStr2, x3, y3, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			if (num)
			{
				Helpers.drawTextStd($" ({subtankScrapCost} scrap)", optionPos.x + 20f + size2.x, optionPos.y, Alignment.Left, outline: true, 24u, (mainPlayer.scrap < subtankScrapCost) ? Color.Red : Color.Green);
			}
		}
		if (subtankTargets.Count > 1 && selectArrowPosY > 0)
		{
			Helpers.drawTextStd(
				TCat.BotHelp, "Left/Right: Change Heal Target",
				Global.halfScreenW, 202f, Alignment.Center, outline: true, 16u
			);
		}
		UpgradeArmorMenu.drawHyperArmorUpgrades(mainPlayer, 20);
		Helpers.drawTextStd(TCat.BotHelp, "Up/Down: Select Item", Global.halfScreenW, 208f, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Buy/Use, [Z]: Back", Global.halfScreenW, 214f, Alignment.Center, outline: true, 16u);
	}

	public void addBlueHp() {
		if (mainPlayer.health > 0) {
			mainPlayer.shieldHealth += mainPlayer.getShieldlHealth();
		}
		if (mainPlayer.isVile
			&& mainPlayer.isPilotVile() && mainPlayer.character?.vileStartRideArmor != null
			&& mainPlayer.character.vileStartRideArmor.health > 0
		) {
			mainPlayer.character.vileStartRideArmor.goliathHealth += mainPlayer.getShieldlHealth();
		}
		if (mainPlayer.isSigma) {
			foreach (Weapon weapon in mainPlayer.weapons) {
				if (weapon is MaverickWeapon maverickWeapon) {
					if (maverickWeapon.maverick != null && maverickWeapon.maverick.health > 0) {
						maverickWeapon.maverick.shieldHealth += mainPlayer.getShieldlHealth();
						maverickWeapon.lastShieldHealth = maverickWeapon.maverick.shieldHealth;
					} else if (maverickWeapon.lastHealth > 0 && maverickWeapon.lastShieldHealth != null) {
						maverickWeapon.lastShieldHealth += mainPlayer.getShieldlHealth();
					}
				}
			}
		}
		if (mainPlayer.isHunters && mainPlayer.character?.maverickHunters != null) {
			for (int i = 0; i < mainPlayer.character.maverickHunters.Length; i++) {
				if (mainPlayer.character.maverickHunters[i] != null
				&& mainPlayer.character.maverickHunters[i].health > 0) {
					mainPlayer.character.maverickHunters[i].shieldHealth++;
				}
			}
		}
	}

	public void addMaxHp() {
		mainPlayer.maxHealth += 1;
		mainPlayer.health += 1;
	}
}
