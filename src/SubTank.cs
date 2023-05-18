namespace MMXOnline;

public class SubTank
{
	public float health;

	public const float maxHealth = 16f;

	public bool isInUse;

	public Player player;

	public void use(Character character, bool useAnim)
	{
		character.addHealth(health);
		character.usedSubtank = this;
		if (useAnim && character.ownedByLocalPlayer) {
			character.changeState(new UsingST(), true);
		}
		RPC.useSubtank.sendRpc(character.netId, (int)health);
	}

	public void use(Maverick maverick)
	{
		if (maverick.commandMode == (int)MaverickModeId.TagTeam) {
			if (maverick.player?.character == null) {
				return;
			}
			use(maverick.player.character, false);
			return;
		}
		maverick.addHealth(health, fillSubtank: false);
		maverick.usedSubtank = this;
		RPC.useSubtank.sendRpc(maverick.netId, (int)health);
	}
}

public class UsingST : CharState {
	private Anim platformAnim;

	public UsingST()
		: base("win") {
	}
	public override void update() {
		base.update();
		if (character.usedSubtank == null) {
			character.changeState(new Idle());
		}
		if (platformAnim != null) {
			platformAnim.pos = character.pos.addxy(0, 5);
			if (character.grounded) {
				platformAnim.destroySelf();
				platformAnim = null;
				new VileSharpnel(
					character.pos.addxy(0, 5), 0, 0, player,
					0, player.getNextActorNetId(), true
				);
			}
		}
		if (!character.grounded && character.vel.y < 200) {
			character.vel.y += Global.level.gravity / 2f;
			if (character.vel.y > 200) {
				character.vel.y = 200;
			}
		}
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
		if (character.ownedByLocalPlayer && !character.grounded) {
			platformAnim = new Anim(
				character.pos.addxy(0, 5), "ms_platform1", 1,
				player.getNextActorNetId(), false, sendRpc: true
			);
			character.stopMovingWeak();
		}
	}
	public override void onExit(CharState newState) {
		character.useGravity = true;
		if (platformAnim != null) {
			platformAnim.destroySelf();
			platformAnim = null;
		}
		base.onExit(newState);
	}
}
