using Lidgren.Network;

namespace MMXOnline;

public class RPCPlayerToggle : RPC
{
	public RPCPlayerToggle()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		RPCToggleType toggleId = (RPCToggleType)arguments[1];
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character != null)
		{
			switch (toggleId)
			{
			case RPCToggleType.AddTransformEffect:
				player.character?.addTransformAnim();
				break;
			case RPCToggleType.PlayDingSound:
				player.character?.playSound("ding");
				break;
			case RPCToggleType.StartCrystalize:
				player.character?.crystalizeStart();
				break;
			case RPCToggleType.StopCrystalize:
				player.character?.crystalizeEnd();
				break;
			case RPCToggleType.StrikeChainReversed:
				player.character?.strikeChainProj?.reverseDir();
				break;
			case RPCToggleType.StockCharge:
				player.character.stockedCharge = true;
				break;
			case RPCToggleType.UnstockCharge:
				player.character.stockedCharge = false;
				break;
			case RPCToggleType.StartRaySplasher:
				player.character.isShootingRaySplasher = true;
				break;
			case RPCToggleType.StopRaySplasher:
				player.character.isShootingRaySplasher = false;
				break;
			case RPCToggleType.StartBarrier:
				player.character.barrierTime = player.character.barrierDuration;
				break;
			case RPCToggleType.StopBarrier:
				player.character.barrierTime = 0f;
				break;
			case RPCToggleType.StockSaber:
				player.character.stockedXSaber = true;
				break;
			case RPCToggleType.UnstockSaber:
				player.character.stockedXSaber = false;
				break;
			case RPCToggleType.SetBlackZero:
				player.character.blackZeroTime = player.character.maxHyperZeroTime;
				break;
			case RPCToggleType.SetWhiteAxl:
				player.character.whiteAxlTime = player.character.maxHyperAxlTime;
				break;
			case RPCToggleType.ReviveVile:
				player.reviveVileNonOwner();
				break;
			case RPCToggleType.ResistDeathVile:
				player.resistDeathVileNonOwner();
				break;
			case RPCToggleType.ReviveX:
				player.reviveXNonOwner();
				break;
			case RPCToggleType.ReviveSigma:
				player.reviveSigmaNonOwner();
				break;
			case RPCToggleType.StartRev:
				player.character.isNonOwnerRev = true;
				break;
			case RPCToggleType.StopRev:
				player.character.isNonOwnerRev = false;
				break;
			}
		}
	}

	public void sendRpc(int playerId, RPCToggleType toggleType)
	{
		Global.serverClient?.rpc(this, (byte)playerId, (byte)toggleType);
	}
}
