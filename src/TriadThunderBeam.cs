using System.Collections.Generic;

namespace MMXOnline;

public class TriadThunderBeam : Actor
{
	private int type;

	private int count;

	private float time = 1f;

	private Player player;

	public List<TriadThunderBeamPiece> pieces = new List<TriadThunderBeamPiece>();

	public TriadThunderBeam(Point pos, int type, int xDir, int yDir, Player player, bool ownedByLocalPlayer)
		: base("empty", pos, null, ownedByLocalPlayer, dontAddToLevel: false)
	{
		base.xDir = xDir;
		base.yDir = yDir;
		this.type = type;
		this.player = player;
		useGravity = false;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		time += Global.spf;
		if (time > 0.03f && count < 5)
		{
			int xInc = 0;
			int yInc = -16 * yDir;
			if (type == 1)
			{
				xInc = 12 * xDir;
				yInc = 12 * yDir;
			}
			time = 0f;
			count++;
			Point lastPos = ((pieces.Count > 0) ? pieces[pieces.Count - 1].pos : pos);
			pieces.Add(new TriadThunderBeamPiece(new TriadThunder(), lastPos.addxy(xInc, yInc), xDir, yDir, player, type, player.getNextActorNetId(), rpc: true));
		}
		if (count >= 5)
		{
			destroySelf();
		}
	}
}
