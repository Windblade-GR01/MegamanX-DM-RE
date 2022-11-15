namespace MMXOnline;

public interface IDamagableChara {
	public float health {get; set;}

	public float maxHealth {get; set;}

	public int scannerDamageStacks {get; set;}

	public float subTankCooldown {get; set;}
}