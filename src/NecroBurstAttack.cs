namespace MMXOnline;

public class NecroBurstAttack : CharState
{
	private bool shot;

	public NecroBurstAttack()
		: base("idle_shoot", "", "", "")
	{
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
			shoot(character);
		}
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shoot(Character character)
	{
		Point poi = character.getCenterPos();
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			poi = character.pos.add(poi);
		}
		if (character.tryUseVileAmmo(character.player.vileLaserWeapon.getAmmoUsage(0)))
		{
			new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), poi, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("necroburst", forcePlay: false, sendRpc: true);

			if (!(character.charState is InRideArmor inRideArmor && inRideArmor.isHiding)) {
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
