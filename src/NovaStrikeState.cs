namespace MMXOnline;

public class NovaStrikeState : CharState
{
	private int leftOrRight;

	private int upOrDown;

	private int powerLevel;
	
	private float speedMultiplier = 1f;

	public NovaStrikeState(int powerLevel)
		: base("nova_strike_start", "", "", "")
	{
		this.powerLevel = powerLevel;
		if (powerLevel == 0) {
			speedMultiplier = 0.4f;
		}

		if (powerLevel >= 2) {
			superArmor = true;
			immuneToWind = true;
			invincible = true;
		}
	}

	public override void update()
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		CollideData hit;
		if (sprite == "nova_strike_start")
		{
			if (character.isAnimOver())
			{
				if (base.player.input.isHeld("up", base.player))
				{
					upOrDown = -1;
					sprite = "nova_strike_up";
					if (character.grounded) {
						character.vel.y = 0;
						character.pos.y -= character.getYMod() * 6;
					}
				}
				else if (base.player.input.isHeld("down", base.player) && !character.grounded)
				{
					upOrDown = 1;
					sprite = "nova_strike_down";
				}
				else
				{
					leftOrRight = 1;
					sprite = "nova_strike";
				}
				if (powerLevel == 0) {
				character.playSound("NovaStrikeX4", forcePlay: false, sendRpc: true);
				}
				if (powerLevel == 1) {
				character.playSound("NovaStrikeX4", forcePlay: false, sendRpc: true);
				character.playSound("speedBurnerCharged", forcePlay: false, sendRpc: true);

				}
				character.changeSpriteFromName(sprite, resetFrame: true);
				if (powerLevel == 2) {
					character.trailActive = true;
					character.playSound("NovaStrikeX6", forcePlay: false, sendRpc: true);

				}
			}
		}
		else if (!character.tryMove(
			new Point(
				character.xDir * 350f * (float)leftOrRight * (float)speedMultiplier,
				350f * (float)upOrDown * speedMultiplier
			),
			out hit
		))
		{
			base.player.character.changeState(new Idle(), forceChange: true);
		}
		else if (character.flag != null)
		{
			base.player.character.changeState(new Idle(), forceChange: true);
		}
		else if (stateTime > 0.6f/speedMultiplier)
		{
			base.player.character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;
		base.player.character.stopCharge();
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		base.player.character.yDir = 1;
		base.player.character.useGravity = true;
		character.trailActive = false;
	}
}
