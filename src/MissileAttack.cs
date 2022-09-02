namespace MMXOnline;

public class MissileAttack : CharState
{
	public MissileAttack()
		: base("idle_shoot", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		groundCodeWithMove();
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shootLogic(Character character)
	{
		Player player = character.player;
		bool isStunShot = player.vileMissileWeapon.type == 0;
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			Point shootVel = character.getVileShootVel(isStunShot);
			Point poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			if (isStunShot)
			{
				new StunShotProj(player.vileMissileWeapon, character.pos.add(poi), character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), shootVel, rpc: true);
				return;
			}
			character.playSound("vileMissile", forcePlay: false, sendRpc: true);
			new VileMissileProj(player.vileMissileWeapon, character.pos.add(poi), character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public static void mk2ShootLogic(Character character, bool isStunShot)
	{
		Player player = character.player;
		Point? headPosNullable = character.getVileMK2StunShotPos();
		if (headPosNullable.HasValue)
		{
			character.playSound("mk2rocket", forcePlay: false, sendRpc: true);
			new Anim(headPosNullable.Value, "dust", 1, character.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			if (isStunShot)
			{
				new VileMK2StunShotProj(new VileMK2StunShot(), headPosNullable.Value, character.getShootXDir(), character.player, character.player.getNextActorNetId(), character.getVileShootVel(aimable: true), rpc: true);
			}
			else
			{
				new VileMissileProj(player.vileMissileWeapon, headPosNullable.Value, character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		shootLogic(character);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
