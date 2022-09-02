using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class LoadoutData
{
	[ProtoMember(1)]
	public int playerId;

	[ProtoMember(2)]
	public XLoadout xLoadout = new XLoadout();

	[ProtoMember(3)]
	public ZeroLoadout zeroLoadout = new ZeroLoadout();

	[ProtoMember(4)]
	public VileLoadout vileLoadout = new VileLoadout();

	[ProtoMember(5)]
	public AxlLoadout axlLoadout = new AxlLoadout();

	[ProtoMember(6)]
	public SigmaLoadout sigmaLoadout = new SigmaLoadout();

	public static LoadoutData createRandom(int playerId)
	{
		return new LoadoutData
		{
			playerId = playerId,
			xLoadout = XLoadout.createRandom(),
			zeroLoadout = ZeroLoadout.createRandom(),
			vileLoadout = VileLoadout.createRandom(),
			axlLoadout = AxlLoadout.createRandom(),
			sigmaLoadout = SigmaLoadout.createRandom()
		};
	}

	public static LoadoutData createFromOptions(int playerId)
	{
		return new LoadoutData
		{
			playerId = playerId,
			xLoadout = Helpers.cloneProtobuf(Options.main.xLoadout),
			zeroLoadout = Helpers.cloneProtobuf(Options.main.zeroLoadout),
			vileLoadout = Helpers.cloneProtobuf(Options.main.vileLoadout),
			axlLoadout = Helpers.cloneProtobuf(Options.main.axlLoadout),
			sigmaLoadout = Helpers.cloneProtobuf(Options.main.sigmaLoadout)
		};
	}
}
