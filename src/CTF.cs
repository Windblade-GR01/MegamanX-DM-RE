namespace MMXOnline;

public class CTF : GameMode
{
	public CTF(Level level, int playingTo, int? timeLimit)
		: base(level, timeLimit)
	{
		base.playingTo = playingTo;
		isTeamMode = true;
	}

	public override void render()
	{
		base.render();
		drawObjectiveNavpoint("Capture", (level.mainPlayer.alliance == 1) ? level.blueFlag.pos : level.redFlag.pos);
		if (level.mainPlayer.character?.ctfFlag != null && level.mainPlayer?.currentMaverick?.ctfFlag != null)
		{
			drawObjectiveNavpoint("Return", (level.mainPlayer.alliance == 1) ? level.redFlag.pedestal.pos : level.blueFlag.pedestal.pos);
		}
		else
		{
			drawObjectiveNavpoint("Defend", (level.mainPlayer.alliance == 1) ? level.redFlag.pos : level.blueFlag.pos);
		}
	}

	public override void drawTopHUD()
	{
		drawTeamTopHUD();
	}

	public override void checkIfWinLogic()
	{
		checkIfWinLogicTeams();
	}

	public override void drawScoreboard()
	{
		drawTeamScoreboard();
	}
}
