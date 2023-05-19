using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class WireSponge : Maverick
{
	public Weapon chainWeapon;

	public ShaderWrapper chargeShader;

	public float chargeTime;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.WSpongeGeneric, 141);
	}

	public static Weapon getChainWeapon(Player player)
	{
		return new Weapon(WeaponIds.WSpongeStrikeChain, 141, new Damager(player, 4f, 26, 0.5f));
	}

	public WireSponge(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(WSpongeSeedThrowState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(WSpongeHangSeedThrowState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(WSpongeLightningState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(WSpongeChainSpinState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		weapon = getWeapon();
		chainWeapon = getChainWeapon(player);
		awardWeaponId = WeaponIds.StrikeChain;
		weakWeaponId = WeaponIds.SonicSlicer;
		weakMaverickWeaponId = WeaponIds.OverdriveOstrich;
		chargeShader = player.spnongeChargeShader; //Helpers.cloneShaderSafe("wspongeCharge");
		netActorCreateId = NetActorCreateId.WireSponge;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 50;
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer || aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (grounded && sprite.name.Contains("vinethrow_jump") == false) {
			canUseAirRisingAttacks = true;
		}

		bool isJumping = state is MFall || state is MJump;

		if (state is MIdle || state is MRun || isJumping)
		{
			if (base.input.isPressed("shoot", player))
			{
				if (base.input.isHeld("up", player))
				{
					changeState(new WSpongeUpChainStartState());
				}
				else
				{
					changeState(new WSpongeChainSpinState());
				}
			}
			else if (base.input.isPressed("special1", player))
			{
				changeState(new WSpongeSeedThrowState("special1"));
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new WSpongeChargeState());
			}
		}
		if (state is MFall && MathF.Sign(base.input.getInputDir(player).x) == xDir)
		{
			CollideData hitWall = getHitWall(xDir, 0f);
			if (hitWall != null && hitWall.isSideWallHit())
			{
				changeState(new WSpongeClingState(), ignoreCooldown: true);
			}
		}
	}

	public override List<ShaderWrapper> getShaders()
	{
		if (sprite.name.EndsWith("angry_start") && chargeShader != null)
		{
			chargeShader.SetUniform("chargeTexture", Global.textures["wspongeChargeRed"]);
			float chargeFactor = Helpers.clamp01(1f - chargeTime / 4f);
			chargeShader.SetUniform("chargeFactor", chargeFactor);
			return new List<ShaderWrapper> { chargeShader };
		}
		return base.getShaders();
	}

	public new CollideData getHitWall(float x, float y)
	{
		Rect rect = base.collider.shape.getRect();
		rect.y1 += 20f;
		rect.y2 -= 20f;
		if (x > 0f)
		{
			rect.x2 += x * 2f;
		}
		else if (x < 0f)
		{
			rect.x1 += x * 2f;
		}
		List<CollideData> hits = Global.level.checkCollisionsShape(rect.getShape(), null);
		CollideData bestWall = hits.FirstOrDefault((CollideData h) => h.gameObject is Wall wall && !wall.collider.isClimbable);
		if (bestWall != null)
		{
			return bestWall;
		}
		return hits.FirstOrDefault((CollideData h) => h.gameObject is Wall);
	}

	public override string getMaverickPrefix()
	{
		return "wsponge";
	}

	public override MaverickState[] summonerStates() {
		return new MaverickState[] {
			new WSpongeChainSpinState(),
			new WSpongeSideChainState(0.5f),
			new WSpongeSeedThrowState("special1"),
			new WSpongeChargeState()
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			new WSpongeChainSpinState(),
			new WSpongeSeedThrowState("special1"),
			new WSpongeChargeState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}
}
