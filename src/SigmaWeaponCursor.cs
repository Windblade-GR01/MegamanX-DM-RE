namespace MMXOnline;

public class SigmaWeaponCursor
{
	public int index;

	public SigmaWeaponCursor(int index)
	{
		this.index = index;
	}

	public int startOffset()
	{
		if (index < 9)
		{
			return 0;
		}
		if (index >= 9 && index <= 17)
		{
			return 9;
		}
		return 18;
	}

	public int numWeapons()
	{
		return 9;
	}

	public void cycleLeft()
	{
		if (index < 9)
		{
			index = 18;
		}
		else if (index >= 9 && index <= 17)
		{
			index = 0;
		}
		else if (index > 17)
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
		else if (index >= 9 && index <= 17)
		{
			index = 18;
		}
		else if (index > 17)
		{
			index = 0;
		}
	}
}
