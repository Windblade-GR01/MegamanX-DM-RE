namespace MMXOnline;

public class NapalmAttack : CharState
{
	private bool shot;

	public NapalmAttack(string transitionSprite = "")
		: base("crouch_nade", "", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (!shot && character.sprite.frameIndex == 2)
		{
			shot = true;
			character.setVileShootTime(base.player.vileNapalmWeapon);
			Point poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			if (base.player.vileNapalmWeapon.type == 0)
			{
				new NapalmGrenadeProj(base.player.vileNapalmWeapon, character.pos.add(poi), character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			}
			else if (base.player.vileNapalmWeapon.type == 1)
			{
				new MK2NapalmGrenadeProj(base.player.vileNapalmWeapon, character.pos.add(poi), character.xDir, character.player, character.player.getNextActorNetId(), null, rpc: true);
			}
			else if (base.player.vileNapalmWeapon.type == 2)
			{
				new SplashHitGrenadeProj(base.player.vileNapalmWeapon, character.pos.add(poi), character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Crouch(""), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
