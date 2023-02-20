namespace MMXOnline;

public class XUPParryMeleeState : CharState
{
	private Actor counterAttackTarget;

	private float damage;

	public XUPParryMeleeState(Actor counterAttackTarget, float damage)
		: base("unpo_parry_attack", "", "", "")
	{
		invincible = true;
		this.counterAttackTarget = counterAttackTarget;
		this.damage = damage;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (counterAttackTarget != null)
		{
			character.turnToPos(counterAttackTarget.pos);
			if (character.pos.distanceTo(counterAttackTarget.pos) < 350f && character.frameIndex >= 4 && !once && character.pos.distanceTo(counterAttackTarget.pos) > 10f)
			{
				character.moveToPos(counterAttackTarget.pos, 350f);
			}
		}
		Point? shootPos = character.getFirstPOI("melee");
		if (!once && shootPos.HasValue)
		{
			once = true;
			new UPParryMeleeProj(new XUPParry(), shootPos.Value, character.xDir, damage, base.player, base.player.getNextActorNetId(), rpc: true);
			character.playSound("upParryAttack", forcePlay: false, sendRpc: true);
			character.shakeCamera(sendRpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.parryCooldown = character.maxParryCooldown;
	}
}
