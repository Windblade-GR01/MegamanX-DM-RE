namespace MMXOnline;

public class AxlWeapon : Weapon
{
	public int altFire;

	public float altFireCooldown;

	public string flashSprite;

	public string chargedFlashSprite;

	public string sprite;

	public bool isSecondShot;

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
		bool num = axlBulletType == AxlBulletType.WhiteAxlCopyShot2;
		if (axlBulletType == AxlBulletType.WhiteAxlCopyShot2)
		{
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
		if (chr.stealthRevealTime < chr.stealthRevealTimeMax) {
			chr.stealthRevealTime = chr.stealthRevealTimeMax;
		}
		int chargeLevel = ((axlBulletType == AxlBulletType.AltFire) ? 3 : chr.getChargeLevel());
		if (chargeLevel == 3 && (this is AxlBullet || this is DoubleBullet))
		{
			chargeLevel = chr.getChargeLevel() + 1;
		}
		if (overrideChargeLevel.HasValue)
		{
			chargeLevel = overrideChargeLevel.Value;
		}
		/*if (chr.isWhiteAxl() && (!Global.level.isHyperDM()))
		{
			chargeLevel += 2;
			if (chargeLevel >= 3)
			{
				chargeLevel = 3;
			}
		}*/
		ammo -= getAmmoUsage(chargeLevel) * Global.level.gameMode.getAmmoModifier() * (chr.isWhiteAxl() ? whiteAxlAmmoMod() : 1f) * miscAmmoMod(chr);
		if (ammo < 0f)
		{
			ammo = 0f;
		}
		bool isCharged = chargeLevel >= 3;
		Point bulletPos = chr.getAxlBulletPos();
		Point cursorPos = chr.getCorrectedCursorPos();
		Point dirTo = bulletPos.directionTo(cursorPos);
		float aimAngle = dirTo.angle;
		if (num && isSecondShot)
		{
			bulletPos.inc(dirTo.normalize().times(-5f));
		}
		Weapon weapon = player.weapon;
		if (axlBulletType == AxlBulletType.Assassin)
		{
			weapon = new AssassinBullet();
		}
		axlGetProjectile(weapon, bulletPos, chr.axlXDir, player, aimAngle, chr.axlCursorTarget, chr.axlHeadshotTarget, cursorPos, chargeLevel, player.getNextActorNetId());
		weapon.rechargeCooldown = 2f;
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
		float aimBackwardsAmount = chr.getAimBackwardsAmount();
		shootTime *= 1f + aimBackwardsAmount * 0.25f;
		altShootTime *= 1f + aimBackwardsAmount * 0.25f;
		isSecondShot = !isSecondShot;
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
}
