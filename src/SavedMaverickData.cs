using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SavedMaverickData
{
	public bool noArmor;

	public int cloakUses;

	public Dictionary<Type, MaverickStateCooldown> stateCooldowns;

	public float ammo;
	
	public int fakeZeroShootNum;

	public List<DamageEvent> damageHistory;

	public SavedMaverickData(Maverick maverick)
	{
		ammo = maverick.ammo;
		stateCooldowns = maverick.stateCooldowns;
		damageHistory = maverick.damageHistory;
		if (maverick is FakeZero fakeZero) {
			fakeZeroShootNum = fakeZero.shootNum;
		}
	}

	public void applySavedMaverickData(Maverick maverick, int commandMode)
	{
		if (maverick != null) {
			if (commandMode != (int)MaverickModeId.Summoner) {
				maverick.stateCooldowns = stateCooldowns;
			}
			maverick.ammo = ammo;
			maverick.damageHistory = damageHistory;
			if (maverick is FakeZero fakeZero) {
				fakeZero.shootNum = fakeZeroShootNum;
			}
		}
	}
}
