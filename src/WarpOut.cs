namespace MMXOnline;

public class WarpOut : CharState
{
	public bool warpSoundPlayed;

	public float destY;

	public float startY;

	public Anim warpAnim;

	public const float yOffset = 200f;

	public bool is1v1MaverickStart;

	public bool isSigma => base.player.isSigma;

	public bool finished = false;

	public WarpOut(bool is1v1MaverickStart = false)
		: base("warp_beam")
	{
		this.is1v1MaverickStart = is1v1MaverickStart;
	}

	public override void update()
	{
		stateTime += Global.spf;
		if (isSigma && finished && player.currentMaverick != null) {
			character.pos = player.currentMaverick.pos;
		}
		if (warpAnim != null && !is1v1MaverickStart)
		{
			if (character.player == Global.level.mainPlayer && !warpSoundPlayed)
			{
				warpSoundPlayed = true;
				//character.playSound("warpIn");
			}
			//warpAnim.pos.y -= Global.spf * 1000f;
			warpAnim.alpha = Helpers.clamp01(1f - stateTime * 2f);
			warpAnim.incPos(new Point(0f, warpAnim.vel.y * Global.spf));
			if (warpAnim.vel.y < -100 / 60) {
				warpAnim.vel.y += 800f * Global.spf;
			}
			if (character.pos.y <= destY)
			{
				warpAnim.destroySelf();
				warpAnim = null;
				finished = true;
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.stopMoving();
		character.useGravity = false;
		character.visible = false;
		destY = character.pos.y - 200f;
		startY = character.pos.y;
		if (!is1v1MaverickStart)
		{
			warpAnim = new Anim(character.pos, character.getSprite("warp_beam"), character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			warpAnim.splashable = false;
			warpAnim.vel.y = -400f;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		if (warpAnim != null)
		{
			warpAnim.destroySelf();
		}
	}
}
