using System;

namespace MMXOnline;

public class MaverickWeapon : Weapon
{
	public Player player;

	public bool isMenuOpened;

	public float cooldown;

	public bool summonedOnce;

	public float lastHealth;

	public float? lastShieldHealth = null;

	public const float summonerCooldown = 2f;

	public const float tagTeamCooldown = 4f;

	public const float strikerCooldown = 4f;

	public SavedMaverickData smd;

	protected Maverick _maverick;

	public int selCommandIndex = 2;

	public int selCommandIndexX = 1;

	public const int maxCommandIndex = 4;

	public float scrapHUDAnimTime;

	public const float scrapHUDMaxAnimTime = 0.75f;

	public float scrapGainCooldown;

	public float subTankCooldown;

	public bool isMoth;

	public Maverick maverick
	{
		get
		{
			if (_maverick != null && _maverick.destroyed)
			{
				cooldown = 2;
				if (maverickMode == (int)MaverickModeId.TagTeam) {
					cooldown = 0;
				} else if (maverickMode == (int)MaverickModeId.Puppeteer) {
					cooldown = 4;
				}
				lastHealth = _maverick.health;
				lastShieldHealth = _maverick.shieldHealth;
				if (_maverick.health <= 0f)
				{
					lastShieldHealth = null;
					smd = null;
				}
				else
				{
					smd = new SavedMaverickData(_maverick);
				}
				_maverick = null;
			}
			return _maverick;
		}
		set
		{
			_maverick = value;
		}
	}

	public float scrapGainMaxCooldown => 10 + player.scrap;

	public int maverickMode = 0;

	public Type maverickObj;

	public MaverickWeapon(Player player) {
		lastHealth = MathF.Ceiling(player?.getMaverickMaxHp() ?? 32);
		this.player = player;
	}

	public override void update()
	{
		base.update();
		reloadAmmo();
		Helpers.decrementTime(ref cooldown);
		if (maverick == null) {
			Helpers.decrementTime(ref subTankCooldown);
		} else {
			subTankCooldown = maverick.subTankCooldown;
		}

		if ((maverickMode == (int)MaverickModeId.Puppeteer || maverickMode == (int)MaverickModeId.Puppeteer) &&
			player != null && !summonedOnce && !player.isStriker() &&
			player.character != null && scrapGainCooldown < scrapGainMaxCooldown
		) {
			scrapGainCooldown += Global.spf;
			if (scrapGainCooldown >= scrapGainMaxCooldown)
			{
				scrapGainCooldown = 0f;
				scrapHUDAnimTime = Global.spf;
				player.scrap++;
			}
		}
		if (scrapHUDAnimTime > 0f)
		{
			scrapHUDAnimTime += Global.spf;
			if (scrapHUDAnimTime > 0.75f)
			{
				scrapHUDAnimTime = 0f;
			}
		}
	}

	public virtual Maverick summon(
		Player player, Point pos, Point destPos,
		int xDir, bool isMothHatch = false
	) {
		if (this is ChillPenguinWeapon) {
			maverick = new ChillPenguin(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is SparkMandrillWeapon) {
			maverick = new SparkMandrill(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is ArmoredArmadilloWeapon) {
			maverick = new ArmoredArmadillo(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is LaunchOctopusWeapon) {
			maverick = new LaunchOctopus(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is BoomerKuwangerWeapon) {
			maverick = new BoomerKuwanger(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is StingChameleonWeapon) {
			maverick = new StingChameleon(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is StormEagleWeapon) {
			maverick = new StormEagle(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is FlameMammothWeapon) {
			maverick = new FlameMammoth(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is VelguarderWeapon) {
			maverick = new Velguarder(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is WireSpongeWeapon) {
			maverick = new WireSponge(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is WheelGatorWeapon) {
			maverick = new WheelGator(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is BubbleCrabWeapon) {
			maverick = new BubbleCrab(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is FlameStagWeapon) {
			maverick = new FlameStag(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is MorphMothWeapon mmw) {
			if (mmw.isMoth) {
				maverick = new MorphMoth(
					player, pos, destPos, xDir,
					player.getNextActorNetId(), ownedByLocalPlayer: true,
					isMothHatch, maverickMode, this, sendRpc: true
				);
			} else {
				maverick = new MorphMothCocoon(
					player, pos, destPos, xDir,
					player.getNextActorNetId(), true,
					maverickMode, this, true
				);
			}
		} else if (this is MagnaCentipedeWeapon) {
			maverick = new MagnaCentipede(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is CrystalSnailWeapon) {
			maverick = new CrystalSnail(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is OverdriveOstrichWeapon) {
			maverick = new OverdriveOstrich(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is FakeZeroWeapon) {
			maverick = new FakeZero(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is BlizzardBuffaloWeapon) {
			maverick = new BlizzardBuffalo(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is ToxicSeahorseWeapon) {
			maverick = new ToxicSeahorse(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is TunnelRhinoWeapon) {
			maverick = new TunnelRhino(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is VoltCatfishWeapon) {
			maverick = new VoltCatfish(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is CrushCrawfishWeapon) {
			maverick = new CrushCrawfish(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is NeonTigerWeapon) {
			maverick = new NeonTiger(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is GravityBeetleWeapon) {
			maverick = new GravityBeetle(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is BlastHornetWeapon) {
			maverick = new BlastHornet(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
		} else if (this is DrDopplerWeapon ddw) {
			maverick = new DrDoppler(
				player, pos, destPos, xDir,
				player.getNextActorNetId(), true,
				maverickMode, true
			);
			(maverick as DrDoppler).ballType = ddw.ballType;
		}
		restoreData(maverick);
		return maverick;
	}

	public void restoreData(Maverick maverick) {
		if (maverick != null) {
			if (maverickMode != (int)MaverickModeId.TagTeam) {
				maverick.setHealth(lastHealth);
				if (lastShieldHealth != null) { maverick.shieldHealth = lastShieldHealth.Value; }
			}
			smd?.applySavedMaverickData(maverick, maverickMode);
			if (maverickMode == (int)MaverickModeId.Striker && !(maverick is MorphMothCocoon)) {
				maverick.ammo = maverick.maxAmmo;
				maverick.health = maverick.maxHealth;
			}
			summonedOnce = true;

			if (player != null && maverickMode == (int)MaverickModeId.TagTeam) {
				maverick.health = player.health;
				maverick.maxHealth = player.maxHealth;
				maverick.shieldHealth = player.shieldHealth;
			}
			maverick.subTankCooldown = subTankCooldown;
		}
	}

	public bool canUseSubtank(SubTank subtank) {
		if (maverick != null && maverick.health < maverick.maxHealth && maverick.subTankCooldown <= 0 &&
			maverick.canBeDamaged(-100, null, null)
		) {
			if (maverick.commandMode == (int)MaverickModeId.TagTeam && player.character != null) {
				return player.character.subTankCooldown <= 0;
			}
			return true;
		}
		return false;
	}

	public void reloadAmmo() {
		if (maverick != null || smd == null) {
			return;
		}
		if (smd.ammo >= 32) {
			return;
		}
		if (this is StormEagleWeapon ||
			this is BlastHornetWeapon
		) {
			smd.ammo += Global.spf * 5f;
		}
		else if (this is BoomerKuwangerWeapon ||
			this is MagnaCentipedeWeapon ||
			this is CrystalSnailWeapon ||
			this is StingChameleonWeapon ||
			this is ToxicSeahorseWeapon
		) {
			smd.ammo += Global.spf * 2f;
		}
		else if (this is ArmoredArmadilloWeapon) {
			smd.ammo += Global.spf * 4f;
		}
		else if (this is LaunchOctopusWeapon) {
			smd.ammo += Global.spf * 2.25f;
		}
		else if (this is BubbleCrabWeapon ||
			this is DrDopplerWeapon
		) {
			smd.ammo += Global.spf * 0.5f;
		}
		else if (this is FakeZeroWeapon) {
			smd.ammo += Global.spf * 1.5f;
		}
		if (smd.ammo >= 32) {
			smd.ammo = 32;
		}
	}
}

public enum MaverickModeId {
	Summoner,
	Puppeteer,
	Striker,
	TagTeam
}