namespace MMXOnline;

public class InJumpZone : AIState
{
	public JumpZone jumpZone;

	public int jumpZoneDir;

	public float time = 0.25f;

	public InJumpZone(Character character, JumpZone jumpZone, int jumpZoneDir)
		: base(character)
	{
		this.jumpZone = jumpZone;
		this.jumpZoneDir = jumpZoneDir;
		facePlayer = false;
		shouldAttack = false;
		shouldDodge = false;
		randomlyChangeState = false;
		randomlyDash = true;
		randomlyJump = false;
		randomlyChangeWeapon = false;
		randomlyChargeWeapon = true;
	}

	public override void update()
	{
		base.update();
		time += Global.spf;
		base.ai.doJump();
		base.ai.jumpZoneTime += Global.spf;
		if (jumpZoneDir == -1)
		{
			base.player.press("left");
		}
		else if (jumpZoneDir == 1)
		{
			base.player.press("right");
		}
		if (character != null && character.abstractedActor().collider != null && !character.abstractedActor().collider.isCollidingWith(jumpZone.collider))
		{
			base.ai.changeState(new FindPlayer(character));
		}
	}
}
