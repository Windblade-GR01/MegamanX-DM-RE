using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class KingOfTheHill : GameMode
{
	public KingOfTheHill(Level level, int? timeLimit)
		: base(level, timeLimit ?? 1)
	{
		isTeamMode = true;
		playingTo = 100;
	}

	public override void render()
	{
		base.render();
		if (level?.hill != null)
		{
			drawObjectiveNavpoint((level.hill.alliance == level.mainPlayer.alliance) ? "Defend" : "Attack", level.hill.pos);
		}
	}

	public override void drawTopHUD()
	{
		int hudcpY = 0;
		ControlPoint hill = level?.hill;
		if (hill != null)
		{
			Color textColor = Color.Green;
			string hillText = hill.getHillText();
			int allianceFactor = ((hill.alliance != 1) ? 2 : 0);
			int hudCpFrameIndex = hill.num - 1 + allianceFactor;
			if (hill.alliance == 2)
			{
				hudCpFrameIndex = 4;
			}
			Global.sprites["hud_cp"].drawToHUD(hudCpFrameIndex, 5f, 5 + hudcpY);
			float perc = hill.captureTime / hill.maxCaptureTime;
			if (hill.alliance == 2)
			{
				perc = Math.Max(hill.redCaptureTime, hill.blueCaptureTime) / hill.maxCaptureTime;
			}
			int barsFull = MathF.Round(perc * 16f);
			for (int i = 0; i < barsFull; i++)
			{
				int hudCpBarIndex = 2;
				hudCpBarIndex = ((hill.alliance == 1 || (hill.alliance != 0 && hill.blueCaptureTime > 0f)) ? 1 : 0);
				Global.sprites["hud_cp_bar"].drawToHUD(hudCpBarIndex, 22 + i * 2, 8 + hudcpY);
			}
			Helpers.drawTextStd(TCat.HUD, hillText, 38f, 10 + hudcpY, Alignment.Center, outline: true, 17u, textColor, Color.Black);
			hudcpY += 16;
			drawTimeIfSet(4 + hudcpY);
		}
	}

	public override void checkIfWinLogic()
	{
		if (remainingTime > 0f)
		{
			return;
		}
		ControlPoint hill = Global.level.hill;
		if (!(hill.captureTime > 0f) && !(hill.blueCaptureTime > 0f) && !(hill.redCaptureTime > 0f) && !hill.contested())
		{
			if (hill.alliance == 0)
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
			else if (hill.alliance == 1)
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
			else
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
