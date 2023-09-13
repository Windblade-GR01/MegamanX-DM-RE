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
		airCode();
		if (character.pos.x != prevPos.x)
		{
			accuracy = 5;
		}
		if (character.vel.y < 0)
		{
			character.vel.y += Global.spf * Global.level.gravity * 0.75f;
			if (character.vel.y > 0)
			{
				character.vel.y = 0;
			}
		}
		if (character.gravityWellModifier > 1f)
		{
			character.vel.y = 53f;
		}
		hoverTime += Global.spf;
		hoverExhaust.changePos(exhaustPos());
		hoverExhaust.xDir = character.getAxlXDir();

		if ((hoverTime > 2f && !character.isWhiteAxl()) ||
			hoverTime > 0.1 && (
				!Options.main.axlHoverHeld && character.player.input.isPressed("jump", character.player) ||
				Options.main.axlHoverHeld && !character.player.input.isHeld("jump", character.player)
			)
		) {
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
		if (character.vel.y > 0) {
			character.vel.y = 0;
		}
		hoverExhaust = new Anim(exhaustPos(), "hover_exhaust", character.getAxlXDir(), base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
		hoverExhaust.setzIndex(-2000001L);
		if (character.ownedByLocalPlayer) {
			sound = character.playSound("Axlhover", forcePlay: false, sendRpc: true);
		}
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
