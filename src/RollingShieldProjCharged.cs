namespace MMXOnline;

public class RollingShieldProjCharged : Projectile
{
	public Character character;

	public LoopingSound rollingShieldSound;

	public float ammoDecCooldown;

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
		if (!ownedByLocalPlayer)
		{
			if (rollingShieldSound != null)
			{
				rollingShieldSound.play();
			}
			return;
		}
		if (isAnimOver() && sprite.name == "rolling_shield_charge_flash")
		{
			changeSprite("rolling_shield_charge", resetFrame: true);
		}
		if (character == null || character.charState is Die || !(character.player.weapon is RollingShield))
		{
			destroySelf();
			return;
		}
		if (character.player.weapon.ammo == 0f)
		{
			destroySelf();
		}
		if (rollingShieldSound != null)
		{
			rollingShieldSound.play();
		}
		changePos(character.getCenterPos());
		if (ammoDecCooldown > 0f) {
			ammoDecCooldown -= Global.spf;
			if (ammoDecCooldown < 0) {
				ammoDecCooldown = 0f;
			}
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(character);
		if (damagable is not Projectile) {
			decAmmo();
		}
	}

	public void decAmmo(float amount = 2.5f)
	{
		if (ammoDecCooldown == 0f)
		{
			ammoDecCooldown = damager.hitCooldown;
			damager.owner.weapon.ammo -= amount;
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
