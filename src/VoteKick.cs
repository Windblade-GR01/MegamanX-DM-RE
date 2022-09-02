using Newtonsoft.Json;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class VoteKick
{
	public Player player;

	public bool ownedByLocalPlayer;

	public int kickDuration;

	public string kickReason;

	public bool voted;

	public int yesVotes;

	public int noVotes;

	public string myVote;

	public float time;

	public int playerCount;

	public VoteKick(Player player, bool ownedByLocalPlayer, int kickDuration, string kickReason)
	{
		this.player = player;
		this.ownedByLocalPlayer = ownedByLocalPlayer;
		this.kickDuration = kickDuration;
		this.kickReason = kickReason;
		playerCount = Global.level.players.Count - 1;
		yesVotes = 1;
		if (ownedByLocalPlayer)
		{
			voted = true;
			myVote = "yes";
		}
	}

	public static void initiate(Player player, int kickDuration, string kickReason)
	{
		if (!(Global.level.gameMode.voteKickCooldown > 0f))
		{
			Global.level.gameMode.voteKickCooldown = 60f;
			if (Global.level.gameMode.currentVoteKick == null)
			{
				VoteKick voteKick = new VoteKick(player, ownedByLocalPlayer: true, kickDuration, kickReason);
				Global.level.gameMode.currentVoteKick = voteKick;
				string voteKickJson = JsonConvert.SerializeObject(new RPCKickPlayerJson(player.name, player.serverPlayer.deviceId, kickDuration, kickReason));
				Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(Global.level.mainPlayer.name + " initiated vote kick on " + player.name + ".", null, null, alwaysShow: true), sendRpc: true);
				Global.serverClient?.rpc(RPC.voteKickStart, voteKickJson);
			}
		}
	}

	public static void sync(Player player, int kickDuration, string kickReason)
	{
		if (Global.level.gameMode.currentVoteKick == null)
		{
			VoteKick voteKick = new VoteKick(player, ownedByLocalPlayer: false, kickDuration, kickReason);
			Global.level.gameMode.currentVoteKick = voteKick;
		}
	}

	public void update()
	{
		time += Global.spf;
		if (time > 60f)
		{
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Vote kick timed out (60 sec max)", null, null, alwaysShow: true));
			Global.level.gameMode.currentVoteKick = null;
			return;
		}
		if (!voted && !isVictim())
		{
			if (Global.input.isPressed(Keyboard.Key.F1))
			{
				vote(yes: true);
			}
			else if (Global.input.isPressed(Keyboard.Key.F2))
			{
				vote(yes: false);
			}
		}
		if (ownedByLocalPlayer)
		{
			if (isVoteKicked())
			{
				RPCKickPlayerJson kickPlayerObj = new RPCKickPlayerJson(player.name, player.serverPlayer.deviceId, kickDuration, kickReason);
				Global.serverClient?.rpc(RPC.kickPlayerRequest, JsonConvert.SerializeObject(kickPlayerObj));
				Global.serverClient?.rpc(RPC.voteKickEnd);
				Global.level.gameMode.currentVoteKick = null;
			}
			else if (voteKickFailed())
			{
				Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Vote kick failed to reach majority.", null, null, alwaysShow: true), sendRpc: true);
				Global.serverClient?.rpc(RPC.voteKickEnd);
				Global.level.gameMode.currentVoteKick = null;
			}
		}
	}

	private bool voteKickFailed()
	{
		if (noVotes < neededVotes())
		{
			return yesVotes + noVotes >= playerCount;
		}
		return true;
	}

	public int neededVotes()
	{
		return playerCount / 2 + 1;
	}

	public void render()
	{
		string textStr = $"Vote kick player {player.name}? Yes: {yesVotes} No: {noVotes} Needed: {neededVotes()}";
		string reason = $"Reason: {kickReason}, Minutes: {kickDuration}";
		string instructions = getInstructions();
		Helpers.drawTextStd(textStr, Global.halfScreenW, 174f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Regular, null, matchAlliance: true);
		Helpers.drawTextStd(reason, Global.halfScreenW, 182f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Regular, null, matchAlliance: true);
		Helpers.drawTextStd(instructions, Global.halfScreenW, 190f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Regular, null, matchAlliance: true);
	}

	public string getInstructions()
	{
		if (isVictim())
		{
			return "";
		}
		if (voted)
		{
			return "(You have voted " + myVote + ")";
		}
		return "F1: Yes, F2: No";
	}

	public bool isVictim()
	{
		return Global.level.mainPlayer.name == player.name;
	}

	public bool isVoteKicked()
	{
		return yesVotes >= neededVotes();
	}

	public void vote(bool yes)
	{
		voted = true;
		byte voteByte;
		if (yes)
		{
			yesVotes++;
			myVote = "yes";
			voteByte = 0;
		}
		else
		{
			noVotes++;
			myVote = "no";
			voteByte = 1;
		}
		if (!ownedByLocalPlayer)
		{
			Global.serverClient?.rpc(RPC.voteKick, voteByte);
		}
	}
}
