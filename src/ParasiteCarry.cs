namespace MMXOnline;

public class ParasiteCarry : CharState
{
	private bool flinch;

	private bool isDone;

	private Character otherChar;

	private float moveAmount;

	private float maxMoveAmount;

	public ParasiteCarry(Character otherChar, bool flinch)
		: base(flinch ? "hurt" : "fall", flinch ? "" : "fall_shoot", flinch ? "" : "fall_attack")
	{
		this.flinch = flinch;
		this.otherChar = otherChar;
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
		if (character.isCCImmuneHyperMode())
		{
			return false;
		}
		return !character.charState.invincible;
	}

	public override bool canExit(Character character, CharState newState)
	{
		if (newState is Hurt || newState is Die)
		{
			return true;
		}
		return isDone;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.grounded = false;
		character.vel.y = 0f;
		maxMoveAmount = character.getCenterPos().distanceTo(otherChar.getCenterPos()) * 1.5f;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		base.player.character.useGravity = true;
	}

	public override void update()
	{
		base.update();
		if (!character.hasParasite || character.parasiteDamager == null)
		{
			isDone = true;
			character.changeState(new Fall(), forceChange: true);
			return;
		}
		Point amount = character.getCenterPos().directionToNorm(otherChar.getCenterPos()).times(250f);
		character.move(amount);
		moveAmount += amount.magnitude * Global.spf;
		if (character.getCenterPos().distanceTo(otherChar.getCenterPos()) < 5f)
		{
			Damager parasiteDamager = character.parasiteDamager;
			parasiteDamager.applyDamage(character, base.player.weapon is FrostShield, new ParasiticBomb(), otherChar, 52, 4f, 26);
			parasiteDamager.applyDamage(otherChar, base.player.weapon is FrostShield, new ParasiticBomb(), character, 52, 4f, 26);
			character.removeParasite(ejected: false, carried: true);
		}
		else if (moveAmount > maxMoveAmount)
		{
			character.removeParasite(ejected: false, carried: false);
		}
	}
}
