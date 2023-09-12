using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class VoltCatfish : Maverick
{
	public Weapon meleeWeapon;

	public List<VoltCTriadThunderProj> mines = new List<VoltCTriadThunderProj>();

	public ShaderWrapper chargeShader;

	public bool bouncedOnce;
	
	public float shootCooldown = 0;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.VoltCatfish, 154);
	}

	public static Weapon getMeleeWeapon(Player player)
	{
		return new Weapon(WeaponIds.VoltCatfish, 154);
	}

	public VoltCatfish(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1f));
		stateCooldowns.Add(typeof(VoltCTriadThunderState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		weapon = getWeapon();
		meleeWeapon = getMeleeWeapon(player);
		awardWeaponId = WeaponIds.TriadThunder;
		weakWeaponId = WeaponIds.TunnelFang;
		weakMaverickWeaponId = WeaponIds.TunnelRhino;
		ammo = 0f;
		netActorCreateId = NetActorCreateId.VoltCatfish;
		bouncedOnce = true;
		chargeShader = Helpers.cloneGenericPaletteShader("paletteVoltCatfishCharge");
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 38;
		usesAmmo = true;
		barIndexes = (65, 54);
		canHealAmmo = true;
		grayAmmoLevel = 8;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref shootCooldown);
		
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}

		if (state.canActAir || state.canActGround)
		{
			if (base.input.isPressed("shoot", player) && !state.canActAir)
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("special1", player))
			{
				if (!input.isHeld("down", player)) {
					if (shootCooldown <= 0 || mines.Count == 0) {
						changeState(new VoltCTriadThunderState());
					}
					if (state is VoltCTriadThunderState) {
						return;
					} {
						foreach (VoltCTriadThunderProj mine in mines) {
							if (!mine.electrified || mine.time <= 0.75f) {
								mine.stopMoving();
							}
						}
						return;
					}
				}
				changeState(new VoltCSuckState());
			}
			else if (base.input.isPressed("dash", player) && ctfFlag == null)
			{
				if (ammo >= 32f)
				{
					changeState(new VoltCSpecialState());
				}
				else if (ammo >= 8f)
				{
					changeState(new VoltCUpBeamState());
				}
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "voltc";
	}

	public override MaverickState[] summonerStates() {
		return new MaverickState[] {
			new VoltCSuckState(),
			new VoltCTriadThunderState(),
			new VoltCUpBeamState(),
			getShootState(isAI: true)
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		if (ammo >= 32f) {
			aiStates.Add(new VoltCSpecialState());
		}
		aiStates.Add(getShootState(isAI: true));
		aiStates.Add(getSpecialState());
		if (mines.Count == 0) {
			float enemyDist = 300;
			if (target != null) {
				enemyDist = MathF.Abs(target.pos.x - pos.x);
			}
			if (enemyDist >= 30) {
				aiStates.Add(new VoltCSuckState());
			}
		}
		return aiStates.ToArray();
	}

	public MaverickState getSpecialState()
	{
		if (!mines.Any((VoltCTriadThunderProj m) => m.electrified))
		{
			return new VoltCTriadThunderState();
		}
		return new VoltCSuckState();
	}

	public MaverickState getDashState()
	{
		if (ammo >= 32f)
		{
			return new VoltCSpecialState();
		}
		if (ammo >= 8f)
		{
			return new VoltCUpBeamState();
		}
		return null;
	}

	public override List<ShaderWrapper> getShaders()
	{
		if (chargeShader == null || !sprite.name.EndsWith("_charge"))
		{
			return new List<ShaderWrapper>();
		}
		if (Global.isOnFrameCycle(4))
		{
			chargeShader.SetUniform("palette", 1);
		}
		else
		{
			chargeShader.SetUniform("palette", 2);
		}
		return new List<ShaderWrapper> { chargeShader };
	}

	public MaverickState getShootState(bool isAI)
	{
		return new MShoot(delegate(Point pos, int xDir)
		{
			playSound("voltcCrash", forcePlay: false, sendRpc: true);
			new TriadThunderProjCharged(weapon, pos, xDir, 2, player, player.getNextActorNetId(), rpc: true);
		}, null);
	}

	public float getStompDamage() {
		float damage = 0;
		if (deltaPos.y > 0) {
			damage = 1;
		}
		if (deltaPos.y > 150 * Global.spf) {
			damage = 2;
		}
		if (deltaPos.y > 235 * Global.spf) {
			damage = 3;
		}
		if (deltaPos.y > 300 * Global.spf) {
			damage = 4;
		}
		return damage;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("fall") && getStompDamage() > 0f) {
			return new GenericMeleeProj(
				weapon, centerPoint, ProjIds.VoltCStomp, player, 
				2, 0, 1f,
				owningActor: this
			);
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj)
	{
		if (sprite.name.EndsWith("fall"))
		{
			proj.damager.damage = getStompDamage();
		}
	}
}
