using Elephant.GeoSystems.Converters;
using Elephant.UnityLibrary.Maths;

namespace UnityLibraryTests.GeoSystems
{
	/// <summary>Coordinate parsing and inverse projection regressions.</summary>
	public class CoordinateConversionTests
	{
		/// <summary>Decimal projection agrees with the double implementation across hemispheres.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0, 0, 0)]
		[InlineData(1, 0, 0)]
		[InlineData(1, 1, 1)]
		[InlineData(10, 500, 300)]
		[InlineData(10, 500, 700)]
		[InlineData(20, 0, 0)]
		[InlineData(20, 1048575, 1048575)]
		public void OsmTileToGpsAsDecimal_ValidTile_MatchesDouble(int zoom, int tileX, int tileY)
		{
			// Arrange.
			(double Latitude, double Longitude) expected = ConverterUtils.OsmTileToGps(zoom, tileX, tileY);

			// Act.
			(decimal Latitude, decimal Longitude) actual = ConverterUtils.OsmTileToGpsAsDecimal(zoom, tileX, tileY);

			// Assert.
			Assert.InRange(Math.Abs((double)actual.Latitude - expected.Latitude), 0d, 1e-10);
			Assert.InRange(Math.Abs((double)actual.Longitude - expected.Longitude), 0d, 1e-10);
		}

		/// <summary>The single world tile is centered on the equator and prime meridian.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void OsmTileToGpsAsDecimal_WorldTile_ReturnsOrigin()
		{
			// Arrange & Act.
			(decimal Latitude, decimal Longitude) actual = ConverterUtils.OsmTileToGpsAsDecimal(0, 0, 0);

			// Assert.
			Assert.InRange(Math.Abs(actual.Latitude), 0m, 0.000000000000000000000001m);
			Assert.Equal(0m, actual.Longitude);
		}

		/// <summary>Point parsing handles separators and retains the documented negative clamp.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData("POINT(100.25 500000.5)", 100.25f, 500000.5f)]
		[InlineData(" point ( 100.25,\t500000.5 ) ", 100.25f, 500000.5f)]
		[InlineData("POINT(-1 5e5)", 0f, 500000f)]
		public void TryParseFromPointString_ValidPoint_ReturnsCoordinates(string value, float expectedX, float expectedY)
		{
			// Arrange & Act.
			bool parsed = MathRd.TryParseFromPointString(value, out float x, out float y);

			// Assert.
			Assert.True(parsed);
			Assert.Equal(expectedX, x);
			Assert.Equal(expectedY, y);
		}

		/// <summary>Invalid coordinates report failure and reset both outputs.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("POINT(wrong 500000)")]
		[InlineData("POINT(1 NaN)")]
		[InlineData("POINT(1 Infinity)")]
		[InlineData("POINT(1 2 3)")]
		[InlineData("POINT(1 2) trailing")]
		[InlineData("LINESTRING(1 2)")]
		public void TryParseFromPointString_InvalidPoint_ReturnsFailure(string? value)
		{
			// Arrange & Act.
			bool parsed = MathRd.TryParseFromPointString(value!, out float x, out float y);

			// Assert.
			Assert.False(parsed);
			Assert.Equal(float.MinValue, x);
			Assert.Equal(float.MinValue, y);
		}

		/// <summary>Polygon parsing accepts standard comma and whitespace variations.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ConvertStringToPolygonRd_CompactPolygon_ReturnsCoordinates()
		{
			// Arrange.
			const string Wkt = "POLYGON((1 300000,2 300001,3 300000,1 300000))";

			// Act.
			List<(float X, float Y)> result = MathRd.ConvertStringToPolygonRd(Wkt);

			// Assert.
			Assert.Equal(new[] { (1f, 300000f), (2f, 300001f), (3f, 300000f), (1f, 300000f) }, result);
		}

		/// <summary>Invalid polygon values cannot silently become zero coordinates.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ConvertStringToPolygonRd_InvalidNumber_Throws()
		{
			// Arrange.
			const string Wkt = "POLYGON((bad 300000,2 300001,3 300000))";

			// Act & Assert.
			Assert.Throws<ArgumentException>(() => MathRd.ConvertStringToPolygonRd(Wkt));
		}
	}
}
