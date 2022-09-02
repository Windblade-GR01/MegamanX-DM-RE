using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class ExtraCpuCharData
{
	[ProtoMember(1)]
	public List<PlayerCharData> cpuDatas;

	public ExtraCpuCharData()
	{
		cpuDatas = new List<PlayerCharData>();
	}
}
