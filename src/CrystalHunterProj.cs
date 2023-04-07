namespace MMXOnline;

public class CrystalHunterProj : Projectile
{
	public CrystalHunterProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 0f, player, "crystalhunter_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1f;
		useGravity = true;
		destroyOnHit = true;
		reflectable = true;
		reflectableByFlameBurner = true;
		gravityModifier = 0.3f;
		projId = 27;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		if (player.input.isHeld("up", player)) {
			{
			 gravityModifier = 0.15f;
			}
		}
	}

	public override void update()
	{
		base.update();
		}
	}
