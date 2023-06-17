namespace MMXOnline;

public class ForceNovaStrikeState : CharState
{
    private int leftOrRight = 1;
    private int powerLevel;
    private float speedMultiplier = 1f;

    public ForceNovaStrikeState(int powerLevel)
		: base("force_nova_start", "", "", "")
	{
        this.powerLevel = powerLevel;
		if (powerLevel == 0) {
			speedMultiplier = 0.4f;
		}

		if (powerLevel >= 2) {
			superArmor = true;
			immuneToWind = true;
		}
    }

	public override void update()
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		CollideData hit;
		if (sprite == "force_nova_start")
		{
			if (character.isAnimOver())
			{
				sprite = "force_nova";
				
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
				0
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