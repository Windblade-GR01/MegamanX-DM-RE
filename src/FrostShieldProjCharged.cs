namespace MMXOnline;

public class FrostShieldProjCharged : Projectile
{
	public Character character;

	public FrostShieldProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 2f, player, "frostshield_charged_start", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 5f;
		projId = 67;
		destroyOnHit = false;
		shouldVortexSuck = false;
		character = player.character;
		iceShield = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			if (character == null || character.destroyed)
			{
				destroySelf();
			}
			else if (character.player.input.isPressed("shoot", character.player))
			{
				destroySelf();
			}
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
			new FrostShieldProjAir(weapon, pos, 1, -100f, base.owner, base.owner.getNextActorNetId(), rpc: true);
			new FrostShieldProjAir(weapon, pos, 1, 0f, base.owner, base.owner.getNextActorNetId(), rpc: true);
			new FrostShieldProjAir(weapon, pos, 1, 100f, base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}
}
