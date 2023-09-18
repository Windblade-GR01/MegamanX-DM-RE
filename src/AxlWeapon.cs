using System;

namespace MMXOnline;

public class AxlWeapon : Weapon
{
	public int altFire;

	public float altFireCooldown;

	public string flashSprite;

	public string chargedFlashSprite;

	public string sprite;

	public bool isSecondShot;

	public float axlRechargeTime;

	public bool darknessRecharge;

	public bool isRealWeapon = true;
	public bool isSideArm = false;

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
		if (this is GLauncher ||
			this is GangarunLauncher ||
			this is IceGattling ||
			this is PlasmaGun ||
			this is BlackArrow ||
			this is FlameBurner ||
			this is AxlBullet axlBlt && axlBlt.type == (int)AxlBulletWeaponType.BeastKiller
		) {
			return true;
		}
		return false;
	}

	public override void update()
	{
		base.update();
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
		darknessRecharge = false;
		bool isWhiteAxlCopyShot = axlBulletType == AxlBulletType.WhiteAxlCopyShot2;
		if (axlBulletType == AxlBulletType.WhiteAxlCopyShot2) {
			axlBulletType = AxlBulletType.AltFire;
		}
		if (player.character == null) {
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

		int chargeLevel = ((axlBulletType == AxlBulletType.AltFire) ? 4 : chr.getChargeLevel());
		if (chargeLevel == 4 && (this is AxlBullet || this is DoubleBullet))
		{
			chargeLevel = chr.getChargeLevel() + 1;
		}
		if (overrideChargeLevel.HasValue)
		{
			chargeLevel = overrideChargeLevel.Value;
		}
		/*
		if (chr.isWhiteAxl() && this is AxlBullet)
		{
			chargeLevel++;
			if (chargeLevel >= 3)
			{
				chargeLevel = 3;
			}
		}
		*/
		float baseAmmoMod = 1;
		// Temporal patch for Axl ammo.
		/*if (this is not AxlBullet && this is not DoubleBullet) {
			baseAmmoMod = 0.75f;
		}*/
		float ammoUsage = baseAmmoMod *
			getAmmoUsage(chargeLevel) *
			Global.level.gameMode.getAmmoModifier() *
			(chr.isWhiteAxl() ? whiteAxlAmmoMod() : 1f) *
			miscAmmoMod(chr);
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
		bool isCharged = chargeLevel >= 4;
		Point bulletPos = chr.getAxlBulletPos();
		Point cursorPos = chr.getCorrectedCursorPos();
		//Point dirTo = bulletPos.directionTo(cursorPos);
		//float aimAngle = dirTo.angle;
		float aimAngle = chr.getShootAngle(true);

		/*if (isWhiteAxlCopyShot && isSecondShot)
		{
			bulletPos.inc(dirTo.normalize().times(-5f));
		}*/
		if (chr.player.weapon is SpiralMagnum && chr.isZooming()) {
			aimAngle = bulletPos.directionTo(cursorPos).angle;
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
		if (axlBulletType == AxlBulletType.AltFire && this is not DoubleBullet)
		{
			chr.playSound((!isCharged) ? "axlBullet" : shootSounds[3]);
		}
		else
		{
			chr.playSound((!isCharged) ? shootSounds[0] : shootSounds[3]);
		}
		float rateOfFireMode = (chr.isWhiteAxl() ? whiteAxlFireRateMod() : 1f);

		if (player.darknessTrigger) {
			if (player.darknessTriggerDebuff) {
				rateOfFireMode *= 0.75f;
			} else {
				rateOfFireMode *= 2;
			}
		}
		shootTime = rateOfFire / rateOfFireMode;
		if (axlBulletType == AxlBulletType.AltFire)
		{
			altShootTime = altFireCooldown / rateOfFireMode;
		}
		float switchCooldown = 0.3f;
		float slowSwitchCooldown = 0.6f;
		chr.switchTime = switchCooldown;
		chr.altSwitchTime = switchCooldown;
		if (shootTime > 0.25f || altShootTime > 0.25f)
		{
			chr.switchTime = slowSwitchCooldown;
			chr.altSwitchTime = slowSwitchCooldown;
		}
		if (shootTime < chr.switchTime) {
			chr.switchTime = shootTime * 1.5f;
			chr.altSwitchTime = shootTime * 1.5f;
		}
		isSecondShot = !isSecondShot;

		bool aimBackwards = chr.isReverseShooting();
		if (aimBackwards) {
			shootTime *= 1.25f;
			altShootTime *= 1.25f;
		}
		// Axl back aim debuff.
		if (chr.isDashing) {
			float targetReverseTime = 0.5f;
			int targetDir = chr.xDir;
			if (aimBackwards) {
				targetDir *= -1;
			}
			if (shootTime > targetReverseTime) {
				targetReverseTime = shootTime;
			}
			if (altShootTime > targetReverseTime) {
				targetReverseTime = altShootTime;
			}
			// If facing rigth we debuff the left.
			if (targetDir == 1) {
				if (targetReverseTime > chr.axlReverseDebuffTime.left) {
					chr.axlReverseDebuffTime.left = targetReverseTime;
				}
			}
			// If facing left we debuff the rigth.
			if (targetDir == -1) {
				if (targetReverseTime > chr.axlReverseDebuffTime.rigth) {
					chr.axlReverseDebuffTime.rigth = targetReverseTime;
				}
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
				player.axlBulletAmmo[player.axlBulletType] = 0;
				player.axlBulletType = 0;
				player.weapons[0] = player.getAxlBulletWeapon(0);
			}
		}
	}

	public virtual void rechargeAxlBulletAmmo(Player player, Character chr, bool shootHeld, float modifier)
	{
		bool isAG = false;
		if (ammo < maxAmmo && this is AxlBullet axlBlt && axlBlt.type == (int)AxlBulletWeaponType.AncientGun) {
			isAG = true;
		}
		if (!isAG) {
			if (ammo >= maxAmmo ||
				shootTime != 0f ||
				altShootTime != 0 ||
				chr.shootAnimTime != 0f
			) {
				return;
			}
		}
		float waMod = (!chr.isWhiteAxl() ? 1 : 0.8f);
		axlRechargeTime += Global.spf;
		if (axlRechargeTime <= 0.1f * modifier * waMod) {
			return;
		}
		axlRechargeTime = 0f;
		addAmmo(1);
	}
}
