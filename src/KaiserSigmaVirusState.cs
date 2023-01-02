using SFML.Graphics;

namespace MMXOnline;

public class KaiserSigmaVirusState : CharState
{
	public Anim kaiserShell;

	public Anim relocatedKaiserShell;

	public Anim viralSigmaHeadReturn;

	public bool isLerpingBack;

	private Point kaiserSigmaDestPos;

	public bool startAnimOver;

	public bool isRelocating;

	public int origXDir;

	public KaiserSigmaVirusState()
		: base("kaiser_virus")
	{
		immuneToWind = true;
	}

	public void lerpBack(Point destPos, bool isRelocating)
	{
		if (!isLerpingBack)
		{
			this.isRelocating = isRelocating;
			isLerpingBack = true;
			character.changeSpriteFromName("kaiser_virus_return", resetFrame: true);
			kaiserSigmaDestPos = destPos;
			if (!isRelocating)
			{
				character.xDir = origXDir;
			}
		}
	}

	public override void update()
	{
		base.update();
		stateTime += Global.spf;
		character.stopMoving();
		if (!startAnimOver)
		{
			character.xScale += Global.spf * 2.5f;
			character.yScale = character.xScale;
			if (character.xScale > 1f)
			{
				startAnimOver = true;
				character.xScale = 1f;
				character.yScale = 1f;
			}
			return;
		}
		if (base.player.input.isPressed("dash", base.player))
		{
			lerpBack(kaiserShell.pos, isRelocating: false);
		}
		if (isLerpingBack)
		{
			if (viralSigmaHeadReturn == null)
			{
				viralSigmaHeadReturn = new Anim(character.pos, "sigma3_kaiser_virus_return", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					zIndex = character.zIndex
				};
				character.visible = false;
				character.changePos(kaiserSigmaDestPos);
				character.changeSpriteFromName("kaiser_idle", resetFrame: true);
			}
			if (isRelocating && !kaiserShell.fadeOut)
			{
				kaiserShell.setFadeOut(0.25f);
				RPC.actorToggle.sendRpc(kaiserShell.netId, RPCActorToggleType.KaiserShellFadeOut);
				relocatedKaiserShell = new Anim(kaiserSigmaDestPos, "sigma3_kaiser_empty", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true, ownedByLocalPlayer: true, null, null, null, fadeIn: true);
			}
			Point lerpDestPos = kaiserSigmaDestPos.addxy(12 * character.xDir, -94f);
			viralSigmaHeadReturn.changePos(Point.lerp(viralSigmaHeadReturn.pos, lerpDestPos, Global.spf * 10f));
			if (viralSigmaHeadReturn.pos.distanceTo(lerpDestPos) < 10f && viralSigmaHeadReturn.xScale == 0f)
			{
				character.changeToKaiserIdleOrFall();
				character.destroyMusicSource();
				character.addMusicSource("kaisersigma", character.getCenterPos(), moveWithActor: true);
				RPC.actorToggle.sendRpc(character.netId, RPCActorToggleType.AddKaiserSigmaMusicSource);
				character.xScale = 1f;
				character.yScale = 1f;
			}
		}
		else
		{
			Point moveAmount = base.player.input.getInputDir(base.player).times(100f);
			character.move(moveAmount);
			character.turnToInput(base.player.input, base.player);
			clampViralSigmaPos();
			Point spawnPoint;
			bool canSpawnAtPos = character.canKaiserSpawn(out spawnPoint);
			if ((base.player.input.isPressed("shoot", base.player) || base.player.input.isPressed("jump", base.player)) && canSpawnAtPos)
			{
				lerpBack(spawnPoint, isRelocating: true);
			}
			else if (!canSpawnAtPos)
			{
				Point redXPos = character.getCenterPos();
				DrawWrappers.DrawLine(redXPos.x - 10f, redXPos.y - 10f, redXPos.x + 10f, redXPos.y + 10f, Color.Red, 2f, 1000000L);
				DrawWrappers.DrawLine(redXPos.x - 10f, redXPos.y + 10f, redXPos.x + 10f, redXPos.y - 10f, Color.Red, 2f, 1000000L);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		kaiserShell = new Anim(character.pos, "sigma3_kaiser_empty", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
		{
			zIndex = character.zIndex - 10
		};
		character.changePos(character.pos.addxy(12 * character.xDir, -94f));
		origXDir = character.xDir;
		character.xScale = 0f;
		character.yScale = 0f;
		RPC.actorToggle.sendRpc(character.netId, RPCActorToggleType.AddKaiserViralSigmaMusicSource);
		character.destroyMusicSource();
		character.addMusicSource("kaisersigmavirus", character.getCenterPos(), moveWithActor: true);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.visible = true;
		if (newState is Die && kaiserShell != null && !kaiserShell.destroyed)
		{
			Point effectPos = kaiserShell.pos.addxy(0f, -55f);
			ExplodeDieEffect ede = new ExplodeDieEffect(base.player, effectPos, effectPos, "empty", 1, character.zIndex, isExploderVisible: false, 60, 3f, isMaverick: false);
			Global.level.addEffect(ede);
			new Anim(kaiserShell.pos, kaiserShell.sprite.name, kaiserShell.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				ttl = 3f,
				blink = true
			};
		}
		kaiserShell?.destroySelf();
		relocatedKaiserShell?.destroySelf();
		viralSigmaHeadReturn?.destroySelf();
	}
}
