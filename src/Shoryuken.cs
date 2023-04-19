namespace MMXOnline;

public class Shoryuken : CharState
{
	private bool jumpedYet;

	private float timeInWall;

	private bool isUnderwater;

	private Anim anim;

	private float projTime;

	public Shoryuken(bool isUnderwater)
		: base("shoryuken", "", "")
	{
		this.isUnderwater = isUnderwater;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		character.shoryukenCooldownTime = character.maxShoryukenCooldownTime;

		if (character.isUnderwater() && anim != null)
		{
			anim.visible = false;
		}
		if (character.sprite.frameIndex >= 2 && !jumpedYet)
		{
			jumpedYet = true;
			character.dashedInAir++;
			character.vel.y = (0f - character.getJumpPower()) * 1.5f;
			if (!isUnderwater)
			{
				character.playSound("shoryukenV", forcePlay: false, sendRpc: true);
			}
		}
		if (character.sprite.frameIndex == 2 && character.currentFrame.POIs.Count > 0)
		{
			character.move(new Point(character.xDir * 150, 0f));
			Point poi = character.currentFrame.POIs[0];
			Point firePos = character.pos.addxy(poi.x * (float)character.xDir, poi.y);
			if (anim == null)
			{
				anim = new Anim(firePos, "shoryuken", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			}
			else
			{
				anim.changePos(firePos);
			}
		}
		else if (character.sprite.frameIndex > 2 && anim != null)
		{
			anim.destroySelf();
			anim = null;
		}
		if (!isUnderwater)
		{
			projTime += Global.spf;
			if (projTime > 0.06f)
			{
				projTime = 0f;
				new Anim(character.getCenterPos(), "shoryuken_fade", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).vel = new Point(-character.xDir * 50, 25f);
			}
		}
		CollideData wallAbove = Global.level.checkCollisionActor(character, 0f, -10f);
		if (wallAbove != null && wallAbove.gameObject is Wall)
		{
			timeInWall += Global.spf;
			if (timeInWall > 0.1f)
			{
				character.vel.y = 1;
				character.changeState(new Fall());
				return;
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Fall());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.shoryukenCooldownTime = character.maxShoryukenCooldownTime;
		character.useGravity = true;
	}

	public override void onExit(CharState newState)
	{
		if (anim != null)
		{
			anim.destroySelf();
			anim = null;
		}
		base.onExit(newState);
		character.shoryukenCooldownTime = character.maxShoryukenCooldownTime;
		character.useGravity = true;
	}
}
