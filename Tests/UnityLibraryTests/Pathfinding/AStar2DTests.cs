using Elephant.UnityLibrary.Pathfinding;
using UnityEngine;

namespace UnityLibraryTests.Pathfinding
{
	/// <summary>
	/// Pathfinding boundaries, blocked cells, and movement costs.
	/// </summary>
	public class AStar2DTests
	{
		/// <summary>
		/// The blocked-start option controls whether a path may leave that cell.
		/// </summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false, 0)]
		[InlineData(true, 3)]
		public void FindPath_BlockedStart_RespectsOption(bool ignoreStart, int expectedCount)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(3, 1);
			grid[0][0].SetFree(false);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 3, 1, new(0, 0), new(2, 0), ignoreStart);

			// Assert.
			Assert.Equal(expectedCount, path.Count);
		}

		/// <summary>
		/// The blocked-destination option only permits the destination cell.
		/// </summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false, 0)]
		[InlineData(true, 3)]
		public void FindPath_BlockedDestination_RespectsOption(bool ignoreDestination, int expectedCount)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(3, 1);
			grid[2][0].SetFree(false);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 3, 1, new(0, 0), new(2, 0), ignoreDestinationBlocked: ignoreDestination);

			// Assert.
			Assert.Equal(expectedCount, path.Count);
		}

		/// <summary>
		/// Endpoints outside the grid have no path.
		/// </summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(-1, 0, 1, 0)]
		[InlineData(0, 0, 3, 0)]
		[InlineData(0, 1, 1, 0)]
		public void FindPath_InvalidEndpoint_ReturnsEmpty(int startX, int startY, int endX, int endY)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(3, 1);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 3, 1, new(startX, startY), new(endX, endY));

			// Assert.
			Assert.Empty(path);
		}

		/// <summary>
		/// Movement costs may make a longer route cheaper.
		/// </summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_ExpensiveCell_TakesCheaperDetour()
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(3, 2);
			grid[1][0] = new Cell(new(1, 0), 20);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 3, 2, new(0, 0), new(2, 0));

			// Assert.
			Assert.Equal(new Vector2Int(0, 0), path[0]);
			Assert.Equal(new Vector2Int(2, 0), path[^1]);
			Assert.Equal(5, path.Count);
			Assert.DoesNotContain(new Vector2Int(1, 0), path);
		}

		/// <summary>
		/// Ignoring the destination does not allow traversal through other blocked cells.
		/// </summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_BlockedIntermediateCell_ReturnsEmpty()
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(3, 1);
			grid[1][0].SetFree(false);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 3, 1, new(0, 0), new(2, 0), ignoreDestinationBlocked: true);

			// Assert.
			Assert.Empty(path);
		}

		/// <summary>
		/// A stationary path contains its one endpoint.
		/// </summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_SameEndpoint_ReturnsSingleCell()
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(1, 1);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 1, 1, new(0, 0), new(0, 0));

			// Assert.
			Assert.Equal(new Vector2Int(0, 0), Assert.Single(path));
		}

		/// <summary>
		/// Heap ordering and decreases produce the same optimal cost as Dijkstra.
		/// </summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(7, false)]
		[InlineData(41, false)]
		[InlineData(123, false)]
		[InlineData(7, true)]
		[InlineData(41, true)]
		[InlineData(123, true)]
		public void FindPath_WeightedGrid_MatchesIndependentShortestCost(int seed, bool obstacles)
		{
			// Arrange.
			const int size = 20;
			System.Random random = new(seed);
			List<List<IGridCell2D>> grid = CreateGrid(size, size);
			for (int x = 0; x < size; x++)
			{
				for (int y = 0; y < size; y++)
				{
					grid[x][y] = new Cell(new(x, y), random.Next(1, 15));
					// Keep an outer corridor open so an optimal route always exists.
					if (obstacles && x != 0 && y != size - 1 && random.Next(4) == 0)
					{
						grid[x][y].SetFree(false);
					}
				}
			}
			int[,] distances = new int[size, size];
			for (int x = 0; x < size; x++)
			{
				for (int y = 0; y < size; y++)
					distances[x, y] = int.MaxValue;
			}
			PriorityQueue<Vector2Int, int> queue = new();
			queue.Enqueue(new(0, 0), 0);
			distances[0, 0] = 0;
			Vector2Int[] directions = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
			while (queue.TryDequeue(out Vector2Int position, out int distance))
			{
				if (distance != distances[position.x, position.y])
					continue;
				foreach (Vector2Int direction in directions)
				{
					Vector2Int next = position + direction;
					if (next.x < 0 || next.y < 0 || next.x >= size || next.y >= size)
						continue;
					if (!grid[next.x][next.y].IsFree())
					{
						continue;
					}
					int candidate = distance + grid[next.x][next.y].MovementCost();
					if (candidate < distances[next.x, next.y])
					{
						distances[next.x, next.y] = candidate;
						queue.Enqueue(next, candidate);
					}
				}
			}

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, size, size, new(0, 0), new(size - 1, size - 1));

			// Assert.
			Assert.NotEmpty(path);
			Assert.Equal(path.Count, path.Distinct().Count());
			Assert.All(path, position => Assert.True(grid[position.x][position.y].IsFree()));
			Assert.Equal(distances[size - 1, size - 1], path.Skip(1).Sum(position => grid[position.x][position.y].MovementCost()));
			Assert.Equal(new Vector2Int(0, 0), path[0]);
			Assert.Equal(new Vector2Int(size - 1, size - 1), path[^1]);
			for (int i = 1; i < path.Count; i++)
				Assert.Equal(1, System.Math.Abs(path[i].x - path[i - 1].x) + System.Math.Abs(path[i].y - path[i - 1].y));
		}

		/// <summary>Null grids produce the documented argument error.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_NullGrid_ThrowsArgumentNullException()
		{
			// Arrange.
			AStar2D finder = new();

			// Act & Assert.
			Assert.Throws<System.ArgumentNullException>(() => finder.FindPath(null!, 1, 1, new(0, 0), new(0, 0)));
		}

		/// <summary>Dimensions cannot be negative or exceed the supplied grid.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(-1, 2)]
		[InlineData(2, -1)]
		[InlineData(3, 2)]
		[InlineData(2, 3)]
		public void FindPath_InvalidDimensions_ThrowsArgumentException(int width, int height)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(2, 2);

			// Act & Assert.
			Assert.Throws<System.ArgumentException>(() => new AStar2D().FindPath(grid, width, height, new(0, 0), new(1, 1)));
		}

		/// <summary>Every column must contain the requested number of rows.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false)]
		[InlineData(true)]
		public void FindPath_MalformedColumn_ThrowsArgumentException(bool nullColumn)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(2, 2);
			grid[1] = nullColumn ? null! : new List<IGridCell2D>();

			// Act & Assert.
			Assert.Throws<System.ArgumentException>(() => new AStar2D().FindPath(grid, 2, 2, new(0, 0), new(1, 1)));
		}

		/// <summary>Empty dimensions contain no valid endpoint.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0, 0)]
		[InlineData(0, 2)]
		[InlineData(2, 0)]
		public void FindPath_EmptyDimension_ReturnsEmpty(int width, int height)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(width, height);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, width, height, new(0, 0), new(0, 0));

			// Assert.
			Assert.Empty(path);
		}

		/// <summary>A blocked stationary path requires both endpoint exceptions.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false, false, 0)]
		[InlineData(false, true, 0)]
		[InlineData(true, false, 0)]
		[InlineData(true, true, 1)]
		public void FindPath_SameBlockedEndpoint_RespectsBothOptions(bool ignoreStart, bool ignoreDestination, int expectedCount)
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(1, 1);
			grid[0][0].SetFree(false);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 1, 1, new(0, 0), new(0, 0), ignoreStart, ignoreDestination);

			// Assert.
			Assert.Equal(expectedCount, path.Count);
		}

		/// <summary>A failed search cannot leave stale nodes in later searches.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_AfterUnreachableSearch_UsesUpdatedGrid()
		{
			// Arrange.
			AStar2D finder = new();
			List<List<IGridCell2D>> grid = CreateGrid(3, 1);
			grid[1][0].SetFree(false);

			// Act.
			List<Vector2Int> blocked = finder.FindPath(grid, 3, 1, new(0, 0), new(2, 0));
			grid[1][0].SetFree(true);
			List<Vector2Int> forward = finder.FindPath(grid, 3, 1, new(0, 0), new(2, 0));
			List<Vector2Int> backward = finder.FindPath(grid, 3, 1, new(2, 0), new(0, 0));

			// Assert.
			Assert.Empty(blocked);
			Assert.Equal(new Vector2Int[] { new(0, 0), new(1, 0), new(2, 0) }, forward);
			Assert.Equal(forward.AsEnumerable().Reverse(), backward);
		}

		/// <summary>A zero heuristic supports routes containing zero-cost cells.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_ZeroHeuristicAndZeroCosts_TakesFreeDetour()
		{
			// Arrange.
			int calls = 0;
			AStar2D finder = new()
			{
				Heuristic = (_, _) =>
				{
					calls++;
					return 0;
				},
			};
			List<List<IGridCell2D>> grid = CreateGrid(3, 2);
			for (int x = 0; x < 3; x++)
			{
				grid[x][1] = new Cell(new(x, 1), 0);
			}
			grid[2][0] = new Cell(new(2, 0), 0);

			// Act.
			List<Vector2Int> path = finder.FindPath(grid, 3, 2, new(0, 0), new(2, 0));

			// Assert.
			Assert.True(calls > 0);
			Assert.Equal(new Vector2Int[] { new(0, 0), new(0, 1), new(1, 1), new(2, 1), new(2, 0) }, path);
			Assert.Equal(0, path.Skip(1).Sum(position => grid[position.x][position.y].MovementCost()));
		}

		/// <summary>Diagonal contact cannot bypass two blocked orthogonal neighbors.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindPath_DiagonalDestinationBehindBlockedNeighbors_ReturnsEmpty()
		{
			// Arrange.
			List<List<IGridCell2D>> grid = CreateGrid(2, 2);
			grid[0][1].SetFree(false);
			grid[1][0].SetFree(false);

			// Act.
			List<Vector2Int> path = new AStar2D().FindPath(grid, 2, 2, new(0, 0), new(1, 1));

			// Assert.
			Assert.Empty(path);
		}

		/// <summary>
		/// Creates a grid stored as columns of cells.
		/// </summary>
		private static List<List<IGridCell2D>> CreateGrid(int width, int height)
		{
			List<List<IGridCell2D>> grid = new();
			for (int x = 0; x < width; x++)
			{
				List<IGridCell2D> column = new();
				for (int y = 0; y < height; y++)
					column.Add(new Cell(new(x, y)));
				grid.Add(column);
			}
			return grid;
		}

		/// <summary>
		/// Managed grid cell for algorithm tests.
		/// </summary>
		private sealed class Cell : IGridCell2D
		{
			/// <summary>Grid position.</summary>
			private readonly Vector2Int _position;

			/// <summary>Cost of entering the cell.</summary>
			private readonly int _cost;

			/// <summary>Whether traversal is allowed.</summary>
			private bool _isFree = true;

			/// <summary>Initializes a free cell.</summary>
			public Cell(Vector2Int position, int cost = 1)
			{
				_position = position;
				_cost = cost;
			}

			/// <inheritdoc/>
			public int MovementCost() => _cost;

			/// <inheritdoc/>
			public bool IsFree() => _isFree;

			/// <inheritdoc/>
			public Vector2Int GetPosition() => _position;

			/// <inheritdoc/>
			public void SetFree(bool isFree) => _isFree = isFree;
		}
	}
}
