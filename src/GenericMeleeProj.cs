namespace MMXOnline;

public partial class GenericMeleeProj : Projectile
{
	public Actor owningActor;

	public GenericMeleeProj(Weapon weapon, Point pos, ProjIds projId, Player player, float? damage = null, int? flinch = null, float? hitCooldown = null, Actor owningActor = null, bool isShield = false, bool isDeflectShield = false, bool isReflectShield = false)
		: base(weapon, pos, 1, 0f, 2f, player, "empty", 0, 0.25f, null, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		base.projId = (int)projId;
		damager.damage = damage ?? weapon.damager.damage;
		damager.flinch = flinch ?? weapon.damager.flinch;
		damager.hitCooldown = hitCooldown ?? weapon.damager.hitCooldown;
		if (damager.hitCooldown == 0f)
		{
			damager.hitCooldown = 0.5f;
		}
		this.owningActor = owningActor;
		xDir = owningActor?.xDir ?? player.character?.xDir ?? 1;
		base.isShield = isShield;
		base.isDeflectShield = isDeflectShield;
		base.isReflectShield = isReflectShield;
	}

	public GenericMeleeProj(Weapon weapon, Point pos, NewProjIds projId, Player player, float? damage = null, int? flinch = null, float? hitCooldown = null, Actor owningActor = null, bool isShield = false, bool isDeflectShield = false, bool isReflectShield = false)
		: base(weapon, pos, 1, 0f, 2f, player, "empty", 0, 0.25f, null, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		base.projId = (int)projId;
		damager.damage = damage ?? weapon.damager.damage;
		damager.flinch = flinch ?? weapon.damager.flinch;
		damager.hitCooldown = hitCooldown ?? weapon.damager.hitCooldown;
		if (damager.hitCooldown == 0f)
		{
			damager.hitCooldown = 0.5f;
		}
		this.owningActor = owningActor;
		xDir = owningActor?.xDir ?? player.character?.xDir ?? 1;
		base.isShield = isShield;
		base.isDeflectShield = isDeflectShield;
		base.isReflectShield = isReflectShield;
	}

	public override void update()
	{
		base.update();
	}

	public void charGrabCode(CommandGrabScenario scenario, Character grabber, IDamagable damagable, CharState grabState, CharState grabbedState)
	{
		if (grabber == null || !(damagable is Character grabbedChar) || !grabbedChar.canBeGrabbed())
		{
			return;
		}
		if (!base.owner.isDefenderFavored)
		{
			if (ownedByLocalPlayer && !Helpers.isOfClass(grabber.charState, grabState.GetType()))
			{
				base.owner.character.changeState(grabState, forceChange: true);
				if (Global.isOffline)
				{
					grabbedChar.changeState(grabbedState, forceChange: true);
				}
				else
				{
					RPC.commandGrabPlayer.sendRpc(grabber.netId, grabbedChar.netId, scenario, isDefenderFavored: false);
				}
			}
		}
		else if (grabbedChar.ownedByLocalPlayer && !Helpers.isOfClass(grabbedChar.charState, grabbedState.GetType()))
		{
			grabbedChar.changeState(grabbedState);
			if (Helpers.isOfClass(grabbedChar.charState, grabbedState.GetType()))
			{
				RPC.commandGrabPlayer.sendRpc(grabber.netId, grabbedChar.netId, scenario, isDefenderFavored: true);
			}
		}
	}

	public void maverickGrabCode(CommandGrabScenario scenario, Maverick grabber, IDamagable damagable, CharState grabbedState)
	{
		if (!(damagable is Character chr) || !chr.canBeGrabbed()) {
			return;
		}
		if (!base.owner.isDefenderFavored)
		{
			if (ownedByLocalPlayer && grabber.state.trySetGrabVictim(chr))
			{
				if (Global.isOffline)
				{
					chr.changeState(grabbedState, forceChange: true);
				}
				else
				{
					RPC.commandGrabPlayer.sendRpc(grabber.netId, chr.netId, scenario, isDefenderFavored: false);
				}
			}
		}
		else if (chr.ownedByLocalPlayer && !Helpers.isOfClass(chr.charState, grabbedState.GetType()))
		{
			chr.changeState(grabbedState);
			if (Helpers.isOfClass(chr.charState, grabbedState.GetType()))
			{
				RPC.commandGrabPlayer.sendRpc(grabber.netId, chr.netId, scenario, isDefenderFavored: true);
			}
		}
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

		if (projId == 112 && base.owner.character?.charState is Hyouretsuzan hyouretsuzanState)
		{
			hyouretsuzanState.quakeBlazerExplode(hitGround: false);
		}
		Character grabberChar = base.owner.character;
		Character grabbedChar = damagable as Character;
		if (projId == 84)
		{
			if (damagable is Maverick) {
				charGrabMaverick(CommandGrabScenario.UPGrab, grabberChar, damagable, new XUPGrabState(damagable as Maverick), new MvrkUPXGrabbed(grabberChar));
				return;
			}
			charGrabCode(CommandGrabScenario.UPGrab, grabberChar, damagable, new XUPGrabState(grabbedChar), new UPGrabbed(grabberChar));
		}
		else if (projId == 182)
		{
			if (damagable is Maverick) {
				charGrabMaverick(CommandGrabScenario.MK2Grab, grabberChar, damagable, new VileMK2GrabState(damagable as Maverick), new MvrkVileMK2Grabbed(grabberChar));
				return;
			}
			charGrabCode(CommandGrabScenario.MK2Grab, grabberChar, damagable, new VileMK2GrabState(grabbedChar), new VileMK2Grabbed(grabberChar));
		}
		else if (projId == 255 && owningActor is LaunchOctopus lo)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.WhirlpoolGrab, lo, damagable, new MvrkWhirlpoolGrabbed(lo));
				return;
			}
			maverickGrabCode(CommandGrabScenario.WhirlpoolGrab, lo, damagable, new WhirlpoolGrabbed(lo));
		}
		else if (projId == 312 && owningActor is FlameStag fs)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.FStagGrab, fs, damagable, new MvrkFStagGrabbed(fs));
				return;
			}
			maverickGrabCode(CommandGrabScenario.FStagGrab, fs, damagable, new FStagGrabbed(fs));
		}
		else if (projId == 300 && owningActor is WheelGator wg)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.WheelGGrab, wg, damagable, new MvrkWheelGGrabbed(wg));
				return;
			}
			maverickGrabCode(CommandGrabScenario.WheelGGrab, wg, damagable, new WheelGGrabbed(wg));
		}
		else if (projId == 324 && owningActor is MagnaCentipede ms)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.MagnaCGrab, ms, damagable, new MvrkMagnaCDrainGrabbed(ms));
				return;
			}
			maverickGrabCode(CommandGrabScenario.MagnaCGrab, ms, damagable, new MagnaCDrainGrabbed(ms));
		}
		else if (projId == 257 && owningActor is BoomerKuwanger bk)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.DeadLiftGrab, bk, damagable, new MvrkDeadLiftGrabbed(bk));
				return;
			}
			maverickGrabCode(CommandGrabScenario.DeadLiftGrab, bk, damagable, new DeadLiftGrabbed(bk));
		}
		else if (projId == 373 && owningActor is GravityBeetle gb)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.BeetleLiftGrab, gb, damagable, new MvrkBeetleGrabbedState(gb));
				return;
			}
			maverickGrabCode(CommandGrabScenario.BeetleLiftGrab, gb, damagable, new BeetleGrabbedState(gb));
		}
		else if (projId == 362 && owningActor is CrushCrawfish cc)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.CrushCGrab, cc, damagable, new MvrkCrushCGrabbed(cc));
				return;
			}
			maverickGrabCode(CommandGrabScenario.CrushCGrab, cc, damagable, new CrushCGrabbed(cc));
		}
		else if (projId == 339 && owningActor is BlizzardBuffalo bb)
		{
			if (damagable is Maverick) {
				maverickGrabOther(CommandGrabScenario.BBuffaloGrab, bb, damagable, new MvrkBBuffaloDragged(bb));
				return;
			}
			maverickGrabCode(CommandGrabScenario.BBuffaloGrab, bb, damagable, new BBuffaloDragged(bb));
		}
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		/*
		if (isZSaber() || projId == 90 || projId == 81)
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
			string swordSparkSprite = ((projId == 94) ? "sword_sparks_horizontal" : "sword_sparks_angled");
			new Anim(hitPoint, swordSparkSprite, 1, Global.level.mainPlayer.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
		*/
		if (damagable is Actor actor && (
			isZSaber() ||
			projId == (int)ProjIds.X6Saber ||
			projId == (int)ProjIds.XSaber)
		) {
			return null;
		}
		return null;
	}

	public bool isZSaber()
	{
		if (projId != 93 && projId != 95 && projId != 99 && projId != 98 && projId != 97 && projId != 100 && projId != 101)
		{
			return projId == 102;
		}
		return true;
	}

	public override void onDestroy()
	{
		base.onDestroy();
	}
}
