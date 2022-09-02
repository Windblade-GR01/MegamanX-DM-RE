using System;

namespace MMXOnline;

public class NetCharBoolState
{
	private Character character;

	private int byteIndex;

	private Func<Character, bool> getBSValue;

	public NetCharBoolStateNum netCharStateNum;

	public NetCharBoolState(Character character, int byteIndex, NetCharBoolStateNum netCharStateNum, Func<Character, bool> getBSValue)
	{
		this.character = character;
		this.byteIndex = byteIndex;
		this.getBSValue = getBSValue;
		this.netCharStateNum = netCharStateNum;
	}

	public bool getValue()
	{
		if (character.ownedByLocalPlayer)
		{
			return getBSValue(character);
		}
		if (netCharStateNum == NetCharBoolStateNum.One)
		{
			return Helpers.getByteValue(character.netCharState1, byteIndex);
		}
		return Helpers.getByteValue(character.netCharState2, byteIndex);
	}

	public void updateValue()
	{
		if (netCharStateNum == NetCharBoolStateNum.One)
		{
			Helpers.setByteValue(ref character.netCharState1, byteIndex, getValue());
		}
		else
		{
			Helpers.setByteValue(ref character.netCharState2, byteIndex, getValue());
		}
	}
}
