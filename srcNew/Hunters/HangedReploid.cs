namespace MMXOnline;

public class HangedReploid : Hunter {
	public HangedReploid(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base(owner, pos, netId, ownedByLocalPlayer, sendRpc) {
		maverickSpriteName = "hanged";
		changeSprite("idle", resetFrame: true);
		this.setMaxHealth();

		netActorCreateId = NetActorCreateId.HangedReploid;
		if (sendRpc) { createActorRpc(owner.id); }
	}
}