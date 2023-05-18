using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class ChillPenguin : Maverick
{
	public ChillPIceShotWeapon iceShotWeapon = new ChillPIceShotWeapon();

	public ChillPIceStatueWeapon iceStatueWeapon = new ChillPIceStatueWeapon();

	public ChillPIceBlowWeapon iceWindWeapon = new ChillPIceBlowWeapon();

	public ChillPBlizzardWeapon blizzardWeapon = new ChillPBlizzardWeapon();

	public ChillPSlideWeapon slideWeapon;

	public ChillPenguin(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		slideWeapon = new ChillPSlideWeapon(player);
		stateCooldowns.Add(typeof(ChillPIceBlowState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		stateCooldowns.Add(typeof(ChillPSlideState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f)); // 0.5
		stateCooldowns.Add(typeof(ChillPBlizzardState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 3f));
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		spriteToCollider.Add("slide", getDashCollider());
		weapon = new Weapon(WeaponIds.ChillPGeneric, 93);
		awardWeaponId = WeaponIds.ShotgunIce;
		weakWeaponId = WeaponIds.FireWave;
		weakMaverickWeaponId = WeaponIds.FlameMammoth;
		netActorCreateId = NetActorCreateId.ChillPenguin;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MTaunt && base.input.isHeld("taunt", player))
		{
			if (base.input.isPressed("down", player) || base.input.isPressed("up", player))
			{
				player.removeOwnedIceStatues();
			}
			else if (base.input.isPressed("left", player) || base.input.isPressed("right", player))
			{
				if (player.iceStatues.Count <= 1)
				{
					player.removeOwnedIceStatues();
				}
				else
				{
					List<ChillPIceStatueProj> list = player.iceStatues.OrderBy((ChillPIceStatueProj ic) => ic.pos.x).ToList();
					ChillPIceStatueProj leftStatue = list[0];
					ChillPIceStatueProj rightStatue = list[1];
					if (base.input.isPressed("left", player))
					{
						leftStatue.destroySelf();
					}
					else
					{
						rightStatue.destroySelf();
					}
				}
			}
		}
		bool isJumping = state is MFall || state is MJump;
		if (isJumping && base.input.isHeld("special1", player) && base.input.isHeld("up", player)) {
			CollideData hit = Global.level.checkCollisionActor(this, 0f, -65f);
			if (vel.y < 0f && hit?.gameObject is Wall wall && !wall.topWall)
			{
				changeState(new ChillPBlizzardState(isAI: false));
				return;
			}
		}

		if (state is MIdle || state is MRun || isJumping)
		{
			if (shootPressed())
			{
				changeState(getShootState(isAI: false));
			}
			else if (specialPressed())
			{
				changeState(new ChillPIceBlowState());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new ChillPSlideState(isAI: false));
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "chillp";
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			new ChillPIceProj(iceShotWeapon, pos, xDir, player, base.input.isHeld("down", player) ? 1 : 0, player.getNextActorNetId(), null, rpc: true);
		}, null);
		if (isAI)
		{
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 2, 0.05f);
		}
		return mshoot;
	}

	public override MaverickState[] summonerStates() {
		var shootState = getShootState(isAI: true);
		return new MaverickState[] {
			shootState,
			shootState,
			new ChillPIceBlowState(),
			new ChillPSlideState(isAI: true)
		};
	}

	public override MaverickState[] aiAttackStates() {
		return new MaverickState[] {
			getShootState(isAI: true),
			new ChillPIceBlowState(),
			new ChillPSlideState(isAI: true)
		};
	}

	public override MaverickState getRandomAttackState() {
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		Projectile proj = null;
		if (isSlidingAndCanDamage())
		{
			proj = new GenericMeleeProj(
				slideWeapon, centerPoint, ProjIds.ChillPSlide, player,
				owningActor: this	
			);
		}
		return proj;
	}

	public bool isSlidingAndCanDamage()
	{
		if (sprite.name.EndsWith("slide"))
		{
			return MathF.Abs(deltaPos.x) > 1.66f;
		}
		return false;
	}
}
