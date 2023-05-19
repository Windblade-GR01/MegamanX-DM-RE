namespace MMXOnline;

public class XUPParryStartState : CharState
{
	public XUPParryStartState()
		: base("unpo_parry_start", "", "", "")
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
		Projectile absorbedProj = null;
		if (damagingActor is GenericMeleeProj gmp)
		{
			counterAttackTarget = gmp.owningActor;
		}
		else if (damagingActor is Projectile proj && !proj.canBeParried() && proj.shouldVortexSuck)
		{
			absorbedProj = proj;
			absorbedProj.destroySelfNoEffect(disableRpc: false, doRpcEvenIfNotOwned: true);
		}
		if (absorbedProj != null)
		{
			if (character.ownedByLocalPlayer)
			{
				bool shootProj = false;
				bool absorbThenShoot = false;
				character.playSound("upParryAbsorb", forcePlay: false, sendRpc: true);
				if (!base.player.input.isWeaponLeftOrRightHeld(base.player))
				{
					character.unpoAbsorbedProj = absorbedProj;
				}
				else
				{
					shootProj = true;
					absorbThenShoot = true;
				}
				character.refillUnpoBuster();
				character.changeState(new XUPParryProjState(absorbedProj, shootProj, absorbThenShoot), forceChange: true);
			}
			return;
		}
		if (counterAttackTarget == null)
		{
			counterAttackTarget = damagingPlayer?.character ?? damagingActor;
		}
		if (counterAttackTarget != null && character.pos.distanceTo(counterAttackTarget.pos) <= 75f && counterAttackTarget is Character chr)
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
		character.refillUnpoBuster();
		character.playSound("upParry", forcePlay: false, sendRpc: true);
		character.changeState(new XUPParryMeleeState(counterAttackTarget, damage), forceChange: true);
	}

	public bool canParry()
	{
		return player.isRaidBoss || character.frameIndex == 0;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		//character.parryCooldown = character.maxParryCooldown;
	}
}
