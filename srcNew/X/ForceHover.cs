namespace MMXOnline;

public class ForceHover : CharState
{
	private float hoverTime;
	private int startXDir;
	public SoundWrapper sound;

	public ForceHover()
		: base("force_hov", "force_hov_shoot", "", "")
	{
	}

	public override void update()
	{
		base.update();
		airCode();
		character.xDir = startXDir;
		Point inputDir = base.player.input.getInputDir(base.player);
		if (inputDir.x == (float)character.xDir)
		{
			if (!sprite.StartsWith("force_hov_forward"))
			{
				sprite = "force_hov_forward";
				shootSprite = sprite + "_shoot";
				character.changeSpriteFromName(sprite, resetFrame: true);
			}
		}
		else if (inputDir.x == (float)(-character.xDir))
		{
			if (base.player.input.isHeld("jump", base.player))
			{
				if (!sprite.StartsWith("force_hov_backward"))
				{
					sprite = "force_hov_backward";
					shootSprite = sprite + "_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			}
			else
			{
				character.xDir = -character.xDir;
				startXDir = character.xDir;
				if (!sprite.StartsWith("force_hov_forward"))
				{
					sprite = "force_hovering_forward";
					shootSprite = sprite + "_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			}
		}
		else if (sprite != "force_hov" && player.hasBootsArmor((int)ArmorId.Force))
		{
			sprite = "force_hov";
			shootSprite = sprite + "_shoot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		if (character.vel.y < 0f)
		{
			character.vel.y += Global.spf * Global.level.gravity;
			if (character.vel.y > 0f)
			{
				character.vel.y = 0f;
			}
		}
		if (character.gravityWellModifier > 1f)
		{
			character.vel.y = 53f;
		}
		hoverTime += Global.spf;
		if (hoverTime > 2f || character.player.input.isPressed("jump", character.player))
		{
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel = default(Point);
		startXDir = character.xDir;
		if(stateTime <= 0.1f){
		sound = character.playSound("UAHover", forcePlay: false, sendRpc: true);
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
		RPC.stopSound.sendRpc("UAHover", character.netId);
	}
}