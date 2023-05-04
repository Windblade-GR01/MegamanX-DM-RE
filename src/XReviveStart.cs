using System;

namespace MMXOnline;

public class XReviveStart : CharState
{
	public float boxHeight;

	public float boxOffset = 30f;

	private const float boxSpeed = 90f;

	public string dialogLine1Content = "X, I gave you the power to grow";

	public string dialogLine2Content = "stronger than you could have ever imagined.";

	public string dialogLine3Content = "Now, activate your unlimited";

	public string dialogLine4Content = "evolutionary potential!";

	public int dialogType;

	public float dialogTime;

	public string dialogLine1 = "";

	public string dialogLine2 = "";

	private int frameCount;

	public int state;

	private int dialogIndex;

	private float subStateTime;

	private Anim drLightAnim;

	public XReviveStart()
		: base("revive_start")
	{
		invincible = true;
		dialogType = Helpers.randomRange(0, 1);
		if (dialogType == 1)
		{
			dialogLine3Content = "You are the world's one true hope,";
			dialogLine4Content = "X...";
		}
	}

	public bool cancellable()
	{
		if (stateTime > 1.8f)
		{
			return true;
		}
		return false;
	}

	public override void update()
	{
		base.update();
		if (player.hasUltimateArmor()) {
			character.changeState(new XRevive(), forceChange: true);
			return;
		}
		if (cancellable() && (Global.input.isPressed("special1", base.player))) {
			character.changeState(new XRevive(), forceChange: true);
			return;
		}
		if (drLightAnim != null && drLightAnim.isAnimOver() && drLightAnim.sprite.name == "drlight")
		{
			drLightAnim.changeSprite("drlight_talk", resetFrame: true);
		}
		if (state == 0)
		{
			boxHeight += Global.spf * 90f;
			boxOffset -= Global.spf * 90f * 0.5f;
			if (boxHeight > 60f)
			{
				state = 1;
				frameCount = 0;
				boxOffset = 0f;
				boxHeight = 60f;
			}
		}
		else if (state == 1)
		{
			if (drLightAnim != null) {
				drLightAnim.frameSpeed = 1f;
			}
			dialogTime += Global.spf;
			float dialogWaitTime = 0.03f;
			if (dialogIndex == 2)
			{
				dialogWaitTime = 0.325f;
			}
			else if (frameCount % 5 == 0)
			{
				Global.playSound("text");
			}
			frameCount++;
			if (dialogTime > dialogWaitTime)
			{
				dialogTime = 0f;
				if (dialogLine1.Length < dialogLine1Content.Length)
				{
					dialogLine1 += dialogLine1Content[dialogIndex];
				}
				else
				{
					if (dialogLine2.Length >= dialogLine2Content.Length)
					{
						state = 2;
						return;
					}
					dialogLine2 += dialogLine2Content[dialogIndex - dialogLine1Content.Length];
				}
				dialogIndex++;
			}
		}
		else if (state == 2)
		{
			if (drLightAnim != null) {
				drLightAnim.frameSpeed = 0f;
				drLightAnim.frameIndex = 0;
			}
			subStateTime += Global.spf;
			if (subStateTime > 1.75f)
			{
				state = 3;
				dialogLine1 = "";
				dialogLine2 = "";
				dialogIndex = 0;
				subStateTime = 0f;
			}
		}
		else if (state == 3)
		{
			if (drLightAnim != null) {
				drLightAnim.frameSpeed = 1f;
			}
			dialogTime += Global.spf;
			float dialogWaitTime2 = 0f;
			if (dialogType == 0)
			{
				dialogWaitTime2 = 0f;
				if (dialogIndex < 4)
				{
					dialogWaitTime2 = 0.03f;
					if (Global.frameCount % 5 == 0)
					{
						Global.playSound("text");
					}
				}
				else if (dialogIndex == 4)
				{
					dialogWaitTime2 = 0.4f;
				}
				else if (Global.frameCount % 5 == 0)
				{
					Global.playSound("text");
				}
			}
			else
			{
				dialogWaitTime2 = 0.03f;
				if (dialogIndex == dialogLine3Content.Length)
				{
					dialogWaitTime2 = 0.4f;
				}
				else if (Global.frameCount % 5 == 0)
				{
					Global.playSound("text");
				}
			}
			if (dialogTime > dialogWaitTime2)
			{
				dialogTime = 0f;
				if (dialogLine1.Length < dialogLine3Content.Length)
				{
					dialogLine1 += dialogLine3Content[dialogIndex];
				}
				else
				{
					if (dialogLine2.Length >= dialogLine4Content.Length)
					{
						state = 4;
						return;
					}
					dialogLine2 += dialogLine4Content[dialogIndex - dialogLine3Content.Length];
				}
				dialogIndex++;
			}
		}
		else if (state == 4 && drLightAnim != null)
		{
			drLightAnim.frameSpeed = 0f;
			drLightAnim.frameIndex = 0;
		}
		if (stateTime > 2f)
		{
			character.unpoShotCount = Math.Max(character.unpoShotCount, 1);
		}
		if (stateTime > 3.75f)
		{
			character.unpoShotCount = Math.Max(character.unpoShotCount, 2);
		}
		if (stateTime > 5.75f)
		{
			character.unpoShotCount = Math.Max(character.unpoShotCount, 3);
		}
		if (stateTime > 7.75f)
		{
			character.unpoShotCount = Math.Max(character.unpoShotCount, 4);
			character.changeState(new XRevive(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!player.hasUltimateArmor()) {
			drLightAnim = new Anim(character.pos.addxy(30 * character.xDir, -15f), "drlight", -character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			drLightAnim.blink = true;
		}
		int busterIndex = base.player.weapons.FindIndex((Weapon w) => w is Buster);
		if (busterIndex >= 0)
		{
			base.player.changeWeaponSlot(busterIndex);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		if (drLightAnim != null) {
			drLightAnim.destroySelf();
		//character.playSound("UPintro", forcePlay: false, sendRpc: true);
		}
	}
}
