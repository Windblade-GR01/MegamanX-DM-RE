namespace MMXOnline;

public class TriadThunderChargedState : CharState
{
	private bool fired;

	private bool groundedOnce;

	public TriadThunderChargedState(bool grounded)
		: base((!grounded) ? "fall" : "punch_ground", "", "", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (!groundedOnce)
		{
			if (!character.grounded)
			{
				stateTime = 0f;
				return;
			}
			groundedOnce = true;
			sprite = "punch_ground";
			character.changeSprite("mmx_punch_ground", resetFrame: true);
		}
		if (character.frameIndex >= 6 && !fired)
		{
			fired = true;
			float x = character.pos.x;
			float y = character.pos.y;
			character.shakeCamera(sendRpc: true);
			TriadThunder weapon = new TriadThunder();
			new TriadThunderProjCharged(weapon, new Point(x, y), -1, 0, base.player, base.player.getNextActorNetId(), rpc: true);
			new TriadThunderProjCharged(weapon, new Point(x, y), 1, 0, base.player, base.player.getNextActorNetId(), rpc: true);
			var quake = new TriadThunderQuake(
				weapon, new Point(x, y), 1, base.player, base.player.getNextActorNetId(), rpc: true
			);
			if (player.hasPlasma()) {
				quake.releasePlasma = true;
			}
			character.playSound("crashX3", forcePlay: false, sendRpc: true);
		}
		if (stateTime > 0.75f)
		{
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.vel.y < 0f)
		{
			character.vel.y = 0f;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
