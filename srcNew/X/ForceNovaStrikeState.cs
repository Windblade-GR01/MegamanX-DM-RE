namespace MMXOnline;

public class ForceNovaStrikeState : CharState
{
    private int leftOrRight = 1;
    private float speedMultiplier = 1f;

    public ForceNovaStrikeState()
		: base("force_nova_start", "", "", "")
	{
		immuneToWind = true;
    }

	public override void update()
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		CollideData hit;
		if (sprite == "force_nova_start")
		{
			if (stateTime < 0.266f) {
				character.move(new Point(character.xDir * 50, character.pos.y * -0.35f));
			}
			if (character.isAnimOver())
			{
				sprite = "force_nova";
				character.playSound("NovaStrikeX4", forcePlay: false, sendRpc: true);
				character.playSound("speedBurnerCharged", forcePlay: false, sendRpc: true);
				
				character.changeSpriteFromName(sprite, resetFrame: true);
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
		else if (stateTime > 0.73f/speedMultiplier)
		{
			base.player.character.changeState(new Idle(), forceChange: true);
			character.dashedInAir++;
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.playSound("wallkick");
		character.grounded = false;
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;
		base.player.character.stopCharge();
		character.specialState = (int)SpecialStateIds.ForceNovaStrike;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		base.player.character.yDir = 1;
		base.player.character.useGravity = true;
		character.specialState = (int)SpecialStateIds.None;
	}
}