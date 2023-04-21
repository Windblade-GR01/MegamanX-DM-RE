namespace MMXOnline;

public class ExplodeDieEffect : Effect
{
	public float timer = 3f;

	public float spawnTime;

	public int radius;

	public Anim exploder;

	public bool isExploderVisible;

	public bool destroyed;

	public Player owner;

	public bool silent;

	public bool isHunter;

	public Actor host;

	public ExplodeDieEffect(
		Player owner, Point centerPos, Point animPos,
		string spriteName, int xDir, long zIndex, bool isExploderVisible,
		int radius, float maxTime, bool isMaverick, bool isHunterAnim = false
	)
		: base(centerPos)
	{
		this.owner = owner;
		this.radius = radius;
		timer = maxTime;
		if (owner.ownedByLocalPlayer)
		{
			exploder = new Anim(animPos, spriteName, xDir, owner.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			exploder.zIndex = zIndex;
			exploder.sprite.frameIndex = exploder.sprite.frames.Count - 1;
			exploder.visible = isExploderVisible;
			exploder.maverickFade = isMaverick;
			isHunter = isHunterAnim;
		}
	}

	public static ExplodeDieEffect createFromActor(Player owner, Actor actor, int radius, float maxTime, bool isMaverick, Point? overrideCenterPos = null, bool hunterAnim = false)
	{
		if (actor == null) {
			return null;
		}
		return new ExplodeDieEffect(owner, overrideCenterPos ?? actor.getCenterPos(), actor.pos, actor.sprite.name, actor.xDir, actor.zIndex, isExploderVisible: true, radius, maxTime, isMaverick);
	}

	public override void update()
	{
		if (!owner.ownedByLocalPlayer)
		{
			destroySelf();
			return;
		}
		base.update();
		if (host != null)
		{
			pos = host.pos;
		}
		timer -= Global.spf;
		if (timer <= 0f)
		{
			exploder.destroySelf();
			destroySelf();
			return;
		}
		spawnTime += Global.spf;
		if (spawnTime >= 0.125f)
		{
			spawnTime = 0f;
			int randX = Helpers.randomRange(-radius, radius);
			int randY = Helpers.randomRange(-radius, radius);
			Point randomPos = pos.addxy(randX, randY);
			if (owner != null && owner.ownedByLocalPlayer)
			{
				new Anim(randomPos, "explosion", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			}
			if ((!exploder.maverickFade && !silent) || isHunter)
			{
				exploder.playSound("explosion", forcePlay: false, sendRpc: true);
			}
		}
	}

	public void changeSprite(string newSprite)
	{
		exploder?.changeSprite(newSprite, resetFrame: true);
	}

	public override void destroySelf()
	{
		base.destroySelf();
		destroyed = true;
		if (exploder != null && !exploder.destroyed)
		{
			exploder.destroySelf();
		}
	}
}
