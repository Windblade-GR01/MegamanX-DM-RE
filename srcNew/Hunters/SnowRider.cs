
namespace MMXOnline;

public class SnowRider: Hunter {

	public SnowRider(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base(owner, pos, netId, ownedByLocalPlayer, sendRpc) {
		maverickSpriteName = "snow_rider";
		changeSprite("idle", resetFrame: true);
		this.setMaxHealth();
	}
}