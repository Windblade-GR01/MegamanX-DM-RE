using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class Race : GameMode
{
	public Race(Level level)
		: base(level, null)
	{
		isTeamMode = false;
		playingTo = 100;
		setupTime = (Global.quickStart ? 2 : 12);
	}

	public override void render()
	{
		base.render();
		if (level?.goal != null)
		{
			drawObjectiveNavpoint("Goal", level.goal.pos);
		}
	}

	public List<Player> getSortedPlayers()
	{
		return (from p in level.nonSpecPlayers()
			orderby (p.character != null) ? p.character.pos.distanceTo(Global.level.goal.pos) : p.lastDeathPos.GetValueOrDefault().distanceTo(Global.level.goal.pos)
			select p).ToList();
	}

	public int getPlace(Player player)
	{
		return getSortedPlayers().IndexOf(player) + 1;
	}

	public override void drawTopHUD()
	{
		string placeStr = Helpers.getNthString(getPlace(Global.level.mainPlayer));
		string topText = "Place: " + placeStr + "/" + level.nonSpecPlayers().Count;
		Helpers.drawTextStd(TCat.HUD, topText, 5f, 5f, Alignment.Left, outline: true, 32u);
		drawTimeIfSet(30);
	}
}
