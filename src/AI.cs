using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class AI
{
	public Character character;

	public AIState aiState;

	public Actor target;

	public float shootTime;

	public float dashTime;

	public float jumpTime;

	public float weaponTime;

	public float maxChargeTime;

	public int framesChargeHeld;

	public float jumpZoneTime;

	public bool flagger;

	public static AITrainingBehavior trainingBehavior;

	public int axlAccuracy;

	public int mashType;

	public RideChaser raceAiSetupRc;

	public Player player => character.player;

	public AI(Character character)
	{
		this.character = character;
		aiState = new AimAtPlayer(this.character);
		if (Global.level.flaggerCount < 2)
		{
			flagger = true;
			Global.level.flaggerCount++;
		}
		axlAccuracy = Helpers.randomRange(10, 30);
		mashType = Helpers.randomRange(0, 2);
		if (Global.level.isTraining())
		{
			mashType = 0;
		}
	}

	public void doJump(float jumpTime = 0.75f)
	{
		if (this.jumpTime == 0f)
		{
			player.press("jump");
			this.jumpTime = jumpTime;
		}
	}

	public RideChaser getRaceAIChaser()
	{
		List<RideChaser> rideChasers = new List<RideChaser>();
		foreach (GameObject gameObject in Global.level.gameObjects)
		{
			if (gameObject is RideChaser rc2 && !rc2.destroyed && rc2.character == null)
			{
				rideChasers.Add(rc2);
			}
		}
		rideChasers = rideChasers.OrderBy((RideChaser rc) => rc.pos.distanceTo(character.pos)).ToList();
		return rideChasers.FirstOrDefault();
	}

	public void raceChaserAI()
	{
		if (character == null || character.charState is WarpIn)
		{
			return;
		}
		if (character.rideChaser == null)
		{
			RideChaser bestAIRideChaser = getRaceAIChaser();
			if (bestAIRideChaser != null)
			{
				raceAiSetupRc = bestAIRideChaser;
			}
			else if (raceAiSetupRc != null && ((raceAiSetupRc.character != null && raceAiSetupRc.character != character) || raceAiSetupRc.destroyed))
			{
				raceAiSetupRc = null;
			}
			if (raceAiSetupRc != null)
			{
				bool movedLastFrame = false;
				if (character.pos.x - raceAiSetupRc.pos.x > 5f)
				{
					player.press("left");
					movedLastFrame = true;
				}
				else if (character.pos.x - raceAiSetupRc.pos.x < -5f)
				{
					player.press("right");
					movedLastFrame = true;
				}
				if (!movedLastFrame)
				{
					player.press("jump");
				}
				else
				{
					player.release("jump");
				}
			}
			return;
		}
		bool shouldShoot = false;
		foreach (CollideData hit in Global.level.raycastAll(character.getCenterPos(), character.getCenterPos().addxy(character.xDir * 100, 0f), new List<Type>
		{
			typeof(RideChaser),
			typeof(Character)
		}))
		{
			if (hit?.gameObject is RideChaser rc)
			{
				if (rc.character != null && rc.character != character)
				{
					shouldShoot = true;
					break;
				}
			}
			else if (hit?.gameObject is Character hitChar && hitChar != character)
			{
				shouldShoot = true;
				break;
			}
		}
		if (shouldShoot)
		{
			player.press("shoot");
		}
		else
		{
			player.release("shoot");
		}
		List<CollideData> brakeZones = Global.level.getTriggerList(character.abstractedActor(), 0f, 0f, null, typeof(BrakeZone));
		if ((Global.level.gameMode as Race).getPlace(character.player) > 1)
		{
			dashTime = 100f;
		}
		else
		{
			dashTime = 0f;
		}
		if ((dashTime > 0f || jumpTime > 0f) && brakeZones.Count == 0)
		{
			player.press("dash");
			dashTime -= Global.spf;
			if (dashTime < 0f)
			{
				dashTime = 0f;
			}
		}
		List<CollideData> turnZones = Global.level.getTriggerList(character.abstractedActor(), 0f, 0f, null, typeof(TurnZone));
		if (turnZones.FirstOrDefault()?.gameObject is TurnZone turnZone2 && turnZone2.xDir != character.xDir)
		{
			if (turnZone2.xDir == -1)
			{
				player.release("left");
				player.press("left");
			}
			else
			{
				player.release("right");
				player.press("right");
			}
		}
		if (jumpTime == 0f)
		{
			List<CollideData> jumpZones = Global.level.getTriggerList(character.abstractedActor(), 0f, 0f, null, typeof(JumpZone));
			int jumpTurnZoneCount = turnZones.Count((CollideData turnZone) => turnZone.gameObject is TurnZone turnZone3 && turnZone3.jumpAfterTurn && turnZone3.xDir == character.xDir);
			if (jumpZones.Count + jumpTurnZoneCount > 0)
			{
				RideChaser rideChaser = character.rideChaser;
				if (rideChaser != null && rideChaser.grounded)
				{
					jumpTime = (jumpZones.FirstOrDefault()?.gameObject as JumpZone)?.jumpTime ?? 0.5f;
					return;
				}
			}
			if (Helpers.randomRange(0, 300) < 1)
			{
				jumpTime = 0.5f;
			}
		}
		else
		{
			player.release("jump");
			player.press("jump");
			jumpTime -= Global.spf;
			if (jumpTime <= 0f)
			{
				jumpTime = 0f;
			}
		}
	}

	public virtual void update()
	{
		if (Global.level.isRace() && Global.level.supportsRideChasers && Global.level.levelData.raceOnly)
		{
			raceChaserAI();
			return;
		}
		if (Global.debug || Global.level.isTraining())
		{
			if (trainingBehavior == AITrainingBehavior.Idle)
			{
				player.release("shoot");
				player.release("jump");
				return;
			}
			if (trainingBehavior == AITrainingBehavior.Attack)
			{
				player.release("jump");
				player.press("shoot");
				return;
			}
			if (trainingBehavior == AITrainingBehavior.Jump)
			{
				player.release("shoot");
				player.press("jump");
				return;
			}
			if (trainingBehavior == AITrainingBehavior.Guard)
			{
				player.press("weaponleft");
				return;
			}
			if (trainingBehavior == AITrainingBehavior.Crouch)
			{
				if (player.isSigma)
				{
					character?.changeState(new SwordBlock(), forceChange: true);
					player.press("down");
				}
				else
				{
					player.press("down");
				}
				return;
			}
		}
		if (Global.level.gameMode.isOver)
		{
			return;
		}
		_ = Global.level.gameMode;
		if (!player.isMainPlayer && player.isX && player.aiArmorPath > 0 &&
			player.aiArmorUpgradeIndex < player.aiArmorUpgradeOrder.Count && !Global.level.is1v1()
		) {
			int upgradeNumber = player.aiArmorUpgradeOrder[player.aiArmorUpgradeIndex];
			if (upgradeNumber == 0 && player.scrap >= 2)
			{
				UpgradeArmorMenu.upgradeBootsArmor(player, player.aiArmorPath);
				player.aiArmorUpgradeIndex++;
			}
			else if (upgradeNumber == 1 && player.scrap >= 3)
			{
				UpgradeArmorMenu.upgradeBodyArmor(player, player.aiArmorPath);
				player.aiArmorUpgradeIndex++;
			}
			else if (upgradeNumber == 2 && player.scrap >= 1)
			{
				UpgradeArmorMenu.upgradeHelmetArmor(player, player.aiArmorPath);
				player.aiArmorUpgradeIndex++;
			}
			else if (upgradeNumber == 3 && player.scrap >= 4)
			{
				UpgradeArmorMenu.upgradeArmArmor(player, player.aiArmorPath);
				player.aiArmorUpgradeIndex++;
			}
		}
		if (framesChargeHeld > 0 && character.chargeTime < maxChargeTime)
		{
			player.press("shoot");
		}
		if (!Global.level.gameObjects.Contains(target))
		{
			target = null;
		}
		target = Global.level.getClosestTarget(character.pos, player.alliance, checkWalls: true, null, isRequesterAI: true);
		if (character.isHyperSigma)
		{
			switch (Helpers.randomRange(0, 1))
			{
			case 0:
				player.release("special1");
				player.press("special1");
				break;
			case 1:
				player.release("shoot");
				player.press("shoot");
				break;
			}
			if (Helpers.randomRange(0, 60) < 5)
			{
				player.changeWeaponSlot(Helpers.randomRange(0, 2));
			}
			return;
		}
		if (!(aiState is InJumpZone))
		{
			List<CollideData> jumpZones = Global.level.getTriggerList(character.abstractedActor(), 0f, 0f, null, typeof(JumpZone));
			NavMeshNeighbor neighbor = (aiState as FindPlayer)?.neighbor;
			if (neighbor != null)
			{
				jumpZones = jumpZones.FindAll((CollideData j) => !neighbor.isJumpZoneExcluded(j.gameObject.name));
			}
			if (jumpZones.Count > 0)
			{
				JumpZone jumpZone = jumpZones[0].gameObject as JumpZone;
				int jumpZoneDir = ((jumpZone.forceDir != 0) ? jumpZone.forceDir : character.xDir);
				if (jumpZoneDir == 0)
				{
					jumpZoneDir = -1;
				}
				if (jumpZone.targetNode == null || jumpZone.targetNode == aiState.getNextNodeName())
				{
					if (!(aiState is FindPlayer))
					{
						changeState(new InJumpZone(character, jumpZone, jumpZoneDir));
					}
					else
					{
						if (jumpZone.forceDir == -1)
						{
							player.press("left");
						}
						else if (jumpZone.forceDir == 1)
						{
							player.press("right");
						}
						if (!(character.charState is LadderClimb))
						{
							doJump();
							jumpZoneTime += Global.spf;
							if (jumpZoneTime > 2f && character.player.isVile)
							{
								jumpZoneTime = 0f;
								player.press("up");
							}
						}
					}
				}
			}
			else
			{
				jumpZoneTime = 0f;
			}
		}
		if (character.ctfFlag != null)
		{
			target = null;
		}
		else
		{
			_ = Global.level.gameMode is CTF;
		}
		float stuckTime = (aiState as FindPlayer)?.stuckTime ?? 0f;
		bool inNodeTransition = (aiState as FindPlayer)?.nodeTransition != null;
		if (!(aiState is InJumpZone))
		{
			if (target == null)
			{
				if (!(aiState is FindPlayer))
				{
					changeState(new FindPlayer(character));
				}
			}
			else if (aiState is FindPlayer)
			{
				changeState(new AimAtPlayer(character));
			}
			if (target != null)
			{
				if (character.charState is LadderClimb)
				{
					doJump();
				}
				if (Math.Abs(target.pos.x - character.pos.x) > getMaxDist())
				{
					changeState(new MoveTowardsTarget(character));
				}
			}
		}
		if (aiState.facePlayer && target != null)
		{
			if (character.pos.x > target.pos.x)
			{
				if (character.xDir != -1)
				{
					player.press("left");
				}
			}
			else if (character.xDir != 1)
			{
				player.press("right");
			}
			if (player.isAxl)
			{
				player.axlCursorPos = target.pos.addxy(0f - Global.level.camX, 0f - Global.level.camY).addxy(Helpers.randomRange(-axlAccuracy, axlAccuracy), Helpers.randomRange(-axlAccuracy, axlAccuracy));
			}
		}
		if (aiState.shouldAttack && target != null)
		{
			if (shootTime == 0f)
			{
				bool isTargetInAir = target.pos.y < character.pos.y - 50f;
				if (target is Character chr && chr.player.isKaiserNonViralSigma())
				{
					isTargetInAir = true;
				}
				if (character.isFacing(target))
				{
					if (framesChargeHeld > 0)
					{
						if (character.chargeTime >= maxChargeTime)
						{
							player.release("shoot");
							framesChargeHeld = 0;
						}
					}
				if (player.isZBusterZero()&& !(character.charState is LadderClimb))
				{
					switch (Helpers.randomRange(0, 4))
					{
					case 0:
					player.press("shoot");
					break;
					case 1:
					player.release("shoot");
					break;
					case 2:
					player.press("special1");
					break;
					case 3:
					if(player.scrap >= 8)
					{
				     player.press("special2");
					}
				    break;
					case 4:
					if (isTargetInAir)
							{
								player.press("jump");
								player.press("special1");
							}
					break;
					}
				}
					else
					{						
						if (player.isZero && !(character.charState is LadderClimb) && !player.isZBusterZero())
						{
							int attack = Helpers.randomRange(0, 6);
							if (isTargetInAir)
							{
								attack = 1;
							}
							switch (attack)
							{
							case 0:
								player.press("shoot");
								break;
							case 1:
								player.press("special1");
								player.press("up");
								break;
							case 2:
								if (!character.grounded || player.zeroGigaAttackWeapon.ammo >= 8f)
								{
									player.press("special1");
									player.press("down");
								}
								else
								{
									player.press("shoot");
								}
								break;
							case 3:
							player.press("special1");
							break;
							case 4:
							player.press("down");
							player.press("shoot");
							break;
							case 5:
							player.press("special1");
							player.press("down");
							break;
							case 6:
							if(player.scrap >= 6)
							{
						    player.press("special2");
							}
							break;
							}
						}
						if (player.isSigma && player.currentMaverick != null)
						{
							if (isTargetInAir && player.maverick1v1.HasValue)
							{
								doJump(1f);
							}
							else
							{
								switch (Helpers.randomRange(0, 1))
								{
								case 0:
									player.press("special1");
									break;
								case 1:
									player.press("shoot");
									break;
								}
							}
						}
						else if (isTargetInAir && (player.isVile || player.isSigma))
						{
							if (player.isVile)
							{
								int cannonSlot = player.weapons.FindIndex((Weapon c) => c is VileCannon);
								if (cannonSlot != -1)
								{
									player.changeWeaponSlot(cannonSlot);
								}
								player.press("up");
								player.press("shoot");
							}
							else if (player.isSigma1AndSigma())
							{
								if (character.grounded)
								{
									player.press("special1");
								}
								else
								{
									player.press("shoot");
								}
							}
							else if (player.isSigma2AndSigma())
							{
								player.press("shoot");
								player.press("up");
							}
							else if (player.isSigma3AndSigma())
							{
								player.press("special1");
							}
						}
						else
						{
							player.press("shoot");
						}
					}
				}
			}
			if(!player.isZero && (player.isX || player.isZBusterZero())){
			shootTime += Global.spf;
			if ((double)shootTime > 0.01)
			{
				shootTime = 0f;
			}
			}
		}
		if (aiState.shouldDodge && !player.isZero && target != null)
		{
			foreach (GameObject proj in Global.level.gameObjects)
			{
				if (proj is Projectile && !(proj is BusterProj))
				{
					Projectile projProj = proj as Projectile;
					if (projProj.isFacing(character) && character.withinX(projProj, 100f) && character.withinY(projProj, 30f) && projProj.damager.owner.alliance != player.alliance)
					{
						doJump();
					}
				}
			}
		}
		if (aiState.shouldDodge && player.isZero && target != null)
        {
            foreach (GameObject proj in Global.level.gameObjects)
            {
                if (proj is Projectile && !(proj is BusterProj))
                {
                    Projectile projProj = proj as Projectile;
                    if (projProj.isFacing(character) && character.withinX(projProj, 150f) && character.withinY(projProj, 30f) && projProj.damager.owner.alliance != player.alliance)
                    {
                        if (Global.time > 0.3f){
                        player.press("weaponleft");
                        }

                    }
                }
            }
        }
		if (aiState.shouldDodge && player.isZero && !player.hasKnuckle() && target!= null)
        {
            foreach (GameObject proj in Global.level.gameObjects)
            {
                if (proj is Projectile && !(proj is BusterProj))
                {
                    Projectile projProj = proj as Projectile;
                    if (projProj.isFacing(character) && character.withinX(projProj, 150f) && character.withinY(projProj, 30f) && projProj.damager.owner.alliance != player.alliance && player.zeroGigaAttackWeapon.ammo >= 8f)
                    {

                        player.press("special1");
                        player.press("down");

                    }
                }
            }
        }

		if (aiState.randomlyChargeWeapon && (player.isX || player.isZBusterZero()) && framesChargeHeld == 0 && player.character.canCharge() && Helpers.randomRange(0, 300) < 1)
		{
			if (player.weapon is Buster)
			{
				maxChargeTime = Helpers.randomRange(0.75f, 4f);
			}
			else if (player.hasArmArmor(ArmorId.Giga) && player.isZBusterZero())
			{
				maxChargeTime = 5f;
			}
			else
			{
				maxChargeTime = 4f;
			}
			framesChargeHeld = 1;
			player.press("shoot");
		}
		if (aiState.randomlyChangeState && Helpers.randomRange(0, 60) < 5)
		{
			int randAmount = Helpers.randomRange(-100, 100);
			changeState(new MoveToPos(character, character.pos.addxy(randAmount, 0f)));
			return;
		}
		if (aiState.randomlyDash && !(character.charState is WallKick) && !inNodeTransition && stuckTime == 0f)
		{
			if (Helpers.randomRange(0, 150) < 5)
			{
				dashTime = Helpers.randomRange(0.2f, 0.5f);
			}
			if (dashTime > 0f)
			{
				player.press("dash");
				dashTime -= Global.spf;
				if (dashTime < 0f)
				{
					dashTime = 0f;
				}
			}
		}
		if (aiState.randomlyJump && !inNodeTransition && stuckTime == 0f)
		{
			int max = (player.isX ? 150 : 600);
			if (Helpers.randomRange(0, max) < 5)
			{
				jumpTime = Helpers.randomRange(0.25f, 0.75f);
			}
		}
		if (aiState.randomlyChangeWeapon && (player.isX || player.isAxl || player.isVile) && !player.lockWeapon && !character.isInvisibleBS.getValue())
		{
			weaponTime += Global.spf;
			if (weaponTime > 5f)
			{
				weaponTime = 0f;
				bool num = player.weapon is Buster;
				player.changeWeaponSlot(getRandomWeaponIndex());
				if (num && maxChargeTime > 0f)
				{
					maxChargeTime = 3.5f;
				}
			}
		}
		if (player.weapon != null && player.weapon.ammo <= 0f && !(player.weapon is Buster))
		{
			player.changeWeaponSlot(getRandomWeaponIndex());
		}
		aiState.update();
		if (jumpTime > 0f)
		{
			jumpTime -= Global.spf;
			if (jumpTime < 0f)
			{
				jumpTime = 0f;
			}
		}
	}

	public int getRandomWeaponIndex()
	{
		if (player.weapons.Count == 0)
		{
			return 0;
		}
		List<Weapon> list = player.weapons.FindAll((Weapon w) => !(w is DoubleBullet) && !(w is DNACore)).ToList();
		return list.IndexOf(list.GetRandomItem());
	}

	public void changeState(AIState newState, bool forceChange = false)
	{
		if ((!(aiState is FindPlayer) || newState is FindPlayer || character.ctfFlag == null) && (!flagger || !(aiState is FindPlayer) || newState is FindPlayer || !(Global.level.gameMode is CTF)) && (!(aiState is FindPlayer) || newState is FindPlayer || !(Global.level.gameMode is Race)) && (forceChange || newState.canChangeTo()))
		{
			aiState = newState;
		}
	}

	public float getMaxDist()
	{
		uint maxDist = 149u;
		if (player.isZero || player.isSigma)
		{
			return 80u;
		}
		int? raNum = player.character?.rideArmor?.raNum;
		if (raNum.HasValue && raNum != 2)
		{
			maxDist = 35u;
		}
		return maxDist;
	}
}
