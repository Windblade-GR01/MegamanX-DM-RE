namespace MMXOnline;

public class KKnuckleParryStartState : CharState
{
	public KKnuckleParryStartState()
		: base("parry_start", "", "", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (stateTime < 0.1f)
		{
			character.turnToInput(base.player.input, base.player);
		}
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}

	public void counterAttack(Player damagingPlayer, Actor damagingActor, float damage)
	{
		Actor counterAttackTarget = null;
		if (damagingActor is GenericMeleeProj gmp)
		{
			counterAttackTarget = gmp.owningActor;
		}
		if (counterAttackTarget == null)
		{
			counterAttackTarget = damagingPlayer?.character ?? damagingActor;
		}
		bool stunnableParry = damagingActor is Projectile proj && proj.canBeParried();
		Character chr = default(Character);
		int num;
		if (counterAttackTarget != null && character.pos.distanceTo(counterAttackTarget.pos) < 75f)
		{
			chr = counterAttackTarget as Character;
			num = ((chr != null) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (stunnableParry ? 1u : 0u)) != 0)
		{
			if (!chr.ownedByLocalPlayer)
			{
				RPC.actorToggle.sendRpc(chr.netId, RPCActorToggleType.ChangeToParriedState);
			}
			else
			{
				chr.changeState(new ParriedState(), forceChange: true);
			}
		}
		character.playSound("zeroParry", forcePlay: false, sendRpc: true);
		character.changeState(new KKnuckleParryMeleeState(counterAttackTarget), forceChange: true);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.parryCooldown = character.maxParryCooldown;
	}

	public bool canParry(Actor damagingActor)
	{
		if (!(damagingActor is Projectile))
		{
			return false;
		}
		return character.frameIndex == 0;
	}
}
