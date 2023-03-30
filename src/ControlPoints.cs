using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class ControlPoints : GameMode
{
	public ControlPoints(Level level, int? timeLimit)
		: base(level, timeLimit)
	{
		isTeamMode = true;
		playingTo = 100;
	}

	public override void render()
	{
		base.render();
		ControlPoint currentControlPoint = level.getCurrentControlPoint();
		if (currentControlPoint != null)
		{
			drawObjectiveNavpoint((Global.level.mainPlayer.alliance == 1) ? "Defend" : "Attack", currentControlPoint.pos);
		}
	}

	public override void drawTopHUD()
	{
		int hudcpY = 0;
		foreach (ControlPoint controlPoint in level.controlPoints)
		{
			string redText = "";
			Color textColor = Color.Green;
			if (controlPoint.attacked())
			{
				redText += $"{controlPoint.getAttackerCount()}x";
			}
			else if (controlPoint.contested())
			{
				redText += $"blocked";
			}
			else if (controlPoint.locked)
			{
				redText += $"locked";
				textColor = Helpers.Gray;
			}
			int allianceFactor = ((controlPoint.alliance != 1) ? 2 : 0);
			Global.sprites["hud_cp"].drawToHUD(controlPoint.num - 1 + allianceFactor, 5f, 5 + hudcpY);
			int barsFull = MathF.Round(controlPoint.captureTime / controlPoint.maxCaptureTime * 16f);
			for (int i = 0; i < barsFull; i++)
			{
				Global.sprites["hud_cp_bar"].drawToHUD(1, 22 + i * 2, 8 + hudcpY);
			}
			Helpers.drawTextStd(TCat.HUD, redText, 38f, 10 + hudcpY, Alignment.Center, outline: true, 17u, textColor, Color.Black);
			hudcpY += 16;
		}
		drawTimeIfSet(4 + hudcpY);
	}

	public override void checkIfWinLogic()
	{
		if (level.controlPoints.All((ControlPoint c) => c.captured))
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
		else if (remainingTime <= 0f && level.controlPoints.All((ControlPoint c) => c.captured || c.captureTime <= 0f))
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
	}

	public override void drawScoreboard()
	{
		drawTeamScoreboard();
	}
}
