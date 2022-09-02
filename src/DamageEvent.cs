namespace MMXOnline;

public struct DamageEvent
{
	public Player attacker;

	public int weapon;

	public int? projId;

	public float time;

	public bool envKillOnly;

	public DamageEvent(Player attacker, int weapon, int? projId, bool envKillOnly, float time)
	{
		this.attacker = attacker;
		this.weapon = weapon;
		this.projId = projId;
		this.envKillOnly = envKillOnly;
		this.time = time;
	}
}
