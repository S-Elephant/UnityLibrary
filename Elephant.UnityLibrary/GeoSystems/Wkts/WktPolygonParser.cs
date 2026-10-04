#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Elephant.UnityLibrary.GeoSystems.Wkts
{
	/// <summary>
	/// WKT (=Well Known Text) parser for Unity that supports multi-polygons and those with holes.
	/// The first ring is the exterior boundary. Subsequent rings are holes.
	/// For more info see: https://en.wikipedia.org/wiki/Well-known_text_representation_of_geometry
	/// </summary>
	public static class WktPolygonParser
	{
		/// <summary>WKT keyword for a polygon.</summary>
		private const string PolygonKey = "POLYGON";

		/// <summary>WKT keyword for multiple polygons.</summary>
		private const string MultiPolygonKey = "MULTIPOLYGON";

#pragma warning disable SA1600 // Elements should be documented.
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member.
		public const string EmptyPoint = "POINT EMPTY";
		public const string EmptyLineString = "LINESTRING EMPTY";
		public const string EmptyMultiPoint = "MULTIPOINT EMPTY";
		public const string EmptyPolygon = "POLYGON EMPTY";
		public const string EmptyMultiLineString = "MULTILINESTRING EMPTY";
		public const string EmptyMultiPolygon = "MULTIPOLYGON EMPTY";
		public const string EmptyGeometryCollection = "GEOMETRYCOLLECTION EMPTY";
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member.
#pragma warning restore SA1600 // Elements should be documented.

		/// <summary>
		/// Parse a WKT string representing either a POLYGON or a MULTIPOLYGON.
		/// More info here: https://en.wikipedia.org/wiki/Well-known_text_representation_of_geometry.
		/// </summary>
		/// <param name="wkt">WKT string to be parsed.</param>
		/// <returns>List of polygons. Each polygon contains an exterior ring followed by zero or more hole rings. Each ring contains its vertices.</returns>
		public static List<List<List<Vector2>>> ParseWkt(string? wkt)
		{
			List<List<List<Vector2>>> multiPolygon = new();
			if (wkt == null || string.IsNullOrWhiteSpace(wkt))
				return multiPolygon;

			foreach (string polygonWkt in SplitMultiPolygonIntoPolygons(wkt.Trim()))
			{
				List<List<Vector2>>? polygon = ParsePolygon(polygonWkt);
				if (polygon != null)
					multiPolygon.Add(polygon);
			}
			return multiPolygon;
		}

		/// <summary>
		/// Splits a multi-polygon string into polygon strings.
		/// </summary>
		/// <param name="wktString">Valid MULTIPOLYGON or POLYGON WKT string.</param>
		public static List<string> SplitMultiPolygonIntoPolygons(string wktString)
		{
			List<string> polygons = new();
			string wkt = wktString.Trim();
			if (wkt.StartsWith(MultiPolygonKey, StringComparison.OrdinalIgnoreCase))
			{
				string content = wkt.Substring(MultiPolygonKey.Length).Trim();
				foreach (string polygon in SplitGroups(content))
					polygons.Add(PolygonKey + polygon);
			}
			else if (wkt.StartsWith(PolygonKey, StringComparison.OrdinalIgnoreCase))
			{
				polygons.Add(wkt);
			}
			return polygons;
		}

		/// <summary>
		/// Splits the immediate parenthesized groups inside one outer pair.
		/// </summary>
		private static List<string> SplitGroups(string content)
		{
			List<string> groups = new();
			if (content.Length < 2 || content[0] != '(' || content[content.Length - 1] != ')')
				return groups;

			int depth = 0;
			int start = -1;
			for (int i = 1; i < content.Length - 1; i++)
			{
				if (content[i] == '(')
				{
					if (depth++ == 0)
						start = i;
				}
				else if (content[i] == ')')
				{
					if (--depth < 0)
						return new List<string>();
					if (depth == 0)
						groups.Add(content.Substring(start, i - start + 1));
				}
				else if (depth == 0 && content[i] != ',' && !char.IsWhiteSpace(content[i]))
				{
					return new List<string>();
				}
			}
			return depth == 0 ? groups : new List<string>();
		}

		/// <summary>
		/// Parses a POLYGON WKT string into its exterior and interior rings.
		/// </summary>
		/// <param name="wkt">The POLYGON WKT string to be parsed.</param>
		/// <returns>A list representing a polygon, consisting of an exterior ring and zero or more interior rings. Returns null if there are no valid rings.</returns>
		private static List<List<Vector2>>? ParsePolygon(string wkt)
		{
			List<List<Vector2>> rings = new();
			string content = wkt.Substring(PolygonKey.Length).Trim();
			foreach (string ringContent in SplitGroups(content))
			{
				List<Vector2>? ring = ParseRing(ringContent);
				if (ring == null)
					return null;
				rings.Add(ring);
			}
			return rings.Count > 0 ? rings : null;
		}

		/// <summary>
		/// Parses a ring (either exterior or interior) string into its vertices.
		/// </summary>
		/// <param name="ringStr">The ring string to be parsed. Valid example value: "(30 20, 45 40, 10 40, 30 20)"</param>
		/// <returns>List of <see cref="Vector2"/>, representing the vertices of the ring. Returns null if there are no rings.</returns>
		/// <remarks>The first and the last coordinate should be the same for a polygon to be considered a valid WKT polygon.</remarks>
		private static List<Vector2>? ParseRing(string ringStr)
		{
			List<Vector2> ring = new();
			string content = ringStr.Substring(1, ringStr.Length - 2);
			foreach (string coordinate in content.Split(','))
			{
				string[] ordinates = coordinate.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
				if (ordinates.Length != 2 ||
					!float.TryParse(ordinates[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) ||
					!float.TryParse(ordinates[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y) ||
					float.IsNaN(x) || float.IsInfinity(x) || float.IsNaN(y) || float.IsInfinity(y))
					return null;

				ring.Add(new Vector2(x, y));
			}
			return ring.Count > 0 ? ring : null;
		}

		/// <summary>
		/// Returns true if the <paramref name="geometry"/> is truly a multi-polygon (instead of a regular polygon).
		/// </summary>
		public static bool IsMultiPolygon(List<List<List<Vector2>>> geometry)
		{
			return geometry.Count > 1;
		}

		/// <summary>
		/// Convert geometry into a POLYGON or MULTIPOLYGON WKT string.
		/// More info here: https://en.wikipedia.org/wiki/Well-known_text_representation_of_geometry.
		/// </summary>
		/// <param name="geometry">Polygon or multi-polygon to be converted into a WKT string.</param>
		/// <param name="forceAsMultiPolygon">If true, the string will always be a MULTIPOLYGON string.</param>
		/// <param name="defaultValue">Default value to return if <paramref name="geometry"/> is empty.</param>
		/// <returns>
		/// WKT string without a space between "MULTIPOLYGON" or "POLYGON" and the first '(' character.
		/// Returns <paramref name="defaultValue"/> if the geometry is empty, has any polygon w/o rings or has any ring with less than 3 points.
		/// </returns>
		public static string ToWktString(List<List<List<Vector2>>> geometry, bool forceAsMultiPolygon = false, string defaultValue = EmptyMultiPolygon)
		{
			if (!geometry.Any() || geometry.Any(polygon => !polygon.Any() || polygon.Any(ring => ring.Count < 3)))
				return defaultValue;

			bool isMultiPolygon = forceAsMultiPolygon || IsMultiPolygon(geometry);
			StringBuilder sb = new();
			sb.Append(isMultiPolygon ? "MULTIPOLYGON(" : "POLYGON");
			for (int i = 0; i < geometry.Count; i++)
			{
				if (i > 0)
					sb.Append(", ");
				sb.Append('(');
				for (int j = 0; j < geometry[i].Count; j++)
				{
					if (j > 0)
						sb.Append(", ");
					sb.Append('(');
					List<Vector2> ring = geometry[i][j];
					for (int k = 0; k < ring.Count; k++)
					{
						if (k > 0)
							sb.Append(", ");
						sb.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", ring[k].x, ring[k].y);
					}
					if (!ring[0].Equals(ring[ring.Count - 1]))
						sb.AppendFormat(CultureInfo.InvariantCulture, ", {0} {1}", ring[0].x, ring[0].y);
					sb.Append(')');
				}
				sb.Append(')');
			}
			if (isMultiPolygon)
				sb.Append(')');
			return sb.ToString();
		}

		/// <summary>
		/// Removes invalid characters and applies some other sanitizations to the <paramref name="wktString"/> and return it.
		/// </summary>
		public static string SanitizeWktString(string wktString)
		{
			return wktString.Replace("),(", "), (").Replace("\r", " ").Replace("\n", " ").Trim();
		}
	}
}
