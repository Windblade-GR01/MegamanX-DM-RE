namespace MMXOnline;

public class NapalmAttack : CharState
{
	private bool shot;

	private NapalmAttackType napalmAttackType;

	private float shootTime;

	private int shootCount;

	public NapalmAttack(NapalmAttackType napalmAttackType, string transitionSprite = "")
		: base(getSprite(napalmAttackType), "", "", transitionSprite)
	{
		this.napalmAttackType = napalmAttackType;
	}

	public static string getSprite(NapalmAttackType napalmAttackType)
	{
		if (napalmAttackType != NapalmAttackType.Flamethrower)
		{
			return "crouch_nade";
		}
		return "crouch_flamethrower";
	}

	public override void update()
	{
		base.update();
		if (napalmAttackType == NapalmAttackType.Napalm)
		{
			if (!shot && character.sprite.frameIndex == 2)
			{
				shot = true;
				character.setVileShootTime(base.player.vileNapalmWeapon);
				Point poi3 = character.sprite.getCurrentFrame().POIs[0];
				poi3.x *= character.xDir;
				if (napalmAttackType == NapalmAttackType.Napalm)
				{
					if (base.player.vileNapalmWeapon.type == 0)
					{
						new NapalmGrenadeProj(base.player.vileNapalmWeapon, character.pos.add(poi3), character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
					}
					else if (base.player.vileNapalmWeapon.type == 1)
					{
						new MK2NapalmGrenadeProj(base.player.vileNapalmWeapon, character.pos.add(poi3), character.xDir, character.player, character.player.getNextActorNetId(), null, rpc: true);
					}
					else if (base.player.vileNapalmWeapon.type == 2)
					{
						new SplashHitGrenadeProj(base.player.vileNapalmWeapon, character.pos.add(poi3), character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
					}
				}
			}
		}
		else if (napalmAttackType == NapalmAttackType.Ball)
		{
			if (base.player.vileBallWeapon.type == 0)
			{
				if (shootCount < 2 && character.sprite.frameIndex == 2)
				{
					if (!character.tryUseVileAmmo(base.player.vileBallWeapon.vileAmmoUsage))
					{
						character.changeState(new Crouch(""), forceChange: true);
						return;
					}
					shootCount++;
					character.setVileShootTime(base.player.vileBallWeapon);
					Point poi4 = character.sprite.getCurrentFrame().POIs[0];
					poi4.x *= character.xDir;
					new VileBombProj(base.player.vileBallWeapon, character.pos.add(poi4), character.xDir, base.player, 0, character.player.getNextActorNetId(), null, rpc: true)
					{
						vel = new Point(character.xDir * 150, -200f),
						maxTime = 0.6f
					};
					character.sprite.frameIndex = 0;
				}
			}
			else if (base.player.vileBallWeapon.type == 1)
			{
				shootTime += Global.spf;
				Point? poi5 = character.getFirstPOI();
				if (shootTime > 0.06f && poi5.HasValue && shootCount <= 4)
				{
					if (!character.tryUseVileAmmo(base.player.vileBallWeapon.vileAmmoUsage))
					{
						character.changeState(new Crouch(""), forceChange: true);
						return;
					}
					shootTime = 0f;
					character.sprite.frameIndex = 1;
					Point shootDir = Point.createFromAngle(-45f).times(150f);
					if (shootCount == 1)
					{
						shootDir = Point.createFromAngle(-22.5f).times(150f);
					}
					if (shootCount == 2)
					{
						shootDir = Point.createFromAngle(0f).times(150f);
					}
					if (shootCount == 3)
					{
						shootDir = Point.createFromAngle(22.5f).times(150f);
					}
					if (shootCount == 4)
					{
						shootDir = Point.createFromAngle(45f).times(150f);
					}
					new StunShotProj(base.player.vileBallWeapon, poi5.Value, character.xDir, 1, character.player, character.player.getNextActorNetId(), new Point(shootDir.x * (float)character.xDir, shootDir.y), rpc: true);
					shootCount++;
				}
			}
			else if (base.player.vileBallWeapon.type == 2 && !shot && character.sprite.frameIndex == 2)
			{
				if (!character.tryUseVileAmmo(base.player.vileBallWeapon.vileAmmoUsage))
				{
					character.changeState(new Crouch(""), forceChange: true);
					return;
				}
				shot = true;
				character.setVileShootTime(base.player.vileBallWeapon);
				Point poi2 = character.sprite.getCurrentFrame().POIs[0];
				poi2.x *= character.xDir;
				new PeaceOutRollerProj(base.player.vileBallWeapon, character.pos.add(poi2), character.xDir, base.player, 0, character.player.getNextActorNetId(), null, rpc: true)
				{
					vel = new Point(character.xDir * 150, -200f),
					gravityModifier = 1f
				};
			}
		}
		else
		{
			shootTime += Global.spf;
			Point? poi = character.getFirstPOI();
			if (shootTime > 0.06f && poi.HasValue)
			{
				if (!character.tryUseVileAmmo(2f))
				{
					character.changeState(new Crouch(""), forceChange: true);
					return;
				}
				shootTime = 0f;
				character.playSound("flamethrower");
				new FlamethrowerProj(base.player.vileFlamethrowerWeapon, poi.Value, character.xDir, napalmInput: true, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
			if (character.loopCount > 4)
			{
				character.changeState(new Crouch(""), forceChange: true);
				return;
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Crouch(""), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
