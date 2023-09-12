using System.Collections.Generic;

namespace MMXOnline;

public interface IDamagable
{
	Dictionary<string, float> projectileCooldown { get; set; }

	void applyDamage(Player owner, int? weaponIndex, float damage, int? projId);

	bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId);

	bool isInvincible(Player attacker, int? projId);
	
	bool isSemiInvincible(Player attacker, int? projId);

	bool canBeHealed(int healerAlliance);

	void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false);
}
