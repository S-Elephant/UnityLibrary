using Elephant.UnityLibrary.SpatialAlgorithms;
using Elephant.UnityLibrary.SpatialAlgorithms.Interfaces;
using UnityEngine;

namespace UnityLibraryTests.SpatialAlgorithms
{
	/// <summary>Spatial query geometry, exclusions, and index updates.</summary>
	public class SpatialHashQueryTests
	{
		/// <summary>Circle queries include tangency across cell boundaries.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, true)]
		[InlineData(1.5f, true)]
		[InlineData(1.501f, false)]
		[InlineData(-1.5f, true)]
		[InlineData(-1.501f, false)]
		public void OverlapsAnyObject_CombinedRadius_RespectsTangency(float x, bool expected)
		{
			// Arrange.
			SpatialHash2D hash = new(0.5f);
			hash.AddObject(new SpatialObject2d(new(0, 0), 1f));

			// Act.
			bool result = hash.OverlapsAnyObject(new(x, 0), 0.5f);

			// Assert.
			Assert.Equal(expected, result);
		}

		/// <summary>Capsule queries use the finite segment and its round end caps.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(2f, 1f, true)]
		[InlineData(2f, 1.01f, false)]
		[InlineData(-1f, 0f, true)]
		[InlineData(-1.01f, 0f, false)]
		[InlineData(5f, 0f, true)]
		[InlineData(5.01f, 0f, false)]
		public void LineOverlapsObjects_SegmentAndEndCaps_RespectsTangency(float x, float y, bool expected)
		{
			// Arrange.
			SpatialHash2D hash = new(0.5f);
			hash.AddObject(new SpatialObject2d(new(x, y), 0.5f));

			// Act.
			bool forward = hash.LineOverlapsObjects(new(0, 0), new(4, 0), 0.5f);
			bool backward = hash.LineOverlapsObjects(new(4, 0), new(0, 0), 0.5f);

			// Assert.
			Assert.Equal(expected, forward);
			Assert.Equal(expected, backward);
		}

		/// <summary>A line exclusion suppresses only the specified obstacle.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void LineOverlapsObjects_Exclusions_LeavesOtherObstaclesActive()
		{
			// Arrange.
			SpatialHash2D hash = new(1f);
			SpatialObject2d first = new(new(1, 0), 0.25f);
			SpatialObject2d second = new(new(3, 0), 0.25f);
			hash.AddObject(first);
			hash.AddObject(second);
			List<ISpatialObject2d> exclusions = new() { first };

			// Act.
			bool withSecond = hash.LineOverlapsObjects(new(0, 0), new(4, 0), 0.1f, exclusions);
			hash.RemoveObject(second);
			bool withoutSecond = hash.LineOverlapsObjects(new(0, 0), new(4, 0), 0.1f, exclusions);

			// Assert.
			Assert.True(withSecond);
			Assert.False(withoutSecond);
			Assert.Same(first, Assert.Single(exclusions));
		}

		/// <summary>The closest eligible object wins regardless of insertion order.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindClosestNeighbor_ExcludedNearest_SelectsNextAndPreservesExclusions()
		{
			// Arrange.
			SpatialHash2D hash = new(10f);
			SpatialObject2d current = new(new(1, 1), 0f);
			SpatialObject2d near = new(new(2, 1), 0f);
			SpatialObject2d far = new(new(6, 1), 0f);
			hash.AddObject(far);
			hash.AddObject(current);
			hash.AddObject(near);
			List<ISpatialObject2d> exclusions = new() { near };

			// Act.
			ISpatialObject2d? closest = hash.FindClosestNeighbor(current);
			ISpatialObject2d? eligible = hash.FindClosestNeighbor(current, exclusions);

			// Assert.
			Assert.Same(near, closest);
			Assert.Same(far, eligible);
			Assert.Same(near, Assert.Single(exclusions));
		}

		/// <summary>A lone object cannot be its own neighbor.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindClosestNeighbor_OnlySelf_ReturnsNull()
		{
			// Arrange.
			SpatialHash2D hash = new(10f);
			SpatialObject2d current = new(new(1, 1), 0f);
			hash.AddObject(current);

			// Act.
			ISpatialObject2d? result = hash.FindClosestNeighbor(current);
			ISpatialObject2d? nonOverlapping = hash.FindClosestNonOverlappingNeighbor(current, new(), 0.1f);

			// Assert.
			Assert.Null(result);
			Assert.Null(nonOverlapping);
		}

		/// <summary>Only the eight surrounding cells are included by default.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false, 8)]
		[InlineData(true, 9)]
		public void FindObjectsInNeighbors_CenterOption_ControlsOnlyCenterCell(bool includeCenter, int expectedCount)
		{
			// Arrange.
			SpatialHash2D hash = new(10f);
			SpatialObject2d center = new(new(5, 5), 0f);
			hash.AddObject(center);
			for (int x = -1; x <= 1; x++)
			{
				for (int y = -1; y <= 1; y++)
				{
					if (x != 0 || y != 0)
					{
						hash.AddObject(new SpatialObject2d(new(x * 10 + 5, y * 10 + 5), 0f));
					}
				}
			}
			hash.AddObject(new SpatialObject2d(new(25, 5), 0f));

			// Act.
			List<ISpatialObject2d> results = hash.FindObjectsInNeighbors(new(0, 0), includeCenter);

			// Assert.
			Assert.Equal(expectedCount, results.Count);
			Assert.Equal(includeCenter, results.Contains(center));
		}

		/// <summary>Removal and reinsertion move an object's index without removing its former neighbors.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void RemoveObject_ThenMoveAndReinsert_UpdatesOccupiedCells()
		{
			// Arrange.
			SpatialHash2D hash = new(1f);
			SpatialObject2d moving = new(new(0, 0), 0.25f);
			SpatialObject2d stationary = new(new(0.5f, 0.5f), 0f);
			hash.AddObject(moving);
			hash.AddObject(stationary);

			// Act.
			hash.RemoveObject(moving);
			hash.RemoveObject(moving);
			moving.Position = new(10, 10);
			hash.AddObject(moving);
			List<ISpatialObject2d> oldNeighbors = hash.FindObjectsInNeighbors(new(0, 0), true);
			List<ISpatialObject2d> newNeighbors = hash.FindObjectsInNeighbors(new(10, 10), true);

			// Assert.
			Assert.Same(stationary, Assert.Single(oldNeighbors));
			Assert.Same(moving, Assert.Single(newNeighbors));
			Assert.Equal(new Vector2Int(10, 10), moving.GridPos);
		}

		/// <summary>A nearby larger obstacle blocks a shorter connection without blocking an alternate direction.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FindClosestNonOverlappingNeighbor_BlockedNearest_SelectsClearAlternative()
		{
			// Arrange.
			SpatialHash2D hash = new(10f);
			SpatialObject2d current = new(new(0, 0), 0.1f);
			SpatialObject2d nearest = new(new(2, 0), 0.1f);
			SpatialObject2d obstacle = new(new(3, 0), 1.5f);
			SpatialObject2d alternative = new(new(0, 4), 0.1f);
			hash.AddObject(current);
			hash.AddObject(nearest);
			hash.AddObject(obstacle);
			hash.AddObject(alternative);
			List<ISpatialObject2d> exclusions = new();

			// Act.
			ISpatialObject2d? result = hash.FindClosestNonOverlappingNeighbor(current, exclusions, 0.1f);

			// Assert.
			Assert.Same(alternative, result);
			Assert.Empty(exclusions);
		}
	}
}
