namespace MMXOnline;

public class AirBombAttack : CharState
{
	private int bombNum;

	private VileBall weapon;

	private bool isGroundAttack = false;

	private Point offset = new(0, 0);

	private string attackButton = "none";

	public AirBombAttack(VileBall weapon, string attackButton)
		: base("air_bomb_attack", "", "", "")
	{
		this.weapon = weapon;
		this.attackButton = attackButton;
		isVileAttack = true;
	}

	public override void update()
	{
		base.update();
		if (weapon.type == 0)
		{
			if (bombNum > 0 && base.player.input.isPressed(attackButton, base.player))
			{
				character.changeToCrouchOrFall();
				return;
			}
			Point inputDir = base.player.input.getInputDir(base.player);
			if (inputDir.x == 0f)
			{
				inputDir.x = character.xDir;
			}
			if (stateTime > 0f && bombNum == 0)
			{
				bombNum++;
				var proj = new VileBombProj(
					weapon, character.pos.add(offset), (int)inputDir.x,
					base.player, 0, character.player.getNextActorNetId(), null, rpc: true
				);
				if (isGroundAttack) {
					proj.vel.y = -200;
					proj.maxTime = 1;
				}
			}
			if (stateTime > 0.23f && bombNum == 1)
			{
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0)))
				{
					character.changeToCrouchOrFall();
					return;
				}
				bombNum++;
				var proj = new VileBombProj(
					weapon, character.pos.add(offset), (int)inputDir.x,
					base.player, 0, character.player.getNextActorNetId(), null, rpc: true
				);
				if (isGroundAttack) {
					proj.vel.y = -200;
					proj.maxTime = 1;
				}
			}
			/*
			if (stateTime > 0.45 && bombNum == 2) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeState(new Fall(), forceChange: true);
					return;
				}
				bombNum++;
				new VileBombProj(weapon, character.pos, (int)inputDir.x, base.player, 0, character.player.getNextActorNetId(), null, rpc: true);
			}
			*/
			if (stateTime > 0.45) // 0.68
			{
				character.changeToCrouchOrFall();
			}
		}
		else if (weapon.type == 1)
		{
			VileElectricBomb ebw = new VileElectricBomb();
			if (bombNum > 2 &&
				stateTime > 0.26f &&
				!player.input.isHeld(attackButton, player)
			) {
				character.changeToIdleOrFall();
				return;
			}
			if (stateTime > 0f && bombNum == 0) {
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(150 * character.xDir, 0f), rpc: true);
			}
			if (stateTime > 0.1f && bombNum == 1) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(133 * character.xDir, 75f), rpc: true);
			}
			if (stateTime > 0.2f && bombNum == 2) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(75 * character.xDir, 133f), rpc: true);
			}
			if (stateTime > 0.3f && bombNum == 3) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(0f, 150f), rpc: true);
			}
			if (stateTime > 0.4f && bombNum == 4) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(-75 * character.xDir, 133f), rpc: true);
			}
			if (stateTime > 0.5f && bombNum == 5) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(-133 * character.xDir, 75f), rpc: true);
			}
			if (stateTime > 0.6f && bombNum == 6) {
				if (!character.tryUseVileAmmo(weapon.getAmmoUsage(0))) {
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos.add(offset), character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(-150 * character.xDir, 0f), rpc: true);
			}
			if (stateTime > 0.66f) {
				character.changeToIdleOrFall();
			}
		}
		else if (weapon.type == 2)
		{
			if (stateTime > 0f && bombNum == 0)
			{
				bombNum++;
				var proj = new PeaceOutRollerProj(
					weapon, character.pos.add(offset), character.xDir,
					base.player, 0, character.player.getNextActorNetId(), null, rpc: true
				);
				if (isGroundAttack) {
					proj.vel.y = -200;
					proj.maxTime = 1.6f;
				}
			}
			if (stateTime > 0.25f)
			{
				character.changeToCrouchOrFall();
			}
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
			isGroundAttack = true;
			offset.y = -11;
			offset.x = 8 * character.xDir;
		}
		if (weapon.type == 1) {
			if (character.grounded) {
				sprite = "idle_gizmo";
				defaultSprite = sprite;
				character.changeSpriteFromName(sprite, resetFrame: true);
				character.useGravity = true;
				isGroundAttack = true;
				offset.y = -29;
				offset.x = 20 * character.xDir;
			} else {
				sprite = "cannon_gizmo_air";
				defaultSprite = sprite;
				character.changeSpriteFromName(sprite, resetFrame: true);
				character.useGravity = false;
				isGroundAttack = false;
				offset.y = -35;
				offset.x = 18 * character.xDir;
			}
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
