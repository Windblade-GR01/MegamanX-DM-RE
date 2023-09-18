namespace MMXOnline;

public class Pickup : Actor
{
	public float healAmount;

	public PickupType pickupType;

	public Pickup(Player owner, Point pos, string sprite, ushort? netId, bool ownedByLocalPlayer, NetActorCreateId netActorCreateId, bool sendRpc = false)
		: base(sprite, pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		netOwner = owner;
		base.collider.wallOnly = true;
		base.collider.isTrigger = false;
		base.netActorCreateId = netActorCreateId;
		if (sendRpc)
		{
			createActorRpc(owner.id);
		}
	}

	public override void update()
	{
		base.update();
		int leeway = 500;
		if ((ownedByLocalPlayer && pos.x > (float)(Global.level.width + leeway)) || pos.x < (float)(-leeway) || pos.y > (float)(Global.level.height + leeway) || pos.y < (float)(-leeway))
		{
			destroySelf();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.otherCollider.flag == 0) {
			return;
		}
		if (other.gameObject is Character)
		{
			Character chr = other.gameObject as Character;
			if (!chr.ownedByLocalPlayer || chr.isHyperSigmaBS.getValue()) {
				return;
			}
			if (chr.charState is HexaInvoluteState) {
				return;
			}
			if (pickupType == PickupType.Health) {
				if (!(chr.player.health >= chr.player.maxHealth) || chr.player.hasSubtankCapacity()) {
					chr.addHealth(healAmount);
					destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
				}
			}
			else if (pickupType == PickupType.Ammo) {
				if (chr.player.isZBusterZero() || chr.player.isVile || chr.isHyperSigmaBS.getValue()) {
					return;
				}
				else if (chr.player.isSigma) {
					if (chr.player.sigmaAmmo >= chr.player.sigmaMaxAmmo) { return; }
				}
				else if (chr.player.isZero) {
					if (chr.player.zeroGigaAttackWeapon.ammo >= chr.player.zeroGigaAttackWeapon.maxAmmo) { return; }
					if (chr.player.isZBusterZero()) { return; }

					if (chr.player.hasKnuckle() &&
						!chr.isNightmareZero &&
						!chr.isAwakenedZero() &&
						!chr.isBlackZero()
					) {
						return;
					}
				}
				else if (chr.player.isX) {
					if (chr.player.weapon == null) { return; }
					bool hasEmptyAmmo = false;
					foreach (Weapon weapon in chr.player.weapons) {
						if (weapon.ammo < weapon.maxAmmo) {
							hasEmptyAmmo = true;
							break;
						}
					}
					if (hasEmptyAmmo == false) {
						return;
					}
				}
				else if (chr.player.isAxl) {
					if (chr.player.weapon == null) { return; }
					bool hasEmptyAmmo = false;
					foreach (Weapon weapon in chr.player.weapons) {
						if (weapon is not AxlWeapon axlWeapon) {
							continue;
						}
						if (!axlWeapon.isSideArm &&
							axlWeapon.isRealWeapon &&
							axlWeapon.ammo < axlWeapon.maxAmmo
						) {
							hasEmptyAmmo = true;
							break;
						}
					}
					if (hasEmptyAmmo == false) {
						return;
					}
				}
				else if (chr.player.weapon == null || chr.player.weapon.ammo >= chr.player.weapon.maxAmmo) {
					return;
				}
				chr.addPercentAmmo(healAmount);
				destroySelf(doRpcEvenIfNotOwned: true);
			}
		}
		else if (other.gameObject is RideArmor)
		{
			RideArmor rideArmor = other.gameObject as RideArmor;
			if (!rideArmor.ownedByLocalPlayer || rideArmor.character == null)
			{
				return;
			}
			if (pickupType == PickupType.Health)
			{
				if (rideArmor.health >= rideArmor.maxHealth)
				{
					if (rideArmor.character != null && (rideArmor.character.player.health >= rideArmor.character.player.maxHealth))
					{
						return;
					}
					rideArmor.character.addHealth(healAmount);
				}
				else
				{
					rideArmor.addHealth(healAmount);
				}
				destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			else
			{
				_ = pickupType;
				_ = 1;
			}
		}
		else if (other.gameObject is RideChaser)
		{
			RideChaser rideChaser = other.gameObject as RideChaser;
			if (!rideChaser.ownedByLocalPlayer || rideChaser.character == null || pickupType != 0)
			{
				return;
			}
			if (rideChaser.health >= rideChaser.maxHealth)
			{
				if (rideChaser.character != null && rideChaser.character.player.health >= rideChaser.character.player.maxHealth)
				{
					return;
				}
				rideChaser.character.addHealth(healAmount);
			}
			else
			{
				rideChaser.addHealth(healAmount);
			}
			destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
		}
		else if (other.gameObject is Maverick maverick && maverick.ownedByLocalPlayer)
		{
			if (pickupType == PickupType.Health && (maverick.health < maverick.maxHealth || maverick.netOwner.hasSubtankCapacity()))
			{
				maverick.addHealth(healAmount, fillSubtank: true);
				destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			else if (pickupType == PickupType.Ammo &&
				maverick.canHealAmmo &&
				maverick.ammo < maverick.maxAmmo &&
				!(maverick is WheelGator wg && wg.damageEaten > 0)
			) {
				maverick.addPercentAmmo(healAmount);
				destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
		} else if (other.gameObject is Hunter hunter && hunter.ownedByLocalPlayer
			&& pickupType == PickupType.Health && hunter.health < hunter.maxHealth)
		{
			hunter.addHealth(healAmount);
			destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
		}
	}
}
