using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class InRideArmor : CharState
{
	public bool isHiding;

	public float frozenTime;

	public float stunTime;

	public float crystalizeTime;

	public Anim stunAnim;

	public Anim freezeAnim;

	public bool winTaunt;

	public float innerCooldown;

	public InRideArmor(string transitionSprite = "")
		: base("ra_idle", "", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		character.shiningSparkStacks = 0;
		Helpers.decrementTime(ref innerCooldown);
		float healthPercent = base.player.health / base.player.maxHealth;
		if (frozenTime > 0f)
		{
			if (freezeAnim == null)
			{
				freezeAnim = new Anim(character.pos, "frozen_block_head", character.xDir, character.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			}
			freezeAnim.pos = character.pos;
			frozenTime -= Global.spf + healthPercent * (float)base.player.input.mashCount * 0.25f;
			if (frozenTime <= 0f)
			{
				frozenTime = 0f;
				character.freezeInvulnTime = 2f;
				character.breakFreeze(base.player, null, sendRpc: true);
				if (freezeAnim != null)
				{
					freezeAnim.destroySelf();
					freezeAnim = null;
				}
			}
		}
		if (stunTime > 0f)
		{
			stunTime -= Global.spf + healthPercent * (float)base.player.input.mashCount * 0.25f;
			if (stunTime <= 0f)
			{
				character.stunInvulnTime = 2f;
				stunTime = 0f;
			}
		}
		if (crystalizeTime > 0f)
		{
			crystalizeTime -= Global.spf + healthPercent * (float)base.player.input.mashCount * 0.25f;
			checkCrystalizeTime();
		}
		if (stunTime > 0f)
		{
			if (stunAnim == null)
			{
				stunAnim = new Anim(character.getCenterPos(), "vile_stun_static", 1, character.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			}
			stunAnim.pos = character.getCenterPos();
		}
		else if (stunAnim != null)
		{
			stunAnim.destroySelf();
			stunAnim = null;
		}
		if (!isHiding)
		{
			if (character.rideArmor != null && character.rideArmor.isAttacking() &&
				character.rideArmor.rideArmorState is not RAChainCharge &&
				character.rideArmor.rideArmorState is not RAChainChargeDash
			) {
				character.changeSpriteFromName("ra_attack", resetFrame: true);
				character.frameSpeed = 0f;
				List<int> mapping = new List<int> { 0, 1, 1, 1, 0 };
				if (mapping.InRange(character.rideArmor.sprite.frameIndex))
				{
					character.frameIndex = mapping[character.rideArmor.sprite.frameIndex];
				}
			}
			else if (!character.sprite.name.Contains("ra_show") || character.sprite.isAnimOver())
			{
				character.changeSpriteFromName("ra_idle", resetFrame: true);
			}
		}
		if (base.player.isVile && base.player.input.isPressed("special1", base.player)) {
			tossGrenade();
		}
		if (character.player.input.isHeld("up", base.player) && character.player.input.isPressed("jump", base.player) && character.canEjectFromRideArmor())
		{
			character.vel.y = 0f - character.getJumpPower();
			character.changeState(new Jump(), forceChange: true);
		}
	}

	public void tossGrenade() {
		Weapon[] rideWeapons = character.player.vileRideWeapon;

		bool shotHideWeapon = isHiding;
		if (isHiding && character.rideArmor?.grounded == false ||
			character.rideArmor?.raNum == 2 ||
			character.rideArmor?.raNum == 3
		) {
			shotHideWeapon = player.input.isHeld("down", player);
		}

		if (!shotHideWeapon) {
			if (rideWeapons[0] != null && rideWeapons[0].shootTime <= 0) {
				rideWeapons[0].rideShoot(character, isHiding);
				if (rideWeapons[1] != null) {
					rideWeapons[1].shootTime = 1;
					if (rideWeapons[0].shootTime < 1) { rideWeapons[1].shootTime = rideWeapons[0].shootTime; }
				}
			}
		} else {
			if (rideWeapons[1] != null && rideWeapons[1].shootTime <= 0) {
				rideWeapons[1].rideShoot(character, isHiding);
				if (rideWeapons[0] != null) {
					rideWeapons[0].shootTime = 1;
					if (rideWeapons[1].shootTime < 1) { rideWeapons[0].shootTime = rideWeapons[1].shootTime; }
				}
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.frameSpeed = 0f;
		character.setGlobalColliderTrigger(boolValue: true);
		if (base.player.weapons.FirstOrDefault((Weapon m) => m is MechMenuWeapon) is MechMenuWeapon mechWeapon)
		{
			mechWeapon.isMenuOpened = false;
		}
		if (character.isCharging() && !base.player.isVile)
		{
			character.stopCharge();
		}
	}

	public override void onExit(CharState newState)
	{
		if (player.isVile) {
			foreach (Weapon wps in player.weapons) {
				if (wps is VileWeaponSystem vws) {
					vws.setAllWeaponsToCooldown(0.6f);
				}
			}
		}
		character.rideArmor = null;
		character.useGravity = true;
		character.frameSpeed = 1f;
		character.setGlobalColliderTrigger(boolValue: false);
		if (stunAnim != null)
		{
			stunAnim.destroySelf();
		}
		if (freezeAnim != null)
		{
			freezeAnim.destroySelf();
		}
		_ = character.player.isCamPlayer;
		if (character.isCrystalized)
		{
			character.crystalizeEnd();
			Global.serverClient?.rpc(RPC.playerToggle, (byte)base.player.id, 3);
		}
		character.incPos(new Point(0f, 30f));
		if (base.player.isAI)
		{
			character.calldownMechCooldown = 2f;
		}
		base.onExit(newState);
	}

	public void setHiding(bool isHiding)
	{
		if (character.rideArmor != null && !character.rideArmor.sprite.name.Contains("attack")
			&& !character.sprite.name.Contains("ra_show") && this.isHiding != isHiding)
		{
			this.isHiding = isHiding;
			if (isHiding)
			{
				character.changeSpriteFromName("ra_hide", resetFrame: true);
			}
			else
			{
				character.changeSpriteFromName("ra_show", resetFrame: true);
			}
		}
	}

	public void freeze(float freezeTime)
	{
		if (frozenTime == 0f && character.freezeInvulnTime == 0f)
		{
			frozenTime = freezeTime;
		}
	}

	public void stun(float timeToStun)
	{
		if (stunTime == 0f && frozenTime == 0f && character.stunInvulnTime == 0f)
		{
			stunTime = timeToStun;
		}
	}

	public void crystalize(float timeToCrystalize)
	{
		if (crystalizeTime == 0f && frozenTime == 0f && character.crystalizeInvulnTime == 0f)
		{
			crystalizeTime = timeToCrystalize;
			character.crystalizeStart();
			Global.serverClient?.rpc(RPC.playerToggle, (byte)base.player.id, 2);
		}
	}

	public void checkCrystalizeTime()
	{
		if (crystalizeTime <= 0f)
		{
			character.crystalizeInvulnTime = 2f;
			crystalizeTime = 0f;
			character.crystalizeEnd();
			Global.serverClient?.rpc(RPC.playerToggle, (byte)base.player.id, 3);
		}
	}
}
