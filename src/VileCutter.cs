namespace MMXOnline;

// Tag: Vile weapon.
public class VileCutter : Weapon
{
	public float vileAmmoUsage;

	public string projSprite;

	public string fadeSprite;

	public ProjIds projId;

	public VileCutter(VileCutterType vileCutterType)
	{
		index = 118;
		type = (int)vileCutterType;
		if (vileCutterType == VileCutterType.None)
		{
			displayName = "None(MISSILE)";
			description = new string[2] { "Do not equip a Cutter.", "MISSILE will be used instead." };
			killFeedIndex = 126;
		}
		switch (vileCutterType)
		{
		case VileCutterType.QuickHomesick:
			rateOfFire = 1f;
			displayName = "Quick Homesick";
			projId = ProjIds.QuickHomesick;
			projSprite = "cutter_qh";
			vileAmmoUsage = 4f;
			description = new string[2] { "This cutter travels in an arc like a", "boomerang. Use it to pick up items!" };
			killFeedIndex = 114;
			vileWeight = 2;
			break;
		case VileCutterType.ParasiteSword:
			rateOfFire = 2f;
			displayName = "Parasite Sword";
			projId = ProjIds.ParasiteSword;
			projSprite = "cutter_ps";
			vileAmmoUsage = 8f;
			description = new string[2] { "Fires cutters that grow as they fly", "and can pierce enemies." };
			killFeedIndex = 115;
			vileWeight = 3;
			break;
		case VileCutterType.MaroonedTomahawk:
			rateOfFire = 5f;
			displayName = "Marooned Tomahawk";
			projId = ProjIds.MaroonedTomahawk;
			projSprite = "cutter_mt";
			vileAmmoUsage = 6f;
			description = new string[2] { "This long-lasting weapon spins", "in place and goes through objects." };
			killFeedIndex = 116;
			vileWeight = 2;
			break;
		}
		vileShootStyle = 1;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return vileAmmoUsage;
	}

	public override void vileShoot(Character character)
	{
		if (shootTime == 0f && character.tryUseVileAmmo(vileAmmoUsage))
		{
			character.setVileShootTime(this);
			character.vileShootThisFrame = true;
			character.changeState(new CutterAttackState(this, character.grounded), forceChange: true);
		}
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		Point shootPos = character.pos.addxy(15 * character.xDir, -10f);
		if (isHiding) {
			shootPos = character.pos;
			shootPos.x += 10;
		}
		character.playSound("frontrunner", forcePlay: false, sendRpc: true);
		var proj = new VileCutterProj(
			this, shootPos, character.getShootXDir(),
			character.player, character.player.getNextActorNetId(), rpc: true
		);
		character.setVileShootTime(this, 1.1f);
	}
}
