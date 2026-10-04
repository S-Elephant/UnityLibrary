#nullable enable

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using Elephant.UnityLibrary.Extensions;
using Elephant.UnityLibrary.GeoSystems.Interfaces;
using Elephant.UnityLibrary.GeoSystems.Wkts;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Elephant.UnityLibrary.GeoSystems
{
	/// <summary>
	/// Note that duplicate vertices are not allowed because they would create a self-intersecting boundary.
	/// </summary>
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	[System.Serializable]
	public class Polygon : Surface, IPolygonal, System.IDisposable
	{
		/// <inheritdoc/>
		public override GeometryType GeometryType => GeometryType.Polygon;

		/// <summary>
		/// Is used for the DebuggerDisplay only.
		/// </summary>
		public string DebuggerDisplay => $"ExteriorRing: {ExteriorRing.DebuggerDisplay}  InteriorRings: {string.Join(", ", InteriorRings.Select(InteriorRing => InteriorRing.DebuggerDisplay))}";

		/// <summary>
		/// Can be only 1 ring.
		/// </summary>
		public Ring ExteriorRing
		{
			get => _exteriorRing;
			set
			{
				if (value == null)
					throw new System.ArgumentNullException(nameof(value));
				_exteriorRing.RemoveParent(this);
				_exteriorRing = value;
				_exteriorRing.AddParent(this);
				MarkAsDirty();
			}
		}

		/// <summary>
		/// Exterior boundary linked to this polygon for cache invalidation.
		/// </summary>
		private Ring _exteriorRing = new();

		/// <summary>
		/// Interior rings currently linked to this polygon.
		/// </summary>
		private readonly List<Geometry> _attachedInteriorRings = new();

		/// <summary>
		/// A.k.a. holes. Can be 0 or more rings.
		/// </summary>
		private readonly ObservableCollection<Ring> _interiorRings = new();

		/// <summary>
		/// A.k.a. holes. Can be 0 or more rings.
		/// </summary>
		public ObservableCollection<Ring> InteriorRings => _interiorRings;

		/// <summary>
		/// Returns true if this <see cref="Polygon"/> is empty.
		/// It's considered empty if it has an empty exterior ring.
		/// </summary>
		public bool IsEmpty => ExteriorRing.IsEmpty;

		/// <summary>
		/// Constructor.
		/// </summary>
		public Polygon()
		{
			_interiorRings.CollectionChanged += InteriorRingsOnCollectionChanged;
			_exteriorRing.AddParent(this);
			SynchronizeChildParents(InteriorRings, _attachedInteriorRings);
		}

		/// <summary>
		/// Constructor with initializers.
		/// </summary>
		public Polygon(Ring exteriorRing, List<Ring> interiorRings)
		{
			ExteriorRing = exteriorRing;

			_interiorRings = new(interiorRings);
			_interiorRings.CollectionChanged += InteriorRingsOnCollectionChanged;
			_exteriorRing.AddParent(this);
			SynchronizeChildParents(InteriorRings, _attachedInteriorRings);
		}

		/// <summary>Refreshes parent links when interior rings change.</summary>
		private void InteriorRingsOnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			UpdateChildParents(InteriorRings, _attachedInteriorRings, e);
		}

		/// <summary>
		/// Returns true if all rings are valid using <see cref="Ring.IsValid"/>.
		/// </summary>
		public bool IsValid()
		{
			// Check if the exterior ring is valid:
			// It must be closed and contain at least 3 lines to form a polygon.
			if (!ExteriorRing.IsClosed() || ExteriorRing.Lines.Count < 3)
			{
				return false;
			}

			// Check each interior ring.
			foreach (Ring interiorRing in InteriorRings)
			{
				// Each interior ring must also be closed and contain at least 3 lines.
				if (!interiorRing.IsClosed() || interiorRing.Lines.Count < 3)
					return false;

				// Ideally, check for self-intersection in each interior ring.
				// Not implemented due to complexity.
			}

			// If all checks pass, the polygon is considered valid.
			return true;
		}

		/// <inheritdoc/>
		protected override Vector2 CalculateCenter()
		{
			List<GeometryVertex> allVertices = AllVertices();

			if (allVertices.None())
				return Vector2.zero;

			float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;

			foreach (GeometryVertex vertex in allVertices)
			{
				if (vertex.Position.x < minX)
					minX = vertex.Position.x;
				if (vertex.Position.x > maxX)
					maxX = vertex.Position.x;
				if (vertex.Position.y < minY)
					minY = vertex.Position.y;
				if (vertex.Position.y > maxY)
					maxY = vertex.Position.y;
			}

			return new Vector2((maxX + minX) / 2f, (maxY + minY) / 2f);
		}

		/// <inheritdoc/>
		public override void RotateAroundPivotUsingRad(float clockwiseAngleInRadians, Vector2 pivot)
		{
			ExteriorRing.RotateAroundPivotUsingRad(clockwiseAngleInRadians, pivot);
			foreach (Ring interiorRing in InteriorRings)
				interiorRing.RotateAroundPivotUsingRad(clockwiseAngleInRadians, pivot);
		}

		/// <inheritdoc/>
		protected override Vector2 CalculateCentroid()
		{
			Vector2 exteriorCentroid = CalculateRingCentroid(ExteriorRing, out double totalArea);
			double weightedX = exteriorCentroid.x * totalArea;
			double weightedY = exteriorCentroid.y * totalArea;
			foreach (Ring ring in InteriorRings)
			{
				Vector2 centroid = CalculateRingCentroid(ring, out double area);
				weightedX -= centroid.x * area;
				weightedY -= centroid.y * area;
				totalArea -= area;
			}
			return totalArea == 0 ? Vector2.zero : new Vector2((float)(weightedX / totalArea), (float)(weightedY / totalArea));
		}

		/// <summary>
		/// Calculates a ring's centroid and unsigned area relative to a nearby origin.
		/// </summary>
		private static Vector2 CalculateRingCentroid(Ring ring, out double area)
		{
			area = 0;
			if (ring.Lines.Count < 3)
				return Vector2.zero;

			Vector2 origin = ring.Lines[0].Start.Position;
			double crossSum = 0, xSum = 0, ySum = 0;
			foreach (GeometryLine line in ring.Lines)
			{
				double x1 = (double)line.Start.Position.x - origin.x;
				double y1 = (double)line.Start.Position.y - origin.y;
				double x2 = (double)line.End.Position.x - origin.x;
				double y2 = (double)line.End.Position.y - origin.y;
				double cross = x1 * y2 - x2 * y1;
				crossSum += cross;
				xSum += (x1 + x2) * cross;
				ySum += (y1 + y2) * cross;
			}
			area = System.Math.Abs(crossSum) * 0.5;
			return crossSum == 0 ? Vector2.zero : new Vector2((float)(origin.x + xSum / (3 * crossSum)), (float)(origin.y + ySum / (3 * crossSum)));
		}

		/// <summary>
		/// Assign a new <see cref="ExteriorRing"/>.
		/// </summary>
		public void SetExteriorRing(Ring ring)
		{
			ExteriorRing = ring;
			MarkAsDirty();
		}

		/// <inheritdoc/>
		protected override float CalculateSurfaceArea()
		{
			// Calculate the area of the exterior ring
			float area = CalculateRingArea(ExteriorRing);

			// Subtract the area of each interior ring
			foreach (Ring interiorRing in InteriorRings)
				area -= CalculateRingArea(interiorRing);

			return System.Math.Abs(area);
		}

		/// <summary>
		/// Calculates the signed area of a ring.
		/// </summary>
		/// <param name="ring">Ring for which to calculate the area.</param>
		/// <returns>Unsigned area of the ring.</returns>
		private float CalculateRingArea(Ring ring)
		{
			CalculateRingCentroid(ring, out double area);
			return (float)area;
		}

		/// <inheritdoc/>
		public override void Recalculate()
		{
			ExteriorRing.Recalculate();
			foreach (Ring interiorRing in InteriorRings)
				interiorRing.Recalculate();

			base.Recalculate();
		}

		/// <summary>
		/// Draw this polygon using gizmos.
		/// </summary>
		/// <param name="position">The center position where the center of this polygon will be rendered.</param>
		public void DrawGizmosOnPosition(Vector2 position)
		{
			Vector2 centerOffset = position - Center; // Calculate offset to move polygon's center to the specified position
			DrawGizmos(centerOffset);
		}

		/// <summary>
		/// Draw this polygon using gizmos.
		/// </summary>
		/// <param name="offset">Render offset to apply onto every vertex of this polygon.</param>
		/// <param name="exteriorRingColor">Optional color to use for drawing the exterior ring of the polygon. If null, a default color is used.</param>
		/// <param name="interiorRingColor">Optional color to use for drawing the interior rings (holes) of the polygon. If null, a default color is used.</param>
		/// <param name="aabbColor">Optional color to use for drawing the axis-aligned bounding box of the polygon. If null, a default color is used.</param>
		/// <param name="centerColor">Optional color to use for marking the center of the polygon. If null, a default color is used.</param>
		/// <param name="centroidColor">Optional color to use for marking the centroid of the polygon. If null, a default color is used.</param>
		/// <remarks>
		/// This method uses Unity's Gizmos to visually debug the polygon by drawing its exterior and interior rings,
		/// axis-aligned bounding box, center, and centroid with the specified colors. This is useful for visual debugging in the Unity Editor.
		/// </remarks>
		public void DrawGizmos(Vector2 offset, Color? exteriorRingColor = null, Color? interiorRingColor = null,
			Color? aabbColor = null, Color? centerColor = null, Color? centroidColor = null)
		{
			DrawAabbGizmo(offset, aabbColor);

			// Draw exterior ring.
			Gizmos.color = exteriorRingColor ?? Color.blue;
			for (int i = 0; i < ExteriorRing.Lines.Count; i++)
			{
				Vector2 start = ExteriorRing.Lines[i].Start.Position + offset;
				Vector2 end = i < ExteriorRing.Lines.Count - 1 ? ExteriorRing.Lines[i + 1].Start.Position + offset : ExteriorRing.Lines[0].Start.Position + offset;
				Gizmos.DrawLine(start, end);
			}

			// Draw interior rings (holes).
			Gizmos.color = interiorRingColor ?? Color.red;
			foreach (Ring ring in InteriorRings)
			{
				for (int i = 0; i < ring.Lines.Count; i++)
				{
					Vector2 start = ring.Lines[i].Start.Position + offset;
					Vector2 end = i < ring.Lines.Count - 1 ? ring.Lines[i + 1].Start.Position + offset : ring.Lines[0].Start.Position + offset;
					Gizmos.DrawLine(start, end);
				}
			}

			// Draw center.
			Gizmos.color = centerColor ?? Color.gray;
			Vector3 centerPosition = new(Center.x + offset.x, Center.y + offset.y, 0);
			Gizmos.DrawSphere(centerPosition, GizmosSphereSize);

			// Draw centroid.
			Gizmos.color = centroidColor ?? Color.cyan;
			Vector3 centroidPosition = new(Centroid.x + offset.x, Centroid.y + offset.y, 0);
			Gizmos.DrawSphere(centroidPosition, GizmosSphereSize);
		}

		/// <summary>
		/// Create a new <see cref="Polygon"/> from a valid polygon WKT string.
		/// </summary>
		public static Polygon FromWktString(string wktString)
		{
			Polygon polygon = new();
			List<List<List<Vector2>>> geometry = WktPolygonParser.ParseWkt(wktString);
			if (geometry.Count == 0)
				return polygon;

			for (int i = 0; i < geometry[0].Count; i++)
			{
				List<Vector2> points = geometry[0][i];
				Ring ring = new();
				if (points.Count > 1)
				{
					int count = points[0].Equals(points[points.Count - 1]) ? points.Count - 1 : points.Count;
					GeometryVertex first = new(points[0]);
					GeometryVertex previous = first;
					for (int j = 1; j < count; j++)
					{
						GeometryVertex next = new(points[j]);
						ring.Lines.Add(new GeometryLine(previous, next));
						previous = next;
					}
					ring.Lines.Add(new GeometryLine(previous, first));
				}
				if (i == 0)
					polygon.ExteriorRing = ring;
				else
					polygon.InteriorRings.Add(ring);
			}
			return polygon;
		}

		/// <summary>
		/// Parses a string representing a series of points into a list of Vector2 objects.
		/// </summary>
		/// <param name="ringString">The input string containing point coordinates, separated by commas and spaces.
		/// Example format: "40 40, 20 45, 45 30, 40 40".</param>
		/// <returns>List of Vector2 objects representing the points parsed from the input string.</returns>
		/// <remarks>
		/// This method expects the input string to be formatted as a sequence of x and y coordinates
		/// separated by spaces and commas. Each pair of x and y coordinates represents a point.
		/// </remarks>
		/// <example>
		/// <![CDATA[
		/// string input = "40 40, 20 45, 45 30, 40 40";
		/// List<Vector2> points = ParsePoints(input);
		/// foreach (Vector2 point in points)
		/// {
		///     Debug.Log(point);
		/// }
		/// ]]>
		/// </example>
		private static List<Vector2> ParsePoints(string ringString)
		{
			List<Vector2> points = new();

			// Split the input string by commas and spaces to extract individual coordinate strings.
			// StringSplitOptions.RemoveEmptyEntries removes any empty entries resulting from consecutive delimiters.
			string[] coords = ringString.Split(new[] { ',', ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

			// Loop through the array of coordinate strings.
			// Increment by 2 each time since points are represented by pairs of coordinates (x and y).
			for (int i = 0; i < coords.Length; i += 2)
			{
				// Parse the x and y coordinates from the string to float.
				// Assumes the format is correct and every x has a corresponding y.
				float x = float.Parse(coords[i]);
				float y = float.Parse(coords[i + 1]);

				// Create a new Vector2 object from the parsed x and y values and add it to the list of points.
				points.Add(new Vector2(x, y));
			}

			// Return the list of parsed points.
			return points;
		}

		/// <inheritdoc/>
		protected override Rect CalculateAabb()
		{
			List<Rect> ringAabbs = InteriorRings.Select(ring => ring.Aabb).ToList();
			ringAabbs.Add(ExteriorRing.Aabb);

			return ringAabbs.Combine();
		}

		/// <inheritdoc/>
		public override void Translate(Vector2 translation, Space space = Space.Self)
		{
			switch (space)
			{
				case Space.World:
					// Determine the offset needed to move the current center to the new center (translation vector) minus offset.
					Vector2 effectiveTranslation = translation - CalculateCenter();

					// Apply this translation to each ring in the polygon.
					ApplyTranslationToRing(ExteriorRing, effectiveTranslation);
					foreach (Ring interiorRing in InteriorRings)
						ApplyTranslationToRing(interiorRing, effectiveTranslation);
					break;
				case Space.Self:
					ExteriorRing.Translate(translation, space);
					foreach (Ring ring in InteriorRings)
						ring.Translate(translation, space);
					break;
				default:
					Debug.LogError($"$Missing case-statement. Got {space}. No translation applied.");
					return;
			}
		}

		/// <summary>Translates every distinct corner in a ring once.</summary>
		private void ApplyTranslationToRing(Ring ring, Vector2 translation)
		{
			ring.Translate(translation, Space.Self);
		}

		/// <inheritdoc/>
		public override List<GeometryVertex> AllVertices()
		{
			List<GeometryVertex> allVertices = ExteriorRing.AllVertices();
			foreach (Ring ring in InteriorRings)
			{
				List<GeometryVertex> ringVertices = ring.AllVertices();
				allVertices.AddRange(ringVertices);
			}

			return allVertices;
		}

		/// <inheritdoc/>
		public override object Clone()
		{
			Polygon result = new();

			result.Aabb = Aabb;
			result.Center = Center;
			result.Centroid = Centroid;

			result.ExteriorRing = ExteriorRing.DeepCloneTyped();
			foreach (Ring interiorRing in InteriorRings)
				result.InteriorRings.Add(interiorRing.DeepCloneTyped());

			return result;
		}

		/// <summary>
		/// Deep clone this typed.
		/// </summary>
		public virtual Polygon DeepCloneTyped()
		{
			return (Polygon)Clone();
		}

		/// <inheritdoc/>
		public void Dispose()
		{
			_interiorRings.CollectionChanged -= InteriorRingsOnCollectionChanged;
			_exteriorRing.RemoveParent(this);
			SynchronizeChildParents(System.Array.Empty<Geometry>(), _attachedInteriorRings);
		}
	}
}
