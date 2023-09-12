namespace MMXOnline;

public class FlameStag : Maverick
{
	public Weapon uppercutWeapon;

	public Sprite antler;

	public Sprite antlerDown;

	public Sprite antlerSide;

	public int summonerShotNum = 0;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.FStagGeneric, 144);
	}

	public static Weapon getUppercutWeapon(Player player)
	{
		return new Weapon(WeaponIds.FStagGeneric, 144, new Damager(player, 4f, 26, 0.25f));
	}

	public FlameStag(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		weapon = getWeapon();
		uppercutWeapon = getUppercutWeapon(player);
		canClimbWall = true;
		width = 20f;
		antler = Global.sprites["fstag_antler"].clone();
		antlerDown = Global.sprites["fstag_antler_down"].clone();
		antlerSide = Global.sprites["fstag_antler_side"].clone();
		stateCooldowns.Add(typeof(FStagDashChargeState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 1.25f));
		stateCooldowns.Add(typeof(FStagDashState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 1.25f));
		awardWeaponId = WeaponIds.SpeedBurner;
		weakWeaponId = WeaponIds.BubbleSplash;
		weakMaverickWeaponId = WeaponIds.BubbleCrab;
		netActorCreateId = NetActorCreateId.FlameStag;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		if (isUnderwater())
		{
			antler.visible = false;
			antlerDown.visible = false;
			antlerSide.visible = false;
		}
		else
		{
			antler.visible = true;
			antlerDown.visible = true;
			antlerSide.visible = true;
		}
		antler.update();
		antlerDown.update();
		antlerSide.update();
		if (!ownedByLocalPlayer || aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}

		if (state.canActAir || state.canActGround)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(new FStagShoot(isSecond: summonerShotNum == 0));
			}
			else if (base.input.isPressed("special1", player) && !state.canActAir)
			{
				changeState(new FStagGrabState(fromDash: false));
			}
			else if (base.input.isPressed("dash", player) && ctfFlag == null)
			{
				changeState(new FStagDashChargeState());
			}
		}
		if (state is MJump || state is MFall)
		{
			if (base.input.getInputDir(player).x != 0f)
			{
				if (!sprite.name.EndsWith("wall_dash"))
				{
					changeSpriteFromName("wall_dash", resetFrame: true);
				}
			}
			else if (sprite.name.EndsWith("wall_dash"))
			{
				changeSpriteFromName("fall", resetFrame: true);
			}
		}
		else
		{
			if (!(state is MWallKick mwk))
			{
				return;
			}
			Point inputDir = base.input.getInputDir(player);
			if (inputDir.x != 0f && inputDir.x == (float)mwk.kickDir)
			{
				if (!sprite.name.EndsWith("wall_dash"))
				{
					changeSpriteFromName("wall_dash", resetFrame: true);
				}
			}
			else if (sprite.name.EndsWith("wall_dash"))
			{
				changeSpriteFromName("fall", resetFrame: true);
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "fstag";
	}

	public override MaverickState[] summonerStates() {
		var shootState = new FStagShoot(true);
		return new MaverickState[] {
			shootState,
			shootState,
			new FStagGrabState(fromDash: true),
			new FStagDashChargeState()
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[] {
			new FStagDashChargeState(),
			new FStagShoot(summonerShotNum == 0),
			new FStagGrabState(fromDash: true),
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public Point? getAntlerPOI(out string tag)
	{
		tag = "";
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			for (int i = 0; i < sprite.getCurrentFrame().POITags.Count; i++)
			{
				tag = sprite.getCurrentFrame().POITags[i];
				if (tag == "antler" || tag == "antler_side" || tag == "antler_down")
				{
					return getFirstPOIOffsetOnly(i);
				}
			}
		}
		return null;
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 198;
	}

	public override float getDashSpeed() {
		if (ctfFlag != null) {
			return 1;
		}
		return 1.375f;
	}

	public Point? getAttackPOI()
	{
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			int poiIndex = sprite.getCurrentFrame().POITags.FindIndex((string tag) => tag != "antler" && tag != "antler_side" && tag != "antler_down");
			if (poiIndex >= 0)
			{
				return getFirstPOIOrDefault(poiIndex);
			}
		}
		return null;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		string tag;
		Point? antlerPOI = getAntlerPOI(out tag);
		if (antlerPOI.HasValue)
		{
			Sprite sprite = antler;
			if (tag == "antler_side")
			{
				sprite = antlerSide;
			}
			if (tag == "antler_down")
			{
				sprite = antlerDown;
			}
			sprite.draw(sprite.frameIndex, pos.x + (float)xDir * antlerPOI.Value.x, pos.y + antlerPOI.Value.y, xDir, 1, null, 1f, 1f, 1f, zIndex + 100, null, 0f, null, useFrameOffsets: true);
		}
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("dash_grab"))
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.FStagUppercut, player, 0f, 0, 0f, this);
		}
		return null;
	}
}
