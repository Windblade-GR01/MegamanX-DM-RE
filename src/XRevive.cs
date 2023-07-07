using System.Linq;

namespace MMXOnline;

public class XRevive : CharState
{
	public float radius = 200f;

	private XReviveAnim reviveAnim;

	private float hpTimer = 0;

	public XRevive()
		: base("revive_shake")
	{
		invincible = true;
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (!once && character.frameIndex >= 1 && sprite == "revive")
		{
			character.playSound("ching", forcePlay: false, sendRpc: true);
			base.player.health = 1f;
			character.addHealth(base.player.maxHealth);
			base.player.weapons.RemoveAll((Weapon w) => (w is not Buster));
			if (base.player.weapons.Count == 0)
			{
				base.player.weapons.Add(new Buster());
			}
		
			if (base.player.weapons.FirstOrDefault((Weapon w) => w is Buster) is Buster busterWeapon) {
				if (!player.isRaidBoss) {
					busterWeapon.setUnpoBuster();
				} else {
					busterWeapon.weaponSlotIndex = 121;
				}
			}
			base.player.weaponSlot = 0;
			if (player.hasUltimateArmor()) {
				if (player.isRaidBoss) {
					var gigaCrush = new GigaCrush();
					var megaCrush = new MegaCrush();
					player.weapons.Add(gigaCrush);
					player.weapons.Add(megaCrush);
					gigaCrush.ammo = gigaCrush.maxAmmo;
					megaCrush.ammo = megaCrush.maxAmmo;
					megaCrush.weaponSlotIndex = 110;
				}
				NovaStrikeSeraph novaWP = new NovaStrikeSeraph(player);
				novaWP.ammo = novaWP.maxAmmo;
				player.weapons.Add(novaWP);
			}
			player.weapons.Add(new AbsorbWeapon(null));
			once = true;
			new Anim(character.pos.addxy(0f, -33f), "up_flash", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).grow = true;
		}
		if (once && player.shieldHealth < player.getShieldlMaxHealth()) {
			if (hpTimer > 0.05) {
				player.shieldHealth += player.getHealthModifier();
				hpTimer = 0;
			} else {
				hpTimer += Global.spf;
			}
		}
		if (character.isAnimOver())
		{
			character.isHyperX = true;
			if (character.grounded)
			{
				character.changeState(new Idle(), forceChange: true);
			}
			else
			{
				character.changeState(new Fall(), forceChange: true);
			}
		}
		if (sprite == "revive_shake" && character.loopCount > 6)
		{
			sprite = "revive_shake2";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		else if (sprite == "revive_shake2" && character.loopCount > 6)
		{
			sprite = "revive";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		reviveAnim = new XReviveAnim(character.getCenterPos(), base.player.getNextActorNetId(), sendRpc: true);
		character.playSound("xRevive", forcePlay: false, sendRpc: true);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		character.isHyperX = true;
		Global.level.addGameObjectToGrid(character);
		if (character != null)
		{
			character.invulnTime = character.maxParryCooldown;
		}
	}
}
