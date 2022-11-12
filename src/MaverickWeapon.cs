namespace MMXOnline;

public class MaverickWeapon : Weapon
{
	public Player player;

	public bool isMenuOpened;

	public float cooldown;

	public bool summonedOnce;

	public float lastHealth;

	public const float summonerCooldown = 2f;

	public const float tagTeamCooldown = 4f;

	public const float strikerCooldown = 4f;

	public SavedMaverickData smd;

	private Maverick _maverick;

	public int selCommandIndex = 2;

	public int selCommandIndexX = 1;

	public const int maxCommandIndex = 4;

	public float scrapHUDAnimTime;

	public const float scrapHUDMaxAnimTime = 0.75f;

	public float scrapGainCooldown;

	public Maverick maverick
	{
		get
		{
			if (_maverick != null && _maverick.destroyed)
			{
				cooldown = (_maverick.player.isTagTeam() ? 4f : 4f);
				lastHealth = _maverick.health;
				if (_maverick.health <= 0f)
				{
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

	public MaverickWeapon(Player player)
	{
		lastHealth = player?.getMaverickMaxHp() ?? 32f;
		this.player = player;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref cooldown);
		if (player != null && !summonedOnce && !player.isStriker() && scrapGainCooldown < scrapGainMaxCooldown)
		{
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

	public Maverick summon(Player player, Point pos, Point destPos, int xDir)
	{
		if (this is ChillPenguinWeapon)
		{
			maverick = new ChillPenguin(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is SparkMandrillWeapon)
		{
			maverick = new SparkMandrill(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is ArmoredArmadilloWeapon)
		{
			maverick = new ArmoredArmadillo(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is LaunchOctopusWeapon)
		{
			maverick = new LaunchOctopus(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is BoomerKuwangerWeapon)
		{
			maverick = new BoomerKuwanger(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is StingChameleonWeapon)
		{
			maverick = new StingChameleon(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is StormEagleWeapon)
		{
			maverick = new StormEagle(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is FlameMammothWeapon)
		{
			maverick = new FlameMammoth(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		else if (this is VelguarderWeapon)
		{
			maverick = new Velguarder(player, pos, destPos, xDir, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
		}
		if (maverick != null)
		{
			maverick.setHealth(lastHealth);
			smd?.applySavedMaverickData(maverick, player.isPuppeteer());
			summonedOnce = true;
		}
		return maverick;
	}

	public bool canUseSubtank(SubTank subtank) {
		if (maverick != null && maverick.health < maverick.maxHealth && maverick.subTankCooldown <= 0) {
			return true;
		}
		return false;
	}
}
