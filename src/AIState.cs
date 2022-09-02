namespace MMXOnline;

public class AIState
{
	public bool facePlayer;

	public Character character;

	public bool shouldAttack;

	public bool shouldDodge;

	public bool randomlyChangeState;

	public bool randomlyDash;

	public bool randomlyJump;

	public bool randomlyChangeWeapon;

	public bool randomlyChargeWeapon;

	public Player player => character.player;

	public AI ai
	{
		get
		{
			if (player.character != null)
			{
				return player.character.ai;
			}
			if (player.limboChar != null)
			{
				return player.limboChar.ai;
			}
			return new AI(character);
		}
	}

	public Actor target => ai?.target;

	public string getPrevNodeName()
	{
		if (this is FindPlayer)
		{
			return (this as FindPlayer).prevNode?.name;
		}
		return "";
	}

	public string getNextNodeName()
	{
		if (this is FindPlayer)
		{
			return (this as FindPlayer).nextNode?.name;
		}
		return "";
	}

	public string getDestNodeName()
	{
		if (this is FindPlayer)
		{
			return (this as FindPlayer).destNode?.name;
		}
		return "";
	}

	public bool canChangeTo()
	{
		if (!(character.charState is LadderClimb))
		{
			return !(character.charState is LadderEnd);
		}
		return false;
	}

	public AIState(Character character)
	{
		this.character = character;
		shouldAttack = true;
		facePlayer = true;
		shouldDodge = true;
		randomlyChangeState = true;
		randomlyDash = true;
		randomlyJump = true;
		randomlyChangeWeapon = true;
		randomlyChargeWeapon = true;
	}

	public virtual void update()
	{
		if (character.charState is LadderClimb && !(this is FindPlayer))
		{
			player.press("down");
			player.press("jump");
		}
	}
}
