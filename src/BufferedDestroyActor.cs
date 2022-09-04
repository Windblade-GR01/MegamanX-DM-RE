namespace MMXOnline;

public class BufferedDestroyActor
{
	public ushort netId;

	public string destroySprite;

	public string destroySound;

	public float time;

	public BufferedDestroyActor(ushort netId, string destroySprite, string destroySound)
	{
		this.netId = netId;
		this.destroySprite = destroySprite;
		this.destroySound = destroySound;
	}
}
