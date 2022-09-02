namespace MMXOnline;

public class VulcanMuzzleAnim : Anim
{
	private Character chr;

	public VulcanMuzzleAnim(Vulcan weapon, Point pos, int xDir, Character chr, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, weapon.muzzleSprite, xDir, netId, destroyOnEnd: true, sendRpc, ownedByLocalPlayer)
	{
		this.chr = chr;
	}

	public override void postUpdate()
	{
		if (chr.currentFrame.getBusterOffset().HasValue)
		{
			changePos(chr.getShootPos());
		}
	}
}
