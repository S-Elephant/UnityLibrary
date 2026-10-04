using Elephant.UnityLibrary.GeoSystems.Validators;

namespace UnityLibraryTests.GeoSystems
{
	/// <summary>Coordinate validation across numeric overloads.</summary>
	public class CoordinateValidatorTests
	{
		/// <summary>GPS coordinates include endpoints and reject each out-of-range axis.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0, 0, true)]
		[InlineData(-90, -180, true)]
		[InlineData(-90, 180, true)]
		[InlineData(90, -180, true)]
		[InlineData(90, 180, true)]
		[InlineData(-90.01, 0, false)]
		[InlineData(90.01, 0, false)]
		[InlineData(0, -180.01, false)]
		[InlineData(0, 180.01, false)]
		public void GpsIsValid_FiniteCoordinates_RespectsBounds(double latitude, double longitude, bool expected)
		{
			// Arrange & Act.
			bool[] results =
			{
				GpsValidator.IsValid((float)latitude, (float)longitude),
				GpsValidator.IsValid(latitude, longitude),
				GpsValidator.IsValid((decimal)latitude, (decimal)longitude),
				GpsValidator.IsValid((float?)latitude, (float?)longitude),
				GpsValidator.IsValid((double?)latitude, (double?)longitude),
				GpsValidator.IsValid((decimal?)latitude, (decimal?)longitude),
			};

			// Assert.
			Assert.All(results, result => Assert.Equal(expected, result));
		}

		/// <summary>RD coordinates include endpoints and reject each out-of-range axis.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(150000, 450000, true)]
		[InlineData(0, 300000, true)]
		[InlineData(0, 625000, true)]
		[InlineData(280000, 300000, true)]
		[InlineData(280000, 625000, true)]
		[InlineData(-0.5, 450000, false)]
		[InlineData(280000.5, 450000, false)]
		[InlineData(150000, 299999.5, false)]
		[InlineData(150000, 625000.5, false)]
		public void RdIsValid_FiniteCoordinates_RespectsBounds(double x, double y, bool expected)
		{
			// Arrange & Act.
			bool[] results =
			{
				RdValidator.IsValid((float)x, (float)y),
				RdValidator.IsValid(x, y),
				RdValidator.IsValid((decimal)x, (decimal)y),
				RdValidator.IsValid((float?)x, (float?)y),
				RdValidator.IsValid((double?)x, (double?)y),
				RdValidator.IsValid((decimal?)x, (decimal?)y),
			};

			// Assert.
			Assert.All(results, result => Assert.Equal(expected, result));
		}

		/// <summary>Either missing coordinate invalidates nullable numeric overloads.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(true, false)]
		[InlineData(false, true)]
		[InlineData(true, true)]
		public void IsValid_MissingCoordinate_ReturnsFalse(bool missingFirst, bool missingSecond)
		{
			// Arrange.
			double? first = missingFirst ? null : 0d;
			double? gpsSecond = missingSecond ? null : 0d;
			double? rdSecond = missingSecond ? null : 450000d;

			// Act.
			bool[] results =
			{
				GpsValidator.IsValid((float?)first, (float?)gpsSecond),
				GpsValidator.IsValid(first, gpsSecond),
				GpsValidator.IsValid((decimal?)first, (decimal?)gpsSecond),
				RdValidator.IsValid((float?)first, (float?)rdSecond),
				RdValidator.IsValid(first, rdSecond),
				RdValidator.IsValid((decimal?)first, (decimal?)rdSecond),
			};

			// Assert.
			Assert.All(results, result => Assert.False(result));
		}

		/// <summary>Nonfinite values on either axis are invalid for floating-point overloads.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(double.NaN)]
		[InlineData(double.NegativeInfinity)]
		[InlineData(double.PositiveInfinity)]
		public void IsValid_NonfiniteCoordinate_ReturnsFalse(double invalid)
		{
			// Arrange & Act.
			bool[] results =
			{
				GpsValidator.IsValid(invalid, 0d),
				GpsValidator.IsValid(0d, invalid),
				GpsValidator.IsValid((float)invalid, 0f),
				GpsValidator.IsValid(0f, (float)invalid),
				GpsValidator.IsValid((double?)invalid, 0d),
				GpsValidator.IsValid(0d, (double?)invalid),
				GpsValidator.IsValid((float?)invalid, 0f),
				GpsValidator.IsValid(0f, (float?)invalid),
				RdValidator.IsValid(invalid, 450000d),
				RdValidator.IsValid(150000d, invalid),
				RdValidator.IsValid((float)invalid, 450000f),
				RdValidator.IsValid(150000f, (float)invalid),
				RdValidator.IsValid((double?)invalid, 450000d),
				RdValidator.IsValid(150000d, (double?)invalid),
				RdValidator.IsValid((float?)invalid, 450000f),
				RdValidator.IsValid(150000f, (float?)invalid),
			};

			// Assert.
			Assert.All(results, result => Assert.False(result));
		}
	}
}
