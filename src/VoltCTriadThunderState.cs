namespace MMXOnline;

public class VoltCTriadThunderState : MaverickState
{
	public VoltCTriadThunderState()
		: base("spit", "")
	{
		exitOnAnimEnd = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();

		Point? shootPos = maverick.getFirstPOI();
		VoltCatfish vc = maverick as VoltCatfish;
		if (!once && shootPos.HasValue)
		{
			maverick.playSound("voltcTriadThunder", forcePlay: false, sendRpc: true);
			once = true;
			int type = ((vc.mines.Count != 0) ? 1 : 0);
			VoltCTriadThunderProj proj1 = new VoltCTriadThunderProj(maverick.weapon, shootPos.Value, maverick.xDir, type, new Point(maverick.xDir, 0.5f), vc, base.player, base.player.getNextActorNetId(), rpc: true);
			VoltCTriadThunderProj proj2 = new VoltCTriadThunderProj(maverick.weapon, shootPos.Value, maverick.xDir, type, new Point(maverick.xDir, 0f), vc, base.player, base.player.getNextActorNetId(), rpc: true);
			VoltCTriadThunderProj proj3 = new VoltCTriadThunderProj(maverick.weapon, shootPos.Value, maverick.xDir, type, new Point(maverick.xDir, -0.5f), vc, base.player, base.player.getNextActorNetId(), rpc: true);
			if (type == 0) {
				vc.mines.Add(proj1);
				vc.mines.Add(proj2);
				vc.mines.Add(proj3);
				vc.shootCooldown = 0;
			} else {
				vc.shootCooldown = 1f;
			}
		}
	}
}
