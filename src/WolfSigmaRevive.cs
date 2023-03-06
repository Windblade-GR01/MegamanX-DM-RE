using System;
using System.Collections.Generic;

namespace MMXOnline;

public class WolfSigmaRevive : CharState
{
	public int state;

	public ExplodeDieEffect explodeDieEffect;

	public bool groundStart;

	private Point destPos;

	private float speed = 1f;

	public WolfSigmaRevive(ExplodeDieEffect explodeDieEffect)
		: base("head_intro")
	{
		this.explodeDieEffect = explodeDieEffect;
	}

	public override void update()
	{
		base.update();
		speed = 1f;
		if (Global.debug && Global.input.isHeld("special1", base.player))
		{
			speed = 10f;
			stateTime += Global.spf * speed;
		}
		if (state == 0)
		{
			if (explodeDieEffect == null || explodeDieEffect.destroyed)
			{
				state = 1;
			}
		}
		else if (state == 1)
		{
			character.visible = true;
			if (character.grounded || groundStart)
			{
				character.sigmaHeadGroundCamCenterPos = character.getCamCenterPos();
				state = 2;
				stateTime = 0f;
			}
			else
			{
				character.useGravity = true;
				character.immuneToKnockback = false;
			}
		}
		else if (state == 2)
		{
			if (stateTime > 1f)
			{
				character.immuneToKnockback = true;
				character.useGravity = false;
				character.grounded = false;
				character.collider.isTrigger = true;
				float destY = Math.Max(character.pos.y - 140f, Global.level.getTopScreenY(character.pos.y) + 30f);
				int headH = 20;
				CollideData hit = Global.level.raycast(character.pos.addxy(0f, -5f), new Point(character.pos.x, Global.level.getTopScreenY(character.pos.y)), new List<Type> { typeof(Wall) });
				if (hit != null)
				{
					destPos = new Point(character.pos.x, Math.Max(destY, hit.getHitPointSafe().y + (float)headH));
				}
				else
				{
					destPos = new Point(character.pos.x, destY);
				}
				stateTime = 0f;
				state = 3;
				if (Global.level.gameMode is not RaidBoss) {
					character.addMusicSource("wolfsigma", character.pos.addxy(0f, -75f), moveWithActor: false);
					RPC.actorToggle.sendRpc(character.netId, RPCActorToggleType.AddWolfSigmaMusicSource);
				}
			}
		}
		else if (state == 3)
		{
			if (character.pos.y > destPos.y)
			{
				character.incPos(new Point(0f, -50f * Global.spf * speed));
				return;
			}
			character.changePos(destPos);
			if (stateTime >= 2.9f)
			{
				stateTime = 0f;
				state = 4;
			}
		}
		else if (state == 4)
		{
			if ((double)stateTime > 1.2 && character.head == null)
			{
				character.head = new WolfSigmaHead(destPos, base.player, base.player.getNextActorNetId(), ownedByLocalPlayer: true, rpc: true);
				character.leftHand = new WolfSigmaHand(destPos.addxy(-85f, 25f), base.player, isLeft: true, base.player.getNextActorNetId(), ownedByLocalPlayer: true, rpc: true);
				character.rightHand = new WolfSigmaHand(destPos.addxy(85f, 25f), base.player, isLeft: false, base.player.getNextActorNetId(), ownedByLocalPlayer: true, rpc: true);
			}
			if (stateTime > 4f)
			{
				character.frameSpeed = 1f;
			}
			if (stateTime > 4.5f)
			{
				base.player.health = 1f;
				character.addHealth(base.player.maxHealth);
				state = 5;
			}
		}
		else if (state == 5 && base.player.health >= base.player.maxHealth)
		{
			base.player.weapons.Add(new WolfSigmaHandWeapon(base.player, character.leftHand));
			base.player.weapons.Add(new WolfSigmaHeadWeapon());
			base.player.weapons.Add(new WolfSigmaHandWeapon(base.player, character.rightHand));
			base.player.weaponSlot = 1;
			character.changeState(new WolfSigma(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.stopMoving();
		character.visible = false;
		character.useGravity = false;
		character.isHyperSigma = true;
		character.frameSpeed = 0f;
		character.immuneToKnockback = true;
		Global.level.addGameObjectToGrid(character);
		groundStart = false;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		player.shieldHealth = 8 * player.getHealthModifier();
	}
}
