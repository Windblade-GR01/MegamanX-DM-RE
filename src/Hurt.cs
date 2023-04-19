namespace MMXOnline;

public class Hurt : CharState
{
	public int hurtDir;

	public float hurtSpeed;

	public float flinchTime;

	public float miniFlinchTime;

	public int baseFlinchFrames;

	public bool spiked;

	public float? spikeSpeed = null;

	public Hurt(
		int dir,
		int flinchFrames,
		float miniFlinchTime,
		bool spiked = false,
		Point? spikeSpeed = null
	) : base("hurt") {
		this.miniFlinchTime = miniFlinchTime;
		if (miniFlinchTime != 0f) {
			flinchTime = miniFlinchTime;
			baseFlinchFrames = (int)(miniFlinchTime * 60);
		} else {
			if (flinchFrames < 6) {
				flinchFrames = 6;
			}
			hurtDir = dir;
			hurtSpeed = dir * 100;
			flinchTime = (float)flinchFrames * (1f / 60f);
			baseFlinchFrames = flinchFrames;
		}
		if (spikeSpeed != null) {
			hurtSpeed = spikeSpeed.Value.x * dir;
			this.spikeSpeed = spikeSpeed.Value.y;
		}
		this.spiked = spiked;
	}

	public bool isMiniFlinch()
	{
		return miniFlinchTime > 0f || baseFlinchFrames <= 6;
	}

	public override bool canEnter(Character character)
	{
		if (character.isCCImmune())
		{
			return false;
		}
		if (character.vaccineTime > 0f)
		{
			return false;
		}
		if (character.mk5RideArmorPlatform != null)
		{
			return false;
		}
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.reversedGravity) {
			character.reversedGravity = false;
			character.useGravity = true;
			character.gravityModifier = 1f;
			character.yDir = 1;
			character.yScale = 1;
			if (character.grounded && baseFlinchFrames > 4) {
				character.pos.y += 2;
			}
		}
		if (!isMiniFlinch() && !spiked) {
			character.vel.y = -100f;
		} else if (spiked && spikeSpeed != null) {
			character.vel.y = spikeSpeed.Value;
		}
		if (base.player.isX && base.player.hasBodyArmor(1))
		{
			flinchTime *= 0.75f;
			sprite = "hurt2";
			character.changeSpriteFromName("hurt2", resetFrame: true);
		}
		if (base.player.isX && base.player.hasBodyArmor((int)ArmorId.Xtreme)) {
			flinchTime *= 0.85f;
		}
		// Release Blue Sharpnel on LastStand flinch.
		if (player.isVile && (player.character.isLastStand || player.isRaidBoss) && character.ownedByLocalPlayer) {
			byte hitTime = 0;
			if (!isMiniFlinch()) {
				hitTime = (byte)System.Math.Floor(baseFlinchFrames / 2.0);
			}
			if (hitTime > 0) {
				player.character.releaseSharpnel(2, hitTime);
			}
		}
		else if (player.isVile && character.ownedByLocalPlayer && player.hasModule(VileModuleIds.ThundergodRage)) {
			if (baseFlinchFrames > 13 && character.thundergodSharpnelCooldown <= 0) {
				player.character.releaseSharpnel(2, 4);
				character.thundergodSharpnelCooldown = 2f;
			}
		}
	}

	public override void update()
	{
		base.update();
		if (hurtSpeed != 0f)
		{
			hurtSpeed = Helpers.toZero(hurtSpeed, 400f * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0f));
		}
		if (isMiniFlinch())
		{
			character.frameSpeed = 0f;
			if (player.isX) {
				character.frameIndex = 0;
			}
			if (player.isZero) {
				character.frameIndex = 1;
			}
			if (player.isAxl) {
				character.frameIndex = 0;
			}
			if (player.isVile) {
				character.frameIndex = 3;
			}
			if (player.isSigma) {
				character.frameIndex = 0;
			}
		}
		if (base.player.character.canCharge() && base.player.input.isHeld("shoot", base.player))
		{
			base.player.character.increaseCharge();
		}
		if (stateTime >= flinchTime)
		{
			character.changeToIdleOrFall();
		}
	}
}
