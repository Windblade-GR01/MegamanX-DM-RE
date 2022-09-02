namespace MMXOnline;

public class BackloggedSpawns
{
	public int playerId;

	public Point spawnPoint;

	public int xDir;

	public ushort charNetId;

	public float time;

	public BackloggedSpawns(int playerId, Point spawnPoint, int xDir, ushort charNetId)
	{
		this.playerId = playerId;
		this.spawnPoint = spawnPoint;
		this.xDir = xDir;
		this.charNetId = charNetId;
		time = 0f;
	}

	public bool trySpawnPlayer()
	{
		Player player = Global.level.getPlayerById(playerId);
		if (player != null)
		{
			player.spawnCharAtPoint(spawnPoint, xDir, charNetId, sendRpc: false);
			return true;
		}
		return false;
	}
}
