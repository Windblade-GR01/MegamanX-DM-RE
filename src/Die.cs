using System.Collections.Generic;

namespace MMXOnline;

public class Die : CharState
{
	private bool once;

	private bool sigmaHasMavericks;

	private bool isLastStand;

	public Die()
		: base("die")
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);

		if (character.ownedByLocalPlayer) {
			isLastStand = character.isLastStand;
		}
		
		character.useGravity = false;
		character.stopMoving();
		character.stopCharge();
		new Anim(character.pos.addxy(0f, -12f), "die_sparks", 1, null, destroyOnEnd: true);
		character.stingChargeTime = 0f;
		character.removeBarrier();
		character.sniperMissileProj?.destroySelf();
		character.sniperMissileProj = null;
		if (character.ownedByLocalPlayer && character.player.isDisguisedAxl)
		{
			character.player.revertToAxlDeath();
			character.changeSpriteFromName("die", resetFrame: true);
		}
		base.player.lastDeathWasVileMK2 = character.isVileMK2;
		base.player.lastDeathWasLastStand = character.isLastStand;
		base.player.lastDeathWasSigmaHyper = character.isHyperSigma;
		base.player.lastDeathWasXHyper = character.isHyperX;
		base.player.lastDeathPos = character.getCenterPos();
		if (base.player.isAI)
		{
			base.player.selectedRAIndex = Helpers.randomRange(0, 3);
		}
		sigmaHasMavericks = base.player.isSigma && base.player.mavericks.Count > 0;
		if (base.player.isSigma && character.isHyperSigma)
		{
			base.player.destroyCharacter();
			Global.serverClient?.rpc(RPC.destroyCharacter, (byte)base.player.id);
			Anim anim = new Anim(character.pos, "sigma_wolf_head_drop", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			anim.useGravity = true;
			anim.ttl = 3f;
			anim.blink = true;
			anim.collider.wallOnly = true;
			ExplodeDieEffect ede = new ExplodeDieEffect(base.player, character.pos, character.pos, "empty", 1, character.zIndex, isExploderVisible: false, 20, 3f, isMaverick: false);
			ede.host = anim;
			Global.level.addEffect(ede);
		}
	}

	public override void onExit(CharState newState)
	{
	}

	public override void update()
	{
		character.xPushVel = 0f;
		character.vel.x = 0f;
		character.vel.y = 0f;
		base.update();
		if (sigmaHasMavericks)
		{
			if (stateTime > 0.75f && !once)
			{
				once = true;
				base.player.destroySigmaEffect();
				character.visible = false;
			}
			if (!once)
			{
				return;
			}
			if (!base.player.isTagTeam())
			{
				foreach (Weapon item in new List<Weapon>(base.player.weapons))
				{
					if (item is MaverickWeapon mw && mw.maverick != null)
					{
						mw.maverick.changeState(new MExit(mw.maverick.pos, isRecall: true), ignoreCooldown: true);
					}
				}
			}
			base.player.destroySigma();
		}
		else if (base.player.isVile || base.player.isSigma)
		{
			if (stateTime > 0.75f && !once)
			{
				once = true;
				character.visible = false;
				base.player.explodeDieStart();
			}
			if (stateTime > 2.25f)
			{
				if (isLastStand) {
					Point pos = new(character.pos.x, character.pos.y - 20);
					new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), pos, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
					character.playSound("necroburst", forcePlay: false, sendRpc: true);
				}
				destroyRideArmor();
				base.player.explodeDieEnd();
			}
		}
		else if (stateTime > 0.75f)
		{
			destroyRideArmor();
			base.player.destroyCharacter();
			Global.serverClient?.rpc(RPC.destroyCharacter, (byte)base.player.id);
		}
	}

	public void destroyRideArmor()
	{
		if (character.vileStartRideArmor != null)
		{
			character.vileStartRideArmor.selfDestructTime = Global.spf;
			RPC.actorToggle.sendRpc(character.vileStartRideArmor.netId, RPCActorToggleType.StartMechSelfDestruct);
		}
	}
}
