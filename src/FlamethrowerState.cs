namespace MMXOnline;

public class FlamethrowerState : CharState
{
	public float shootTime;

	public Point shootPOI = new Point(-1f, -1f);

	public bool isGroundAttack = false;

	public VileFlamethrower weapon;

	public string attackButton;

	public FlamethrowerState(VileFlamethrower weapon, string attackButton = "none")
		: base("flamethrower", "", "", "")
	{
		this.weapon = weapon;
		this.attackButton = attackButton;
		isVileAttack = true;
	}

	public override void update()
	{
		base.update();
		character.turnToInput(base.player.input, base.player);
		shootTime += Global.spf;
		if (shootTime > 0.06f)
		{
			if (!character.tryUseVileAmmo(2f))
			{
				character.changeToCrouchOrFall();
				return;
			}
			shootTime = 0f;
			character.playSound("flamethrower");
			var proj = new FlamethrowerProj(
				weapon, character.getPOIPos(shootPOI),
				character.xDir, napalmInput: false,
				player, player.getNextActorNetId(),
				sendRpc: true
			);
			if (isGroundAttack && weapon.projId != (int)ProjIds.DragonsWrath) {
				proj.vel.y = -200;
				proj.vel.x *= 2f;
				proj.maxTimeMul = 2.125f;
				if (proj.projId == (int)ProjIds.SeaDragonRage) {
					proj.maxTimeMul = 3;
				}
				proj.useGravity = true;
			}
		}
		if (character.loopCount > 4 || stateTime > 0.24f && !player.input.isHeld(attackButton, base.player))
		{
			character.changeToCrouchOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false; 
		character.vel = default(Point);
		if (character.grounded) {
			sprite = "crouch_nade";
			defaultSprite = sprite;
			character.changeSpriteFromName(sprite, resetFrame: true);
			character.useGravity = true;
			character.sprite.wrapMode = "loop";
			character.sprite.loopStartFrame = 2;
			isGroundAttack = true;
			shootPOI.y = -11;
			shootPOI.x = 8;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
