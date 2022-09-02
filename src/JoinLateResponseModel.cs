using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class JoinLateResponseModel
{
	[ProtoMember(1)]
	public List<PlayerPB> players;

	[ProtoMember(2)]
	public ServerPlayer newPlayer;

	[ProtoMember(3)]
	public List<ControlPointResponseModel> controlPoints;

	[ProtoMember(4)]
	public List<MagnetMineResponseModel> magnetMines;

	[ProtoMember(5)]
	public List<TurretResponseModel> turrets;
}
