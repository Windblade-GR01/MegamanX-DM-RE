using System.Collections.Generic;

namespace MMXOnline;

public struct Cell
{
	public int i;

	public int j;

	public HashSet<GameObject> gameobjects;

	public Cell(int i, int j, HashSet<GameObject> gameobjects)
	{
		this.i = i;
		this.j = j;
		this.gameobjects = gameobjects;
	}
}
