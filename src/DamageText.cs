namespace MMXOnline;

public class DamageText
{
	public string text;

	public float time;

	public Point pos;

	public Point offset;

	public bool isHeal;

	public DamageText(string text, float time, Point pos, Point offset, bool isHeal)
	{
		this.text = text;
		this.time = time;
		this.pos = pos;
		this.offset = offset;
		this.isHeal = isHeal;
	}
}
