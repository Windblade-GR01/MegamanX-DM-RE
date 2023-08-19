using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class RollingShieldProjCharged : Projectile
{
	public Character character;

	public LoopingSound rollingShieldSound;

	public float shieldCooldown;

	public float shieldHP = 8;

	public RollingShieldProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 1f, player, "rolling_shield_charge_flash", 0, 0.75f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 14;
		fadeSprite = "rolling_shield_charge_break";
		fadeSound = "hit";
		useGravity = false;
		character = player.character;
		rollingShieldSound = new LoopingSound("rollingShieldCharge", "rollingShieldChargeLoop", this);
		player.character.chargedRollingShieldProj = this;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		alpha = 0.65f;
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (shieldCooldown > 0f) {
			shieldCooldown -= Global.spf;
			if (shieldCooldown < 0) {
				shieldCooldown = 0f;
			}
		}
		if (!ownedByLocalPlayer) {
			if (rollingShieldSound != null && shieldCooldown <= 0f) {
				rollingShieldSound.play();
			}
			return;
		}
		if (isAnimOver() && sprite.name == "rolling_shield_charge_flash") {
			changeSprite("rolling_shield_charge", resetFrame: true);
		}
		if (character == null || character.charState is Die) {
			destroySelf();
			return;
		}
		if (rollingShieldSound != null && shieldCooldown <= 0f) {
			rollingShieldSound.play();
		}
		changePos(character.getCenterPos());
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(character);
	}

	public void DecAmmo(float amount, float hitCooldown, string id) {
		if (shieldCooldown > 0 || projectileCooldown.GetValueOrDefault(id) > 0) {
			return;
		}
		shieldCooldown = 0.1f;
		if (projId == (int)ProjIds.SparkMSpark || projId == (int)ProjIds.PlasmaGun ||
			projId == (int)ProjIds.ElectricSpark || projId == (int)ProjIds.ElectricSparkCharged
		) {
			shieldCooldown = 2f;
		}
		shieldHP -= amount;
		projectileCooldown[id] = hitCooldown;
		if (projectileCooldown[id] > 0 &&
			character.projectileCooldown.GetValueOrDefault(id) < hitCooldown
		) {
			character.projectileCooldown[id] = hitCooldown;
		}
		if (shieldHP <= 0) {
			destroySelf();
		}
	}

	public override void render(float x, float y) {
		Character mainChara = Global.level.mainPlayer.character;
		if (mainChara == character) {
			renderShieldHP();
		}
		if (shieldCooldown > 0) {
			return;
		}
		base.render(x, y);
	}

	public void renderShieldHP() {
		float healthPct = Helpers.clamp01(shieldHP/8);
		float maxHP = 8;
		float sy = (28 - (maxHP * 2)) / 2;
		float sx = -22f * character.xDir;
		var color = Color.Green;

		if ((double)healthPct <= 0.66 && (double)healthPct >= 0.33) {
			color = Color.Yellow;
		} else if ((double)healthPct < 0.33) {
			color = Color.Red;
		}

		DrawWrappers.DrawRect(
			pos.x + sx - 4, pos.y + sy - (maxHP * 2), pos.x + sx + 4, pos.y + sy + 3,
			true, Color.White, 1, ZIndex.HUD - 1, true, Color.Black
		);

		for (int i = 0; i < maxHP; i++) {
			Color curColor = color;
			if (i >= shieldHP) {
				curColor = Color.Black;
			}
			DrawWrappers.DrawRect(
				pos.x + sx - 2, pos.y + sy, pos.x + sx + 2, pos.y + sy + 1,
				true, curColor, 1, ZIndex.HUD - 1, true, Color.Black
			);
			sy -= 2;
		}
	}

	public override void onDestroy()
	{
		if (damager.owner.character != null)
		{
			damager.owner.character.chargedRollingShieldProj = null;
		}
		if (rollingShieldSound != null)
		{
			rollingShieldSound.destroy();
			rollingShieldSound = null;
		}
	}
}
