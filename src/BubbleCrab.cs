using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class BubbleCrab : Maverick
{
	public BCrabShieldProj shield;

	public List<BCrabSummonCrabProj> crabs = new List<BCrabSummonCrabProj>();

	public bool lastFrameWasUnderwater;

	private float clawSoundTime;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.BCrabGeneric, 143);
	}

	public BubbleCrab(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		weapon = getWeapon();
		awardWeaponId = WeaponIds.BubbleSplash;
		weakWeaponId = WeaponIds.SpinWheel;
		weakMaverickWeaponId = WeaponIds.WheelGator;
		netActorCreateId = NetActorCreateId.BubbleCrab;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref clawSoundTime);
		if (sprite.name.Contains("jump_attack") && clawSoundTime == 0f)
		{
			clawSoundTime = 0.03f;
			playSound("bcrabClaw");
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (sprite.name.Contains("jump_attack") && shield != null)
		{
			shield.destroySelf();
			shield = null;
		}
		if (shield != null)
		{
			if (shield.destroyed)
			{
				shield = null;
			}
			else
			{
				shield.changePos(getCenterPos());
			}
		}
		if (shield == null)
		{
			rechargeAmmo(1f);
		}
		bool floating = false;
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			bool isJumping = state is MFall || state is MJump;

			if (state is MIdle || state is MRun || isJumping)
			{
				if (base.input.isPressed("shoot", player))
				{
					changeState(new BCrabShootState());
				}
				else if (base.input.isPressed("special1", player))
				{
					changeState(getSpecialState());
				}
				else if (base.input.isPressed("dash", player) && !isJumping)
				{
					changeState(new BCrabClawState());
				}
			}
			if ((state is MJump || state is MFall) && base.input.isPressed("dash", player))
			{
				changeState(new BCrabClawJumpState());
			}
			float floatY = -150f;
			if ((state is MJump || state is MFall) && !grounded)
			{
				if (isUnderwater() && shield != null)
				{
					if (base.input.isHeld("jump", player) && vel.y > floatY)
					{
						vel.y = floatY;
						if (state is MFall)
						{
							floating = true;
							changeSpriteFromName("jump", resetFrame: true);
						}
					}
				}
				else if (lastFrameWasUnderwater && base.input.isHeld("jump", player) && base.input.isHeld("up", player))
				{
					vel.y = -425f;
				}
			}
		}
		if (!floating && state is MFall && vel.y > 0f)
		{
			changeSpriteFromName("fall", resetFrame: true);
		}
		lastFrameWasUnderwater = isUnderwater() && shield != null;
	}

	public MaverickState getSpecialState()
	{
		if (shield == null && ammo >= 8f)
		{
			return new BCrabShieldStartState();
		}
		if (crabs.Count < 3)
		{
			return new BCrabSummonState();
		}
		return null;
	}

	public override string getMaverickPrefix()
	{
		return "bcrab";
	}

	public override MaverickState[] summonerStates() {
		var shootState = new BCrabShootState();
		return new MaverickState[] {
			shootState,
			shootState,
			new BCrabClawState(),
			new BCrabSummonState()
		};
	}

	public override MaverickState[] aiAttackStates() {
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (enemyDist <= 30) {
			return new MaverickState[] {
				new BCrabShootState(),
				getSpecialState(),
			};
		}
		return new MaverickState[]
		{
			new BCrabShootState(),
			getSpecialState(),
			new BCrabClawState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("jump_attack"))
		{
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.BCrabClaw, player,
				1f, 26, 0.15f,
				owningActor: this
			);
		}
		return null;
	}

	public override void onDestroy()
	{
		base.onDestroy();
		shield?.destroySelf();
		foreach (BCrabSummonCrabProj item in crabs.ToList())
		{
			item?.destroySelf();
		}
		crabs.Clear();
	}
}
