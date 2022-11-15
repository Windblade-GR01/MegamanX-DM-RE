
namespace MMXOnline;

public class Hoganmer: Hunter {

	public Hoganmer(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base(owner, pos, netId, ownedByLocalPlayer, sendRpc) {
		maverickSpriteName = "hoganmer";
		changeSprite("idle", resetFrame: true);
		this.setMaxHealth();

		netActorCreateId = NetActorCreateId.Hoganmer;
		if (sendRpc) { createActorRpc(owner.id); }
	}
}