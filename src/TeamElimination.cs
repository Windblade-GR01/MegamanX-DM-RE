using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class TeamElimination : GameMode
{
	public TeamElimination(Level level, int playingTo, int? timeLimit)
		: base(level, timeLimit)
	{
		base.playingTo = playingTo;
		isTeamMode = true;
		if (!remainingTime.HasValue)
		{
			remainingTime = 300f;
			startTimeLimit = remainingTime;
		}
	}

	public override void drawTopHUD()
	{
		if (level.is1v1())
		{
			draw1v1TopHUD();
			return;
		}
		List<Player> redPlayersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo && p.alliance == 1).ToList();
		List<Player> bluePlayersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo && p.alliance == 0).ToList();
		Helpers.drawTextStd(TCat.HUD, "Lives: " + (playingTo - level.mainPlayer.deaths), 5f, 5f, Alignment.Left, outline: true, 32u);
		Helpers.drawTextStd(TCat.HUD, "Alive: ", 5f, 15f, Alignment.Left, outline: true, 32u);
		string textStr = redPlayersStillAlive.Count.ToString();
		Color? outlineColor = Helpers.DarkRed;
		Helpers.drawTextStd(TCat.HUDColored, textStr, 62f, 15f, Alignment.Left, outline: true, 32u, null, outlineColor);
		string textStr2 = "/" + bluePlayersStillAlive.Count;
		outlineColor = Helpers.DarkBlue;
		Helpers.drawTextStd(TCat.HUDColored, textStr2, 70f, 15f, Alignment.Left, outline: true, 32u, null, outlineColor);
		if (virusStarted != 1)
		{
			drawTimeIfSet(40);
		}
		else
		{
			drawVirusTime(40);
		}
	}

	public override void checkIfWinLogic()
	{
		if (!(level.time < 15f))
		{
			List<Player> redPlayersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo && p.alliance == 1).ToList();
			List<Player> bluePlayersStillAlive = level.players.Where((Player p) => !p.isSpectator && p.deaths < playingTo && p.alliance == 0).ToList();
			if (redPlayersStillAlive.Count > 0 && bluePlayersStillAlive.Count == 0)
			{
				matchOverResponse = new RPCMatchOverResponse
				{
					winningAlliances = new HashSet<int> { 1 },
					winMessage = "Victory!",
					winMessage2 = "Red team wins",
					loseMessage = "You lost!",
					loseMessage2 = "Red team wins"
				};
			}
			else if (bluePlayersStillAlive.Count > 0 && redPlayersStillAlive.Count == 0)
			{
				matchOverResponse = new RPCMatchOverResponse
				{
					winningAlliances = new HashSet<int> { 0 },
					winMessage = "Victory!",
					winMessage2 = "Blue team wins",
					loseMessage = "You lost!",
					loseMessage2 = "Blue team wins"
				};
			}
			else if (remainingTime <= 0f && virusStarted >= 3)
			{
				matchOverResponse = new RPCMatchOverResponse
				{
					winningAlliances = new HashSet<int>(),
					winMessage = "Stalemate!",
					loseMessage = "Stalemate!"
				};
			}
		}
	}

	public override void drawScoreboard()
	{
		drawTeamScoreboard();
	}
}
