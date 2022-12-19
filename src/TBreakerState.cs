using System.Collections.Generic;

namespace MMXOnline;

public class TBreakerState : CharState
{
	public bool once;

	public float dashTime;

	public Projectile fSplasherProj;

	public bool isAlt;

	public TBreakerState(bool isAlt)
		: base("tbreaker", "")
	{
		this.isAlt = isAlt;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (isAlt)
		{
			if (character.sprite.frameIndex % 2 == 0)
			{
				character.sprite.frameSpeed = 2f;
			}
			else
			{
				character.sprite.frameSpeed = 1f;
			}
		}
		List<Point> pois = character.sprite.getCurrentFrame().POIs;
		if (pois != null && pois.Count > 0 && !once)
		{
			once = true;
			Point poi = character.getFirstPOIOrDefault();
			Shape shape = new Rect(poi.x - 10f, poi.y - 5f, poi.x + 10f, poi.y + 5f).getShape();
			CollideData hit = Global.level.checkCollisionShape(shape, null);
			if (hit != null && hit.gameObject is Wall)
			{
				var tproj = new TBreakerProj(
					base.player.raijingekiWeapon, poi, character.xDir,
					base.player, base.player.getNextActorNetId(), sendRpc: true
				);
				if (character.reversedGravity) {
					tproj.yDir = -1;
				}
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
