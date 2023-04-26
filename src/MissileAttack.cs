namespace MMXOnline;

public class MissileAttack : CharState
{
	public VileMissile weapon;

	public MissileAttack(VileMissile weapon, bool grounded)
		: base(grounded ? "idle_shoot" : "cannon_air", "", "", "")
	{
		this.weapon = weapon;
		isVileAttack = true;
	}

	public override void update()
	{
		base.update();
		if (character.grounded) {
			//groundCode();
			if (sprite == "cannon_air") {
				sprite = "idle_shoot";
				character.changeSpriteFromName(sprite, resetFrame: false);
				character.playSound("land", forcePlay: false, sendRpc: true);
			}
		} else {
			airChecks();
			if (!wasVileHovering) {
				wallClimbCheck();
				airMove();
			}
		}
		if (stateTime > VileWeaponData.shootTime)
		{
			character.changeToIdleOrFall();
		}
	}

	public static void shootLogic(Character character, VileMissile weapon)
	{
		Player player = character.player;
		bool isStunShot = weapon.type == 0;
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			Point shootVel = character.getVileShootVel(isStunShot);
			Point shootPos = character.pos.add(new Point(
				character.sprite.getCurrentFrame().POIs[0].x * character.getShootXDir(),
				character.sprite.getCurrentFrame().POIs[0].y
			));
			if (character.sprite.name.EndsWith("idle_shoot")) {
				shootPos = character.setCannonAim(shootVel);
			}
			if (isStunShot)
			{
				new StunShotProj(weapon, shootPos, character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), shootVel, rpc: true);
				return;
			}
			character.playSound("vileMissile", forcePlay: false, sendRpc: true);
			new VileMissileProj(weapon, shootPos, character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public static void mk2ShootLogic(Character character, VileMissile weapon) {
		Player player = character.player;
		Point? headPosNullable = character.getVileMK2StunShotPos();
		bool isStunShot = weapon.type == 0;
		if (headPosNullable.HasValue) {
			character.playSound("MK2Stunshot", forcePlay: false, sendRpc: true);
			new Anim(headPosNullable.Value, "dust", 1, character.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			if (isStunShot) {
				new VileMK2StunShotProj(new VileMK2StunShot(), headPosNullable.Value, character.getShootXDir(), character.player, character.player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true);
			} else {
				new VileMissileProj(weapon, headPosNullable.Value, character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		bool wasHover = false;
		if (!character.grounded && character.isVileMK5 &&
			(oldState is VileHover || oldState is AirDash || (
				oldState.wasVileHovering && oldState is not Fall && oldState is not Jump
			))
		) {
			sprite = "hover";
			defaultSprite = sprite;
			character.changeSpriteFromName("hover", resetFrame: true);
			character.useGravity = false;
			character.vel.y = 0;
			wasHover = true;
		}
		base.onEnter(oldState);
		if (wasHover) {
			wasVileHovering = true;
		}
		if (!character.isVileMK2) {
			shootLogic(character, weapon);
		} else {
			mk2ShootLogic(character, weapon);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
