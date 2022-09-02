using System;
using System.Collections.Generic;

namespace MMXOnline;

public class ItemTracer : Weapon
{
	public ItemTracer()
	{
		shootSounds = new List<string> { "", "", "", "" };
		rateOfFire = 1f;
		index = 26;
		weaponBarBaseIndex = 26;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 26;
		killFeedIndex = 20 + (index - 9);
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (player?.character != null && player.character.ownedByLocalPlayer)
		{
			player.character.scannerCooldown = 1f;
			ammo -= 3f;
			Character target = null;
			player.character.playSound("itemTracer", forcePlay: false, sendRpc: true);
			if (Global.level.raycast(pos, pos.addxy(150 * xDir, 0f), new List<Type> { typeof(Actor) })?.gameObject is Character chr && chr.player.alliance != player.alliance && !chr.player.scanned)
			{
				target = chr;
			}
			new ItemTracerProj(this, pos, xDir, player, target, netProjId, rpc: true);
		}
	}
}
