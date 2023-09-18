using System.Collections.Generic;

namespace MMXOnline;

public class DNACore : AxlWeapon
{
	public int charNum;

	public LoadoutData loadout;

	public float maxHealth;

	public string name;

	public int alliance;

	public ushort armorFlag;

	public bool frozenCastle;

	public bool speedDevil;

	public bool ultimateArmor;

	public DNACoreHyperMode hyperMode;

	public float rakuhouhaAmmo;

	public List<Weapon> weapons = new List<Weapon>();

	public Weapon[] rideWeapons = { null, null };

	public bool usedOnce = false;

	public DNACore(Character character)
		: base(0)
	{
		if (character != null)
		{
			charNum = character.player.charNum;
			loadout = character.player.loadout;
			maxHealth = character.player.maxHealth;
			name = character.player.name;
			alliance = character.player.alliance;
			armorFlag = character.player.armorFlag;
			//frozenCastle = character.isFrozenCastleActiveBS.getValue();
			//speedDevil = character.isSpeedDevilActiveBS.getValue();
			ultimateArmor = character.hasUltimateArmorBS.getValue();
			if (charNum == 0)
			{
				weapons = loadout.xLoadout.getWeaponsFromLoadout(character.player);
			}
			if (charNum == 1)
			{
				rakuhouhaAmmo = character.player.zeroGigaAttackWeapon.ammo;
				if (character.isNightmareZeroBS.getValue())
				{
					rakuhouhaAmmo = character.player.zeroDarkHoldWeapon.ammo;
				}
			}
			if (charNum == 2)
			{
				bool allowMech = false;
				if (loadout.vileLoadout.core == 1) allowMech = true;

				weapons = loadout.vileLoadout.getWeaponsFromLoadout(includeMech: allowMech);
				loadout.vileLoadout.getRideWeapons(rideWeapons);
			}
			if (charNum == 3)
			{
				weapons = loadout.axlLoadout.getWeaponsFromLoadout();
				if (weapons.Count > 0 && character.player.axlBulletType > 0)
				{
					weapons[0] = character.player.getAxlBulletWeapon();
				}
			}
			if (charNum == 4)
			{
				rakuhouhaAmmo = character.player.sigmaAmmo;
			}
			if (character.sprite.name.Contains("vilemk2"))
			{
				hyperMode = DNACoreHyperMode.VileMK2;
			}
			else if (character.sprite.name.Contains("vilemk5"))
			{
				hyperMode = DNACoreHyperMode.VileMK5;
			}
			else if (character.isBlackZero())
			{
				hyperMode = DNACoreHyperMode.BlackZero;
			}
			/*else if (character.isBlackZero2())
			{
				hyperMode = DNACoreHyperMode.BlackZero2;
			}
			else if (character.isWhiteAxl())
			{
				hyperMode = DNACoreHyperMode.WhiteAxl;
			}
			else if (character.isVile())
			{
				hyperMode = DNACoreHyperMode.LastStand;
			}
			else if (character.isSigma2AndSigma())
			{
				hyperMode = DNACoreHyperMode.ViralSigma;
			} Why its not working?*/
			else if (character.isAwakenedZeroBS.getValue())
			{
				hyperMode = DNACoreHyperMode.AwakenedZero;
			}
			else if (character.isNightmareZeroBS.getValue())
			{
				hyperMode = DNACoreHyperMode.NightmareZero;
			}
		}
		rateOfFire = 1f;
		index = 250;
		weaponBarBaseIndex = 30 + charNum;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 30 + charNum;
		if (charNum == 4)
		{
			weaponSlotIndex = 65;
		}
		sprite = "axl_arm_pistol";
		isRealWeapon = false;
	}

	public override void axlShoot(Player player, AxlBulletType axlBulletType = AxlBulletType.Normal, int? overrideChargeLevel = null)
	{
		player.lastDNACore = this;
		player.lastDNACoreIndex = player.weaponSlot;
		//player.savedDNACoreWeapons.Remove(this);
		//player.weapons.RemoveAt(player.weaponSlot);
		player.character.cleanupBeforeTransform();
		player.preTransformedAxl = player.character;
		Global.level.gameObjects.Remove(player.preTransformedAxl);
		player.transformAxl(this, usedOnce == false);
		usedOnce = true;
	}
}
