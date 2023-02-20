using System;

namespace MMXOnline;

public class XUPParryProjState : CharState
{
	private Projectile otherProj;

	private Anim absorbAnim;

	private bool shootProj;

	private bool absorbThenShoot;

	private bool hasShootProjectile;

	public XUPParryProjState(Projectile otherProj, bool shootProj, bool absorbThenShoot)
		: base("unpo_parry_attack", "", "", "")
	{
		this.otherProj = otherProj;
		invincible = true;
		this.shootProj = shootProj;
		this.absorbThenShoot = absorbThenShoot;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (!shootProj && character.sprite.frameIndex >= 1)
		{
			character.sprite.frameIndex = 1;
			character.sprite.frameSpeed = 0f;
		}
		if (absorbAnim != null)
		{
			absorbAnim.moveToPos(character.getFirstPOIOrDefault(), 350f);
			absorbAnim.xScale -= Global.spf * 5f;
			absorbAnim.yScale -= Global.spf * 5f;
			if (absorbAnim.xScale <= 0f)
			{
				absorbAnim.destroySelf();
				absorbAnim = null;
				if (!shootProj)
				{
					character.changeToIdleOrFall();
					return;
				}
			}
		}
		Point? shootPos = character.getFirstPOI("proj");
		if (!once && shootPos.HasValue)
		{
			once = true;
			hasShootProjectile = true;
			float damage = Math.Max(otherProj.damager.damage * 2f, 4f);
			int flinch = 26;
			float hitCooldown = otherProj.damager.hitCooldown;
			new UPParryRangedProj(new XUPParry(), shootPos.Value, character.xDir, otherProj.sprite.name, damage, flinch, hitCooldown, base.player, base.player.getNextActorNetId(), rpc: true);

		}
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!shootProj || absorbThenShoot)
		{
			absorbAnim = new Anim(otherProj.pos, otherProj.sprite.name, otherProj.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			absorbAnim.syncScale = true;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		absorbAnim?.destroySelf();
		if (hasShootProjectile) {
			character.parryCooldown = character.maxParryCooldown;
		}
	}
}
