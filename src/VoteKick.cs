using System.Linq;
using Newtonsoft.Json;
using SFML.Window;

namespace MMXOnline;

public class VoteKick
{
	public Player player;

	public bool ownedByLocalPlayer;

	public bool voted;

	public int yesVotes;

	public int noVotes;

	public string myVote;

	public float time;

	public int playerCount;

	public VoteType type;

	public int kickDuration;

	public string kickReason;

	public VoteKick(Player player, bool ownedByLocalPlayer, VoteType type, int kickDuration, string kickReason)
	{
		this.player = player;
		this.ownedByLocalPlayer = ownedByLocalPlayer;
		this.type = type;
		this.kickDuration = kickDuration;
		this.kickReason = kickReason;
		playerCount = Global.level.players.Count((Player p) => !p.isBot) - 1;
		yesVotes = 1;
		if (ownedByLocalPlayer)
		{
			voted = true;
			myVote = "yes";
		}
	}

	public static void initiate(Player player, VoteType type, int kickDuration, string kickReason)
	{
		if (Global.level.gameMode.voteKickCooldown > 0f)
		{
			return;
		}
		Global.level.gameMode.voteKickCooldown = 180f;
		if (Global.level.gameMode.currentVoteKick == null)
		{
			VoteKick voteKick = new VoteKick(player, ownedByLocalPlayer: true, type, kickDuration, kickReason);
			Global.level.gameMode.currentVoteKick = voteKick;
			string voteKickJson = JsonConvert.SerializeObject(new RPCKickPlayerJson(type, player.name, player.serverPlayer.deviceId, kickDuration, kickReason));
			string chatMsg = Global.level.mainPlayer.name + " initiated Vote Kick on " + player.name + ".";
			if (type == VoteType.EndMatch)
			{
				chatMsg = Global.level.mainPlayer.name + " initiated vote to end match.";
			}
			if (type == VoteType.ResetFlags)
			{
				chatMsg = Global.level.mainPlayer.name + " initiated vote to reset flags.";
			}
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(chatMsg, null, null, alwaysShow: true), sendRpc: true);
			Global.serverClient?.rpc(RPC.voteKickStart, voteKickJson);
		}
	}

	public static void sync(Player player, VoteType type, int kickDuration, string kickReason)
	{
		if (Global.level.gameMode.currentVoteKick == null)
		{
			VoteKick voteKick = new VoteKick(player, ownedByLocalPlayer: false, type, kickDuration, kickReason);
			Global.level.gameMode.currentVoteKick = voteKick;
		}
	}

	public void update()
	{
		time += Global.spf;
		if (time > 60f)
		{
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(getGenericMessage("{0} timed out (60 sec max)"), null, null, alwaysShow: true));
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
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (isVoteKicked())
		{
			if (type == VoteType.Kick)
			{
				RPCKickPlayerJson kickPlayerObj = new RPCKickPlayerJson(type, player.name, player.serverPlayer.deviceId, kickDuration, kickReason);
				Global.serverClient?.rpc(RPC.kickPlayerRequest, JsonConvert.SerializeObject(kickPlayerObj));
			}
			else if (type == VoteType.EndMatch)
			{
				if (Global.isHost)
				{
					Global.level.gameMode.noContest = true;
				}
				else
				{
					RPC.endMatchRequest.sendRpc();
				}
			}
			else if (type == VoteType.ResetFlags)
			{
				if (Global.isHost)
				{
					Global.level.resetFlags();
				}
				else
				{
					RPC.resetFlags.sendRpc();
				}
			}
			Global.serverClient?.rpc(RPC.voteKickEnd);
			Global.level.gameMode.currentVoteKick = null;
		}
		else if (voteKickFailed())
		{
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(getGenericMessage("{0} failed to reach majority."), null, null, alwaysShow: true), sendRpc: true);
			Global.serverClient?.rpc(RPC.voteKickEnd);
			Global.level.gameMode.currentVoteKick = null;
		}
	}

	public string getGenericMessage(string message)
	{
		if (type == VoteType.Kick)
		{
			return string.Format(message, "Vote Kick");
		}
		if (type == VoteType.ResetFlags)
		{
			return string.Format(message, "Reset Flag Vote");
		}
		return string.Format(message, "End Match Vote");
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
		if (type == VoteType.Kick)
		{
			string message = $"Vote Kick player {player.name}? Yes: {yesVotes} No: {noVotes} Needed: {neededVotes()}";
			string reason = $"Reason: {kickReason}, Minutes: {kickDuration}";
			string instructions = getInstructions();
			Helpers.drawTextStd(TCat.HUD, message, Global.halfScreenW, 174f, Alignment.Center, outline: true, 20u);
			Helpers.drawTextStd(TCat.HUD, reason, Global.halfScreenW, 182f, Alignment.Center, outline: true, 20u);
			Helpers.drawTextStd(TCat.HUD, instructions, Global.halfScreenW, 190f, Alignment.Center, outline: true, 20u);
		}
		else if (type == VoteType.EndMatch)
		{
			string message2 = $"Vote End Match? Yes: {yesVotes} No: {noVotes} Needed: {neededVotes()}";
			string instructions2 = getInstructions();
			Helpers.drawTextStd(TCat.HUD, message2, Global.halfScreenW, 174f, Alignment.Center, outline: true, 20u);
			Helpers.drawTextStd(TCat.HUD, instructions2, Global.halfScreenW, 190f, Alignment.Center, outline: true, 20u);
		}
		else if (type == VoteType.ResetFlags)
		{
			string message3 = $"Vote Reset Flags? Yes: {yesVotes} No: {noVotes} Needed: {neededVotes()}";
			string instructions3 = getInstructions();
			Helpers.drawTextStd(TCat.HUD, message3, Global.halfScreenW, 174f, Alignment.Center, outline: true, 20u);
			Helpers.drawTextStd(TCat.HUD, instructions3, Global.halfScreenW, 190f, Alignment.Center, outline: true, 20u);
		}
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
