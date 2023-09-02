namespace MMXOnline;

public class NecroBurstAttack : CharState
{
	private bool shot;

	public VileLaser weapon;

	public NecroBurstAttack(VileLaser weapon, bool grounded)
		: base(grounded ? "idle_shoot" : "cannon_air", "", "", "")
	{
		this.weapon = weapon;
		isVileAttack = true;
		isVileAttack = true;
	}

	public override void update()
	{
		base.update();
		if (!character.grounded) {
			airChecks();
			airMove();
			if (shot) { wallClimbCheck(); }
		}
		if (character.sprite.name.Contains("cannon_air") && character.grounded) {
			character.changeSpriteFromName("idle_shoot", resetFrame: false);
			character.playSound("land", forcePlay: false, sendRpc: true);
		}
		if (!shot)
		{
			shot = true;
			shoot(character, weapon, false);
		}
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shoot(Character character, VileLaser weapon, bool inRideArmor)
	{
		if (character.tryUseVileAmmo(weapon.getAmmoUsage(0)))
		{
			Point shootPos = character.setCannonAim(new Point(1f, 0f));
			new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), shootPos, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("necroburst", forcePlay: false, sendRpc: true);

			if (!inRideArmor) {
				float selfDmg = 5;
				if (character.player.health < 7) {
					selfDmg = 5;
				}
				character.applyDamage(
					character.player, 75,
					selfDmg, (int)NewProjIds.SelfDmg
				);
			}
		}
	}
}
