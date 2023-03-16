namespace MMXOnline;

public class Hurt : CharState
{
	public int hurtDir;

	public float hurtSpeed;

	public float flinchTime;

	public float miniFlinchTime;

	public int baseFlinchFrames;

	public bool spiked;

	public Hurt(int dir, int flinchFrames, float miniFlinchTime, bool spiked = false)
		: base("hurt")
	{
		this.miniFlinchTime = miniFlinchTime;
		if (miniFlinchTime == 0f && flinchFrames >= 4)
		{
			hurtDir = dir;
			hurtSpeed = dir * 100;
			flinchTime = (float)flinchFrames * (1f / 60f);
			baseFlinchFrames = flinchFrames;
		}
		else
		{
			flinchTime = miniFlinchTime;
			baseFlinchFrames = (int)(miniFlinchTime * 60);
		}
		this.spiked = spiked;
	}

	public bool isMiniFlinch()
	{
		return miniFlinchTime > 0f;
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
		if (miniFlinchTime == 0f && !spiked)
		{
			character.vel.y = -100f;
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
			if (!isMiniFlinch() || baseFlinchFrames > 4) {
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
		if (miniFlinchTime > 0f)
		{
			character.frameSpeed = 0f;
			if (Global.frameCount % 2 == 0)
			{
				if (base.player.charNum == 0)
				{
					character.frameIndex = 3;
				}
				if (base.player.charNum == 1)
				{
					character.frameIndex = 3;
				}
				if (base.player.charNum == 2)
				{
					character.frameIndex = 0;
				}
				if (base.player.charNum == 3)
				{
					character.frameIndex = 3;
				}
			}
			else
			{
				if (base.player.charNum == 0)
				{
					character.frameIndex = 2;
				}
				if (base.player.charNum == 1)
				{
					character.frameIndex = 2;
				}
				if (base.player.charNum == 2)
				{
					character.frameIndex = 1;
				}
				if (base.player.charNum == 3)
				{
					character.frameIndex = 2;
				}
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
