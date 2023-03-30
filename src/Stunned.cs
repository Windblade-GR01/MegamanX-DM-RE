namespace MMXOnline;

public class Stunned : CharState
{
	public float stunTime = 2f;

	public float maxStunTime = 2f;

	public bool mashEnabled = true;

	public Anim stunAnim;

	public Stunned()
		: base("lose")
	{
	}

	public Stunned(float time, bool mashEnabled) : base("lose") {
		stunTime = time;
		maxStunTime = time;
		this.mashEnabled = mashEnabled;
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character.stunInvulnTime > 0f)
		{
			return false;
		}
		if (character.isInvulnerable())
		{
			return false;
		}
		if (character.charState is SwordBlock)
		{
			return false;
		}
		if (character.grabInvulnTime > 0f)
		{
			return false;
		}
		if (character.isVaccinated())
		{
			return false;
		}
		if (!(character.charState is Frozen) && !(character.charState is VileMK2Grabbed) && !character.isCCImmune() && character.chargedRollingShieldProj == null)
		{
			return !character.charState.invincible;
		}
		return false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.ownedByLocalPlayer)
		{
			stunAnim = new Anim(character.getCenterPos(), "vile_stun_static", 1, character.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			stunAnim.setzIndex(character.zIndex + 100);
			if (character.vel.y < 0f)
			{
				character.vel.y = 0f;
			}
			character.stopMovingWeak();
			character.useGravity = false;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		if (character.ownedByLocalPlayer)
		{
			stunAnim?.destroySelf();
			character.stunInvulnTime = 2f;
			character.useGravity = true;
		}
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer) {
			return;
		}
		if (character.grounded) {
			if (player.isX && (character.player.hasArmor(2) || character.player.hasArmor((int)ArmorId.Xtreme))) {
				character.changeSprite("mmx_lose_x2", resetFrame: true);
			} else if (player.isX && character.player.hasArmor(3)) {
				character.changeSprite("mmx_lose_x3", resetFrame: true);
			}
		} else if (!character.sprite.name.EndsWith("air_stunned")) {
			character.changeSpriteFromName("air_stunned", true);
		}
		if (stunAnim != null) {
			stunAnim.pos = character.getCenterPos();
		}
		if (mashEnabled) {
			stunTime -= base.player.mashValue();
		} else {
			stunTime -= Global.spf;
		}
		if (stunTime <= 0f) {
			stunTime = 0f;
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
