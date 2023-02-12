namespace MMXOnline;

public class HyperAxlStart : CharState
{
	public float radius = 200f;

	public float time;

	public HyperAxlStart(bool isGrounded)
		: base(isGrounded ? "hyper_start" : "hyper_start_air", "", "", "")
	{
		invincible = true;
	}

	public override void update()
	{
		base.update();
		foreach (Weapon weapon in base.player.weapons)
		{
			for (int i = 0; i < 10; i++)
			{
				weapon.rechargeAmmo(0.1f);
			}
		}
		if (time == 0) {
			if (character.ownedByLocalPlayer) {
				character.useAllSubTanks();
			}
		}
		if (character.loopCount > 8)
		{
			character.whiteAxlTime = character.maxHyperAxlTime;
			RPC.setHyperZeroTime.sendRpc(character.player.id, character.whiteAxlTime, 1);
			character.playSound("ching");
			if (base.player.input.isHeld("jump", base.player))
			{
				character.changeState(new Hover(), forceChange: true);
			}
			else
			{
				character.changeState(new Idle(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!character.hyperAxlUsed)
		{
			character.hyperAxlUsed = true;
			character.player.scrap -= character.hyperAxlCost;
		}
		character.useGravity = false;
		character.vel = default(Point);
		//character.fillHealthToMax();
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		if (character != null)
		{
			character.invulnTime = 0.5f;
		}
	}
}
