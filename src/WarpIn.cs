using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class WarpIn : CharState
{
	public bool warpSoundPlayed;

	public float destY;

	public float startY;

	public Anim warpAnim;

	private bool warpAnimOnce;

	public int sigmaRounds;

	public const float yOffset = 200f;

	public bool landOnce;

	public bool decloaked;

	public bool addInvulnFrames;

	public bool sigma2Once;

	public bool isSigma => base.player.isSigma;

	public bool tagWrap;

	public WarpIn(bool addInvulnFrames = true, bool tagWrap = false)
		: base("warp_in")
	{
		this.addInvulnFrames = addInvulnFrames;
		this.tagWrap = tagWrap;
	}

	public override void update()
	{
		stateTime += Global.spf;
		if (!character.ownedByLocalPlayer || !Global.level.mainPlayer.readyTextOver)
		{
			return;
		}
		if (warpAnim == null && !warpAnimOnce)
		{
			warpAnimOnce = true;
			float yPos = -200;
			string sprite = character.getSprite("warp_beam");
			if (tagWrap) {
				yPos = -112f;
				sprite = character.getSprite("fall");
			}
			warpAnim = new Anim(
				character.pos.addxy(0f, yPos), sprite,
				character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true
			);
			warpAnim.splashable = false;
		}
		if (warpAnim == null)
		{
			character.visible = true;
			character.frameSpeed = 1f;
			if (isSigma && base.player.isSigma1() && character.sprite.frameIndex >= 2 && !decloaked)
			{
				decloaked = true;
				Anim anim = new Anim(character.getFirstPOI() ?? character.getCenterPos(), "sigma_cloak", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true);
				anim.vel = new Point(-25 * character.xDir, -10f);
				anim.fadeOut = true;
				anim.setzIndex(character.zIndex - 1);
			}
			if (isSigma && base.player.isSigma2() && character.sprite.frameIndex >= 4 && !sigma2Once)
			{
				sigma2Once = true;
				if (!tagWrap) {
					character.playSound("sigma2start", forcePlay: false, sendRpc: true);
				}
			}
			if (character.isAnimOver()) {
				if (tagWrap) {
					sigmaStateChange();
					character.vel.y = 255;
				} else {
					character.changeState(new Idle());
				}
			}
			return;
		}
		if (character.player == Global.level.mainPlayer && !warpSoundPlayed) {
			warpSoundPlayed = true;
			if (!tagWrap) {
				character.playSound("warpIn", forcePlay: false, sendRpc: true);
			}
		}
		float yInc = 0;
		if (!tagWrap) {
			yInc = Global.spf * 450f * getSigmaRoundsMod(sigmaRounds);
			warpAnim.incPos(new Point(0f, yInc));
		} else {
			if (warpAnim.pos.y < destY - 0.25) {
				warpAnim.incPos(new Point(0f, 2 * warpAnim.vel.y * Global.spf));
				warpAnim.vel.y = warpAnim.vel.y + 800f * Global.spf;
				warpAnim.alpha = Helpers.clamp01(stateTime * 2f);
			} else {
				warpAnim.pos.y = destY;
				warpAnim.vel.y = 0;
			}
		}
		if (isSigma && !landOnce && warpAnim.pos.y >= destY - 1f) {
			landOnce = true;
			warpAnim.changePos(new Point(warpAnim.pos.x, destY - 1f));
		}
		if (warpAnim.pos.y >= destY) {
			if (!isSigma || sigmaRounds > 6)
			{
				warpAnim.destroySelf();
				warpAnim = null;
			}
			else
			{
				sigmaRounds++;
				landOnce = false;
				warpAnim.changePos(new Point(warpAnim.pos.x, destY - getSigmaYOffset(sigmaRounds)));
			}
			if (player.isSigma && player.isTagTeam() && tagWrap) {
				sigmaStateChange();
				character.vel.y = 255;
			}
		}
	}

	public void sigmaStateChange() {
		List<Point> points = new List<Point>();
		points.Add(character.pos.addxy(-5, -5));
		points.Add(character.pos.addxy(5, -5));
		points.Add(character.pos.addxy(5, 5));
		points.Add(character.pos.addxy(-5, 5));
		Shape shape = new Shape(points);
		List<CollideData> colideDatas = Global.level.checkCollisionsShape(shape, null);

		if (colideDatas.Any((CollideData cs) => cs.isGroundHit())) {
			character.grounded = true;
			character.changeState(new Idle());
		} else {
			character.grounded = false;
			character.changeState(new Fall());
		}
	}

	private float getSigmaRoundsMod(int aSigmaRounds)
	{
		if (!isSigma)
		{
			return 1f;
		}
		return 2f;
	}

	private float getSigmaYOffset(int aSigmaRounds)
	{
		return aSigmaRounds switch
		{
			0 => 200f, 
			1 => 200f, 
			2 => 200f, 
			3 => 150f, 
			4 => 100f, 
			_ => 50f, 
		};
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.stopMoving();
		character.useGravity = false;
		character.visible = false;
		character.frameSpeed = 0f;
		destY = character.pos.y;
		startY = character.pos.y;
		if (base.player.warpedInOnce || Global.debug)
		{
			sigmaRounds = 10;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.visible = true;
		character.useGravity = true;
		character.splashable = true;
		if (warpAnim != null)
		{
			warpAnim.destroySelf();
		}
		if (addInvulnFrames && character.ownedByLocalPlayer)
		{
			character.invulnTime = ((base.player.warpedInOnce || Global.level.joinedLate) ? 2 : 0);
		}
		base.player.warpedInOnce = true;
	}
}
