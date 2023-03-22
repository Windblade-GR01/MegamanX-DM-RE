using System.Collections.Generic;

namespace MMXOnline;

public class RaidBoss : GameMode {
	public RaidBoss(Level level, int playingTo, int? timeLimit) : base(level, timeLimit) {
		this.playingTo = playingTo;
		isTeamMode = true;
	}

	public override void drawTopHUD() {
		drawRaidTopHUD();
	}

	public override void checkIfWinLogic() {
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

	public override void drawScoreboard() {
		drawTeamScoreboard();
	}
}


public class TripleTeams : GameMode {
	public TripleTeams(Level level, int playingTo, int? timeLimit) : base(level, timeLimit) {
		this.playingTo = playingTo;
		isTeamMode = true;
	}

	public override void drawTopHUD() {
		drawTripleTeamTopHUD();
	}

	public override void checkIfWinLogic() {
		byte redWins = 0;
		byte blueWins = 0;
		byte team3Wins = 0;

		bool stalemate = false;
		bool draw = false;

		if (remainingTime <= 0f) {
			stalemate = true;
		}
		if (redPoints >= playingTo) {
			redWins = 1;
		}
		if (bluePoints >= playingTo) {
			blueWins = 1;
		}
		if (team3Points >= playingTo) {
			team3Wins = 1;
		}
		if (redWins + blueWins + team3Wins > 1) {
			draw = true;
		}

		if (draw) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int> { 1 },
				winMessage = "Draw",
				loseMessage = "Draw",
			};
		} else if (redWins == 1) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int> { 1 },
				winMessage = "Victory!",
				winMessage2 = "Team 1 wins",
				loseMessage = "You lost!",
				loseMessage2 = "Team 1 wins"
			};
		} else if (blueWins == 1) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int> { 0 },
				winMessage = "Victory!",
				winMessage2 = "Team 2 wins",
				loseMessage = "You lost!",
				loseMessage2 = "Team 2 wins"
			};
		} else if (blueWins == 3) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int> { 0 },
				winMessage = "Victory!",
				winMessage2 = "Team 3 wins",
				loseMessage = "You lost!",
				loseMessage2 = "Team 3 wins"
			};
		} else if (stalemate) {
			matchOverResponse = new RPCMatchOverResponse {
				winningAlliances = new HashSet<int>(),
				winMessage = "Stalemate!",
				loseMessage = "Stalemate!"
			};
		}
	}

	public override void drawScoreboard() {
		drawTeamScoreboard();
	}
}