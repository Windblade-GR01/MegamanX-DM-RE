namespace MMXOnline;

public class SonicSlicerProj : Projectile
{
	public Sprite twin;
	public int numOfBounces = 0;
	public float dmgUpdate = 1f;
	private int type;

	public SonicSlicerProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 1f, player, "sonicslicer_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1f;
		this.type = type;
		destroyOnHit = true;
		base.collider.wallOnly = true;
		projId = 37;
		twin = Global.sprites["sonicslicer_twin"].clone();
		vel.y = 75f;
		if (type == 1)
		{
			vel.x *= 1.45f;
			base.frameIndex = 1;
		}
		if (type == 1)
		{
			vel.y = 0f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
	public override void update()
	{
		base.update();
		if (type == 0)
		{
			vel.y -= Global.spf * 100f;
		}
		else
		{
			vel.y -= Global.spf * 50f;
		}
		CollideData collideData = Global.level.checkCollisionActor(this, xDir, 0f, vel);
		if (collideData != null && collideData.hitData != null)
		{
			playSound("dingX2");
			numOfBounces++;
			dmgUpdate += 0.5f;
			xDir *= -1;
			vel.x *= -1f;
			maxTime += 0.20f;
			new Anim(pos, "sonicslicer_sparks", xDir, null, destroyOnEnd: true);
			RPC.actorToggle.sendRpc(netId, RPCActorToggleType.SonicSlicerBounce);

			if (numOfBounces <= 2) {
				updateDamager(dmgUpdate, 0);
			}
			if (numOfBounces == 5) {
				destroySelf();
			}
		}
		int velYSign = MathF.Sign(vel.y);
		if (velYSign != 0)
		{
			collideData = Global.level.checkCollisionActor(this, 0f, velYSign, vel);
			if (collideData != null && collideData.hitData != null)
			{
				playSound("dingX2");
				vel.y *= -1f;
				new Anim(pos, "sonicslicer_sparks", xDir, null, destroyOnEnd: true);
				RPC.actorToggle.sendRpc(netId, RPCActorToggleType.SonicSlicerBounce);
			}
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		float ox = (0f - vel.x) * Global.spf * 3f;
		float oy = (0f - vel.y) * Global.spf * 3f;
		twin.draw(base.frameIndex, pos.x + x + ox, pos.y + y + oy, 1, 1, null, 1f, 1f, 1f, zIndex);
	}
}
