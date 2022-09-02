using System.Collections.Generic;
using System.Linq;
using Lidgren.Network;

namespace MMXOnline;

public class RPCJoinLateRequest : RPC
{
	public RPCJoinLateRequest()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		toHostOnly = true;
	}

	public override void invoke(params byte[] arguments)
	{
		ServerPlayer serverPlayer = Helpers.deserialize<ServerPlayer>(arguments);
		Global.level.addPlayer(serverPlayer, joinedLate: true);
		foreach (Player player in Global.level.players)
		{
			player.charNetId = null;
			if (player.character != null)
			{
				player.charNetId = player.character.netId;
				player.charXPos = player.character.pos.x;
				player.charYPos = player.character.pos.y;
				player.charXDir = player.character.xDir;
				player.charRollingShieldNetId = player.character.chargedRollingShieldProj?.netId;
			}
		}
		List<ControlPointResponseModel> controlPoints = new List<ControlPointResponseModel>();
		foreach (ControlPoint cp in Global.level.controlPoints)
		{
			controlPoints.Add(new ControlPointResponseModel
			{
				alliance = cp.alliance,
				num = cp.num,
				locked = cp.locked,
				captured = cp.captured,
				captureTime = cp.captureTime
			});
		}
		List<MagnetMineResponseModel> magnetMines = new List<MagnetMineResponseModel>();
		foreach (GameObject gameObject in Global.level.gameObjects)
		{
			if (gameObject is MagnetMineProj magnetMine && magnetMine.netId.HasValue && magnetMine.player != null)
			{
				magnetMines.Add(new MagnetMineResponseModel
				{
					x = magnetMine.pos.x,
					y = magnetMine.pos.y,
					netId = magnetMine.netId.Value,
					playerId = magnetMine.player.id
				});
			}
		}
		List<TurretResponseModel> turrets = new List<TurretResponseModel>();
		foreach (GameObject gameObject2 in Global.level.gameObjects)
		{
			if (gameObject2 is RaySplasherTurret turret && turret.netId.HasValue && turret.netOwner != null)
			{
				turrets.Add(new TurretResponseModel
				{
					x = turret.pos.x,
					y = turret.pos.y,
					netId = turret.netId.Value,
					playerId = turret.netOwner.id
				});
			}
		}
		JoinLateResponseModel joinLateResponseModel = new JoinLateResponseModel
		{
			players = Global.level.players.Select((Player p) => new PlayerPB(p)).ToList(),
			newPlayer = serverPlayer,
			controlPoints = controlPoints,
			magnetMines = magnetMines,
			turrets = turrets
		};
		Global.serverClient?.rpc(RPC.joinLateResponse, Helpers.serialize(joinLateResponseModel));
	}
}
