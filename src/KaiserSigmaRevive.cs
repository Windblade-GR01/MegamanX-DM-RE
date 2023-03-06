namespace MMXOnline;

public class KaiserSigmaRevive : CharState
{
	private int state;

	public ExplodeDieEffect explodeDieEffect;

	public Point spawnPoint;

	private float alphaTime;

	public KaiserSigmaRevive(ExplodeDieEffect explodeDieEffect, Point spawnPoint)
		: base("kaiser_enter")
	{
		this.explodeDieEffect = explodeDieEffect;
		this.spawnPoint = spawnPoint;
	}

	public override void update()
	{
		base.update();
		if (state == 0)
		{
			if (explodeDieEffect == null || explodeDieEffect.destroyed)
			{
				state = 1;
				if (Global.level.gameMode is not RaidBoss) {
					character.addMusicSource("kaisersigma", character.pos, moveWithActor: true);
					RPC.actorToggle.sendRpc(character.netId, RPCActorToggleType.AddKaiserSigmaMusicSource);
				}
				character.visible = true;
				character.changePos(spawnPoint);
			}
		}
		else if (state == 1)
		{
			alphaTime += Global.spf;
			if ((double)alphaTime >= 0.2)
			{
				character.alpha = 0.2f;
			}
			if ((double)alphaTime >= 0.4)
			{
				character.alpha = 0.4f;
			}
			if ((double)alphaTime >= 0.6)
			{
				character.alpha = 0.6f;
			}
			if ((double)alphaTime >= 0.8)
			{
				character.alpha = 0.8f;
			}
			if (alphaTime >= 1f)
			{
				character.alpha = 1f;
			}
			if (character.alpha >= 1f)
			{
				character.alpha = 1f;
				character.frameSpeed = 1f;
				state = 2;
			}
		}
		else if (state == 2)
		{
			if (Global.debug && base.player.input.isPressed("special1", base.player))
			{
				character.frameIndex = character.sprite.frames.Count - 1;
			}
			if (character.isAnimOver())
			{
				state = 3;
			}
		}
		else if (state == 3)
		{
			if (stateTime > 0.5f)
			{
				base.player.health = 1f;
				character.addHealth(base.player.maxHealth);
				state = 4;
			}
		}
		else if (state == 4)
		{
			if (Global.debug && base.player.input.isPressed("special1", base.player))
			{
				base.player.health = base.player.maxHealth;
			}
			if (base.player.health >= base.player.maxHealth)
			{
				character.invulnTime = 0.5f;
				character.useGravity = false;
				character.stopMoving();
				character.grounded = false;
				character.canBeGrounded = false;
				character.changeState(new KaiserSigmaIdleState(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.syncScale = true;
		character.isHyperSigma = true;
		character.frameIndex = 0;
		character.frameSpeed = 0f;
		character.immuneToKnockback = true;
		character.alpha = 0f;
		base.player.sigmaAmmo = base.player.sigmaMaxAmmo;
		if (character.kaiserExhaustL == null)
		{
			character.kaiserExhaustL = new Anim(character.pos, "sigma3_kaiser_exhaust", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				visible = false
			};
		}
		if (character.kaiserExhaustR == null)
		{
			character.kaiserExhaustR = new Anim(character.pos, "sigma3_kaiser_exhaust", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				visible = false
			};
		}
	}
}
