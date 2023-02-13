using System;

namespace MMXOnline;

public class StrikeChainHooked : CharState
{
	private float stunTime;

	private Projectile scp;

	private Point lastScpPos;

	private bool isDone;

	private bool flinch;

	private bool isWireSponge;

	public StrikeChainHooked(Projectile scp, bool flinch)
		: base(flinch ? "hurt" : "fall", flinch ? "" : "fall_shoot", flinch ? "" : "fall_attack")
	{
		this.scp = scp;
		this.flinch = flinch;
		isGrabbedState = true;
		lastScpPos = scp.pos;
		isWireSponge = scp is WSpongeSideChainProj;
	}

	public override bool canEnter(Character character)
	{
		if (!character.ownedByLocalPlayer)
		{
			return false;
		}
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character.isCCImmune())
		{
			return false;
		}
		return !character.charState.invincible;
	}

	public override bool canExit(Character character, CharState newState)
	{
		if (newState is Die)
		{
			return true;
		}
		return isDone;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;
		base.player.character.mk5RideArmorPlatform = null;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		base.player.character.useGravity = true;
	}

	public override void update()
	{
		base.update();
		Character scpChar = scp.damager?.owner?.character;
		if (scp is StrikeChainProj && scpChar != null && !isWireSponge)
		{
			if (scpChar.getShootXDir() == 1 && character.pos.x < scpChar.pos.x + 15f)
			{
				stateTime = 5f;
			}
			else if (scpChar.getShootXDir() == -1 && character.pos.x > scpChar.pos.x - 15f)
			{
				stateTime = 5f;
			}
		}
		if (scp.destroyed || stateTime >= 5f)
		{
			base.player.character.useGravity = true;
			stunTime += Global.spf;
			if (!flinch || stunTime > 0.375f)
			{
				isDone = true;
				character.changeState(new Idle(), forceChange: true);
			}
		}
		else
		{
			if (scpChar == null)
			{
				return;
			}
			if (!isWireSponge)
			{
				if (character.pos.add(scp.deltaPos).distanceTo(scpChar.pos) < character.pos.distanceTo(scpChar.pos))
				{
					character.move(scp.deltaPos, useDeltaTime: false);
				}
			}
			else if (Math.Sign(scp.deltaPos.x) != scp.xDir)
			{
				character.move(scp.deltaPos, useDeltaTime: false);
			}
		}
	}
}
