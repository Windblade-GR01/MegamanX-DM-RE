namespace MMXOnline;

public class GBeetleBallProj : Projectile
{
	private bool firstHit;

	private int size;

	private float hitWallCooldown;

	private const float moveSpeed = 200f;

	private bool isSecond;

	public GBeetleBallProj(Weapon weapon, Point pos, int xDir, bool isSecond, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 200f, 2f, player, "gbeetle_proj1", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 371;
		maxTime = 3f;
		destroyOnHit = false;
		reflectableByFlameBurner = true;
		this.isSecond = isSecond;
		if (isSecond)
		{
			vel = new Point(0f, -200f);
		}
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			Helpers.decrementTime(ref hitWallCooldown);
		}
	}

	public void increaseSize()
	{
		if (ownedByLocalPlayer && size < 2)
		{
			if (size == 0)
			{
				changeSprite("gbeetle_proj2", resetFrame: true);
			}
			else if (size == 1)
			{
				changeSprite("gbeetle_proj3", resetFrame: true);
			}
			int flinch = 0;
			if (size == 1)
			{
				flinch = 13;
			}
			if (size == 2)
			{
				flinch = 26;
			}
			updateDamager((size + 1) * 2, flinch);
			size++;
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (!ownedByLocalPlayer || hitWallCooldown > 0f || other.myCollider.isTrigger)
		{
			return;
		}
		bool didHit = false;
		if (!firstHit)
		{
			firstHit = true;
			didHit = true;
			if (!isSecond)
			{
				vel.x *= -1f;
				vel.y = -200f;
			}
			else
			{
				vel.x = (float)xDir * 200f;
				vel.y = 200f;
			}
		}
		else if (other.isSideWallHit())
		{
			vel.x *= -1f;
			didHit = true;
		}
		else if (other.isCeilingHit() || other.isGroundHit())
		{
			vel.y *= -1f;
			didHit = true;
		}
		if (didHit)
		{
			playSound("gbeetleProjBounce", forcePlay: false, sendRpc: true);
			increaseSize();
		}
	}
}
