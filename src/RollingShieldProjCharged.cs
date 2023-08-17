namespace MMXOnline;

public class RollingShieldProjCharged : Projectile
{
	public Character character;

	public LoopingSound rollingShieldSound;

	public float shieldCooldown;

	public float shieldHP = 6;

	public RollingShieldProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 1f, player, "rolling_shield_charge_flash", 0, 0.55f, netProjId, player.ownedByLocalPlayer)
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
	}

	public override void update()
	{
		base.update();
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
		if (damagable is not Projectile) {
			DecAmmo();
		}
	}

	public void DecAmmo(float amount = 2.5f) {
		shieldHP -= amount;
		if (shieldHP <= 0) {
			destroySelf();
		}
	}

	public override void render(float x, float y) {
		if (shieldCooldown > 0) {
			return;
		}
		base.render(x, y);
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
