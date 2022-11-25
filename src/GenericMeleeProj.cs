namespace MMXOnline;

public class GenericMeleeProj : Projectile
{
	public Actor owningActor;

	public GenericMeleeProj(Weapon weapon, Point pos, ProjIds projId, Player player, float? damage = null, int? flinch = null, float? hitCooldown = null, Actor owningActor = null)
		: base(weapon, pos, 1, 0f, 2f, player, "empty", 0, 0.25f, null, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		base.projId = (int)projId;
		damager.damage = damage ?? weapon.damager.damage;
		damager.flinch = flinch ?? weapon.damager.flinch;
		damager.hitCooldown = hitCooldown ?? weapon.damager.hitCooldown;
		this.owningActor = owningActor;
		xDir = owningActor?.xDir ?? player.character?.xDir ?? 1;
	}

	public GenericMeleeProj(Weapon weapon, Point pos, NewProjIds projId, Player player, float? damage = null, int? flinch = null, float? hitCooldown = null, Actor owningActor = null)
		: base(weapon, pos, 1, 0f, 2f, player, "empty", 0, 0.25f, null, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		base.projId = (int)projId;
		damager.damage = damage ?? weapon.damager.damage;
		damager.flinch = flinch ?? weapon.damager.flinch;
		damager.hitCooldown = hitCooldown ?? weapon.damager.hitCooldown;
		this.owningActor = owningActor;
		xDir = owningActor?.xDir ?? player.character?.xDir ?? 1;
	}

	public override void update()
	{
		base.update();
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);

		if (ownedByLocalPlayer && projId == (int)ProjIds.WheelGBite && owningActor is WheelGator gator) {
			if (gator.eatCooldown <= 0) {
				gator.ammo += 4;
				gator.eatCooldown = 20;
				if (gator.ammo > gator.maxAmmo) {
					gator.ammo = gator.maxAmmo;
				}
			}
		}

		Character grabber = base.owner.character;
		if (projId == 103)
		{
			if (base.owner.character?.charState is Hyouretsuzan hyouretsuzanState)
			{
				hyouretsuzanState.quakeBlazerExplode(hitGround: false);
			}
		}
		else if (projId == 80)
		{
			if (grabber == null || !(damagable is Character upGrabbedChar) || upGrabbedChar.grabInvulnTime != 0f)
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && !(grabber.charState is XUPGrabState))
				{
					grabber.changeState(new XUPGrabState(upGrabbedChar), forceChange: true);
					if (Global.isOffline)
					{
						upGrabbedChar.changeState(new UPGrabbed(grabber), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(grabber.netId, upGrabbedChar.netId, CommandGrabScenario.UPGrab, isDefenderFavored: false);
					}
				}
			}
			else if (upGrabbedChar.ownedByLocalPlayer && !(upGrabbedChar.charState is UPGrabbed))
			{
				upGrabbedChar.changeState(new UPGrabbed(grabber));
				if (upGrabbedChar.charState is UPGrabbed)
				{
					RPC.commandGrabPlayer.sendRpc(grabber.netId, upGrabbedChar.netId, CommandGrabScenario.UPGrab, isDefenderFavored: true);
				}
			}
		}
		else if (projId == 165)
		{
			if (grabber == null || !(damagable is Character mk2GrabbedChar) || mk2GrabbedChar.grabInvulnTime != 0f || mk2GrabbedChar.isCCImmuneHyperMode())
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && !(grabber.charState is VileMK2GrabState))
				{
					base.owner.character.changeState(new VileMK2GrabState(mk2GrabbedChar), forceChange: true);
					if (Global.isOffline)
					{
						mk2GrabbedChar.changeState(new Grabbed(grabber), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(grabber.netId, mk2GrabbedChar.netId, CommandGrabScenario.MK2Grab, isDefenderFavored: false);
					}
				}
			}
			else if (mk2GrabbedChar.ownedByLocalPlayer && !(mk2GrabbedChar.charState is Grabbed))
			{
				mk2GrabbedChar.changeState(new Grabbed(grabber));
				if (mk2GrabbedChar.charState is Grabbed)
				{
					RPC.commandGrabPlayer.sendRpc(grabber.netId, mk2GrabbedChar.netId, CommandGrabScenario.MK2Grab, isDefenderFavored: true);
				}
			}
		}
		else if (projId == 236)
		{
			if (!(owningActor is LaunchOctopus launcho) || !(damagable is Character chr5) || chr5.grabInvulnTime != 0f || chr5.isCCImmuneHyperMode())
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && !(launcho.state is LaunchODrainState))
				{
					launcho.changeState(new LaunchODrainState(chr5));
					if (Global.isOffline)
					{
						chr5.changeState(new WhirlpoolGrabbed(launcho), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(launcho.netId, chr5.netId, CommandGrabScenario.WhirlpoolGrab, isDefenderFavored: false);
					}
				}
			}
			else if (chr5.ownedByLocalPlayer && !(chr5.charState is WhirlpoolGrabbed))
			{
				chr5.changeState(new WhirlpoolGrabbed(launcho));
				if (chr5.charState is WhirlpoolGrabbed)
				{
					RPC.commandGrabPlayer.sendRpc(launcho.netId, chr5.netId, CommandGrabScenario.WhirlpoolGrab, isDefenderFavored: true);
				}
			}
		}
		else if (projId == 238)
		{
			if (!(owningActor is BoomerKuwanger bk) || !(damagable is Character chr4) || chr4.grabInvulnTime != 0f || chr4.charState is DeadLiftGrabbed || chr4.isCCImmuneHyperMode())
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && bk.state is BoomerKDeadLiftState deadliftState)
				{
					deadliftState.grabbedChar = chr4;
					if (Global.isOffline)
					{
						chr4.changeState(new DeadLiftGrabbed(bk), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(bk.netId, chr4.netId, CommandGrabScenario.DeadLiftGrab, isDefenderFavored: false);
					}
				}
			}
			else if (chr4.ownedByLocalPlayer && !(chr4.charState is DeadLiftGrabbed))
			{
				chr4.changeState(new DeadLiftGrabbed(bk));
				if (chr4.charState is DeadLiftGrabbed)
				{
					RPC.commandGrabPlayer.sendRpc(bk.netId, chr4.netId, CommandGrabScenario.DeadLiftGrab, isDefenderFavored: true);
				}
			}
		}
		else if (projId == 293)
		{
			if (!(owningActor is FlameStag fs) || !(damagable is Character chr3) || chr3.grabInvulnTime != 0f || chr3.charState is FStagGrabbed || chr3.isCCImmuneHyperMode())
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && fs.state is FStagGrabState grabState2)
				{
					grabState2.victim = chr3;
					if (Global.isOffline)
					{
						chr3.changeState(new FStagGrabbed(fs), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(fs.netId, chr3.netId, CommandGrabScenario.FStagGrab, isDefenderFavored: false);
					}
				}
			}
			else if (chr3.ownedByLocalPlayer && !(chr3.charState is FStagGrabbed))
			{
				chr3.changeState(new FStagGrabbed(fs));
				if (chr3.charState is FStagGrabbed)
				{
					RPC.commandGrabPlayer.sendRpc(fs.netId, chr3.netId, CommandGrabScenario.FStagGrab, isDefenderFavored: true);
				}
			}
		}
		else if (projId == 281)
		{
			if (!(owningActor is WheelGator wg) || !(damagable is Character chr2) || chr2.grabInvulnTime != 0f || chr2.charState is WheelGGrabbed || chr2.isCCImmuneHyperMode())
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && wg.state is WheelGUpBiteState grabState)
				{
					grabState.setGrabbedChar(chr2);
					if (Global.isOffline)
					{
						chr2.changeState(new WheelGGrabbed(wg), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(wg.netId, chr2.netId, CommandGrabScenario.WheelGGrab, isDefenderFavored: false);
					}
				}
			}
			else if (chr2.ownedByLocalPlayer && !(chr2.charState is WheelGGrabbed))
			{
				chr2.changeState(new WheelGGrabbed(wg));
				if (chr2.charState is WheelGGrabbed)
				{
					RPC.commandGrabPlayer.sendRpc(wg.netId, chr2.netId, CommandGrabScenario.WheelGGrab, isDefenderFavored: true);
				}
			}
		}
		else
		{
			if (projId != 305 || !(owningActor is MagnaCentipede magnac) || !(damagable is Character chr) || chr.grabInvulnTime != 0f || chr.isCCImmuneHyperMode())
			{
				return;
			}
			if (!base.owner.isDefenderFavored)
			{
				if (ownedByLocalPlayer && !(magnac.state is MagnaCDrainState))
				{
					magnac.changeState(new MagnaCDrainState(chr));
					if (Global.isOffline)
					{
						chr.changeState(new MagnaCDrainGrabbed(magnac), forceChange: true);
					}
					else
					{
						RPC.commandGrabPlayer.sendRpc(magnac.netId, chr.netId, CommandGrabScenario.MagnaCGrab, isDefenderFavored: false);
					}
				}
			}
			else if (chr.ownedByLocalPlayer && !(chr.charState is MagnaCDrainGrabbed))
			{
				chr.changeState(new MagnaCDrainGrabbed(magnac));
				if (chr.charState is MagnaCDrainGrabbed)
				{
					RPC.commandGrabPlayer.sendRpc(magnac.netId, chr.netId, CommandGrabScenario.MagnaCGrab, isDefenderFavored: true);
				}
			}
		}
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		if (isZSaber() || projId == 82 || projId == 78)
		{
			Point hitPoint = (damagable as Actor).getCenterPos();
			Collider hitbox = getGlobalCollider();
			Collider collider = (damagable as Actor).collider;
			if (hitbox != null)
			{
				_ = hitbox.shape;
				if (collider != null)
				{
					_ = collider.shape;
					Point hitboxCenter = hitbox.shape.getRect().center();
					Point hitCenter = collider.shape.getRect().center();
					hitPoint = new Point((hitboxCenter.x + hitCenter.x) * 0.5f, (hitboxCenter.y + hitCenter.y) * 0.5f);
				}
			}
			string swordSparkSprite = ((projId == 86) ? "sword_sparks_horizontal" : "sword_sparks_angled");
			new Anim(hitPoint, swordSparkSprite, 1, Global.level.mainPlayer.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
		return null;
	}

	public bool isZSaber()
	{
		if (projId != 85 && projId != 87 && projId != 90 && projId != 89 && projId != 88 && projId != 91 && projId != 92)
		{
			return projId == 93;
		}
		return true;
	}

	public void feedWheelGator(float damage)
	{
		if (projId == 280 && owningActor is WheelGator wg && ownedByLocalPlayer)
		{
			wg.damageEaten = damage;
			wg.changeState(new WheelGEatState());
		}
	}
}
