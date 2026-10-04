using Elephant.UnityLibrary.SpatialAlgorithms;
using Elephant.UnityLibrary.SpatialAlgorithms.Interfaces;
using UnityEngine;

namespace UnityLibraryTests.SpatialAlgorithms
{
	/// <summary>
	/// Spatial indexing and overlap regressions.
	/// </summary>
	public class SpatialHash2DTests
	{
		/// <summary>Invalid cell sizes cannot produce a usable grid.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f)]
		[InlineData(-1f)]
		[InlineData(float.NaN)]
		[InlineData(float.PositiveInfinity)]
		public void Constructor_InvalidCellSize_Throws(float size)
		{
			// Arrange & Act & Assert.
			Assert.Throws<ArgumentOutOfRangeException>(() => new SpatialHash2D(size));
		}

		/// <summary>Removal clears every cell even after the object's position changes.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void RemoveObject_MultipleCellsAndMovedObject_RemovesAllEntries()
		{
			// Arrange.
			SpatialHash2D hash = new(1f);
			SpatialObject2d obj = new(new Vector2(0, 0), 2f);
			hash.AddObject(obj);
			obj.Position = new Vector2(100, 100);

			// Act.
			hash.RemoveObject(obj);

			// Assert.
			Assert.Empty(hash.FindObjectsInNeighbors(new Vector2Int(1, 1), true));
		}

		/// <summary>Large objects and repeated insertion produce one query result.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindObjectsInNeighbors_MultiCellObject_ReturnsUniqueObject()
		{
			// Arrange.
			SpatialHash2D hash = new(1f);
			SpatialObject2d obj = new(new Vector2(0, 0), 2f);
			hash.AddObject(obj);
			hash.AddObject(obj);

			// Act.
			List<ISpatialObject2d> results = hash.FindObjectsInNeighbors(new Vector2Int(0, 0), true);

			// Assert.
			Assert.Same(obj, Assert.Single(results));
			Assert.Equal(new Vector2Int(0, 0), obj.GridPos);
		}

		/// <summary>A zero-length line is a circle query, including tangent contact.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, true)]
		[InlineData(1.5f, true)]
		[InlineData(1.6f, false)]
		public void LineOverlapsObjects_ZeroLength_UsesCombinedRadius(float x, bool expected)
		{
			// Arrange.
			SpatialHash2D hash = new(10f);
			hash.AddObject(new SpatialObject2d(new Vector2(0, 0), 1f));

			// Act.
			bool result = hash.LineOverlapsObjects(new Vector2(x, 0), new Vector2(x, 0), 0.5f);

			// Assert.
			Assert.Equal(expected, result);
		}

		/// <summary>Connection endpoints do not block their own connection.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindClosestNonOverlappingNeighbor_OnlyEndpoints_FindsNeighbor()
		{
			// Arrange.
			SpatialHash2D hash = new(10f);
			SpatialObject2d start = new(new Vector2(0, 0), 1f);
			SpatialObject2d end = new(new Vector2(5, 0), 1f);
			hash.AddObject(start);
			hash.AddObject(end);
			List<ISpatialObject2d> exclusions = new();

			// Act.
			ISpatialObject2d? result = hash.FindClosestNonOverlappingNeighbor(start, exclusions, 0.1f);

			// Assert.
			Assert.Same(end, result);
			Assert.Empty(exclusions);
		}

		/// <summary>Negative positions use floor division for cell coordinates.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void WorldToGrid_NegativePosition_FloorsCoordinates()
		{
			// Arrange.
			SpatialHash2D hash = new(10f);

			// Act.
			Vector2Int position = hash.WorldToGrid(new Vector2(-0.1f, -10.1f));

			// Assert.
			Assert.Equal(new Vector2Int(-1, -2), position);
		}
	}
}
