namespace MMXOnline;

public class Ryuenjin : CharState
{
	private bool jumpedYet;

	private float timeInWall;

	private bool isUnderwater;

	public Weapon weapon;

	public bool isHeld = true;

	public float holdTime;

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
		case 3:
			return "shoryuken";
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
			float ySpeedMod = 1.2f;
			if (type == RyuenjinType.Shoryuken)
			{
				ySpeedMod = 1.5f;
			}
			character.vel.y = (0f - character.getJumpPower()) * ySpeedMod;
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
				if (type == RyuenjinType.Shoryuken)
				{
					character.playSound("punch2", forcePlay: false, sendRpc: true);
				}
			}
		}
		if (!base.player.input.isHeld("special1", base.player) && !base.player.input.isHeld("shoot", base.player))
		{
			isHeld = false;
		}
		if (character.sprite.frameIndex == 6 && type == RyuenjinType.Rising)
		{
			if (isHeld && holdTime < 0.2f)
			{
				holdTime += Global.spf;
				character.frameSpeed = 0f;
				character.frameIndex = 6;
			}
			else
			{
				character.frameSpeed = 1f;
				character.frameIndex = 6;
			}
		}
		if (character.sprite.frameIndex >= 3 && character.sprite.frameIndex < 6)
		{
			float speed = 100f;
			if (type == RyuenjinType.EBlade)
			{
				speed = 120f;
			}
			character.move(new Point((float)character.xDir * speed, 0f));
			if (type == RyuenjinType.Shoryuken && jumpedYet)
			{
				character.vel.y += 800f * Global.spf * 0.5f * character.getYMod();
			}
		}
		CollideData wallAbove = Global.level.checkCollisionActor(character, 0f, -10f * character.getYMod());
		if (wallAbove != null && wallAbove.gameObject is Wall)
		{
			timeInWall += Global.spf;
			if (timeInWall > 0.1f)
			{
				character.changeState(new Fall());
				return;
			}
		}
		if (canDownSpecial())
		{
			if (player.input.isPressed("shoot", player) &&
				((player.input.isHeld("down", player) && !character.reversedGravity) ||
				(player.input.isHeld("up", player) && character.reversedGravity))
			) {
				if (!base.player.hasKnuckle())
				{
					character.changeState(new Hyouretsuzan(base.player.zeroDownThrustWeaponA), forceChange: true);
				}
				else
				{
					character.changeState(new DropKickState(), forceChange: true);
				}
				return;
			}
			if (player.input.isPressed("special1", player) &&
				((player.input.isHeld("down", player) && !character.reversedGravity) ||
				(player.input.isHeld("up", player) && character.reversedGravity))
			) {
				if (!base.player.hasKnuckle())
				{
					character.changeState(new Hyouretsuzan(base.player.zeroDownThrustWeaponS), forceChange: true);
				}
				else
				{
					character.changeState(new DropKickState(), forceChange: true);
				}
				return;
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Fall());
		}
	}

	public bool canDownSpecial()
	{
		if (character.airAttackCooldown == 0f)
		{
			return false;
		}
		int fc = character.sprite.frames.Count;
		if (type == RyuenjinType.Rising)
		{
			return character.sprite.frameIndex >= fc - 1;
		}
		return character.sprite.frameIndex >= fc - 3;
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
