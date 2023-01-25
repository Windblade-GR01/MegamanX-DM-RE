namespace MMXOnline;

public class NecroBurstAttack : CharState
{
	private bool shot;

	public VileLaser weapon;

	public NecroBurstAttack(VileLaser weapon)
		: base("idle_shoot", "", "", "")
	{
		this.weapon = weapon;
	}

	public override void update()
	{
		if (!character.grounded) {
			airCode();
		}
		base.update();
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
		Point poi = character.getCenterPos();
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			poi = character.pos.add(poi);
		}
		if (character.tryUseVileAmmo(weapon.getAmmoUsage(0)))
		{
			new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), poi, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("necroburst", forcePlay: false, sendRpc: true);

			if (!inRideArmor) {
				float selfDmg = 6;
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
