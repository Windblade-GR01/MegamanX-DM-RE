using System.Collections.Generic;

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
		// Stun enemy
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
		if (Helpers.randomRange(0, 1) == 0)
				{
					character.playSound("zeroParry", forcePlay: false, sendRpc: true);
				}
				else
				{
					character.playSound("zeroParry2", forcePlay: false, sendRpc: true);
				}
		character.changeState(new KKnuckleParryMeleeState(counterAttackTarget), forceChange: true);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		//character.parryCooldown = character.maxParryCooldown;
	}

	public bool canParry(Actor damagingActor) {
		if (player.isRaidBoss) {
			return true;
		}
		if (damagingActor is Projectile proj && (Damager.isDot(proj.projId) || !canParryId(proj.projId))) {
			return false;
		}
		return character.frameIndex == 0;
	}

	public bool canParryId(int projId) {
		return projId switch {
			(int)NewProjIds.MegaCrush => false,
			(int)NewProjIds.MegaCrushOverclock => false,
			(int)NewProjIds.EnemyTracer => false,
			(int)NewProjIds.EnemyTracerOverclock => false,
			(int)NewProjIds.SelfDmg => false,
			(int)ProjIds.ItemTracer => false,
			(int)ProjIds.GigaCrush => false,
			(int)ProjIds.Rekkoha => false,
			(int)ProjIds.Rakuhouha => false,
			(int)ProjIds.CFlasher => false,
			(int)ProjIds.DarkHold => false,
			(int)ProjIds.ShinMessenkou => false,
			(int)ProjIds.Sigma2Ball2 => false,
			_=> true
		};
	}
}
