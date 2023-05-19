namespace MMXOnline;

public class Rakuhouha : CharState
{
	public Weapon weapon;

	private bool fired;

	private bool fired2;

	private bool fired3;

	private const float shinMessenkouWidth = 40f;

	public DarkHoldProj darkHoldProj;

	private RakuhouhaType type => (RakuhouhaType)weapon.type;

	public Rakuhouha(Weapon weapon)
		: base((weapon.type == 4) ? "darkhold" : (weapon.type == 1 || weapon.type == 4) ? "cflasher" : "rakuhouha", "", "", "")
	{
		this.weapon = weapon;
		invincible = true;
		immuneToWind = false;
	}

	public override void update()
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		bool isCFlasher = type == RakuhouhaType.CFlasher;
		_ = type;
		bool isShinMessenkou = type == RakuhouhaType.ShinMessenkou;
		bool isDarkHold = type == RakuhouhaType.DarkHold;
		float x = character.pos.x;
		float y = character.pos.y;
		if (character.reversedGravity) {
			y -= character.reversedGravityOffset;
		}
		if (character.frameIndex > 7 && !fired)
		{
			fired = true;
			if (isShinMessenkou || player.isRaidBoss)
			{
				character.playSound("ZeroShinMassenkouBullet", forcePlay: false, sendRpc: true);
				new ShinMessenkouProj(weapon, new Point(x - 40f, y), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				new ShinMessenkouProj(weapon, new Point(x + 40f, y), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (isDarkHold || player.isRaidBoss)
			{
				darkHoldProj = new DarkHoldProj(weapon, new Point(character.pos.x, character.pos.y + -34f), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (!isShinMessenkou && !isDarkHold || player.isRaidBoss)
			{
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, -1f, 0f, base.player, base.player.getNextActorNetId(), 180, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, -0.92f, -0.38f * character.getYMod(), base.player, base.player.getNextActorNetId(), 135, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, -0.707f, -0.707f * character.getYMod(), base.player, base.player.getNextActorNetId(), 135, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, -0.38f, -0.92f * character.getYMod(), base.player, base.player.getNextActorNetId(), 135, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, 0f, -1f * character.getYMod(), base.player, base.player.getNextActorNetId(), 90, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, 0.92f, -0.38f * character.getYMod(), base.player, base.player.getNextActorNetId(), 45, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, 0.707f, -0.707f * character.getYMod(), base.player, base.player.getNextActorNetId(), 45, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, 0.38f, -0.92f * character.getYMod(), base.player, base.player.getNextActorNetId(), 45, rpc: true);
				new RakuhouhaProj(weapon, new Point(x, y), isCFlasher, 1f, 0f, base.player, base.player.getNextActorNetId(), 0, rpc: true);
			}
			if (player.isRaidBoss) {
				float topScreenY = Global.level.getTopScreenY(character.pos.y);
				new RekkohaProj(weapon, new Point(character.pos.x, topScreenY), base.player, base.player.getNextActorNetId(), rpc: true);
				new RekkohaProj(weapon, new Point(character.pos.x - 35f, topScreenY-20), base.player, base.player.getNextActorNetId(), rpc: true);
				new RekkohaProj(weapon, new Point(character.pos.x + 35f, topScreenY-20), base.player, base.player.getNextActorNetId(), rpc: true);
				new RekkohaProj(weapon, new Point(character.pos.x - 70f, topScreenY-40), base.player, base.player.getNextActorNetId(), rpc: true);
				new RekkohaProj(weapon, new Point(character.pos.x + 70f, topScreenY-40), base.player, base.player.getNextActorNetId(), rpc: true);
			}

			if ((!isCFlasher && !isDarkHold && !isShinMessenkou) || player.isRaidBoss)
			{
				character.shakeCamera(sendRpc: true);
				character.playSound("rakuhouha", forcePlay: false, sendRpc: true);

				if (player.isRaidBoss) {
				character.playSound("rekkoha", forcePlay: false, sendRpc: true);
				character.playSound("dark_hold", forcePlay: false, sendRpc: true);
				if (Helpers.randomRange(0, 1) == 0)
				{
					character.playSound("X6_ZeroN_Nigeru", forcePlay: false, sendRpc: true);
				}
				else
				{
					character.playSound("X6_ZeroN_Owari", forcePlay: false, sendRpc: true);
				}
				}
			}
			else if (isCFlasher && !isDarkHold)
			{
				character.playSound("cflasher", forcePlay: false, sendRpc: true);
			}
			else if (!isCFlasher && isDarkHold)
			{
				character.playSound("dark_hold", forcePlay: false, sendRpc: true);
				if (Helpers.randomRange(0, 1) == 0)
				{
					character.playSound("X6_ZeroN_Nigeru", forcePlay: false, sendRpc: true);
				}
				else
				{
					character.playSound("X6_ZeroN_Owari", forcePlay: false, sendRpc: true);
				}

			}
			else if (!isCFlasher && !isDarkHold && isShinMessenkou)
			{
				character.shakeCamera(sendRpc: true);
				character.playSound("rakuhouha", forcePlay: false, sendRpc: true);
			}
		}
		if (!fired2 && isShinMessenkou && character.frameIndex > 11)
		{
			fired2 = true;
			character.playSound("ZeroShinMassenkouBullet", forcePlay: false, sendRpc: true);
			new ShinMessenkouProj(weapon, new Point(x - 80f, y), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			new ShinMessenkouProj(weapon, new Point(x + 80f, y), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (!fired3 && isShinMessenkou && character.frameIndex > 14)
		{
			fired3 = true;
			character.playSound("ZeroShinMassenkouBullet", forcePlay: false, sendRpc: true);
			new ShinMessenkouProj(weapon, new Point(x - 120f, y), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			new ShinMessenkouProj(weapon, new Point(x + 120f, y), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		weapon.shootTime = weapon.rateOfFire;
		base.onExit(newState);
	}
}
