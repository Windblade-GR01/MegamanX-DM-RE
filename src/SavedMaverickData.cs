using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SavedMaverickData
{
	public bool noArmor;

	public int cloakUses;

	public Dictionary<Type, MaverickStateCooldown> stateCooldowns;

	public float ammo;

	public SavedMaverickData(Maverick maverick)
	{
		ammo = maverick.ammo;
		stateCooldowns = maverick.stateCooldowns;
	}

	public void applySavedMaverickData(Maverick maverick, bool isPuppeteer)
	{
		if (maverick != null)
		{
			if (isPuppeteer)
			{
				maverick.stateCooldowns = stateCooldowns;
			}
			maverick.ammo = ammo;
		}
	}
}
