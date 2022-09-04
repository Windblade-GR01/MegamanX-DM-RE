using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class Elimination : GameMode
{
	public Elimination(Level level, int lives, int? timeLimit)
		: base(level, timeLimit)
	{
		playingTo = lives;
		if (!remainingTime.HasValue && !level.is1v1())
		{
			remainingTime = 300f;
			startTimeLimit = remainingTime;
		}
	}

	public override void render()
	{
		base.render();
	}

	public override void checkIfWinLogic()
	{
		if (!(level.time < 10f))
		{
			Player winningPlayer = null;
			List<Player> playersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo).ToList();
			if (playersStillAlive.Count == 1)
			{
				winningPlayer = playersStillAlive[0];
			}
			if (remainingTime <= 0f && (virusStarted >= 3 || level.is1v1()) && winningPlayer == null)
			{
				matchOverResponse = new RPCMatchOverResponse
				{
					winningAlliances = new HashSet<int>(),
					winMessage = "Stalemate!",
					loseMessage = "Stalemate!"
				};
			}
			else if (winningPlayer != null)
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
	}

	public override void drawTopHUD()
	{
		if (level.is1v1())
		{
			draw1v1TopHUD();
			return;
		}
		List<Player> playersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo).ToList();
		string topText = "Lives: " + (playingTo - level.mainPlayer.deaths);
		string botText = "Alive: " + playersStillAlive.Count;
		Helpers.drawTextStd(TCat.HUD, topText, 5f, 5f, Alignment.Left, outline: true, 32u);
		Helpers.drawTextStd(TCat.HUD, botText, 5f, 15f, Alignment.Left, outline: true, 32u);
		if (virusStarted != 1)
		{
			drawTimeIfSet(30);
		}
		else
		{
			drawVirusTime(30);
		}
	}

	public override void drawScoreboard()
	{
		base.drawScoreboard();
	}
}
