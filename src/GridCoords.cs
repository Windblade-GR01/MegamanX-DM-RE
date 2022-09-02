using System;

namespace MMXOnline;

public struct GridCoords
{
	public int i;

	public int j;

	public GridCoords(int i, int j)
	{
		this.i = i;
		this.j = j;
	}

	public GridCoords(Point pos)
	{
		i = (int)Math.Floor(pos.y / 8f);
		j = (int)Math.Floor(pos.x / 8f);
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object o)
	{
		return this == (GridCoords)o;
	}

	public static bool operator ==(GridCoords mine, GridCoords other)
	{
		if (mine.i == other.i)
		{
			return mine.j == other.j;
		}
		return false;
	}

	public static bool operator !=(GridCoords mine, GridCoords other)
	{
		if (mine.i == other.i)
		{
			return mine.j != other.j;
		}
		return true;
	}

	public float distTo(GridCoords other)
	{
		return (float)Math.Sqrt(Math.Pow(i - other.i, 2.0) + Math.Pow(j - other.j, 2.0));
	}
}
