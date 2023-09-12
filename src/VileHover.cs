namespace MMXOnline;

public class VileHover : CharState
{
	public SoundWrapper sound;
	public Point flyVel;

	private float flyVelAcc = 500f;

	private float flyVelMaxSpeed = 200f;

	private float flyVelAccFinal {
		get {
			return flyVelAcc + 5 * character.shiningSparkStacks;
		}
	}

	private float flyVelMaxSpeedFinal {
		get {
			return flyVelMaxSpeed + 10 * character.shiningSparkStacks;
		}
	}
	 

	public float fallY;

	public VileHover(string transitionSprite = "")
		: base("hover", "hover_shoot", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (character.ctfFlag != null)
		{
			character.changeToIdleOrFall();
			return;
		}
		if (character.vileHoverTime >= character.vileMaxHoverTime)
		{
			character.vileHoverTime = character.vileMaxHoverTime;
			character.changeToIdleOrFall();
			return;
		}
		airCode();
		if (!(character.charState is VileHover))
		{
			return;
		}
		if (Global.level.checkCollisionActor(character, 0f, 0f - character.getYMod()) != null &&
			character.vel.y * character.getYMod() < 0f
		) {
			character.vel.y = 0f;
		}
		Point move = getHoverMove();
		if (!character.sprite.name.EndsWith("cannon_air") || character.sprite.time > 0.1f)
		{
			if (MathF.Abs(move.x) > 75f && !character.isUnderwater())
			{
				sprite = "hover_forward";
				character.changeSpriteFromNameIfDifferent("hover_forward", resetFrame: false);
			}
			else
			{
				sprite = "hover";
				character.changeSpriteFromNameIfDifferent("hover", resetFrame: false);
			}
		}
		if (move.magnitude > 0f)
		{
			character.move(move);
		}
		if (character.isUnderwater())
		{
			character.frameIndex = 0;
			character.frameSpeed = 0f;
		}
		if (player.weapon is MechMenuWeapon && character.isVileMK5Linked()) {
			character.vel.y = 0;
		}
		if(base.player.input.isHeld("jump", base.player) && !once){
			once = true;
			sound = character.playSound("Vilehover", forcePlay: false, sendRpc: true);
		}
	}

	public Point getHoverMove()
	{
		bool num = character.isSoftLocked();
		bool staticHover = false;
		if (player.weapon is MechMenuWeapon && character.isVileMK5Linked()) {
			staticHover = true;
		}
		
		bool isJumpHeld = !num && base.player.input.isHeld("jump", base.player) && character.pos.y > -5f;
		Point inputDir = (num ? Point.zero : base.player.input.getInputDir(base.player));
		inputDir.y = (isJumpHeld ? (-1) : 0);
		if (inputDir.x > 0f)
		{
			character.xDir = 1;
		}
		if (inputDir.x < 0f)
		{
			character.xDir = -1;
		}
		if (staticHover) {
			character.frameSpeed = 1f;
			fallY = 0;
			character.vileHoverTime += Global.spf / 6;
		}
		else if (inputDir.y == 0f || character.gravityWellModifier > 1f)
		{
			if (character.frameIndex >= character.sprite.loopStartFrame)
			{
				character.frameIndex = character.sprite.loopStartFrame;
				character.frameSpeed = 0f;
			}
			character.addGravity(ref fallY);
		}
		else
		{
			character.frameSpeed = 1f;
			fallY = Helpers.lerp(fallY, 0f, Global.spf * 10f);
			character.vileHoverTime += Global.spf;
		}
		if (inputDir.isZero() || staticHover)
		{
			flyVel = Point.lerp(flyVel, Point.zero, Global.spf * 5f);
		}
		else
		{
			float modifier = MathF.Clamp(flyVel.angleWith(inputDir) / 90f, 1f, 2f);
			flyVel.inc(inputDir.times(Global.spf * flyVelAccFinal * modifier));
			if (flyVel.magnitude > flyVelMaxSpeedFinal)
			{
				flyVel = flyVel.normalize().times(flyVelMaxSpeedFinal);
			}
		}
		CollideData hit = character.checkCollision(flyVel.x * Global.spf, flyVel.y * Global.spf);
		if (hit != null && !hit.isGroundHit())
		{
			flyVel = flyVel.subtract(flyVel.project(hit.getNormalSafe()));
		}
		
		return flyVel.addxy(0f, fallY);
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		if (character.speedDevilTimer > 0) {
			flyVelMaxSpeed *= 1.15f;
			flyVelAcc *= 1.15f;
		}
		float flyVelX = 0f;
		if (character.isDashing && character.deltaPos.x != 0f)
		{
			flyVelX = (float)character.xDir * character.getDashSpeed() * character.getRunSpeed() * 0.5f;
		}
		else if (character.deltaPos.x != 0f)
		{
			flyVelX = (float)character.xDir * character.getRunSpeed() * 0.5f;
		}
		float flyVelY = 0f;
		if (character.vel.y < 0f)
		{
			flyVelY = character.vel.y;
		}
		flyVel = new Point(flyVelX, flyVelY);
		if (flyVel.magnitude > flyVelMaxSpeed)
		{
			flyVel = flyVel.normalize().times(flyVelMaxSpeed);
		}
		if (character.vel.y > 0f)
		{
			fallY = character.vel.y;
		}
		character.isDashing = false;
		character.stopMoving();
	}

	public override void onExit(CharState newState)
	{
		if (sound != null && !sound.deleted)
		{
			sound.sound?.Stop();
		}
		base.onExit(newState);
		character.useGravity = true;
		character.sprite.restart();
		character.stopMoving();
		RPC.stopSound.sendRpc("Vilehover", character.netId);
	}
}
