namespace MMXOnline;

public class SpeedBurnerCharState : CharState
{
	private Anim proj;

	public SpeedBurnerCharState()
		: base("speedburner", "", "", "")
	{
		superArmor = false;
		immuneToWind = false;
	}

	public override void update()
	{
		base.update();
		if (character.isUnderwater() && proj != null)
		{
			proj.destroySelf();
			proj = null;
		}
		character.move(new Point(character.xDir * 300, 0f));
		CollideData collideData = Global.level.checkCollisionActor(character, character.xDir, 0f);
		if (collideData != null && collideData.isSideWallHit())
		{
			character.applyDamage(base.player, 16, 2f, 47);
			character.changeState(new Idle(), forceChange: true);
			character.playSound("hurt", forcePlay: false, sendRpc: true);
		}
		else if (stateTime > 0.6f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
		else if (proj != null)
		{
			proj.changePos(character.pos.addxy(0f, -15f));
			proj.xDir = character.xDir;
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel.y = 0f;
		if (!character.isUnderwater())
		{
			proj = new Anim(character.pos, "speedburner_charged", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		if (proj != null && !proj.destroyed)
		{
			proj.destroySelf();
		}
		if (player.hasPlasma() && player.ownedByLocalPlayer) {
			new BusterForcePlasmaHit(
				0, player.weapon, character.getCenterPos(), -character.xDir,
				player, player.getNextActorNetId(), rpc: true
			);
		}
	}
}
