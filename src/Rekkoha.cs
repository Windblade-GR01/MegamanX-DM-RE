namespace MMXOnline;

public class Rekkoha : CharState
{
	private bool fired1;

	private bool fired2;

	private bool fired3;

	private bool fired4;

	private bool fired5;

	private bool sound;

	private int loop;

	public RekkohaEffect effect;

	public Weapon weapon;

	public Rekkoha(Weapon weapon)
		: base("rekkoha", "", "", "")
	{
		this.weapon = weapon;
		invincible = true;
	}

	public override void update()
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		float topScreenY = Global.level.getTopScreenY(character.pos.y);
		if (character.frameIndex == 13 && loop < 15)
		{
			character.frameIndex = 10;
			loop++;
		}
		if (character.frameIndex == 5 && !sound)
		{
			sound = true;
			character.playSound("rekkoha", forcePlay: false, sendRpc: true);
		}
		if (stateTime > 0.5f && !fired1)
		{
			fired1 = true;
			new RekkohaProj(weapon, new Point(character.pos.x, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (stateTime > 0.7f && !fired2)
		{
			fired2 = true;
			new RekkohaProj(weapon, new Point(character.pos.x - 35f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
			new RekkohaProj(weapon, new Point(character.pos.x + 35f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (stateTime > 0.9f && !fired3)
		{
			fired3 = true;
			new RekkohaProj(weapon, new Point(character.pos.x - 70f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
			new RekkohaProj(weapon, new Point(character.pos.x + 70f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (stateTime > 1.1f && !fired4)
		{
			fired4 = true;
			new RekkohaProj(weapon, new Point(character.pos.x - 110f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
			new RekkohaProj(weapon, new Point(character.pos.x + 110f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (stateTime > 1.4f && !fired5)
		{
			fired5 = true;
			new RekkohaProj(weapon, new Point(character.pos.x - 150f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
			new RekkohaProj(weapon, new Point(character.pos.x + 150f, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (base.player.isMainPlayer)
		{
			effect = new RekkohaEffect();
		}
	}

	public override void onExit(CharState newState)
	{
		weapon.shootTime = weapon.rateOfFire;
		base.onExit(newState);
	}
}
