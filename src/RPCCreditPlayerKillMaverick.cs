using System.Collections.Generic;
using System.Linq;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCreditPlayerKillMaverick : RPC
{
	public RPCCreditPlayerKillMaverick()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int killerId = arguments[0];
		int assisterId = arguments[1];
		int victimId = arguments[2];
		int maverickKillFeedIndex = arguments[3];
		int rewardWeaponId = arguments[4];
		int? weaponIndex = null;
		if (arguments.Length >= 6)
		{
			weaponIndex = arguments[5];
		}
		Player killer = Global.level.getPlayerById(killerId);
		Player assister = Global.level.getPlayerById(assisterId);
		Player victim = Global.level.getPlayerById(victimId);
		Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(killer, assister, victim, weaponIndex, maverickKillFeedIndex));
		Player[] array = new Player[2] { killer, assister };
		foreach (Player player in array)
		{
			if (player == null || !player.ownedByLocalPlayer)
			{
				continue;
			}
			player.addKill();
			player.awardScrap(2);
			if (!player.isX || player.isDisguisedAxl)
			{
				continue;
			}
			Weapon weaponToAdd = null;
			if (rewardWeaponId == 8)
			{
				weaponToAdd = new ShotgunIce();
			}
			if (rewardWeaponId == 6)
			{
				weaponToAdd = new ElectricSpark();
			}
			if (rewardWeaponId == 3)
			{
				weaponToAdd = new RollingShield();
			}
			if (rewardWeaponId == 1)
			{
				weaponToAdd = new Torpedo();
			}
			if (rewardWeaponId == 7)
			{
				weaponToAdd = new Boomerang();
			}
			if (rewardWeaponId == 2)
			{
				weaponToAdd = new Sting();
			}
			if (rewardWeaponId == 5)
			{
				weaponToAdd = new Tornado();
			}
			if (rewardWeaponId == 4)
			{
				weaponToAdd = new FireWave();
			}
			if (weaponToAdd != null)
			{
				Weapon matchingW = player.weapons.FirstOrDefault((Weapon w) => w.index == weaponToAdd.index);
				if (matchingW != null)
				{
					matchingW.ammo = matchingW.maxAmmo;
				}
				else if (player.weapons.Count < 9)
				{
					player.weapons.Insert(3, weaponToAdd);
				}
			}
		}
	}

	public void sendRpc(Player killer, Player assister, Player victim, int maverickKillFeedIndex, int rewardWeaponId, int? weaponIndex)
	{
		if (killer != null)
		{
			byte assisterId = ((assister == null) ? byte.MaxValue : ((byte)assister.id));
			List<byte> bytesToAdd = new List<byte>
			{
				(byte)killer.id,
				assisterId,
				(byte)victim.id,
				(byte)maverickKillFeedIndex,
				(byte)rewardWeaponId
			};
			if (weaponIndex.HasValue)
			{
				bytesToAdd.Add((byte)weaponIndex.Value);
			}
			if (Global.serverClient != null)
			{
				Global.serverClient.rpc(RPC.creditPlayerKillMaverick, bytesToAdd.ToArray());
			}
		}
	}
}
