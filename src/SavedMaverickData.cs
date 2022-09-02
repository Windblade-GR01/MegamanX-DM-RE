using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SavedMaverickData
{
	public bool noArmor;

	public int cloakUses;

	public Dictionary<Type, MaverickStateCooldown> stateCooldowns;

	public SavedMaverickData(Maverick maverick)
	{
		if (maverick is StingChameleon sc)
		{
			cloakUses = sc.cloakUses;
		}
		if (maverick is ArmoredArmadillo aa)
		{
			noArmor = aa.noArmor;
		}
		stateCooldowns = maverick.stateCooldowns;
	}

	public void applySavedMaverickData(Maverick maverick, bool isPuppeteer)
	{
		if (maverick != null)
		{
			if (maverick is StingChameleon sc)
			{
				sc.cloakUses = cloakUses;
			}
			if (maverick is ArmoredArmadillo aa)
			{
				aa.noArmor = noArmor;
			}
			if (isPuppeteer)
			{
				maverick.stateCooldowns = stateCooldowns;
			}
		}
	}
}
