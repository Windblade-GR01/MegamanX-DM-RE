using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class ZeroLoadout
{
	[ProtoMember(1)]
	public int uppercutS;

	[ProtoMember(2)]
	public int uppercutA;

	[ProtoMember(3)]
	public int downThrustS;

	[ProtoMember(4)]
	public int downThrustA;

	[ProtoMember(5)]
	public int gigaAttack;

	[ProtoMember(6)]
	public int hyperMode;

	[ProtoMember(7)]
	public int groundSpecial;

	[ProtoMember(8)]
	public int airSpecial;

	[ProtoMember(9)]
	public int melee;

	public static ZeroLoadout createRandom()
	{
		return new ZeroLoadout
		{
			uppercutS = Helpers.randomRange(0, 2),
			uppercutA = Helpers.randomRange(0, 2),
			downThrustS = Helpers.randomRange(0, 2),
			downThrustA = Helpers.randomRange(0, 2),
			gigaAttack = Helpers.randomRange(0, 2),
			hyperMode = Helpers.randomRange(0, 2),
			groundSpecial = Helpers.randomRange(0, 2),
			airSpecial = Helpers.randomRange(0, 2),
			melee = Helpers.randomRange(0, 2)
		};
	}

	public void validate()
	{
		if (!inRange(uppercutS))
		{
			uppercutS = 0;
		}
		if (!inRange(uppercutA))
		{
			uppercutA = 0;
		}
		if (!inRange(downThrustS))
		{
			downThrustS = 0;
		}
		if (!inRange(downThrustA))
		{
			downThrustA = 0;
		}
		if (!inRange(gigaAttack))
		{
			gigaAttack = 0;
		}
		if (!inRange(groundSpecial))
		{
			groundSpecial = 0;
		}
		if (!inRange(airSpecial))
		{
			airSpecial = 0;
		}
		if (uppercutA == uppercutS)
		{
			uppercutA++;
			if (uppercutA > 2)
			{
				uppercutA = 0;
			}
		}
		if (downThrustA == downThrustS)
		{
			downThrustA++;
			if (downThrustA > 2)
			{
				downThrustA = 0;
			}
		}
		if (hyperMode < 0 || hyperMode > 2)
		{
			hyperMode = 0;
		}
		if (melee < 0 || melee > 2)
		{
			melee = 0;
		}
	}

	private bool inRange(int weaponNum)
	{
		if (weaponNum >= 0)
		{
			return weaponNum <= 2;
		}
		return false;
	}
}
