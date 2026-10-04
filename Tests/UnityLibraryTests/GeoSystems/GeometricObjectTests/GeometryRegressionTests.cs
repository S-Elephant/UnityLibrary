using Elephant.UnityLibrary.GeoSystems;
using Elephant.UnityLibrary.GeoSystems.Wkts;
using UnityEngine;

namespace UnityLibraryTests.GeoSystems.GeometricObjectTests
{
	/// <summary>Geometry mutation, cloning, and area regressions.</summary>
	public class GeometryRegressionTests
	{
		/// <summary>A polygon's shared corner vertices move only once.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Translate_SharedVertices_MovesOnceAndInvalidatesCachedBounds()
		{
			// Arrange.
			Polygon polygon = Polygon.FromWktString("POLYGON((0 0, 4 0, 4 4, 0 4, 0 0))");
			MultiPolygon multi = new(new List<Polygon> { polygon });
			Rect before = multi.Aabb;

			// Act.
			polygon.Translate(new Vector2(2, 3));

			// Assert.
			Assert.Equal(new Rect(0, 0, 4, 4), before);
			Assert.Equal(new Rect(2, 3, 4, 4), multi.Aabb);
			Assert.Equal(16f, multi.SurfaceArea);
			Assert.True(polygon.IsValid());
		}

		/// <summary>Editing a vertex invalidates every containing geometry.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void VertexEdit_AfterBoundsRead_UpdatesAncestors()
		{
			// Arrange.
			Polygon polygon = Polygon.FromWktString("POLYGON((0 0, 4 0, 4 4, 0 4, 0 0))");
			MultiPolygon multi = new(new List<Polygon> { polygon });
			Rect before = multi.Aabb;

			// Act.
			polygon.ExteriorRing.Lines[1].Start.Position = new Vector2(8, 0);

			// Assert.
			Assert.Equal(4f, before.width);
			Assert.True(multi.IsDirty);
			Assert.Equal(8f, multi.Aabb.width);
		}

		/// <summary>Clearing a child collection detaches its old parent links.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ClearPolygons_DetachesRemovedChildren()
		{
			// Arrange.
			Polygon polygon = Polygon.FromWktString("POLYGON((0 0, 4 0, 4 4, 0 0))");
			MultiPolygon multi = new(new List<Polygon> { polygon });

			// Act.
			multi.Polygons.Clear();

			// Assert.
			Assert.Empty(polygon.ParentsAsReadonly());
			Assert.Equal(Rect.zero, multi.Aabb);
		}

		/// <summary>Interior rings are deep-cloned instead of shared with the original.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void DeepCloneTyped_WithHole_IsIndependent()
		{
			// Arrange.
			Polygon original = Polygon.FromWktString("POLYGON((0 0, 8 0, 8 8, 0 8, 0 0), (1 1, 3 1, 3 3, 1 3, 1 1))");
			Polygon clone = original.DeepCloneTyped();

			// Act.
			clone.InteriorRings[0].Translate(new Vector2(1, 1));

			// Assert.
			Assert.NotSame(original.InteriorRings[0], clone.InteriorRings[0]);
			Assert.Equal(new Vector2(1, 1), original.InteriorRings[0].Lines[0].Start.Position);
			Assert.Equal(new Vector2(2, 2), clone.InteriorRings[0].Lines[0].Start.Position);
			Assert.True(clone.IsValid());
		}

		/// <summary>A triangular centroid differs from its bounding-box center.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Centroid_Triangle_ReturnsAreaCentroid()
		{
			// Arrange.
			Polygon polygon = Polygon.FromWktString("POLYGON((0 0, 6 0, 0 6, 0 0))");

			// Act.
			Vector2 centroid = polygon.Centroid;

			// Assert.
			Assert.Equal(new Vector2(2, 2), centroid);
			Assert.Equal(new Vector2(3, 3), polygon.Center);
		}

		/// <summary>Holes subtract area independently of ring winding.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData("POLYGON((0 0, 10 0, 10 10, 0 10, 0 0), (1 1, 3 1, 3 3, 1 3, 1 1))")]
		[InlineData("POLYGON((0 0, 0 10, 10 10, 10 0, 0 0), (1 1, 3 1, 3 3, 1 3, 1 1))")]
		public void SurfaceArea_WithHole_IgnoresWinding(string wkt)
		{
			// Arrange.
			Polygon polygon = Polygon.FromWktString(wkt);

			// Act.
			float area = polygon.SurfaceArea;
			float wktArea = WktPolygonUtils.CalculateSurfaceArea(WktPolygonParser.ParseWkt(wkt));

			// Assert.
			Assert.Equal(96f, area);
			Assert.Equal(96f, wktArea);
			Assert.Equal(5.125f, polygon.Centroid.x, 0.0001f);
			Assert.Equal(5.125f, polygon.Centroid.y, 0.0001f);
		}

		/// <summary>Large coordinate offsets do not erase small polygon areas.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void CalculateRingArea_LargeOffset_PreservesSmallArea()
		{
			// Arrange.
			List<Vector2> ring = new() { new(200000, 500000), new(200001, 500000), new(200001, 500001), new(200000, 500001) };

			// Act.
			float area = WktPolygonUtils.CalculateRingArea(ring);

			// Assert.
			Assert.Equal(1f, area);
		}
	}
}
