namespace MMXOnline;

public class FailedSpawn
{
	public Point spawnPos;

	public int xDir;

	public ushort netId;

	public float time;

	public FailedSpawn(Point spawnPos, int xDir, ushort netId)
	{
		this.spawnPos = spawnPos;
		this.xDir = xDir;
		this.netId = netId;
	}
}
