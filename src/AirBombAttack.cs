namespace MMXOnline;

public class AirBombAttack : CharState
{
	private int bombNum;

	private bool isNapalm;

	public AirBombAttack(bool isNapalm, string transitionSprite = "")
		: base("air_bomb_attack", "", "", transitionSprite)
	{
		this.isNapalm = isNapalm;
	}

	public override void update()
	{
		base.update();
		if (isNapalm)
		{
			Point? poi = character.getFirstPOI();
			if (!once && poi.HasValue)
			{
				once = true;
				if (base.player.vileNapalmWeapon.type == 0)
				{
					new NapalmGrenadeProj(base.player.vileNapalmWeapon, poi.Value, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true).vel = new Point(character.xDir * 100, 0f);
				}
				if (base.player.vileNapalmWeapon.type == 1)
				{
					new MK2NapalmGrenadeProj(base.player.vileNapalmWeapon, poi.Value, character.xDir, character.player, character.player.getNextActorNetId(), null, rpc: true).vel = new Point(character.xDir * 100, 0f);
				}
				if (base.player.vileNapalmWeapon.type == 2)
				{
					new SplashHitGrenadeProj(base.player.vileNapalmWeapon, poi.Value, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true).vel = new Point(character.xDir * 100, 0f);
				}
			}
			if (stateTime > 0.25f)
			{
				character.changeToIdleOrFall();
			}
		}
		else if (base.player.vileBallWeapon.type == 0)
		{
			if (bombNum > 0 && base.player.input.isPressed("special1", base.player))
			{
				character.changeState(new Fall(), forceChange: true);
				return;
			}
			Point inputDir = base.player.input.getInputDir(base.player);
			if (inputDir.x == 0f)
			{
				inputDir.x = character.xDir;
			}
			if (stateTime > 0f && bombNum == 0)
			{
				bombNum++;
				new VileBombProj(base.player.vileBallWeapon, character.pos, (int)inputDir.x, base.player, 0, character.player.getNextActorNetId(), null, rpc: true);
			}
			if (stateTime > 0.23f && bombNum == 1)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeState(new Fall(), forceChange: true);
					return;
				}
				bombNum++;
				new VileBombProj(base.player.vileBallWeapon, character.pos, (int)inputDir.x, base.player, 0, character.player.getNextActorNetId(), null, rpc: true);
			}
			if (stateTime > 0.45f && bombNum == 2)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeState(new Fall(), forceChange: true);
					return;
				}
				bombNum++;
				new VileBombProj(base.player.vileBallWeapon, character.pos, (int)inputDir.x, base.player, 0, character.player.getNextActorNetId(), null, rpc: true);
			}
			if (stateTime > 0.68f)
			{
				character.changeToIdleOrFall();
			}
		}
		else if (base.player.vileBallWeapon.type == 1)
		{
			VileElectricBomb ebw = new VileElectricBomb();
			if (bombNum > 0 && base.player.input.isPressed("special1", base.player))
			{
				character.changeToIdleOrFall();
				return;
			}
			if (stateTime > 0f && bombNum == 0)
			{
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(150 * character.xDir, 0f), rpc: true);
			}
			if (stateTime > 0.1f && bombNum == 1)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(133 * character.xDir, 75f), rpc: true);
			}
			if (stateTime > 0.2f && bombNum == 2)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(75 * character.xDir, 133f), rpc: true);
			}
			if (stateTime > 0.3f && bombNum == 3)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(0f, 150f), rpc: true);
			}
			if (stateTime > 0.4f && bombNum == 4)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(-75 * character.xDir, 133f), rpc: true);
			}
			if (stateTime > 0.5f && bombNum == 5)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(-133 * character.xDir, 75f), rpc: true);
			}
			if (stateTime > 0.6f && bombNum == 6)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.getAmmoUsage(0)))
				{
					character.changeToIdleOrFall();
					return;
				}
				bombNum++;
				new StunShotProj(ebw, character.pos, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(-150 * character.xDir, 0f), rpc: true);
			}
			if (stateTime > 0.66f)
			{
				character.changeToIdleOrFall();
			}
		}
		else if (base.player.vileBallWeapon.type == 2)
		{
			if (stateTime > 0f && bombNum == 0)
			{
				bombNum++;
				new PeaceOutRollerProj(base.player.vileBallWeapon, character.pos, character.xDir, base.player, 0, character.player.getNextActorNetId(), null, rpc: true);
			}
			if (stateTime > 0.25f)
			{
				character.changeToIdleOrFall();
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel = default(Point);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
