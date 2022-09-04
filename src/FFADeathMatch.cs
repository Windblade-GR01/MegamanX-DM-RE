using System.Collections.Generic;

namespace MMXOnline;

public class FFADeathMatch : GameMode
{
	public FFADeathMatch(Level level, int killsToWin, int? timeLimit)
		: base(level, timeLimit)
	{
		playingTo = killsToWin;
	}

	public override void render()
	{
		base.render();
	}

	public override void checkIfWinLogic()
	{
		Player winningPlayer = null;
		if (remainingTime <= 0f)
		{
			winningPlayer = level.players[0];
		}
		else
		{
			foreach (Player player in level.players)
			{
				if (player.kills >= playingTo)
				{
					winningPlayer = player;
					break;
				}
			}
		}
		if (winningPlayer != null)
		{
			string winMessage = "You won!";
			string loseMessage = "You lost!";
			string loseMessage2 = winningPlayer.name + " wins";
			matchOverResponse = new RPCMatchOverResponse
			{
				winningAlliances = new HashSet<int> { winningPlayer.alliance },
				winMessage = winMessage,
				loseMessage = loseMessage,
				loseMessage2 = loseMessage2
			};
		}
	}

	public override void drawTopHUD()
	{
		string placeStr = "";
		placeStr = Helpers.getNthString(level.players.IndexOf(level.mainPlayer) + 1);
		string topText = "Leader: " + level.players[0].kills;
		string botText = "Kills: " + level.mainPlayer.kills + "(" + placeStr + ")";
		Helpers.drawTextStd(TCat.HUD, topText, 5f, 5f, Alignment.Left, outline: true, 32u);
		Helpers.drawTextStd(TCat.HUD, botText, 5f, 15f, Alignment.Left, outline: true, 32u);
		drawTimeIfSet(30);
	}

	public override void drawScoreboard()
	{
		base.drawScoreboard();
	}
}
