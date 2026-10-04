using System.Collections.Generic;
using Elephant.UnityLibrary.Pathfinding.Interfaces;
using UnityEngine;

namespace Elephant.UnityLibrary.Pathfinding
{
	/// <summary>
	/// A Star (a.k.a. A*) 2D pathfinding.
	/// </summary>
	public class AStar2D : IAStar2D
	{
		/// <summary>
		/// Delegate for heuristic calculation.
		/// </summary>
		public System.Func<Vector2Int, Vector2Int, int> Heuristic { get; set; } = ManhattanHeuristic;

		/// <summary>
		/// Direction offsets.
		/// </summary>
		private static readonly Vector2Int[] DirectionOffsets =
		{
			new(0, 1),  // Up.
			new(0, -1), // Down.
			new(1, 0),  // Right.
			new(-1, 0), // Left.
		};

		/// <inheritdoc/>
		public List<Vector2Int> FindPath(List<List<IGridCell2D>> grid, int gridWidth, int gridHeight, Vector2Int start, Vector2Int destination, bool ignoreStartBlocked = true, bool ignoreDestinationBlocked = false)
		{
			if (grid == null)
				throw new System.ArgumentNullException(nameof(grid));
			if (gridWidth < 0 || gridHeight < 0 || grid.Count < gridWidth)
				throw new System.ArgumentException("Grid dimensions must fit the supplied cells.", nameof(grid));
			for (int x = 0; x < gridWidth; x++)
			{
				if (grid[x] == null || grid[x].Count < gridHeight)
					throw new System.ArgumentException("Grid dimensions must fit the supplied cells.", nameof(grid));
			}

			if (start.x < 0 || start.x >= gridWidth || start.y < 0 || start.y >= gridHeight ||
				destination.x < 0 || destination.x >= gridWidth || destination.y < 0 || destination.y >= gridHeight)
				return new List<Vector2Int>();

			if (!ignoreStartBlocked && !grid[start.x][start.y].IsFree())
				return new List<Vector2Int>();

			// Early return if the destination is not free and we are not ignoring destination blockages.
			if (!ignoreDestinationBlocked && !grid[destination.x][destination.y].IsFree())
				return new List<Vector2Int>();

			// Each visited position owns one node. Open nodes form an indexed min-heap.
			List<Node> openList = new();
			Dictionary<Vector2Int, Node> nodes = new();

			// Add the start node (player's position) to the open list.
			Node startNode = new(start, null, 0, Heuristic(start, destination));
			startNode.HeapIndex = 0;
			openList.Add(startNode);
			nodes.Add(start, startNode);

			// Loop until we find the path or run out of options.
			while (openList.Count > 0)
			{
				// Get the node with the lowest F cost.
				Node currentNode = PopLowestCost(openList);

				// If we reached the destination, reconstruct the path.
				if (currentNode.Position == destination)
					return ReconstructPath(currentNode);

				currentNode.Closed = true;
				foreach (Vector2Int direction in DirectionOffsets)
				{
					Vector2Int position = currentNode.Position + direction;
					if (position.x < 0 || position.x >= gridWidth || position.y < 0 || position.y >= gridHeight)
						continue;

					IGridCell2D cell = grid[position.x][position.y];
					if (!cell.IsFree() && position != destination)
						continue;
					if (nodes.TryGetValue(position, out Node neighbor) && neighbor.Closed)
						continue;

					int cost = currentNode.GCost + cell.MovementCost();
					if (neighbor == null)
					{
						neighbor = new Node(position, currentNode, cost, cost + Heuristic(position, destination))
						{
							Order = nodes.Count,
							HeapIndex = openList.Count,
						};
						nodes.Add(position, neighbor);
						openList.Add(neighbor);
						MoveUp(openList, neighbor.HeapIndex);
					}
					else if (cost < neighbor.GCost)
					{
						neighbor.Parent = currentNode;
						neighbor.FCost -= neighbor.GCost - cost;
						neighbor.GCost = cost;
						MoveUp(openList, neighbor.HeapIndex);
					}
				}
			}

			// If we exit the loop, no path was found.
			return new List<Vector2Int>();
		}

		/// <summary>
		/// Orders equal-cost nodes by discovery order to preserve deterministic paths.
		/// </summary>
		private static bool ComesBefore(Node first, Node second)
		{
			return first.FCost < second.FCost || (first.FCost == second.FCost && first.Order < second.Order);
		}

		/// <summary>
		/// Default Manhattan heuristic.
		/// </summary>
		private static int ManhattanHeuristic(Vector2Int start, Vector2Int end)
		{
			return Mathf.Abs(start.x - end.x) + Mathf.Abs(start.y - end.y);
		}

		/// <summary>
		/// Moves a newly inserted or cheaper node toward the heap root.
		/// </summary>
		private static void MoveUp(List<Node> heap, int index)
		{
			while (index > 0)
			{
				int parent = (index - 1) / 2;
				if (!ComesBefore(heap[index], heap[parent]))
					break;
				Swap(heap, index, parent);
				index = parent;
			}
		}

		/// <summary>Removes the minimum node and restores heap order in logarithmic time.</summary>
		private static Node PopLowestCost(List<Node> heap)
		{
			Node result = heap[0];
			Swap(heap, 0, heap.Count - 1);
			heap.RemoveAt(heap.Count - 1);
			result.HeapIndex = -1;
			int index = 0;
			while (index < heap.Count / 2)
			{
				int child = index * 2 + 1;
				if (child + 1 < heap.Count && ComesBefore(heap[child + 1], heap[child]))
					child++;
				if (!ComesBefore(heap[child], heap[index]))
					break;
				Swap(heap, index, child);
				index = child;
			}

			return result;
		}

		/// <summary>Swaps heap entries and updates their lookup indices.</summary>
		private static void Swap(List<Node> heap, int first, int second)
		{
			Node temporary = heap[first];
			heap[first] = heap[second];
			heap[second] = temporary;
			heap[first].HeapIndex = first;
			heap[second].HeapIndex = second;
		}

		/// <summary>
		/// Reconstructs the path from the end node to the start node by following parent nodes.
		/// </summary>
		/// <param name="endNode">Node representing the end of the path.</param>
		/// <returns>List of positions representing the path from start to destination.</returns>
		private static List<Vector2Int> ReconstructPath(Node endNode)
		{
			List<Vector2Int> path = new();
			Node currentNode = endNode;

			while (currentNode != null)
			{
				path.Add(currentNode.Position);
				currentNode = currentNode.Parent;
			}

			// Reverse the path to get it from start to destination.
			path.Reverse();

			return path;
		}

		/// <summary>
		/// Represents a node in the grid for pathfinding purposes.
		/// </summary>
		private class Node
		{
			/// <summary>
			/// Position of the node in the grid.
			/// </summary>
			public readonly Vector2Int Position;

			/// <summary>
			/// Parent node from which this node was reached.
			/// </summary>
			public Node Parent;

			/// <summary>
			/// Cost from the start node to this node.
			/// </summary>
			public int GCost;

			/// <summary>
			/// Total cost (GCost + Heuristic) for this node.
			/// </summary>
			public int FCost;

			/// <summary>Index in the open heap, or minus one after removal.</summary>
			public int HeapIndex = -1;

			/// <summary>Discovery order used to break ties.</summary>
			public int Order;

			/// <summary>Whether this node has already been expanded.</summary>
			public bool Closed;

			/// <summary>
			/// Constructor.
			/// </summary>
			public Node(Vector2Int position, Node parent, int gCost, int fCost)
			{
				Position = position;
				Parent = parent;
				GCost = gCost;
				FCost = fCost;
			}

			/// <summary>
			/// Override Equals and GetHashCode to use Node in HashSet
			/// </summary>
			public override bool Equals(object obj)
			{
				if (obj == null || !(obj is Node))
					return false;
				return Position == ((Node)obj).Position;
			}

			/// <summary>
			/// Serves as the default hash function.
			/// </summary>
			/// <returns>Hash code for the current node.</returns>
			public override int GetHashCode()
			{
				return Position.GetHashCode();
			}
		}
	}
}
