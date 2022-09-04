namespace MMXOnline;

public class XWeaponCursor
{
	public int index;

	public XWeaponCursor(int index)
	{
		this.index = index;
	}

	public int startOffset()
	{
		if (index < 9)
		{
			return 0;
		}
		if (index >= 9 && index <= 16)
		{
			return 9;
		}
		return 17;
	}

	public int numWeapons()
	{
		if (index < 9)
		{
			return 9;
		}
		return 8;
	}

	public void cycleLeft()
	{
		if (index < 9)
		{
			index = 17;
		}
		else if (index >= 9 && index <= 16)
		{
			index = 0;
		}
		else if (index > 16)
		{
			index = 9;
		}
	}

	public void cycleRight()
	{
		if (index < 9)
		{
			index = 9;
		}
		else if (index >= 9 && index <= 16)
		{
			index = 17;
		}
		else if (index > 16)
		{
			index = 0;
		}
	}
}
