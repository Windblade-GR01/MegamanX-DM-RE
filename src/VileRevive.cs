using SFML.Graphics;

namespace MMXOnline;

public class VileRevive : CharState
{
	public float radius = 200f;

	private Anim drDopplerAnim;

	private bool isMK5;

	public float hpTimer = 1;

	public VileRevive(bool isMK5)
		: base(isMK5 ? "revive_to5" : "revive")
	{
		invincible = true;
		this.isMK5 = isMK5;
	}

	public override void update()
	{
		base.update();
		if (radius >= 0f)
		{
			radius -= Global.spf * 150f;
		}
		if (character.frameIndex < 2)
		{
			if (Global.frameCount % 4 < 2)
			{
				character.addRenderEffect(RenderEffectType.Flash);
			}
			else
			{
				character.removeRenderEffect(RenderEffectType.Flash);
			}
		}
		else
		{
			character.removeRenderEffect(RenderEffectType.Flash);
		}
		if (character.frameIndex == 7 && !once)
		{
			character.playSound("ching");
			base.player.health = 1f; 
			character.addHealth(base.player.maxHealth);
			once = true;
		}
		if (character.frameIndex >= 7 && player.shieldHealth < player.getShieldlMaxHealth()) {
			if (hpTimer > 0.05) {
				player.shieldHealth += player.getHealthModifier();
				hpTimer = 0;
			} else {
				hpTimer += Global.spf;
			}
		}
		if (character.ownedByLocalPlayer)
		{
			if (character.isAnimOver())
			{
				setFlags();
				character.changeState(new Fall(), forceChange: true);
			}
		}
		else if (character?.sprite?.name != null && !character.sprite.name.EndsWith("_revive") && !character.sprite.name.EndsWith("_revive_to5") && radius <= 0f)
		{
			setFlags();
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public void setFlags()
	{
		if (!isMK5)
		{
			character.vileForm = 1;
		}
		else
		{
			character.vileForm = 2;
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.playSound("revive");
		character.destroyMusicSource();
		character.addMusicSource("drdoppler", character.getCenterPos(), moveWithActor: false);
		if (!isMK5)
		{
			drDopplerAnim = new Anim(character.pos.addxy(30 * character.xDir, -15f), "drdoppler", -character.xDir, null, destroyOnEnd: false);
			drDopplerAnim.fadeIn = true;
			drDopplerAnim.blink = true;
		}
		else if (character.vileStartRideArmor != null)
		{
			character.vileStartRideArmor.ownedByMK5 = true;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		setFlags();
		character.removeRenderEffect(RenderEffectType.Flash);
		Global.level.delayedActions.Add(new DelayedAction(delegate
		{
			character.destroyMusicSource();
		}, 0.75f));
		drDopplerAnim?.destroySelf();
		if (character != null)
		{
			character.invulnTime = 0.5f;
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (character.ownedByLocalPlayer && !(radius <= 0f))
		{
			Point pos = character.getCenterPos();
			DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: false, Color.White, 5f, character.zIndex + 1, isWorldPos: true, Color.White);
		}
	}
}
