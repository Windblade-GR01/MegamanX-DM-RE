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
				weapon.rechargeAmmo();
			}
		}
		if (character.loopCount > 8)
		{
			character.whiteAxlTime = character.maxHyperAxlTime;
			DoubleBullet db = new DoubleBullet();
			base.player.weapons[0] = db;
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
			character.player.scrap -= 10;
		}
		character.useGravity = false;
		character.vel = default(Point);
		character.addHealth(character.player.maxHealth);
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
