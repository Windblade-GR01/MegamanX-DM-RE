using System.Linq;

namespace MMXOnline;

public class Hover : CharState
{
	public SoundWrapper sound;
	private float hoverTime;
	private Anim hoverExhaust;
	public Hover()
		: base("hover", "hover", "hover", "hover")
	{
	}

	public override void update()
	{
		base.update();
		accuracy = 0;
		Point prevPos = character.pos;
		character.isDashing = true;
		airCode();
		if (character.pos.x != prevPos.x)
		{
			accuracy = 5;
		}
		if (character.vel.y < 30f)
		{
			character.vel.y += Global.spf * Global.level.gravity;
			if (character.vel.y > 30f)
			{
				character.vel.y = 30f;
			}
		}
		if (character.gravityWellModifier > 1f)
		{
			character.vel.y = 53f;
		}
		hoverTime += Global.spf;
		hoverExhaust.changePos(exhaustPos());
		hoverExhaust.xDir = character.getAxlXDir();

		if (hoverTime < 0.5f) {
			character.vel.y -= 400f * Global.spf;
		}

		if ((hoverTime > 2f && !character.isWhiteAxl()) ||
			hoverTime > 0.1 && !character.player.input.isHeld("jump", character.player))
		{
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public Point exhaustPos()
	{
		if (character.currentFrame.POIs.Count == 0)
		{
			return character.pos;
		}
		Point exhaustPOI = character.currentFrame.POIs.Last();
		return character.pos.addxy(exhaustPOI.x * (float)character.getAxlXDir(), exhaustPOI.y);
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel = default(Point);
		hoverExhaust = new Anim(exhaustPos(), "hover_exhaust", character.getAxlXDir(), base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
		hoverExhaust.setzIndex(-2000001L);
		if(stateTime <= 0.1f){
			sound = character.playSound("Axlhover", forcePlay: false, sendRpc: true);
		}
		character.vel.y = -200f;
	}

	public override void onExit(CharState newState)
	{
		if (sound != null && !sound.deleted)
		{
			sound.sound?.Stop();
		}
		base.onExit(newState);
		character.useGravity = true;
		hoverExhaust.destroySelf();
		RPC.stopSound.sendRpc("Axlhover", character.netId);
	}
}
