namespace MMXOnline;

public class FStagUppercutState : MaverickState
{
	private FStagDashProj proj;

	private float yDist;

	private int state;

	public Actor victim;

	private float topDelay;

	private int upHitCount;

	private int downHitCount;

	public FStagUppercutState(Actor victim)
		: base("updash", "")
	{
		this.victim = victim;
		enterSound = "fstagUppercut";
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		proj.incPos(maverick.deltaPos);
		float speed = 450f;
		float yFactor = 1f;
		if (state == 2)
		{
			yFactor = -1f;
		}
		Point moveAmount = new Point(maverick.xDir * 50, (0f - speed) * yFactor);
		if (state != 1)
		{
			maverick.move(moveAmount);
			yDist += Global.spf * speed;
		}
		if (state == 0)
		{
			CollideData hit2 = checkCollisionNormal(moveAmount.x * Global.spf, moveAmount.y * Global.spf);
			if (hit2 != null)
			{
				if (hit2.isCeilingHit())
				{
					crashAndDamage(isCeiling: true);
					reverse();
					return;
				}
				upHitCount++;
				if (upHitCount > 5)
				{
					crashAndDamage(isCeiling: true);
					reverse();
				}
				else
				{
					maverick.xDir *= -1;
				}
			}
			else if (yDist > 224f)
			{
				reverse();
			}
			return;
		}
		if (state == 1)
		{
			topDelay += Global.spf;
			if (topDelay > 0.1f)
			{
				state = 2;
			}
			return;
		}
		CollideData hit = checkCollisionNormal(moveAmount.x * Global.spf, moveAmount.y * Global.spf);
		if (hit == null)
		{
			return;
		}
		if (hit.isGroundHit())
		{
			crashAndDamage(isCeiling: false);
			maverick.changeToIdleOrFall();
			return;
		}
		downHitCount++;
		if (downHitCount > 5)
		{
			crashAndDamage(isCeiling: false);
			maverick.changeToIdleOrFall();
		}
		else
		{
			maverick.xDir *= -1;
		}
	}

	public void crashAndDamage(bool isCeiling)
	{
		if (getGrabVictim(victim) != null)
		{
			if (victim is IDamagable damagable) {
				(maverick as FlameStag).uppercutWeapon.applyDamage(
					damagable, weakness: false, maverick,
					(int)ProjIds.FStagUppercut, isCeiling ? 2 : 2, (!isCeiling) ? 26 : 0
				);
			}
		}
		maverick.playSound("crash", forcePlay: false, sendRpc: true);
		maverick.shakeCamera(sendRpc: true);
	}

	public void reverse()
	{
		if (state == 0)
		{
			state = 1;
			proj.changeSprite("fstag_fire_downdash", resetFrame: true);
			maverick.changeSpriteFromName("downdash", resetFrame: true);
			if (getGrabVictim(victim) != null && getGrabVictim(victim) is Maverick maverickVictim && maverickVictim.isHeavy) {
				maverickVictim.releaseGrab(maverick);
				victim = null;
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.unstickFromGround();
		proj = new FStagDashProj(maverick.weapon, maverick.pos, maverick.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		proj?.destroySelf();
		if (getGrabVictim(victim) != null)
		{
			victim.releaseGrab(maverick);
		}
	}
}
