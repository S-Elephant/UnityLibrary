using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using UnityEngine;

namespace Elephant.UnityLibrary.Maths
{
	/// <summary>
	/// Rijksdriehoek math library.
	/// </summary>
	public static class MathRd
	{
		#region Min and max valid coordinate values

		/// <summary>
		/// Minimum allowed valid Rd X coordinate (in meter, inclusive).
		/// </summary>
		public const int RdMinX = 0;

		/// <summary>
		/// Maximum allowed valid Rd X coordinate (in meter, inclusive).
		/// </summary>
		public const int RdMaxX = 280000;

		/// <summary>
		/// Minimum allowed valid Rd Y coordinate (in meter, inclusive).
		/// </summary>
		public const int RdMinY = 300000;

		/// <summary>
		/// Maximum allowed valid Rd Y coordinate (in meter, inclusive).
		/// </summary>
		public const int RdMaxY = 625000;

		#endregion

		#region IsValidRdCoordinate helpers

		/// <summary>
		/// Returns true if the supplied coordinates are considered valid Rijksdriehoekscoördinaten.
		/// </summary>
		public static bool IsValidRdCoordinate(decimal x, decimal y)
		{
			return x >= RdMinX && x <= RdMaxX &&
				   y >= RdMinY && y <= RdMaxY;
		}

		/// <summary>
		/// Returns true if the supplied coordinates are considered valid Rijksdriehoekscoördinaten and if both aren't null.
		/// </summary>
		public static bool IsValidRdCoordinate(decimal? x, decimal? y)
		{
			return x != null && y != null &&
				   x >= RdMinX && x <= RdMaxX &&
				   y >= RdMinY && y <= RdMaxY;
		}

		/// <summary>
		/// Returns true if the supplied coordinates are considered valid Rijksdriehoekscoördinaten.
		/// </summary>
		public static bool IsValidRdCoordinate(double x, double y)
		{
			return x >= RdMinX && x <= RdMaxX &&
				   y >= RdMinY && y <= RdMaxY;
		}

		/// <summary>
		/// Returns true if the supplied coordinates are considered valid Rijksdriehoekscoördinaten  and if both aren't null.
		/// </summary>
		public static bool IsValidRdCoordinate(double? x, double? y)
		{
			return x != null && y != null &&
				   x >= RdMinX && x <= RdMaxX &&
				   y >= RdMinY && y <= RdMaxY;
		}

		/// <summary>
		/// Returns true if the supplied coordinates are considered valid Rijksdriehoekscoördinaten.
		/// </summary>
		public static bool IsValidRdCoordinate(float x, float y)
		{
			return x >= RdMinX && x <= RdMaxX &&
				   y >= RdMinY && y <= RdMaxY;
		}

		/// <summary>
		/// Returns true if the supplied coordinates are considered valid Rijksdriehoekscoördinaten and if both aren't null.
		/// </summary>
		public static bool IsValidRdCoordinate(float? x, float? y)
		{
			return x != null && y != null &&
				   x >= RdMinX && x <= RdMaxX &&
				   y >= RdMinY && y <= RdMaxY;
		}

		#endregion

		/// <summary>
		/// Parses a string like "POINT(10500.123 350000.456)" into 10500.123f and 350000.456f.
		/// </summary>
		/// <param name="pointString">The string. Example (w/o quotes): "POINT(1001.100 550000.789)"</param>
		/// <param name="x">The parsed x value or <see cref="float.MinValue"/> if something went wrong.</param>
		/// <param name="y">The parsed y value or <see cref="float.MinValue"/> if something went wrong.</param>
		/// <returns>true if success.</returns>
		/// <remarks><para>The optional decimal separator must be a dot.</para>
		/// <para>The x and y values must be separated by whitespace or a comma.</para>
		/// <para>Negative values will result in a 0f value. Rd coordinates can never be smaller than 0.</para></remarks>
		public static bool TryParseFromPointString(string pointString, out float x, out float y)
		{
			x = y = float.MinValue;
			if (string.IsNullOrWhiteSpace(pointString))
				return false;

			string text = pointString.Trim();
			if (!text.StartsWith("POINT", System.StringComparison.OrdinalIgnoreCase))
				return false;
			string contents = text.Substring(5).Trim();
			if (contents.Length < 2 || contents[0] != '(' || contents[contents.Length - 1] != ')')
				return false;

			string[] coordinates = contents.Substring(1, contents.Length - 2)
				.Split(new[] { ' ', '\t', '\r', '\n', ',' }, System.StringSplitOptions.RemoveEmptyEntries);
			if (coordinates.Length != 2 ||
				!float.TryParse(coordinates[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float parsedX) ||
				!float.TryParse(coordinates[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float parsedY) ||
				float.IsNaN(parsedX) || float.IsInfinity(parsedX) || float.IsNaN(parsedY) || float.IsInfinity(parsedY))
				return false;

			x = System.Math.Max(0f, parsedX);
			y = System.Math.Max(0f, parsedY);
			return true;
		}

		/// <summary>
		/// Converts a single RD polygon ring into a list of floats (rd-x and rd-y).
		/// Negative coordinates are clamped to zero.
		/// </summary>
		/// <param name="polygonString">Example value: POLYGON ((12.194 500500.123, 121.888 488444.423, 2000.101 450400.400))</param>
		/// <exception cref="System.ArgumentNullException">Thrown when the input is null or blank.</exception>
		/// <exception cref="System.ArgumentException">Thrown when the input does not contain one valid polygon ring.</exception>
		public static List<(float X, float Y)> ConvertStringToPolygonRd(string polygonString)
		{
			if (string.IsNullOrWhiteSpace(polygonString))
				throw new System.ArgumentNullException(nameof(polygonString));

			List<List<List<Vector2>>> polygons = GeoSystems.Wkts.WktPolygonParser.ParseWkt(polygonString);
			if (polygons.Count != 1 || polygons[0].Count != 1 || polygons[0][0].Count < 3)
				throw new System.ArgumentException("Expected one valid polygon ring.", nameof(polygonString));

			List<(float, float)> result = new(polygons[0][0].Count);
			foreach (Vector2 coordinate in polygons[0][0])
				result.Add((System.Math.Max(0f, coordinate.x), System.Math.Max(0f, coordinate.y)));
			return result;
		}

		/// <summary>
		/// RD (=Rijksdriehoek) x coordinate of the City Amersfoort (in The Netherlands).
		/// </summary>
		[SuppressMessage("Microsoft.StyleCop.CSharp.OrderingRules", "SA1203:ConstantsShouldAppearBeforeFields", Justification = "Group related items for clarity.")]
		private const int AmersfoortRdCoordinateX = 155000;

		/// <summary>
		/// RD (=Rijksdriehoek) y coordinate of the City Amersfoort (in The Netherlands).
		/// </summary>
		private const int AmersfoortRdCoordinateY = 463000;

		/// <summary>
		/// WSG84 GPS x coordinate of the City Amersfoort (in The Netherlands).
		/// </summary>
		private const double AmersfoortWgs84CoordinateX = 52.15517d;

		/// <summary>
		/// WSG84 GPS y coordinate of the City Amersfoort (in The Netherlands).
		/// </summary>
		private const double AmersfoortWgs84CoordinateY = 5.387206d;

		/// <summary>
		/// Convert a WGS84 GPS coordinate into RD (=Rijksdriehoek) coordinates.
		/// </summary>
		/// <param name="latitudeWgs84">The WGS84 latitude coordinate.</param>
		/// <param name="longitudeWgs84">The WGS84 longitude coordinate.</param>
		public static (double RdX, double RdY) ConvertToRijksdriehoek(double latitudeWgs84, double longitudeWgs84)
		{
			double[,] rpq = new double[4, 5];
			rpq[0, 1] = 190094.945;
			rpq[1, 1] = -11832.228;
			rpq[2, 1] = -114.221;
			rpq[0, 3] = -32.391;
			rpq[1, 0] = -0.705;
			rpq[3, 1] = -2.340;
			rpq[0, 2] = -0.008;
			rpq[1, 3] = -0.608;
			rpq[2, 3] = 0.148;

			double[,] spq = new double[4, 5];
			spq[0, 1] = 0.433;
			spq[0, 2] = 3638.893;
			spq[0, 4] = 0.092;
			spq[1, 0] = 309056.544;
			spq[2, 0] = 73.077;
			spq[1, 2] = -157.984;
			spq[3, 0] = 59.788;
			spq[2, 2] = -6.439;
			spq[1, 1] = -0.032;
			spq[1, 4] = -0.054;

			double dLatitude = (0.36 * (latitudeWgs84 - AmersfoortWgs84CoordinateX));
			double dLongitude = (0.36 * (longitudeWgs84 - AmersfoortWgs84CoordinateY));
			double latitudeCalculation = 0;
			double longitudeCalculation = 0;

			for (int p = 0; p < 4; p++)
			{
				for (int q = 0; q < 5; q++)
				{
					latitudeCalculation += rpq[p, q] * System.Math.Pow(dLatitude, p) * System.Math.Pow(dLongitude, q);
					longitudeCalculation += spq[p, q] * System.Math.Pow(dLatitude, p) * System.Math.Pow(dLongitude, q);
				}
			}

			double rdX = AmersfoortRdCoordinateX + latitudeCalculation;
			double rdY = AmersfoortRdCoordinateY + longitudeCalculation;

			return (rdX, rdY);
		}

		/// <summary>
		/// Convert a WGS84 GPS coordinate into RD (=Rijksdriehoek) coordinates.
		/// </summary>
		/// <param name="latitudeWgs84">The WGS84 latitude coordinate.</param>
		/// <param name="longitudeWgs84">The WGS84 longitude coordinate.</param>
		public static (float RdX, float RdY) ConvertToRijksdriehoek(float latitudeWgs84, float longitudeWgs84)
		{
			double[,] rpq = new double[4, 5];
			rpq[0, 1] = 190094.945d;
			rpq[1, 1] = -11832.228d;
			rpq[2, 1] = -114.221d;
			rpq[0, 3] = -32.391d;
			rpq[1, 0] = -0.705d;
			rpq[3, 1] = -2.340d;
			rpq[0, 2] = -0.008d;
			rpq[1, 3] = -0.608d;
			rpq[2, 3] = 0.148d;

			double[,] spq = new double[4, 5];
			spq[0, 1] = 0.433d;
			spq[0, 2] = 3638.893d;
			spq[0, 4] = 0.092d;
			spq[1, 0] = 309056.544d;
			spq[2, 0] = 73.077d;
			spq[1, 2] = -157.984d;
			spq[3, 0] = 59.788d;
			spq[2, 2] = -6.439d;
			spq[1, 1] = -0.032d;
			spq[1, 4] = -0.054d;

			double dLatitude = (0.36d * (latitudeWgs84 - AmersfoortWgs84CoordinateX));
			double dLongitude = (0.36d * (longitudeWgs84 - AmersfoortWgs84CoordinateY));
			double latitudeCalculation = 0d;
			double longitudeCalculation = 0d;

			for (int p = 0; p < 4; p++)
			{
				for (int q = 0; q < 5; q++)
				{
					latitudeCalculation += rpq[p, q] * System.Math.Pow(dLatitude, p) * System.Math.Pow(dLongitude, q);
					longitudeCalculation += spq[p, q] * System.Math.Pow(dLatitude, p) * System.Math.Pow(dLongitude, q);
				}
			}

			double rdX = AmersfoortRdCoordinateX + latitudeCalculation;
			double rdY = AmersfoortRdCoordinateY + longitudeCalculation;

			return ((float)rdX, (float)rdY);
		}

		/// <summary>
		/// Convert a RD (=Rijksdriehoek) coordinates into a WGS84 GPS coordinate.
		/// </summary>
		/// <param name="x">RD x coordinate.</param>
		/// <param name="y">RD y coordinate.</param>
		public static (double Latitude, double Longitude) ConvertToLatitudeLongitude(double x, double y)
		{
			double deltaX = (x - AmersfoortRdCoordinateX) * System.Math.Pow(10, -5);
			double deltaY = (y - AmersfoortRdCoordinateY) * System.Math.Pow(10, -5);

			// All lines of latitude above the Equator are indicated with the letter 'N'.
			double sumN =
				3235.65389d * deltaY +
				-32.58297d * System.Math.Pow(deltaX, 2) +
				-0.2475d * System.Math.Pow(deltaY, 2) +
				-0.84978d * System.Math.Pow(deltaX, 2) * deltaY +
				-0.0655d * System.Math.Pow(deltaY, 3) +
				-0.01709d * System.Math.Pow(deltaX, 2) * System.Math.Pow(deltaY, 2) +
				-0.00738d * deltaX +
				0.0053d * System.Math.Pow(deltaX, 4) +
				-0.00039d * System.Math.Pow(deltaX, 2) * System.Math.Pow(deltaY, 3) +
				0.00033d * System.Math.Pow(deltaX, 4) * deltaY +
				-0.00012d * deltaX * deltaY;

			// All lines of longitude east of the Prime Meridian are indicated with the letter 'E' to denote east of the Prime Meridian.
			double sumE =
				5260.52916d * deltaX +
				105.94684d * deltaX * deltaY +
				2.45656d * deltaX * System.Math.Pow(deltaY, 2) +
				-0.81885d * System.Math.Pow(deltaX, 3) +
				0.05594d * deltaX * System.Math.Pow(deltaY, 3) +
				-0.05607d * System.Math.Pow(deltaX, 3) * deltaY +
				0.01199d * deltaY +
				-0.00256d * System.Math.Pow(deltaX, 3) * System.Math.Pow(deltaY, 2) +
				0.00128d * deltaX * System.Math.Pow(deltaY, 4) +
				0.00022d * System.Math.Pow(deltaY, 2) +
				-0.00022d * System.Math.Pow(deltaX, 2) +
				0.00026d * System.Math.Pow(deltaX, 5);

			double latitude = AmersfoortWgs84CoordinateX + (sumN / 3600d);
			double longitude = AmersfoortWgs84CoordinateY + (sumE / 3600d);

			return (latitude, longitude);
		}

		/// <summary>
		/// Convert a RD (=Rijksdriehoek) coordinates into a WGS84 GPS coordinate.
		/// </summary>
		/// <param name="x">RD x coordinate.</param>
		/// <param name="y">RD y coordinate.</param>
		/// <param name="allowInvalidCoordinate">If true, invalid coordinates will not show an error.</param>
		public static (float Latitude, float Longitude) ConvertToLatitudeLongitude(float x, float y, bool allowInvalidCoordinate = false)
		{
			double deltaX = (x - AmersfoortRdCoordinateX) * System.Math.Pow(10, -5);
			double deltaY = (y - AmersfoortRdCoordinateY) * System.Math.Pow(10, -5);

			// All lines of latitude above the Equator are indicated with the letter 'N'.
			double sumN =
				3235.65389d * deltaY +
				-32.58297d * System.Math.Pow(deltaX, 2) +
				-0.2475d * System.Math.Pow(deltaY, 2) +
				-0.84978d * System.Math.Pow(deltaX, 2) * deltaY +
				-0.0655d * System.Math.Pow(deltaY, 3) +
				-0.01709d * System.Math.Pow(deltaX, 2) * System.Math.Pow(deltaY, 2) +
				-0.00738d * deltaX +
				0.0053d * System.Math.Pow(deltaX, 4) +
				-0.00039d * System.Math.Pow(deltaX, 2) * System.Math.Pow(deltaY, 3) +
				0.00033d * System.Math.Pow(deltaX, 4) * deltaY +
				-0.00012d * deltaX * deltaY;

			// All lines of longitude east of the Prime Meridian are indicated with the letter 'E' to denote east of the Prime Meridian.
			double sumE =
				5260.52916d * deltaX +
				105.94684d * deltaX * deltaY +
				2.45656d * deltaX * System.Math.Pow(deltaY, 2) +
				-0.81885d * System.Math.Pow(deltaX, 3) +
				0.05594d * deltaX * System.Math.Pow(deltaY, 3) +
				-0.05607d * System.Math.Pow(deltaX, 3) * deltaY +
				0.01199d * deltaY +
				-0.00256d * System.Math.Pow(deltaX, 3) * System.Math.Pow(deltaY, 2) +
				0.00128d * deltaX * System.Math.Pow(deltaY, 4) +
				0.00022d * System.Math.Pow(deltaY, 2) +
				-0.00022d * System.Math.Pow(deltaX, 2) +
				0.00026d * System.Math.Pow(deltaX, 5);

			double latitude = AmersfoortWgs84CoordinateX + (sumN / 3600d);
			double longitude = AmersfoortWgs84CoordinateY + (sumE / 3600d);

			if (!allowInvalidCoordinate && (!IsValidLatitude(latitude) || !IsValidLongitude(longitude)))
			{
				Debug.LogError($"Got invalid GPS coordinate. RDS: {x},{y}, GPS: {latitude},{longitude}");
			}

			return ((float)latitude, (float)longitude);
		}

		/// <summary>
		/// Convert a RD (=Rijksdriehoek) coordinate into a WGS84 GPS coordinate.
		/// </summary>
		/// <param name="rds">RDS coordinates.</param>
		public static Vector2 ConvertToLatitudeLongitude(Vector2 rds)
		{
			(float Latitude, float Longitude) result = ConvertToLatitudeLongitude(rds.x, rds.y);
			return new Vector2(result.Latitude, result.Longitude);
		}

		/// <summary>
		/// Convert a GPS coordinate into a RD (=Rijksdriehoek) coordinate.
		/// </summary>
		/// <param name="gps">GPS coordinates.</param>
		public static Vector2 ConvertToRds(Vector2 gps)
		{
			(float X, float Y) result = ConvertToRijksdriehoek(gps.x, gps.y);
			return new Vector2(result.X, result.Y);
		}

		/// <summary>
		/// Returns true if <paramref name="gpsCoordinate"/> is a valid GPS coordinate.
		/// </summary>
		public static bool IsValidLatitude(Vector2 gpsCoordinate)
		{
			return IsValidLatitude(gpsCoordinate.x) && IsValidLongitude(gpsCoordinate.y);
		}

		/// <summary>
		/// Returns true if <paramref name="latitude"/> is a valid GPS latitude.
		/// </summary>
		public static bool IsValidLatitude(float latitude)
		{
			return latitude >= (-90f - float.Epsilon) && latitude <= (90f + float.Epsilon);
		}

		/// <summary>
		/// Returns true if <paramref name="longitude"/> is a valid GPS longitude.
		/// </summary>
		public static bool IsValidLongitude(float longitude)
		{
			return longitude >= (-180f - float.Epsilon) && longitude <= (180f + float.Epsilon);
		}

		/// <summary>
		/// Returns true if <paramref name="latitude"/> is a valid GPS latitude.
		/// </summary>
		public static bool IsValidLatitude(double latitude)
		{
			return latitude >= -90 && latitude <= 90;
		}

		/// <summary>
		/// Returns true if <paramref name="longitude"/> is a valid GPS longitude.
		/// </summary>
		public static bool IsValidLongitude(double longitude)
		{
			return longitude >= -180 && longitude <= 180;
		}
	}
}