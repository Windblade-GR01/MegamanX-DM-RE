using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class NavMeshNode
{
	public string name;

	public Point pos;

	public dynamic neighborJson;

	public List<NavMeshNeighbor> neighbors = new List<NavMeshNeighbor>();

	public MovingPlatform movingPlatform;

	public bool isMovingPlatform => movingPlatform != null;

	public NavMeshNode(string name, Point pos, dynamic neighborJson)
	{
		this.name = name;
		this.pos = pos;
		this.neighborJson = neighborJson;
	}

	public void setNeighbors(List<NavMeshNode> nodeList, List<GameObject> gameObjects)
	{
		dynamic properties = neighborJson;
		if (properties?.neighbors == null)
		{
			return;
		}
		foreach (dynamic jsonNeighbor in properties.neighbors)
		{
			NavMeshNode node = nodeList.Where((NavMeshNode iterNode) => iterNode.name == (string)jsonNeighbor.nodeName).FirstOrDefault();
			gameObjects.Where((GameObject gameobject) => gameobject is Ladder && gameobject.name == (string)jsonNeighbor.ladderName).FirstOrDefault();
			NavMeshNeighbor navMeshNeighbor = new NavMeshNeighbor(this, node, jsonNeighbor);
			neighbors.Add(navMeshNeighbor);
		}
	}

	public NavMeshNeighbor getNeighbor(NavMeshNode neighborNode)
	{
		return neighbors.Where((NavMeshNeighbor neighbor) => neighbor.neighborNode == neighborNode).FirstOrDefault();
	}

	public List<NavMeshNode> getNodePath(NavMeshNode destNode)
	{
		if (this == destNode)
		{
			return new List<NavMeshNode> { destNode };
		}
		bool found = false;
		List<NavMeshNode> pathToNode = new List<NavMeshNode>();
		List<NavMeshNode> foundPath = new List<NavMeshNode>();
		HashSet<NavMeshNode> visited = new HashSet<NavMeshNode>();
		getNextNodeDfs(this, destNode, ref found, ref pathToNode, ref foundPath, ref visited);
		if (foundPath.Count > 0)
		{
			return foundPath;
		}
		return new List<NavMeshNode> { destNode };
	}

	private void getNextNodeDfs(NavMeshNode curNode, NavMeshNode destNode, ref bool found, ref List<NavMeshNode> pathToNode, ref List<NavMeshNode> foundPath, ref HashSet<NavMeshNode> visited)
	{
		if (found || visited.Contains(curNode))
		{
			return;
		}
		visited.Add(curNode);
		if (!found && curNode == destNode)
		{
			found = true;
			foundPath = new List<NavMeshNode>(pathToNode);
			return;
		}
		foreach (NavMeshNeighbor neighbor in curNode.neighbors.Shuffle())
		{
			pathToNode.Add(neighbor.neighborNode);
			getNextNodeDfs(neighbor.neighborNode, destNode, ref found, ref pathToNode, ref foundPath, ref visited);
			pathToNode.Pop();
		}
	}
}
