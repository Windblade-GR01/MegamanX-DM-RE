using System;

namespace MMXOnline;

public class HyperSigmaManager {
	public Player player;

	public int maverickSummoned = 0;

	public MaverickWeapon[] maverickWps;

	private static readonly Random getrandom = new Random();

	public HyperSigmaManager(Player player) {
		this.player = player;
		GetMaverickList();
	}

	public void GetMaverickList() {
		maverickWps = new MaverickWeapon[] {
			new ChillPenguinWeapon(player),
			new SparkMandrillWeapon(player),
			new ArmoredArmadilloWeapon(player),
			new LaunchOctopusWeapon(player),
			new BoomerKuwangerWeapon(player),
			new StingChameleonWeapon(player),
			new StormEagleWeapon(player),
			new FlameMammothWeapon(player),
			new VelguarderWeapon(player),
			new WireSpongeWeapon(player),
			new WheelGatorWeapon(player),
			new BubbleCrabWeapon(player),
			new FlameStagWeapon(player),
			new MorphMothWeapon(player),
			new MagnaCentipedeWeapon(player),
			new CrystalSnailWeapon(player),
			new OverdriveOstrichWeapon(player),
			new FakeZeroWeapon(player)
		};
		maverickWps[13].isMoth = true;
		foreach (MaverickWeapon mwp in maverickWps) {
			mwp.maverickMode = (int)MaverickModeId.Summoner;
		}
	}

	public void SummonMaverick() {
		if (player.character == null) {
			return;
		}
		RecallAll();

		int cost = GetMaverickCost();

		if (player.scrap < cost || cost > 4) {
			return;
		}
		if (cost > 4) { cost = 4; }

		int target = (int)getrandom.Next(0, maverickWps.Length - 1);

		if (maverickWps[target].maverick == null) {
			SummonMaverickById(target);
			player.scrap -= cost;
			return;
		}

		for (int i = 0; i < maverickWps.Length; i++) {
			if (maverickWps[i].maverick == null) {
				SummonMaverickById(i);
				player.scrap -= cost;
				return;
			}
		}
	}

	public void SummonMaverickById(int id) {
		if (maverickWps[id].maverick == null) {
			maverickWps[id].summon(
				player, player.character.pos.addxy((float)getrandom.Next(-20, 20), -112f),
				player.character.pos, player.character.xDir,
				isMothHatch: false
			);
			maverickWps[id].maverick.aiBehavior = MaverickAIBehavior.Follow;
			maverickWps[id].maverick.isHyperMaverick = true;
			maverickWps[id].maverick.maxHealth = 24 * player.getHealthModifier();
			maverickWps[id].maverick.health = 24 * player.getHealthModifier();
			maverickWps[id].maverick.shieldHealth = 0;
			maverickWps[id].maverick.ammo = maverickWps[id].maverick.maxAmmo;
			return;
		}
	}

	public int GetMaverickCost() {
		int cost = 1;
		foreach (MaverickWeapon maverickWp in maverickWps) {
			if (maverickWp.maverick != null) {
				cost++;
			}
		}
		return cost;
	}

	public int RecallAll() {
		int cost = 1;
		for (int i = 0; i < maverickWps.Length; i++) {
			if (maverickWps[i].maverick != null) {
				cost++;
				maverickWps[i].maverick.changeState(new MExit(player.character.pos, false));
			}
		}
		return cost;
	}

	public void DesummonAll() {
		int scrapAdd = 0;
		foreach (MaverickWeapon maverickWp in maverickWps) {
			if (maverickWp.maverick != null) {
				maverickWp.maverick.changeState(new MExit(maverickWp.maverick.pos, true), true);
				player.scrap += scrapAdd;
				scrapAdd++;
			}
		}
	}

	public void RemoveAll() {
		foreach (MaverickWeapon maverickWp in maverickWps) {
			if (maverickWp.maverick != null) {
				maverickWp.maverick.changeState(new MExit(maverickWp.maverick.pos, true), true);
			}
		}
	}
}