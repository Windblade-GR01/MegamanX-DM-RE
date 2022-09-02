namespace MMXOnline;

public class CopyShotDamageEvent
{
	public Character character;

	public float time;

	public CopyShotDamageEvent(Character character)
	{
		this.character = character;
		time = Global.time;
	}
}
