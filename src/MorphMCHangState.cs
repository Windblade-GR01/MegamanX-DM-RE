namespace MMXOnline;

public class MorphMCHangState : MaverickState
{
	private float shootTime;

	private MorphMothCocoon mmCocoon;

	private Point latchPos;

	private float len;

	private Point origin;

	private Point swingVel;

	private float suckSoundTime;

	private float suckAngle;

	private float suckRadius = 125f;

	public MorphMCHangState()
		: base("hang", "")
	{
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref shootTime);
		Helpers.decrementTime(ref suckSoundTime);
		if (base.input.isHeld("shoot", base.player) && mmCocoon.ammo > 0f)
		{
			if (shootTime == 0f)
			{
				shootTime = 0.15f;
				Point vel = new Point(Helpers.randomRange(-75, 75), Helpers.randomRange(-300, -250));
				new MorphMCScrapProj(maverick.weapon, maverick.getFirstPOIOrDefault(), MathF.Sign(vel.x), vel, 1.5f, isSuck: false, null, base.player, base.player.getNextActorNetId(), rpc: true);
				mmCocoon.ammo -= 1f;
				mmCocoon.scrapRegenTime = 0f;
			}
		}
		else if (base.input.isHeld("special1", base.player))
		{
			suckAngle += Global.spf * 100f;
			if (suckAngle >= 360f)
			{
				suckAngle = 0f;
			}
			if (suckSoundTime <= 0f)
			{
				suckSoundTime = 0.269f;
				mmCocoon.playSound("morphmVacuum", forcePlay: false, sendRpc: true);
			}
			if (shootTime == 0f)
			{
				shootTime = 0.1f;
				Point suckPos = maverick.getCenterPos().add(Point.createFromAngle(suckAngle).times(suckRadius));
				Point vel2 = suckPos.directionToNorm(maverick.getCenterPos()).times(350f);
				new MorphMCScrapProj(maverick.weapon, suckPos, MathF.Sign(vel2.x), vel2, 0.5f, isSuck: true, mmCocoon, base.player, base.player.getNextActorNetId(), rpc: true);
				mmCocoon.scrapRegenTime = 0f;
			}
		}
		Point inputDir = base.input.getInputDir(base.player);
		if (inputDir.y != 0f)
		{
			float oldLatchLen = mmCocoon.latchLen;
			mmCocoon.latchLen += inputDir.y * Global.spf * 100f;
			mmCocoon.latchLen = Helpers.clamp(mmCocoon.latchLen, 10f, 200f);
			float angle = mmCocoon.latchPos.directionToNorm(maverick.pos).angle;
			if (Global.level.checkCollisionActor(mmCocoon, Helpers.cosd(angle) * 5f, Helpers.sind(angle) * 5f) != null)
			{
				mmCocoon.latchLen = oldLatchLen;
			}
		}
		latchPos = mmCocoon.latchPos;
		len = mmCocoon.latchLen;
		origin = latchPos.addxy(0f, len);
		mmCocoon.globalCollider = mmCocoon.getHangingCollider();
		float swingMod = Helpers.clamp01(len / 75f);
		swingVel.y += 800f * Global.spf * swingMod;
		Point vec = latchPos.directionToNorm(maverick.pos);
		Point leftNorm = vec.leftNormal();
		Point rightNorm = vec.rightNormal();
		Point norm = ((leftNorm.y > rightNorm.y) ? leftNorm : rightNorm);
		if (inputDir.x != 0f)
		{
			swingVel.x += inputDir.x * 150f * swingMod * Global.spf;
		}
		else if (swingMod == 0f)
		{
			swingVel.x = 0f;
		}
		else
		{
			swingVel.x = Helpers.lerp(swingVel.x, 0f, Global.spf / swingMod);
		}
		swingVel = swingVel.project(norm);
		Point destPos = maverick.pos.add(swingVel.times(Global.spf));
		if (MathF.Abs(destPos.distanceTo(latchPos) - len) > 0.1f)
		{
			float newAngle = latchPos.directionToNorm(destPos).angle;
			destPos.x = latchPos.x + Helpers.cosd(newAngle) * len;
			destPos.y = latchPos.y + Helpers.sind(newAngle) * len;
		}
		Point moveAmount = maverick.pos.directionTo(destPos);
		CollideData hit = Global.level.checkCollisionActor(maverick, moveAmount.x, moveAmount.y);
		if (hit == null)
		{
			maverick.incPos(moveAmount);
		}
		else
		{
			swingVel = Point.zero;
			if (hit.hitData.normal.HasValue && hit.getNormalSafe().isGroundNormal())
			{
				snapPosOnExit(destPos);
				maverick.changeToIdleOrFall();
				return;
			}
		}
		maverick.angle = vec.angle - 90f;
		if (base.input.isPressed("jump", base.player))
		{
			snapPosOnExit(destPos);
			maverick.changeToIdleOrFall();
			maverick.xSwingVel = swingVel.x;
			maverick.vel.y = swingVel.y;
		}
	}

	public void snapPosOnExit(Point destPos)
	{
		float newAngle = latchPos.directionToNorm(destPos).angle;
		Point snapPos = default(Point);
		snapPos.x = latchPos.x + Helpers.cosd(newAngle) * (len + 14f * mmCocoon.xScale);
		snapPos.y = latchPos.y + Helpers.sind(newAngle) * (len + 14f * mmCocoon.yScale);
		mmCocoon.changePos(snapPos);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.angle = 0f;
		mmCocoon = maverick as MorphMothCocoon;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		if (newState is MFall || newState is MIdle)
		{
			mmCocoon.globalCollider = mmCocoon.getGlobalCollider();
		}
	}
}
