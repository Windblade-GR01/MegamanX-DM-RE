namespace MMXOnline;

public class Ryuenjin : CharState
{
	private bool jumpedYet;

	private float timeInWall;

	private bool isUnderwater;

	public Weapon weapon;

	public RyuenjinType type => (RyuenjinType)weapon.type;

	public Ryuenjin(Weapon weapon, bool isUnderwater)
		: base(getSprite(weapon.type, isUnderwater), "", "")
	{
		this.weapon = weapon;
		this.isUnderwater = type == RyuenjinType.Ryuenjin && isUnderwater;
	}

	public static string getSprite(int type, bool isUnderwater)
	{
		switch (type)
		{
		case 0:
			if (!isUnderwater)
			{
				return "ryuenjin";
			}
			return "ryuenjin_underwater";
		case 1:
			return "eblade";
		default:
			return "rising";
		}
	}

	public override void update()
	{
		base.update();
		if (character.sprite.frameIndex >= 3 && !jumpedYet)
		{
			jumpedYet = true;
			character.dashedInAir++;
			character.vel.y = (0f - character.getJumpPower()) * 1.2f;
			if (!isUnderwater)
			{
				if (type == RyuenjinType.Ryuenjin)
				{
					character.playSound("ryuenjin", forcePlay: false, sendRpc: true);
				}
				if (type == RyuenjinType.EBlade)
				{
					character.playSound("raijingeki", forcePlay: false, sendRpc: true);
				}
				if (type == RyuenjinType.Rising)
				{
					character.playSound("saber1", forcePlay: false, sendRpc: true);
				}
			}
		}
		if (character.sprite.frameIndex >= 3 && character.sprite.frameIndex < 6)
		{
			character.move(new Point(character.xDir * ((type == RyuenjinType.EBlade) ? 120 : 100), 0f));
		}
		CollideData wallAbove = Global.level.checkCollisionActor(character, 0f, -10f);
		if (wallAbove != null && wallAbove.gameObject is Wall)
		{
			timeInWall += Global.spf;
			if (timeInWall > 0.1f)
			{
				character.changeState(new Fall());
				return;
			}
		}
		int fc = character.sprite.frames.Count;
		if (character.sprite.frameIndex >= fc - 3)
		{
			if (base.player.input.isPressed("shoot", base.player) && base.player.input.isHeld("down", base.player))
			{
				character.changeState(new Hyouretsuzan(base.player.zeroDownThrustWeaponA), forceChange: true);
				return;
			}
			if (base.player.input.isPressed("special1", base.player) && base.player.input.isHeld("down", base.player))
			{
				character.changeState(new Hyouretsuzan(base.player.zeroDownThrustWeaponS), forceChange: true);
				return;
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Fall());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!character.grounded)
		{
			character.sprite.frameIndex = 3;
		}
	}

	public override void onExit(CharState newState)
	{
		weapon.shootTime = weapon.rateOfFire;
		base.onExit(newState);
	}
}
