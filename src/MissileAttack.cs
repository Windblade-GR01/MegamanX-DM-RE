namespace MMXOnline;

public class MissileAttack : CharState
{
	public VileMissile weapon;

	public MissileAttack(VileMissile weapon)
		: base("idle_shoot", "", "", "")
	{
		this.weapon = weapon;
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

	public static void shootLogic(Character character, VileMissile weapon)
	{
		Player player = character.player;
		bool isStunShot = weapon.type == 0;
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			Point shootVel = character.getVileShootVel(isStunShot);
			Point poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			if (isStunShot)
			{
				new StunShotProj(weapon, character.pos.add(poi), character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), shootVel, rpc: true);
				return;
			}
			character.playSound("vileMissile", forcePlay: false, sendRpc: true);
			new VileMissileProj(weapon, character.pos.add(poi), character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public static void mk2ShootLogic(Character character, VileMissile weapon)
	{
		Player player = character.player;
		Point? headPosNullable = character.getVileMK2StunShotPos();
		bool isStunShot = weapon.type == 0;
		if (headPosNullable.HasValue)
		{
			character.playSound("mk2rocket", forcePlay: false, sendRpc: true);
			new Anim(headPosNullable.Value, "dust", 1, character.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			if (isStunShot)
			{
				new VileMK2StunShotProj(new VileMK2StunShot(), headPosNullable.Value, character.getShootXDir(), character.player, character.player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true);
			}
			else
			{
				new VileMissileProj(weapon, headPosNullable.Value, character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		shootLogic(character, weapon);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
