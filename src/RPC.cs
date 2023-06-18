using System;
using System.Collections.Generic;
using Lidgren.Network;

namespace MMXOnline;

public class RPC
{
	public NetDeliveryMethod netDeliveryMethod;

	public bool isString;

	public bool toHostOnly;

	public bool isServerMessage;

	public static RPCSendString sendString;

	public static RPCStartLevel startLevel;

	public static RPCSpawnCharacter spawnCharacter;

	public static RPCUpdateActor updateActor;

	public static RPCApplyDamage applyDamage;

	public static RPCDecShieldAmmo decShieldAmmo;

	public static RPCShoot shoot;

	public static RPCShoot shootFast;

	public static RPCDestroyActor destroyActor;

	public static RPCPlayerToggle playerToggle;

	public static RPCDestroyPlayer destroyCharacter;

	public static RPCKillPlayer killPlayer;

	public static RPCCreateAnim createAnim;

	public static RPCCreateProj createProj;

	public static RPCCreateActor createActor;

	public static RPCSwitchCharacter switchCharacter;

	public static RPCReflectProj reflectProj;

	public static RPCJoinLateRequest joinLateRequest;

	public static RPCJoinLateResponse joinLateResponse;

	public static RPCUpdateStarted updateStarted;

	public static RPCHostPromotion hostPromotion;

	public static RPCMatchOver matchOver;

	public static RPCSwitchTeam switchTeam;

	public static RPCSyncTeamScores syncTeamScores;

	public static RPCSyncGameTime syncGameTime;

	public static RPCSyncSetupTime syncSetupTime;

	public static RPCSendKillFeedEntry sendKillFeedEntry;

	public static RPCSendChatMessage sendChatMessage;

	public static RPCSyncControlPoints syncControlPoints;

	public static RPCSetHyperZeroTime setHyperZeroTime;

	public static RPCAxlShoot axlShoot;

	public static RPCAxlDisguise axlDisguise;

	public static RPCReportPlayerRequest reportPlayerRequest;

	public static RPCReportPlayerResponse reportPlayerResponse;

	public static RPCKickPlayerRequest kickPlayerRequest;

	public static RPCKickPlayerResponse kickPlayerResponse;

	public static RPCVoteKickStart voteKickStart;

	public static RPCVoteKickEnd voteKickEnd;

	public static RPCVoteKick voteKick;

	public static RPCEndMatchRequest endMatchRequest;

	public static RPCPeriodicServerSync periodicServerSync;

	public static RPCPeriodicServerPing periodicServerPing;

	public static RPCPeriodicHostSync periodicHostSync;

	public static RPCUpdatePlayer updatePlayer;

	public static RPCAddBot addBot;

	public static RPCRemoveBot removeBot;

	public static RPCMakeSpectator makeSpectator;

	public static RPCSyncValue syncValue;

	public static RPCHeal heal;

	public static RPCCommandGrabPlayer commandGrabPlayer;

	public static RPCClearOwnership clearOwnership;

	public static RPCActorToggle actorToggle;

	public static RPCPlaySound playSound;

	public static RPCStopSound stopSound;

	public static RPCAddDamageText addDamageText;

	public static RPCSyncAxlBulletPos syncAxlBulletPos;

	public static RPCSyncAxlScopePos syncAxlScopePos;

	public static RPCBoundBlasterStick boundBlasterStick;

	public static RPCBroadcastLoadout broadcastLoadout;

	public static RPCCreditPlayerKillMaverick creditPlayerKillMaverick;

	public static RPCCreditPlayerKillVehicle creditPlayerKillVehicle;

	public static RPCChangeDamage changeDamage;

	public static RPCLogWeaponKills logWeaponKills;

	public static RPCCheckRAEnter checkRAEnter;

	public static RPCRAEnter raEnter;

	public static RPCCheckRCEnter checkRCEnter;

	public static RPCRCEnter rcEnter;

	public static RPCUseSubTank useSubtank;

	public static RPCPossess possess;

	public static RPCSyncPossessInput syncPossessInput;

	public static RPCFeedWheelGator feedWheelGator = new RPCFeedWheelGator();

	public static RPCHealDoppler healDoppler;

	public static RPCResetFlag resetFlags;

	public static List<RPC> templates = new List<RPC>
	{
		(sendString = new RPCSendString()),
		(startLevel = new RPCStartLevel()),
		(spawnCharacter = new RPCSpawnCharacter()),
		(updateActor = new RPCUpdateActor()),
		(applyDamage = new RPCApplyDamage()),
		(decShieldAmmo = new RPCDecShieldAmmo()),
		(shoot = new RPCShoot(NetDeliveryMethod.ReliableOrdered)),
		(shootFast = new RPCShoot(NetDeliveryMethod.Unreliable)),
		(destroyActor = new RPCDestroyActor()),
		(destroyCharacter = new RPCDestroyPlayer()),
		(playerToggle = new RPCPlayerToggle()),
		(killPlayer = new RPCKillPlayer()),
		(createAnim = new RPCCreateAnim()),
		(createProj = new RPCCreateProj()),
		(createActor = new RPCCreateActor()),
		(switchCharacter = new RPCSwitchCharacter()),
		(reflectProj = new RPCReflectProj()),
		(joinLateRequest = new RPCJoinLateRequest()),
		(joinLateResponse = new RPCJoinLateResponse()),
		(updateStarted = new RPCUpdateStarted()),
		(hostPromotion = new RPCHostPromotion()),
		(matchOver = new RPCMatchOver()),
		(switchTeam = new RPCSwitchTeam()),
		(syncTeamScores = new RPCSyncTeamScores()),
		(syncGameTime = new RPCSyncGameTime()),
		(syncSetupTime = new RPCSyncSetupTime()),
		(sendKillFeedEntry = new RPCSendKillFeedEntry()),
		(sendChatMessage = new RPCSendChatMessage()),
		(syncControlPoints = new RPCSyncControlPoints()),
		(setHyperZeroTime = new RPCSetHyperZeroTime()),
		(axlShoot = new RPCAxlShoot()),
		(axlDisguise = new RPCAxlDisguise()),
		(reportPlayerRequest = new RPCReportPlayerRequest()),
		(reportPlayerResponse = new RPCReportPlayerResponse()),
		(kickPlayerRequest = new RPCKickPlayerRequest()),
		(kickPlayerResponse = new RPCKickPlayerResponse()),
		(voteKickStart = new RPCVoteKickStart()),
		(voteKickEnd = new RPCVoteKickEnd()),
		(voteKick = new RPCVoteKick()),
		(endMatchRequest = new RPCEndMatchRequest()),
		(periodicServerSync = new RPCPeriodicServerSync()),
		(periodicServerPing = new RPCPeriodicServerPing()),
		(periodicHostSync = new RPCPeriodicHostSync()),
		(updatePlayer = new RPCUpdatePlayer()),
		(addBot = new RPCAddBot()),
		(removeBot = new RPCRemoveBot()),
		(makeSpectator = new RPCMakeSpectator()),
		(syncValue = new RPCSyncValue()),
		(heal = new RPCHeal()),
		(commandGrabPlayer = new RPCCommandGrabPlayer()),
		(clearOwnership = new RPCClearOwnership()),
		(actorToggle = new RPCActorToggle()),
		(playSound = new RPCPlaySound()),
		(stopSound = new RPCStopSound()),
		(addDamageText = new RPCAddDamageText()),
		(syncAxlBulletPos = new RPCSyncAxlBulletPos()),
		(syncAxlScopePos = new RPCSyncAxlScopePos()),
		(boundBlasterStick = new RPCBoundBlasterStick()),
		(broadcastLoadout = new RPCBroadcastLoadout()),
		(creditPlayerKillMaverick = new RPCCreditPlayerKillMaverick()),
		(creditPlayerKillVehicle = new RPCCreditPlayerKillVehicle()),
		(changeDamage = new RPCChangeDamage()),
		(logWeaponKills = new RPCLogWeaponKills()),
		(checkRAEnter = new RPCCheckRAEnter()),
		(raEnter = new RPCRAEnter()),
		(checkRCEnter = new RPCCheckRCEnter()),
		(rcEnter = new RPCRCEnter()),
		(useSubtank = new RPCUseSubTank()),
		(possess = new RPCPossess()),
		(syncPossessInput = new RPCSyncPossessInput()),
		(hdmCustomRPC = new HdmCustomRPC()), // (feedWheelGator = new RPCFeedWheelGator()),
		(healDoppler = new RPCHealDoppler()),
		(resetFlags = new RPCResetFlag())
	};

	public static HdmCustomRPC hdmCustomRPC;

	public static RPC_CreditKillOther creditKillOther = new RPC_CreditKillOther();

	public static RPC_GiveMaverickAmmo giveMaverickAmmo = new RPC_GiveMaverickAmmo();

	public static RPC_UpdateHdmPlayer updateHdmPlayer = new RPC_UpdateHdmPlayer();

	public static RPC_maverickGrabMaverick grabMaverick = new RPC_maverickGrabMaverick();

	public static RPC_ShootTriad shootTriad = new RPC_ShootTriad();
	
	public static RPC_CreateEffect createEffect = new RPC_CreateEffect();

	public static RPC_CreateEffect createEffect = new RPC_CreateEffect();

	public virtual void invoke(params byte[] arguments)
	{
	}

	public virtual void invoke(string message)
	{
	}

	public void sendFromServer(NetServer s_server, byte[] bytes)
	{
		if (s_server.Connections.Count != 0)
		{
			NetOutgoingMessage om = s_server.CreateMessage();
			om.Write((byte)templates.IndexOf(this));
			if (bytes.Length > 65535)
			{
				throw new Exception("SendFromServer RPC bytes too big, max ushort.MaxValue");
			}
			byte[] argCountBytes = BitConverter.GetBytes((ushort)bytes.Length);
			om.Write(argCountBytes[0]);
			om.Write(argCountBytes[1]);
			if (bytes.Length != 0)
			{
				om.Write(bytes);
			}
			s_server.SendMessage(om, s_server.Connections, netDeliveryMethod, 0);
		}
	}
}
