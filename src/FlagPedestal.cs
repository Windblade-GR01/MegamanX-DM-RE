namespace MMXOnline;

public class FlagPedestal : Actor {
	public int alliance;

	public FlagPedestal(int alliance, Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base("flag_pedastal", pos, netId, ownedByLocalPlayer, dontAddToLevel: false) {
		this.alliance = alliance;
		useGravity = false;
		setzIndex(-2000001L);
		if (this.alliance == 0) {
			addRenderEffect(RenderEffectType.BlueShadow);
		} else {
			addRenderEffect(RenderEffectType.RedShadow);
		}
	}

	public override void onCollision(CollideData other) {
		base.onCollision(other);
		if (!ownedByLocalPlayer) {
			return;
		}
		Collider otherCollider = other.otherCollider;
		if (otherCollider != null && otherCollider.flag == 0 ||
			other.gameObject is not Actor actor ||
			actor.ctfFlag == null ||
			actor.getOwner()?.alliance != alliance
		) {
			return;
		}
		actor.ctfFlag.returnFlag();
		actor.ctfFlag = null;
		if (actor is Character chr) {
			if (chr.ai != null) {
				chr.ai.changeState(new FindPlayer(chr));
			}
			chr.player.scrap += 5;
			RPC.actorToggle.sendRpc(chr.netId, RPCActorToggleType.AwardScrap);
			string msg = chr.player.name + " scored";
			Global.level.gameMode.addKillFeedEntry(
				new KillFeedEntry(msg, chr.player.alliance, chr.player), sendRpc: true
			);
		}
		if (actor is Maverick mvrk) {
			mvrk.player.scrap += 5;
			RPC.actorToggle.sendRpc(mvrk.player.character.netId, RPCActorToggleType.AwardScrap);
			string msg = mvrk.player.name + " scored";
			Global.level.gameMode.addKillFeedEntry(
				new KillFeedEntry(msg, mvrk.player.alliance, mvrk.player), sendRpc: true
			);
		}
		CTF ctf = Global.level.gameMode as CTF;
		if (Global.isHost) {
			if (alliance == 0) {
				ctf.bluePoints++;
			} else {
				ctf.redPoints++;
			}
			Global.level.gameMode.syncTeamScores();
		}
	}
}
