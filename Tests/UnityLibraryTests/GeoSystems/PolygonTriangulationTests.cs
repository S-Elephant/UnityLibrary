using Elephant.UnityLibrary.GeoSystems.Renderers;
using UnityEngine;

namespace UnityLibraryTests.GeoSystems
{
	/// <summary>Polygon fill coverage and winding without a running Unity renderer.</summary>
	public class PolygonTriangulationTests
	{
		/// <summary>Concave polygons are filled completely in either winding and all coordinate planes.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0, false)]
		[InlineData(0, true)]
		[InlineData(1, false)]
		[InlineData(1, true)]
		[InlineData(2, false)]
		[InlineData(2, true)]
		public void Triangulate_ConcavePolygon_PreservesAreaAndWinding(int axis, bool reverse)
		{
			// Arrange.
			Vector2[] outline = { new(0, 0), new(3, 0), new(3, 1), new(1, 1), new(1, 3), new(0, 3) };
			Vector3[] vertices = outline.Select(point => axis == 0 ? new Vector3(7, point.x, point.y)
				: axis == 1 ? new Vector3(point.y, 7, point.x) : new Vector3(point.x, point.y, 7)).ToArray();
			if (reverse)
				System.Array.Reverse(vertices);

			// Act.
			int[] triangles = Triangulate(vertices);

			// Assert.
			Assert.Equal(12, triangles.Length);
			float area = 0;
			for (int i = 0; i < triangles.Length; i += 3)
			{
				Vector3 a = vertices[triangles[i]];
				Vector3 b = vertices[triangles[i + 1]];
				Vector3 c = vertices[triangles[i + 2]];
				float signedArea = Vector3.Cross(b - a, c - a)[axis] / 2;
				Assert.True(reverse ? signedArea < 0 : signedArea > 0);
				area += signedArea;
				Vector3 centroid = (a + b + c) / 3;
				Assert.False(centroid[(axis + 1) % 3] > 1 && centroid[(axis + 2) % 3] > 1);
			}
			Assert.Equal(reverse ? -5f : 5f, area, 0.0001f);
		}

		/// <summary>Closing and adjacent duplicates do not prevent a complete rectangular fill.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Triangulate_ClosedRectangleWithDuplicates_ReturnsTwoTriangles()
		{
			// Arrange.
			Vector3[] vertices = { new(0, 0, 0), new(2, 0, 0), new(2, 0, 0), new(2, 2, 0), new(0, 2, 0), new(0, 0, 0) };

			// Act.
			int[] triangles = Triangulate(vertices);

			// Assert.
			Assert.Equal(6, triangles.Length);
			Assert.All(triangles, index => Assert.InRange(index, 0, vertices.Length - 1));
		}

		/// <summary>Empty and collinear polygons produce no triangles.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0)]
		[InlineData(1)]
		[InlineData(2)]
		[InlineData(4)]
		public void Triangulate_DegeneratePolygon_ReturnsEmpty(int count)
		{
			// Arrange.
			Vector3[] vertices = Enumerable.Range(0, count).Select(index => new Vector3(index, 0, 0)).ToArray();

			// Act.
			int[] triangles = Triangulate(vertices);

			// Assert.
			Assert.Empty(triangles);
		}

		/// <summary>Invokes the private managed algorithm without constructing a MonoBehaviour.</summary>
		private static int[] Triangulate(Vector3[] vertices)
		{
			System.Type triangulator = typeof(GeometryFillRenderer).GetNestedType("PolygonTriangulator", System.Reflection.BindingFlags.NonPublic)!;
			return (int[])triangulator.GetMethod("Triangulate")!.Invoke(null, new object[] { vertices })!;
		}
	}
}
