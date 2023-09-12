namespace MMXOnline;

public class BHornetStingState : MaverickState
{
	private float moveTime;

	private Anim stingAnim;

	private bool isAIRise;

	public BHornetStingState()
		: base("fly_stinger_attack", "fly_stinger_start")
	{
		useGravity = false;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (inTransition())
		{
			if (isAIRise && maverick.frameIndex < 7)
			{
				maverick.useGravity = false;
				maverick.grounded = false;
				maverick.move(new Point(0f, -200f));
			}
			maverick.turnToInput(base.input, base.player);
			if (!once && maverick.frameIndex >= 7)
			{
				once = true;
				maverick.playSound("bhornetSting", forcePlay: false, sendRpc: true);
			}
			Point? stingAnimPos = maverick.getFirstPOI("spark");
			if (stingAnim == null && stingAnimPos.HasValue)
			{
				stingAnim = new Anim(stingAnimPos.Value, "bhornet_particle_stingerflash", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			}
			return;
		}
		Point moveVel = new Point(maverick.xDir * 300, 400f);
		if (maverick.isUnderwater())
		{
			moveVel = moveVel.times(0.75f);
		}
		maverick.move(moveVel);
		moveTime += Global.spf;
		if (maverick.grounded)
		{
			maverick.changeState(new MIdle("fly_stinger_end"));
			return;
		}
		CollideData hit = checkCollisionNormal(moveVel.x * Global.spf, moveVel.y * Global.spf);
		if (maverick.ctfFlag != null) {
			wasFlying = false;
		}
		if (hit != null && !hit.getNormalSafe().isGroundNormal())
		{
			maverick.changeState(wasFlying ? ((MaverickState)new MFly("fly_stinger_end")) : ((MaverickState)new MFall("fly_stinger_end")));
		}
		else if (moveTime > 0.375f)
		{
			maverick.changeState(wasFlying ? ((MaverickState)new MFly("fly_stinger_end")) : ((MaverickState)new MFall("fly_stinger_end")));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		if (maverick.grounded && base.isAI)
		{
			isAIRise = true;
		}
	}
}
