using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MMXOnline;

public class VictoryPoint : Actor
{
	private bool once;

	public VictoryPoint(Point pos)
		: base("victory_point", pos, null, ownedByLocalPlayer: true, dontAddToLevel: false)
	{
		useGravity = false;
	}

	public override void update()
	{
		base.update();
	}

	public override void onStart()
	{
		CollideData hit = Global.level.raycast(pos.addxy(0f, -10f), pos.addxy(0f, 60f), new List<Type>
		{
			typeof(Wall),
			typeof(Ladder)
		});
		if (hit != null)
		{
			HitData hitData = hit.hitData;
			if (hitData != null && hitData.hitPoint.HasValue)
			{
				pos = hit.hitData.hitPoint.Value;
				changePos(pos);
			}
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!Global.isHost || Global.level.gameMode.isOver)
		{
			return;
		}
		Collider otherCollider = other.otherCollider;
		if (otherCollider != null && otherCollider.flag == 0)
		{
			return;
		}
		if (other.gameObject is Character)
		{
			Character chr = other.gameObject as Character;
			onWin(chr.player);
		}
		else if (other.gameObject is RideArmor)
		{
			RideArmor rideArmor = other.gameObject as RideArmor;
			if (rideArmor.character != null && !rideArmor.character.isVileMK5)
			{
				onWin(rideArmor.character.player);
			}
		}
		else if (other.gameObject is RideChaser)
		{
			RideChaser rideChaser = other.gameObject as RideChaser;
			if (rideChaser.character != null)
			{
				onWin(rideChaser.character.player);
			}
		}
	}

	public void onWin(Player player)
	{
		if (!once)
		{
			once = true;
			string winMessage = "You won!";
			string loseMessage = "You lost!";
			string loseMessage2 = player.name + " wins";
			RPCMatchOverResponse matchOverResponse = new RPCMatchOverResponse
			{
				winningAlliances = new HashSet<int> { player.alliance },
				winMessage = winMessage,
				loseMessage = loseMessage,
				loseMessage2 = loseMessage2
			};
			Global.level.gameMode.matchOverRpc(matchOverResponse);
			Global.serverClient?.rpc(RPC.matchOver, JsonConvert.SerializeObject(matchOverResponse));
		}
	}
}
