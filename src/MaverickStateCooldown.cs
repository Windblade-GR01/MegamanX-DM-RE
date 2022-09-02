namespace MMXOnline;

public class MaverickStateCooldown
{
	public readonly bool isGlobal;

	public readonly bool startOnEnter;

	public readonly float maxCooldown;

	public float cooldown;

	public MaverickStateCooldown(bool isGlobal, bool startOnEnter, float maxCooldown)
	{
		this.isGlobal = isGlobal;
		this.startOnEnter = startOnEnter;
		this.maxCooldown = maxCooldown;
	}
}
