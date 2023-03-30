namespace MMXOnline;

public class NapalmAttack : CharState
{
	private bool shot;

	private int shootFrame = 2;

	public Napalm weapon;

	public NapalmAttack(Napalm weapon, string transitionSprite = "")
		: base("crouch_nade", "", "", transitionSprite)
	{
		this.weapon = weapon;
		isVileAttack = true;
	}

	public override void update()
	{
		base.update();
		if (!shot && character.sprite.frameIndex == shootFrame)
		{
			shot = true;
			character.setVileShootTime(weapon);
	
			Point poi = new(0, 0);
			if (character.sprite.getCurrentFrame().POIs.Count > 0) {
				poi = character.sprite.getCurrentFrame().POIs[0];
			}
			poi.x *= character.xDir;

			if (weapon.type == 0)
			{
				var proj = new NapalmGrenadeProj(
					weapon, character.pos.add(poi), character.xDir,
					character.player, character.player.getNextActorNetId(), rpc: true
				);
				if (!character.grounded) {
					proj.vel.y = 0;
				}
			}
			else if (weapon.type == 1)
			{
				if(character.isVileMK2){
				character.playSound("FireNappalmMK2", forcePlay: false, sendRpc: true);
				}
				if(character.isVileMK5){
				character.playSound("91_buster_shot", forcePlay: false, sendRpc: true);
				}
				var proj = new MK2NapalmGrenadeProj(
					weapon, character.pos.add(poi), character.xDir,
					character.player, character.player.getNextActorNetId(), null, rpc: true
				);
				if (!character.grounded) {
					proj.vel.y = 0;
				}
			}
			else if (weapon.type == 2)
			{
				var proj = new SplashHitGrenadeProj(
					weapon, character.pos.add(poi), character.xDir,
					character.player, character.player.getNextActorNetId(), rpc: true
				);
				if (!character.grounded) {
					proj.vel.y = 0;
				}
			}
		}
		if (character.isAnimOver())
		{
			character.changeToCrouchOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!character.grounded) {
			sprite = "air_bomb_attack";
			defaultSprite = sprite;
			character.changeSpriteFromName(sprite, resetFrame: true);
			character.useGravity = false;
			character.vel.y = 0;
			character.vel.x = 0;
			shootFrame = 2;
			character.sprite.wrapMode = "once";
		}
		if (player.isVile) {
			character.sharedNapalmCooldown = character.sharedNapalmMaxCooldown;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		if (player.isVile) {
			character.sharedNapalmCooldown = character.sharedNapalmMaxCooldown;
		}
	}
}
