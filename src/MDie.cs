namespace MMXOnline;

public class MDie : MaverickState
{
	private bool isEnvDeath;

	private Point deathPos;

	public MDie(bool isEnvDeath)
		: base("die")
	{
		this.isEnvDeath = isEnvDeath;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
		maverick.stopMoving();
		maverick.globalCollider = null;
		deathPos = maverick.pos;
		if (maverick is Velguarder)
		{
			maverick.visible = false;
			new VelGDeathAnim(deathPos, maverick.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		else if (maverick is FakeZero)
		{
			maverick.visible = false;
			Anim.createGibEffect("fakezero_piece", maverick.getCenterPos(), base.player, GibPattern.SemiCircle, 100f, 200f, 0f, 25f, sendRpc: true);
			maverick.playSound("explosion", forcePlay: true, sendRpc: true);
		}
		if (isEnvDeath)
		{
			maverick.lastMaverickGroundedPos = null;
		}
	}

	public override void update()
	{
		base.update();
		if (base.player == null || maverick.destroyed)
		{
			return;
		}
		float maxTime = 0.75f;
		if (maverick is Velguarder)
		{
			maxTime = 0.5f;
		}
		else if (maverick is FakeZero)
		{
			maxTime = 0f;
		}
		if (!(stateTime > maxTime) || once)
		{
			return;
		}
		once = true;
		if (!(maverick is Velguarder) && !(maverick is FakeZero))
		{
			ExplodeDieEffect dieEffect = ExplodeDieEffect.createFromActor(maverick.player, maverick, 20, 5.5f, isMaverick: true, maverick.getCenterPos());
			if (player.currentMaverick == maverick && maverick.commandMode == (int)MaverickModeId.TagTeam) {
				dieEffect.isHunter = true;
			}
			Global.level.addEffect(dieEffect);
		}
		if ((player.maverick1v1.HasValue || maverick.commandMode == (int)MaverickModeId.TagTeam)
			&& player.health <= 0
		) {
			base.player.maverick1v1Kill();
		}
		else if (base.player.currentMaverick == maverick)
		{
			if (base.player.character != null && !(base.player.character.charState is Die))
			{
				Point closestSpawnPoint = Global.level.getClosestSpawnPoint(deathPos).pos;
				Point spawnPos = (isEnvDeath ? (maverick.lastMaverickGroundedPos.HasValue ? ((deathPos.distanceTo(closestSpawnPoint) < deathPos.distanceTo(maverick.lastMaverickGroundedPos.Value)) ? closestSpawnPoint : maverick.lastMaverickGroundedPos.Value) : closestSpawnPoint) : ((!maverick.lastMaverickGroundedPos.HasValue) ? closestSpawnPoint : ((deathPos.distanceTo(closestSpawnPoint) < deathPos.distanceTo(maverick.lastMaverickGroundedPos.Value)) ? closestSpawnPoint : maverick.lastMaverickGroundedPos.Value)));
				base.player.character.becomeSigma(spawnPos, maverick.xDir);
				base.player.removeWeaponSlot(base.player.weapons.FindIndex((Weapon w) => w is MaverickWeapon maverickWeapon2 && maverickWeapon2.maverick == maverick));
				base.player.changeWeaponSlot(base.player.weapons.FindIndex((Weapon w) => w is SigmaMenuWeapon));
			}
		}
		else
		{
			base.player.weapons.RemoveAll((Weapon w) => w is MaverickWeapon maverickWeapon && maverickWeapon.maverick == maverick);
			base.player.changeToSigmaSlot();
		}
		maverick.destroySelf();
	}
}
