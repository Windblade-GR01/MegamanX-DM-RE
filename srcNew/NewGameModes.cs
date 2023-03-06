using System.Collections.Generic;

namespace MMXOnline;

public class RaidBoss : GameMode
{
	public RaidBoss(Level level,  int playingTo, int? timeLimit) : base(level, timeLimit) {
		this.playingTo = playingTo;
		isTeamMode = true;
	}

	public override void drawTopHUD()
	{
		drawRaidTopHUD();
	}

	public override void checkIfWinLogic()
	{
		bool redWins = false;
		bool blueWins = false;
		bool stalemate = false;
		if (remainingTime <= 0f) {
			if (redPoints <= 0) {
				blueWins = true;
			} else {
				stalemate = true;
			}
		}
		if (redPoints >= playingTo) {
			redWins = true;
		} else if (bluePoints >= 1) {
			blueWins = true;
		}
		if (redWins) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int> { 1 },
				winMessage = "Victory!",
				winMessage2 = "Raid thwarted",
				loseMessage = "You lost!",
				loseMessage2 = "Raid failed"
			};
		} else if (blueWins) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int> { 0 },
				winMessage = "Victory!",
				winMessage2 = "Raid boss defeated",
				loseMessage = "You lost!",
				loseMessage2 = "Raid boss defeated"
			};
		} else if (stalemate) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int>(),
				winMessage = "Stalemate!",
				loseMessage = "Stalemate!"
			};
		}
	}

	public override void drawScoreboard()
	{
		drawTeamScoreboard();
	}
}