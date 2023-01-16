namespace MMXOnline;

public class AxlWeapon : Weapon
{
	public int altFire;

	public float altFireCooldown;

	public string flashSprite;

	public string chargedFlashSprite;

	public string sprite;

	public float switchTime;

	public float altSwitchTime;

	public bool isSecondShot;

	public float axlRechargeTime;

	public AxlWeapon(int altFire)
	{
		this.altFire = altFire;
	}

	public bool isTwoHanded(bool includeDoubleBullet)
	{
		if (includeDoubleBullet && this is DoubleBullet)
		{
			return true;
		}
		if (!(this is GLauncher) && !(this is IceGattling))
		{
			return this is FlameBurner;
		}
		return true;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref switchTime);
		Helpers.decrementTime(ref altSwitchTime);
	}

	public virtual float whiteAxlFireRateMod()
	{
		return 1f;
	}

	public virtual float whiteAxlAmmoMod()
	{
		return 1f;
	}

	public virtual float miscAmmoMod(Character character)
	{
		return 1f;
	}

	public virtual void axlShoot(Player player, AxlBulletType axlBulletType = AxlBulletType.Normal, int? overrideChargeLevel = null)
	{
		bool isWhiteAxlCopyShot = axlBulletType == AxlBulletType.WhiteAxlCopyShot2;
		if (axlBulletType == AxlBulletType.WhiteAxlCopyShot2)
		{
			axlBulletType = AxlBulletType.AltFire;
		}
		if (player.character == null) {
			return;
		}
		if (sharedCooldown > 0) {
			player.character.recoilTime = 0;
			return;
		}

		Character chr = player.character;
		/*
		if (player.ping.HasValue)
		{
			float ping = player.ping.Value;
			chr.stealthRevealTime = ping / 200f;
			if (chr.stealthRevealTime < 0.25f)
			{
				chr.stealthRevealTime = 0.25f;
			}
		}
		else
		{
			chr.stealthRevealTime = 0.25f;
		}*/

		int chargeLevel = ((axlBulletType == AxlBulletType.AltFire) ? 3 : chr.getChargeLevel());
		if (chargeLevel == 3 && (this is AxlBullet || this is DoubleBullet))
		{
			chargeLevel = chr.getChargeLevel() + 1;
		}
		if (overrideChargeLevel.HasValue)
		{
			chargeLevel = overrideChargeLevel.Value;
		}
		/*if (chr.isWhiteAxl() && !Global.level.isHyperDM() && this is not IceGattling)
		{
			chargeLevel += 2;
			if (chargeLevel >= 3)
			{
				chargeLevel = 3;
			}
		}
		*/
		float ammoUsage = getAmmoUsage(chargeLevel) * Global.level.gameMode.getAmmoModifier() * (chr.isWhiteAxl() ? whiteAxlAmmoMod() : 1f) * miscAmmoMod(chr);
		ammo -= ammoUsage;
		if (ammo < 0f)
		{
			ammo = 0f;
		}
		if (player.weapon.type > 0 && !chr.isWhiteAxl())
		{
			if (axlBulletType == AxlBulletType.AltFire && !(player.weapon is DoubleBullet))
			{
				for (int j = 0; (float)j < ammoUsage; j++)
				{
					chr.ammoUsages.Add(0);
				}
			}
			else
			{
				for (int i = 0; (float)i < ammoUsage; i++)
				{
					chr.ammoUsages.Add(1);
				}
			}
		}
		bool isCharged = chargeLevel >= 3;
		Point bulletPos = chr.getAxlBulletPos();
		Point cursorPos = chr.getCorrectedCursorPos();
		Point dirTo = bulletPos.directionTo(cursorPos);
		float aimAngle = dirTo.angle;
		if (isWhiteAxlCopyShot && isSecondShot)
		{
			bulletPos.inc(dirTo.normalize().times(-5f));
		}
		Weapon weapon = player.weapon;
		if (axlBulletType == AxlBulletType.Assassin)
		{
			weapon = new AssassinBullet();
		}
		axlGetProjectile(weapon, bulletPos, chr.axlXDir, player, aimAngle, chr.axlCursorTarget, chr.axlHeadshotTarget, cursorPos, chargeLevel, player.getNextActorNetId());
		string fs = ((!isCharged) ? flashSprite : chargedFlashSprite);
		if (this is RayGun && axlBulletType == AxlBulletType.AltFire && player.axlLoadout.rayGunAlt == 0)
		{
			fs = "";
		}
		if (!string.IsNullOrEmpty(fs))
		{
			if (fs == "axl_raygun_flash" && Global.level.gameMode.isTeamMode && player.alliance == 1)
			{
				fs = "axl_raygun_flash2";
			}
			chr.muzzleFlash.changeSprite(fs, resetFrame: true);
			chr.muzzleFlash.sprite.restart();
		}
		if (axlBulletType == AxlBulletType.AltFire)
		{
			chr.playSound((!isCharged) ? "axlBullet" : shootSounds[3]);
		}
		else
		{
			chr.playSound((!isCharged) ? shootSounds[0] : shootSounds[3]);
		}
		float rateOfFireMode = (chr.isWhiteAxl() ? whiteAxlFireRateMod() : 1f);
		shootTime = rateOfFire / rateOfFireMode;
		if (axlBulletType == AxlBulletType.AltFire)
		{
			altShootTime = altFireCooldown / rateOfFireMode;
		}
		switchTime = 0.25f;
		altSwitchTime = 0.25f;
		if (shootTime > 0.25f || altShootTime > 0.25f)
		{
			switchTime = 0.5f;
			altSwitchTime = 0.5f;
		}
		float aimBackwardsAmount = chr.getAimBackwardsAmount();
		shootTime *= 1f + aimBackwardsAmount * 0.25f;
		altShootTime *= 1f + aimBackwardsAmount * 0.25f;
		isSecondShot = !isSecondShot;

		foreach (Weapon wps in player.weapons) {
			if (wps != this && wps is AxlWeapon) {
				wps.sharedCooldown = 0.3f;
			}
		}
	}

	public virtual void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
	}

	public void axlUseAmmo(Player player) {
		if (player.axlBulletType != 0) {
			player.axlBulletAmmo[player.axlBulletType] -= player.axlBulletAmmoPerShot[player.axlBulletType];
			if (player.axlBulletAmmo[player.axlBulletType] < 1) {
				player.axlBulletTypeBought[player.axlBulletType] = false;
				player.axlBulletType = 0;
				player.weapons[0] = player.getAxlBulletWeapon(0);
			}
		}
	}

	public virtual void rechargeAxlBulletAmmo(Player player, Character chr, bool shootHeld, float modifier)
	{
		if (shootTime != 0f || chr.shootAnimTime != 0f || shootHeld || !(ammo < base.maxAmmo))
		{
			return;
		}
		float waMod = ((!chr.isWhiteAxl()) ? 1 : 0);
		axlRechargeTime += Global.spf;
		if (!(axlRechargeTime > 0.1f * modifier * waMod))
		{
			return;
		}
		axlRechargeTime = 0f;
		bool canAddAmmo = true;
		/*if (type > 0)
		{
			int lastAmmoUsage = 1;
			if (chr.ammoUsages.Count > 0)
			{
				lastAmmoUsage = chr.ammoUsages.Pop();
			}
			if (lastAmmoUsage > 0)
			{
				float maxAmmo = player.axlBulletTypeAmmo[type];
				maxAmmo = Helpers.clampMin0(maxAmmo - 1f);
				player.axlBulletTypeAmmo[type] = maxAmmo;
				if (maxAmmo <= 0f)
				{
					canAddAmmo = false;
				}
			}
		}*/
		if (canAddAmmo)
		{
			addAmmo(1f, player);
		}
	}
}
