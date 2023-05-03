using SFML.Graphics;

namespace MMXOnline;

public class HyperZeroStart : CharState
{
	public float radius = 200f;

	public float time;

	private Anim drWilyAnim;

	public HyperZeroStart(int type)
		: base((type == 2) ? "hyper_start3" : (type == 1) ? "hyper_start2" : "hyper_start", "", "", "")
	{
		invincible = true;
	}

	public override void update()
	{
		base.update();
		if (time == 0f)
		{
			if (radius >= 0f)
			{
				radius -= Global.spf * 200f;
				return;
			}
			time = Global.spf;
			radius = 0f;
			if (base.player.isZBusterZero())
			{
				character.blackZeroTime = 9999f;
				RPC.actorToggle.sendRpc(character.netId, RPCActorToggleType.ActivateBlackZero2);
			}
			else if (base.player.zeroHyperMode == 0)
			{
				character.blackZeroTime = character.maxHyperZeroTime + 1f;
				RPC.setHyperZeroTime.sendRpc(character.player.id, character.blackZeroTime, 0);
			}
			else if (base.player.zeroHyperMode == 1)
			{
				character.awakenedZeroTime = Global.spf;
				RPC.setHyperZeroTime.sendRpc(character.player.id, character.awakenedZeroTime, 2);
			}
			else if (base.player.zeroHyperMode == 2)
			{
				character.isNightmareZero = true;
			}
			character.playSound("ching");
			if (character.ownedByLocalPlayer) {
				character.useAllSubTanks();
			}
			//character.fillHealthToMax();
		}
		else
		{
			time += Global.spf;
			if (time > 1.25f)
			{
				character.changeState(new Idle(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.chargeTime = 0;
		if (!character.hyperZeroUsed)
		{
			if (base.player.isZBusterZero())
			{
				character.player.scrap -= character.hyperZeroCost;
				drWilyAnim = new Anim(character.pos.addxy(50 * character.xDir, 0f), "LightX3", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
				drWilyAnim.fadeIn = true;
				character.playSound("BlackZeroEntry", forcePlay: false, sendRpc: true);
			}
			else if (base.player.zeroHyperMode == 0)
			{
				character.player.scrap -= character.hyperZeroCost;
				drWilyAnim = new Anim(character.pos.addxy(50 * character.xDir, 0f), "LightX3", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
				drWilyAnim.fadeIn = true;
				character.playSound("BlackZeroEntry", forcePlay: false, sendRpc: true);

			}
			else if (base.player.zeroHyperMode == 1)
			{
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus1", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus2", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus3", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus4", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus5", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				//drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus6", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_virus7", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim = new Anim(character.pos.addxy(0f * character.xDir, 0f), "zero_viruseffectx5", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				drWilyAnim.fadeIn = true;
				drWilyAnim.blink = true;
				character.player.scrap -= character.hyperZeroCost;
				character.playSound("AwakenedZeroEntry", forcePlay: false, sendRpc: true);
				//character.player.awakenedScrapEnd = character.player.scrap - 10;
			}
			else if (base.player.zeroHyperMode == 2)
			{
				drWilyAnim = new Anim(character.pos.addxy(30 * character.xDir, -30f), "gate", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
				drWilyAnim.fadeIn = true;
				drWilyAnim.blink = true;
				character.player.scrap -= character.hyperZeroCost;
				character.playSound("NightmareZeroEntry", forcePlay: false, sendRpc: true);
				//character.player.awakenedScrapEnd = character.player.scrap - 10;
			}
			character.hyperZeroUsed = true;
		}
		character.useGravity = false;
		character.vel = default(Point);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		drWilyAnim?.destroySelf();
		if (character != null)
		{
			character.invulnTime = 0.5f;
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Point pos = character.getCenterPos();
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: false, Color.White, 5f, character.zIndex + 1, isWorldPos: true, Color.White);
	}
}
