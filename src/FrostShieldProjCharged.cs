namespace MMXOnline;

public class FrostShieldProjCharged : Projectile
{
	public Character character;

	public FrostShieldProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 2f, player, "frostshield_charged_start", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 5f;
		projId = 68;
		destroyOnHit = false;
		shouldVortexSuck = false;
		character = player.character;
		isShield = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, new byte[] { 1 } );
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (isAnimOver())
		{
			if (character.charState is Dash || character.charState is AirDash)
			{
				if (damager.damage != 3f)
				{
					updateDamager(2f);
				}
			}
			else if (damager.damage != 0f)
			{
				updateDamager(0f);
			}
		}
		if (character == null || character.destroyed)
		{
			destroySelf();
		}
		else if (character.player.input.isPressed("shoot", character.player))
		{
			destroySelf();
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (ownedByLocalPlayer && !destroyed)
		{
			changePos(character.getShootPos());
			xDir = character.getShootXDir();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		breakFreeze(base.owner);
		if (ownedByLocalPlayer)
		{
			character.removeBusterProjs();
			var proj = new FrostShieldProjChargedGround(
				weapon, pos, character.xDir, base.owner, base.owner.getNextActorNetId(), rpc: true
			);
			if (releasePlasma && !hasReleasedPlasma) {
				proj.releasePlasma = true;
			}
		}
	}
}
