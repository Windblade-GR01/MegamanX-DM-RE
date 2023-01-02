using System;

namespace MMXOnline;

public class UPParryRangedProj : Projectile
{
	public UPParryRangedProj(Weapon weapon, Point pos, int xDir, string sprite, float damage, int flinch, float hitCooldown, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, damage, player, sprite, flinch, hitCooldown, netProjId, player.ownedByLocalPlayer)
	{
		projId = 88;
		maxDistance = 150f;
		if (rpc)
		{
			byte[] hitCooldownBytes = BitConverter.GetBytes(hitCooldown);
			rpcCreate(pos, player, netProjId, xDir, hitCooldownBytes[0], hitCooldownBytes[1], hitCooldownBytes[2], hitCooldownBytes[3]);
		}
	}
}
