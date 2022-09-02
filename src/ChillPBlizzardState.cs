using System;
using System.Collections.Generic;

namespace MMXOnline;

public class ChillPBlizzardState : MaverickState
{
	private Point? switchPos;

	private int state;

	private bool once;

	private new bool isAI;

	public const float switchSpriteHeight = 60f;

	public ChillPBlizzardState(bool isAI)
		: base("jump", "")
	{
		this.isAI = isAI;
	}

	public override bool canEnter(Maverick maverick)
	{
		CollideData ceiling = Global.level.raycast(maverick.pos, maverick.pos.addxy(0f, -175f), new List<Type> { typeof(Wall) });
		if (ceiling != null)
		{
			HitData hitData = ceiling.hitData;
			if (hitData != null && hitData.hitPoint.HasValue)
			{
				switchPos = ceiling.hitData.hitPoint.Value;
			}
		}
		if (!switchPos.HasValue)
		{
			return false;
		}
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (!isAI)
		{
			state = 1;
		}
		else
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * 1.75f;
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (state == 0)
		{
			if (maverick.pos.y - 60f <= switchPos.Value.y + 5f)
			{
				state = 1;
			}
		}
		else
		{
			if (state != 1)
			{
				return;
			}
			if (!maverick.sprite.name.Contains("switch"))
			{
				maverick.changeSpriteFromName("switch", resetFrame: true);
				maverick.changePos(new Point(maverick.pos.x, switchPos.Value.y + 60f));
			}
			maverick.useGravity = false;
			maverick.stopMoving();
			if (!once && maverick.frameIndex == 3)
			{
				once = true;
				float topY = Global.level.getTopScreenY(maverick.pos.y);
				if (base.player.isPuppeteer() && base.player.currentMaverick == maverick)
				{
					topY = maverick.pos.y - 80f;
				}
				new ChillPBlizzardProj((maverick as ChillPenguin).blizzardWeapon, new Point(maverick.pos.x, topY), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				maverick.playSound("chillpBlizzard", forcePlay: false, sendRpc: true);
			}
			if (maverick.sprite.isAnimOver())
			{
				maverick.changeState(new MFall());
			}
		}
	}
}
