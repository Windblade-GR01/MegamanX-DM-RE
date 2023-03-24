using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SavedMaverickData
{
	public bool noArmor;

	public int cloakUses;

	public Dictionary<Type, MaverickStateCooldown> stateCooldowns;

	public float ammo;

	public List<DamageEvent> damageHistory;

	public SavedMaverickData(Maverick maverick)
	{
		ammo = maverick.ammo;
		stateCooldowns = maverick.stateCooldowns;
		damageHistory = maverick.damageHistory;
	}

	public void applySavedMaverickData(Maverick maverick, int commandMode)
	{
		if (maverick != null) {
			if (commandMode != (int)MaverickModeId.Summoner) {
				maverick.stateCooldowns = stateCooldowns;
			}
			maverick.ammo = ammo;
			maverick.damageHistory = damageHistory;
		}
	}
}
