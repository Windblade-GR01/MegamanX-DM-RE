using System.Collections.Generic;

namespace MMXOnline;

public class Weapon
{
	public List<string> shootSounds = new List<string>();

	public float ammo;

	public float maxAmmo;

	public float rateOfFire;

	public float? switchCooldown;

	public float soundTime;

	public bool isStream;

	public float shootTime;

	public float altShootTime;

	public float streamTime;

	public string displayName;

	public string[] description;

	public Damager damager;

	public int type;

	public int streams;

	public int maxStreams;

	public float streamCooldown;

	public int index;

	public int killFeedIndex;

	public int weaponBarBaseIndex;

	public int weaponBarIndex;

	public int weaponSlotIndex;

	public int weaknessIndex;

	public int vileWeight;

	public bool displayWeight = true;

	public float rechargeTime;

	public float rechargeCooldown;

	public float? timeSinceLastShoot;

	public int spriteIndex => index;

	public float sharedCooldown;

	public int vileShootStyle = 0;

	public int moduleId = -1;

	public bool isTemp = false;

	public bool allowSmallBar = true;

	public float ammoDisplayScale = 1;
	public float ammoDisplayScaleSmall = 2;

	public float weaponHealAmount = 0;
	public float weaponHealTime = 0;
	public float weaponHealCount = 0;

	public float ammoGainMultiplier = 1;

	public bool cannotHealAmmo = false;
	public bool forceDefaultXShot = false;

	Weapon hyperChargeWeapon;

	public Weapon()
	{
		ammo = 32f;
		maxAmmo = 32f;
		rateOfFire = 0.15f;
		shootSounds = new List<string> { "", "", "", "" };
	}

	public Weapon(WeaponIds index, int killFeedIndex, Damager damager = null)
	{
		this.index = (int)index;
		this.killFeedIndex = killFeedIndex;
		this.damager = damager;
	}

	public Weapon clone()
	{
		return MemberwiseClone() as Weapon;
	}

	public static List<Weapon> getAllSwitchableWeapons(AxlLoadout axlLoadout)
	{
		List<Weapon> list = new List<Weapon>();
		list.Add(new GigaCrush());
		list.Add(new MegaCrush());
		list.Add(new HyperBuster());
		list.Add(new NovaStrikeSeraph(null));
		list.Add(new ForceNovaStrike(null));
		list.Add(new DoubleBullet());
		list.Add(new DNACore(null));
		list.Add(new VileMissile(VileMissileType.StunShot));
		list.Add(new VileCannon(VileCannonType.FrontRunner));
		list.Add(new Vulcan(VulcanType.CherryBlast));
		list.AddRange(getAllXWeapons());
		list.AddRange(getAllAxlWeapons(axlLoadout));
		list.AddRange(getAllSigmaWeapons(null));
		return list;
	}

	public static List<Weapon> getAllSwitchableXWeapons() {
		List<Weapon> list = new List<Weapon>();
		list.Add(new GigaCrush());
		list.Add(new MegaCrush());
		list.Add(new HyperBuster());
		list.Add(new NovaStrikeSeraph(null));
		list.Add(new ForceNovaStrike(null));
		list.Add(new DoubleBullet());
		list.Add(new DNACore(null));
		list.AddRange(getAllXWeapons());
		return list;
	}

	public static List<Weapon> getAllSigmaWeapons(Player player, int? sigmaForm = null)
	{
		List<Weapon> weapons = new List<Weapon>
		{
			new SigmaMenuWeapon()
		};
		if (!sigmaForm.HasValue || sigmaForm == 0)
		{
			weapons.Add(new ChillPenguinWeapon(player));
			weapons.Add(new SparkMandrillWeapon(player));
			weapons.Add(new ArmoredArmadilloWeapon(player));
			weapons.Add(new LaunchOctopusWeapon(player));
			weapons.Add(new BoomerKuwangerWeapon(player));
			weapons.Add(new StingChameleonWeapon(player));
			weapons.Add(new StormEagleWeapon(player));
			weapons.Add(new FlameMammothWeapon(player));
			weapons.Add(new VelguarderWeapon(player));
		}
		if (!sigmaForm.HasValue || sigmaForm == 1)
		{
			weapons.Add(new WireSpongeWeapon(player));
			weapons.Add(new WheelGatorWeapon(player));
			weapons.Add(new BubbleCrabWeapon(player));
			weapons.Add(new FlameStagWeapon(player));
			weapons.Add(new MorphMothWeapon(player));
			weapons.Add(new MagnaCentipedeWeapon(player));
			weapons.Add(new CrystalSnailWeapon(player));
			weapons.Add(new OverdriveOstrichWeapon(player));
			weapons.Add(new FakeZeroWeapon(player));
		}
		if (!sigmaForm.HasValue || sigmaForm == 2)
		{
			weapons.Add(new BlizzardBuffaloWeapon(player));
			weapons.Add(new ToxicSeahorseWeapon(player));
			weapons.Add(new TunnelRhinoWeapon(player));
			weapons.Add(new VoltCatfishWeapon(player));
			weapons.Add(new CrushCrawfishWeapon(player));
			weapons.Add(new NeonTigerWeapon(player));
			weapons.Add(new GravityBeetleWeapon(player));
			weapons.Add(new BlastHornetWeapon(player));
			weapons.Add(new DrDopplerWeapon(player));
		}
		if (player != null) {
			int maverickModeId = (int)MaverickModeId.Summoner;
			if (player.isPuppeteer()) {
				maverickModeId = (int)MaverickModeId.Puppeteer;
			} else if (player.isStriker()) {
				maverickModeId = (int)MaverickModeId.Striker;
			} else if (player.isTagTeam()) {
				maverickModeId = (int)MaverickModeId.TagTeam;
			}
			foreach (Weapon weapon in weapons) {
				if (weapon is MaverickWeapon mwp) {
					mwp.maverickMode = maverickModeId;
				}
			}
		}
		return weapons;
	}

	public static List<Weapon> getAllXWeapons()
	{
		return new List<Weapon>
		{
			new Buster(),
			new Torpedo(),
			new Sting(),
			new RollingShield(),
			new FireWave(),
			new Tornado(),
			new ElectricSpark(),
			new Boomerang(),
			new ShotgunIce(),
			new CrystalHunter(),
			new BubbleSplash(),
			new SilkShot(),
			new SpinWheel(),
			new SonicSlicer(),
			new StrikeChain(),
			new MagnetMine(),
			new SpeedBurner(null),
			new AcidBurst(),
			new ParasiticBomb(),
			new TriadThunder(),
			new SpinningBlade(),
			new RaySplasher(),
			new GravityWell(),
			new FrostShield(),
			new TunnelFang()
		};
	}

	public static List<Weapon> getAllAxlWeapons(AxlLoadout axlLoadout)
	{
		return new List<Weapon>
		{
			new AxlBullet(),
			new RayGun(axlLoadout.rayGunAlt),
			new GLauncher(axlLoadout.blastLauncherAlt),
			new BlackArrow(axlLoadout.blackArrowAlt),
			new SpiralMagnum(axlLoadout.spiralMagnumAlt),
			new BoundBlaster(axlLoadout.boundBlasterAlt),
			new PlasmaGun(axlLoadout.plasmaGunAlt),
			new IceGattling(axlLoadout.iceGattlingAlt),
			new FlameBurner(axlLoadout.flameBurnerAlt)
		};
	}

	public static AxlWeapon fiToAxlWep(int friendlyIndex)
	{
		return friendlyIndex switch
		{
			0 => new AxlBullet(), 
			1 => new RayGun(0), 
			2 => new GLauncher(0), 
			3 => new BlackArrow(0), 
			4 => new SpiralMagnum(0), 
			5 => new BoundBlaster(0), 
			6 => new PlasmaGun(0), 
			7 => new IceGattling(0), 
			8 => new FlameBurner(0), 
			_ => null, 
		};
	}

	public static int wiToFi(int weaponIndex)
	{
		return weaponIndex switch
		{
			126 => 0, 
			128 => 1, 
			127 => 2, 
			132 => 3, 
			133 => 4, 
			134 => 5, 
			135 => 6, 
			136 => 7, 
			137 => 8, 
			_ => 0, 
		};
	}

	public static List<int> getWeaponPool(bool includeBuster)
	{
		List<int> weaponPool = new List<int>
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
			21, 22, 23, 24
		};
		if (includeBuster)
		{
			weaponPool.Insert(0, 0);
		}
		return weaponPool;
	}

	public static List<int> getRandomXWeapons()
	{
		return Helpers.getRandomSubarray(getWeaponPool(includeBuster: true), 3);
	}

	public static List<int> getRandomAxlWeapons()
	{
		List<int> selWepIndices = Helpers.getRandomSubarray(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 }, 2);
		return new List<int>
		{
			0,
			selWepIndices[0],
			selWepIndices[1]
		};
	}

	public virtual void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
	}

	public virtual float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 3)
		{
			return 8f;
		}
		return 1f;
	}

	public virtual void rechargeAmmo(float maxRechargeTime)
	{
		rechargeCooldown -= Global.spf;
		if (rechargeCooldown < 0f)
		{
			rechargeCooldown = 0f;
		}
		if (rechargeCooldown != 0f)
		{
			return;
		}
		rechargeTime += Global.spf;
		if (rechargeTime > maxRechargeTime)
		{
			rechargeTime = 0f;
			ammo += 1f;
			if (ammo > maxAmmo)
			{
				ammo = maxAmmo;
			}
		}
	}

	public virtual void update()
	{
		if (soundTime > 0f)
		{
			soundTime = Helpers.clampMin(soundTime - Global.spf, 0f);
		}
		Helpers.decrementTime(ref shootTime);
		Helpers.decrementTime(ref altShootTime);
		Helpers.decrementTime(ref sharedCooldown);

		if (timeSinceLastShoot.HasValue)
		{
			timeSinceLastShoot += Global.spf;
		}
	}

	public void charLinkedUpdate(Character character, bool isAlwaysOn) {
		if (ammo >= maxAmmo) {
			weaponHealAmount = 0f;
		}
		if (weaponHealAmount > 0f) {
			weaponHealTime += 1;
			if (weaponHealTime >= 4) {
				weaponHealCount += ammoDisplayScale;
				weaponHealTime = 0;
				weaponHealAmount -= ammoDisplayScale;
				ammo = Helpers.clampMax(ammo + ammoDisplayScale, maxAmmo);
				if (weaponHealCount >= 1) {
					weaponHealCount = 0;
					if (isAlwaysOn || character.player.weapon == this) {
						character.playSound("heal", forcePlay: true);
					}
				}
			}
		}
	}

	public void addAmmoHeal(float ammoAdd) {
		if (ammoAdd < 0 || ammo >= maxAmmo) {
			return;
		}
		weaponHealAmount += MathF.Ceiling(maxAmmo * ammoAdd * ammoGainMultiplier / 100f);
	}

	public void addPercentAmmo(float ammoAdd) {
		if (ammoAdd < 0 || ammo >= maxAmmo) {
			return;
		}
		ammo += MathF.Ceiling(maxAmmo * ammoAdd * ammoGainMultiplier / 100f);
		if (ammo >= maxAmmo) {
			ammo = maxAmmo;
		}
	}

	public float getDamage(float currentDamage)
	{
		if (currentDamage == 1f)
		{
			return 1f;
		}
		if (ammo <= 0f)
		{
			if (currentDamage == 7f)
			{
				return 3f;
			}
			if (currentDamage == 5f)
			{
				return 2f;
			}
			if (currentDamage == 3f)
			{
				return 1f;
			}
		}
		return currentDamage;
	}

	public void createBuster4Line(float x, float y, int xDir, Player player, float offsetTime, bool smoothStart = false)
	{
		new Buster4Proj(
			this, new Point(x + xDir, y), xDir,
			player, 0, offsetTime,
			player.getNextActorNetId(allowNonMainPlayer: true), smoothStart
		);
		Global.level.delayedActions.Add(new DelayedAction(delegate{
			new Buster4Proj(
				this, new Point(x + xDir, y), xDir,
				player, 1, offsetTime,
				player.getNextActorNetId(allowNonMainPlayer: true), smoothStart
			);
			}, 1.8f/60f
		));
		Global.level.delayedActions.Add(new DelayedAction(delegate{ 
			new Buster4Proj(
				this, new Point(x + xDir, y), xDir,
				player, 2, offsetTime,
				player.getNextActorNetId(allowNonMainPlayer: true), smoothStart
			);
			}, 3.8f/60f
		));
		Global.level.delayedActions.Add(new DelayedAction(delegate{ 
			new Buster4Proj(
				this, new Point(x + xDir, y), xDir,
				player, 2, offsetTime,
				player.getNextActorNetId(allowNonMainPlayer: true), smoothStart
			);
			}, 5.8f/60f
		));
		Global.level.delayedActions.Add(new DelayedAction(delegate{ 
			new Buster4Proj(
				this, new Point(x + xDir, y), xDir,
				player, 3, offsetTime,
				player.getNextActorNetId(allowNonMainPlayer: true), smoothStart
			);
			}, 7.8f/60f
		));
	}

	public bool isCooldownPercentDone(float percent)
	{
		if (rateOfFire == 0f)
		{
			return true;
		}
		return shootTime / rateOfFire < 1f - percent;
	}

	public virtual void vileShoot(Character character)
	{
	}

	public virtual void rideShoot(Character character, bool isHiding) {
	}

	public virtual void attack(Character character)
	{
	}

	public virtual void attack2(Character character)
	{
	}

	public void shoot(Point pos, int xDir, Player player, int chargeLevel, ushort netProjId)
	{
		if (player.character == null)
		{
			return;
		}
		getProjectile(pos, xDir, player, chargeLevel, netProjId);
		if (chargeLevel > 3) {
			chargeLevel = 3;
		}
		if (soundTime == 0f)
		{
			if (shootSounds != null && shootSounds.Count > 0)
			{
				player.character.playSound(shootSounds[chargeLevel]);
			}
			if (this is FireWave)
			{
				soundTime = 0.25f;
			}
		}
		if (player.character.ownedByLocalPlayer) {
			float ammoUsage = 0;
			if (this is Sting sting && player.character.isInvisibleBS.getValue()) {
				ammoUsage = sting.getAltAmmoUsage(chargeLevel);
			} else if (this is HyperBuster hb) {
				ammo -= hb.getChipFactoredAmmoUsage(player, chargeLevel);
				if (ammo < 0) { ammo = 0; }
				return;
			} else {
				ammoUsage = getAmmoUsage(chargeLevel);
			}
			if (ammoUsage != 0) {
				useAmmo(ammoUsage, player);
			}
		}
	}

	public void getNeededAmmo(Point pos, int xDir, Player player, int chargeLevel, ushort netProjId) {
		if (player.character == null) {
			return;
		}
		if (player.character.ownedByLocalPlayer) {
			float ammoUsage = 0;
			if (this is Sting sting && player.character.isInvisibleBS.getValue()) {
				ammoUsage = sting.getAltAmmoUsage(chargeLevel);
			} else if (this is HyperBuster hb) {
				ammo -= hb.getChipFactoredAmmoUsage(player, chargeLevel);
				if (ammo < 0) { ammo = 0; }
				return;
			} else {
				ammoUsage = getAmmoUsage(chargeLevel);
			}
			if (ammoUsage != 0) {
				useAmmo(ammoUsage, player);
			}
		}
	}

	public void addAmmo(float amount) {
		if (amount < 0 || ammo >= maxAmmo) {
			return;
		}
		ammo += amount * ammoGainMultiplier;
		if (ammo >= maxAmmo) {
			ammo = maxAmmo;
		}
	}

	public void useAmmo(float amount, Player player) {
		if (amount < 0) {
			return;
		}
		if (player.isX && player.armArmorNum == 3) {
			if (player.weapon is not HyperBuster && hyperChargeWeapon is not Buster) {
				amount *= 0.75f;
			}
		}
		ammo -= amount;
		if (ammo <= 0) {
			ammo = 0;
		}
	}

	public virtual bool noAmmo() {
		return ammo <= 0f;
	}

	public virtual bool canShoot(int chargeLevel, Player player) {
		return ammo > 0f;
	}

	public virtual bool applyDamage(IDamagable victim, bool weakness, Actor actor, int projId, float? overrideDamage = null, int? overrideFlinch = null, bool sendRpc = true)
	{
		return damager?.applyDamage(victim, weakness, this, actor, projId, overrideDamage, overrideFlinch, sendRpc) ?? false;
	}

	public bool isCmWeapon()
	{
		if (type > 0)
		{
			if (!(this is AxlBullet))
			{
				return this is DoubleBullet;
			}
			return true;
		}
		return false;
	}

	public virtual bool customShootCondition(Player player, Actor actor) {
		return false;
	}
}
