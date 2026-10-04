using System.Globalization;
using Elephant.UnityLibrary.GeoSystems.Wkts;
using UnityEngine;

namespace UnityLibraryTests.GeoSystems.WktPolygonParserTests
{
	/// <summary>WKT topology, numeric parsing, and round-trip regressions.</summary>
	public class WktRegressionTests
	{
		/// <summary>A polygon with holes remains a single polygon.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false, "POLYGON((0 0, 8 0, 8 8, 0 8, 0 0), (2 2, 2 4, 4 4, 4 2, 2 2))")]
		[InlineData(true, "MULTIPOLYGON(((0 0, 8 0, 8 8, 0 8, 0 0), (2 2, 2 4, 4 4, 4 2, 2 2)))")]
		public void ToWktString_PolygonWithHole_PreservesTopology(bool forceMulti, string expected)
		{
			// Arrange.
			List<List<List<Vector2>>> geometry = WktPolygonParser.ParseWkt(expected);

			// Act.
			string actual = WktPolygonParser.ToWktString(geometry, forceMulti);
			List<List<List<Vector2>>> roundTrip = WktPolygonParser.ParseWkt(actual);

			// Assert.
			Assert.Equal(expected, actual);
			Assert.False(WktPolygonParser.IsMultiPolygon(geometry));
			Assert.Equal(2, Assert.Single(roundTrip).Count);
		}

		/// <summary>Whitespace, numeric exponents, and current culture do not alter coordinates.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData("en-US")]
		[InlineData("de-DE")]
		[InlineData("fr-FR")]
		public void ParseWkt_DifferentCultures_UsesInvariantCoordinates(string cultureName)
		{
			// Arrange.
			CultureInfo original = CultureInfo.CurrentCulture;
			try
			{
				CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);

				// Act.
				List<List<List<Vector2>>> geometry = WktPolygonParser.ParseWkt(" polygon ((+1.5\t2.25, 1e1 -2.5e-1, .5 3, +1.5 2.25)) ");

				// Assert.
				List<Vector2> ring = Assert.Single(Assert.Single(geometry));
				Assert.Equal(new Vector2(1.5f, 2.25f), ring[0]);
				Assert.Equal(new Vector2(10f, -0.25f), ring[1]);
				Assert.Equal(new Vector2(0.5f, 3f), ring[2]);
			}
			finally
			{
				CultureInfo.CurrentCulture = original;
			}
		}

		/// <summary>Nested holes stay attached to their polygon regardless of spacing.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ParseWkt_MultiplePolygonsAndHoles_PreservesGrouping()
		{
			// Arrange.
			const string wkt = "MULTIPOLYGON(((0 0,8 0,8 8,0 0),(1 1,2 1,2 2,1 1)),\n((20 20,30 20,30 30,20 20)))";

			// Act.
			List<List<List<Vector2>>> geometry = WktPolygonParser.ParseWkt(wkt);
			List<List<List<Vector2>>> roundTrip = WktPolygonParser.ParseWkt(WktPolygonParser.ToWktString(geometry));

			// Assert.
			Assert.Equal(2, roundTrip.Count);
			Assert.Equal(2, roundTrip[0].Count);
			Assert.Single(roundTrip[1]);
			Assert.Equal(new Vector2(20, 20), roundTrip[1][0][0]);
		}

		/// <summary>Empty and malformed coordinates produce no polygon.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(null)]
		[InlineData(" polygon empty ")]
		[InlineData("MULTIPOLYGON EMPTY")]
		[InlineData("POLYGON((bad 1, 2 3, 4 5))")]
		[InlineData("POLYGON((0 0, 1 1, 2 2)")]
		public void ParseWkt_EmptyOrInvalid_ReturnsEmpty(string? wkt)
		{
			// Arrange & Act.
			List<List<List<Vector2>>> geometry = WktPolygonParser.ParseWkt(wkt);

			// Assert.
			Assert.Empty(geometry);
		}
	}
}
