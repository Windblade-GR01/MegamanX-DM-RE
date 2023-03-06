namespace MMXOnline;

public class SubTank
{
	public float health;

	public const float maxHealth = 16f;

	public bool isInUse;

	public Player player;

	public void use(Character character)
	{
		character.addHealth(health);
		character.usedSubtank = this;
		RPC.useSubtank.sendRpc(character.netId, (int)health);
	}

	public void use(Maverick maverick)
	{
		if (maverick.commandMode == (int)MaverickModeId.TagTeam) {
			if (maverick.player?.character == null) {
				return;
			}
			use(maverick.player.character);
			return;
		}
		maverick.addHealth(health, fillSubtank: false);
		maverick.usedSubtank = this;
		RPC.useSubtank.sendRpc(maverick.netId, (int)health);
	}
}
