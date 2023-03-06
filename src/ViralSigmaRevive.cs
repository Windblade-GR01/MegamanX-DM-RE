namespace MMXOnline;

public class ViralSigmaRevive : CharState
{
	private int state;

	public ExplodeDieEffect explodeDieEffect;

	public ViralSigmaRevive(ExplodeDieEffect explodeDieEffect)
		: base("viral_enter")
	{
		this.explodeDieEffect = explodeDieEffect;
	}

	public override void update()
	{
		base.update();
		if (state == 0)
		{
			if (explodeDieEffect == null || explodeDieEffect.destroyed)
			{
				state = 1;
				character.frameSpeed = 1f;
				if (Global.level.gameMode is not RaidBoss) {
					character.addMusicSource("viralsigma", character.pos, moveWithActor: true);
					RPC.actorToggle.sendRpc(character.netId, RPCActorToggleType.AddViralSigmaMusicSource);
				}
				character.visible = true;
			}
		}
		else if (state == 1)
		{
			if (Global.debug && base.player.input.isPressed("special1", base.player))
			{
				character.xScale = 1f;
				character.yScale = 1f;
				state = 2;
				stateTime = 0f;
				character.frameSpeed = 0f;
				character.frameIndex = character.sprite.frames.Count - 1;
				return;
			}
			if (character.xScale < 1f)
			{
				character.xScale += Global.spf * 0.5f;
			}
			else
			{
				character.xScale = 1f;
			}
			character.yScale = character.xScale;
			if (character.loopCount > 1)
			{
				if ((float)character.frameIndex > (float)character.sprite.frames.Count * 0.5f)
				{
					character.frameSpeed = Helpers.lerp(character.frameSpeed, 0f, Global.spf * 2f);
				}
				if (character.frameIndex >= character.sprite.frames.Count - 1)
				{
					state = 2;
					stateTime = 0f;
					character.frameSpeed = 0f;
					character.frameIndex = character.sprite.frames.Count - 1;
				}
			}
		}
		else if (state == 2)
		{
			if (stateTime > 0f)
			{
				base.player.health = 1f;
				character.addHealth(base.player.maxHealth);
				state = 3;
			}
		}
		else if (state == 3)
		{
			if (Global.debug && base.player.input.isPressed("special1", base.player))
			{
				base.player.health = base.player.maxHealth;
			}
			if (base.player.health >= base.player.maxHealth)
			{
				base.player.weapons.Add(new MechaniloidWeapon(base.player, MechaniloidType.Tank));
				base.player.weapons.Add(new MechaniloidWeapon(base.player, MechaniloidType.Hopper));
				base.player.weapons.Add(new MechaniloidWeapon(base.player, MechaniloidType.Bird));
				base.player.weaponSlot = 0;
				character.frameSpeed = 1f;
				character.invulnTime = 0.5f;
				character.useGravity = false;
				character.angle = 0f;
				character.stopMoving();
				character.grounded = false;
				character.canBeGrounded = false;
				character.changeState(new ViralSigmaIdle(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.syncScale = true;
		character.isHyperSigma = true;
		character.frameSpeed = 0f;
		character.frameIndex = 0;
		character.xScale = 0f;
		character.yScale = 0f;
		character.incPos(new Point(0f, -33f));
		character.immuneToKnockback = true;
		base.player.sigmaAmmo = base.player.sigmaMaxAmmo;
	}
}
