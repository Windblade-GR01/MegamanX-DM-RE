using System.Collections.Generic;

namespace MMXOnline;

public class BlastHornet : Maverick
{
	public BHornetCursorProj cursor;

	public Sprite wings;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.BHornetGeneric, 158);
	}

	public BlastHornet(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(BHornetShootState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		stateCooldowns.Add(typeof(BHornetShootCursorState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.25f));
		stateCooldowns.Add(typeof(BHornetShoot2State), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0f));
		stateCooldowns.Add(typeof(BHornetStingState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.5f));
		weapon = getWeapon();
		wings = Global.sprites["bhornet_wings"].clone();
		canFly = true;
		awardWeaponId = WeaponIds.ParasiticBomb;
		weakWeaponId = WeaponIds.GravityWell;
		weakMaverickWeaponId = WeaponIds.GravityBeetle;
		netActorCreateId = NetActorCreateId.BlastHornet;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		isTough = true;
	}

	public override void update()
	{
		base.update();
		wings.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (cursor != null && cursor.destroyed)
		{
			cursor = null;
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MIdle || state is MRun)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(new BHornetShootState(isGrounded: true));
			}
			else if (base.input.isPressed("special1", player))
			{
				MaverickState specialState = getSpecialState();
				if (specialState != null) {
					changeState(specialState);
				}
			}
		}
		else
		{
			if (!(state is MJump) && !(state is MFall) && !(state is MFly))
			{
				return;
			}
			if (base.input.isPressed("shoot", player))
			{
				changeState(new BHornetShootState(isGrounded: false));
			}
			else if (base.input.isPressed("special1", player))
			{
				MaverickState specialState = getSpecialState();
				if (specialState != null)
				{
					changeState(specialState);
				}
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new BHornetStingState());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "bhornet";
	}

	public override MaverickState[] summonerStates() {
		return new MaverickState[] {
			new BHornetShootState(true),
			new BHornetShootCursorState(true),
			new BHornetShoot2State(cursor?.target),
			new BHornetStingState()
		};
	}

	public MaverickState getSpecialState()
	{
		if (cursor != null)
		{
			if (cursor.target != null)
			{
				return new BHornetShoot2State(cursor.target);
			}
			return null;
		}
		return new BHornetShootCursorState(grounded);
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] aiAttackStates()
	{
		if (grounded) {
			return new MaverickState[] {
				new BHornetShootState(grounded),
				getSpecialState()
			};
		} else {
			return new MaverickState[] {
				new BHornetShootState(grounded),
				getSpecialState(),
				new BHornetStingState()
			};
		}
	}

	public Point? getWingPOI(out string tag)
	{
		tag = "";
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			for (int i = 0; i < sprite.getCurrentFrame().POITags.Count; i++)
			{
				tag = sprite.getCurrentFrame().POITags[i];
				if (tag == "wings")
				{
					return getFirstPOIOffsetOnly(i);
				}
			}
		}
		return null;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		string tag;
		Point? wingsPOI = getWingPOI(out tag);
		if (wingsPOI.HasValue && tag == "wings")
		{
			wings.draw(wings.frameIndex, pos.x + (float)xDir * wingsPOI.Value.x, pos.y + wingsPOI.Value.y, xDir, 1, null, alpha, 1f, 1f, zIndex - 100, null, 0f, null, useFrameOffsets: true);
		}
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.EndsWith("_stinger_attack"))
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.BHornetSting, player, 4f, 26, 0.5f, this);
		}
		return null;
	}
}
