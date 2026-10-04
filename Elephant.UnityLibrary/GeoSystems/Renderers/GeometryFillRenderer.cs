using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Elephant.UnityLibrary.GeoSystems.Renderers
{
	/// <summary>
	/// Geometry fill renderer.
	/// </summary>
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class GeometryFillRenderer : MonoBehaviour
	{
		/// <summary>
		/// Vertices that make up the fill area.
		/// </summary>
		public List<Vector3> Vertices = new();

		/// <summary>
		/// Mesh that is the fill area.
		/// </summary>
		protected Mesh FillMesh = null!;

		/// <summary>
		/// If true, <see cref="Refresh"/> is called upon <see cref="Start"/>.
		/// </summary>
		public bool RefreshOnStart = true;

		/// <summary>
		/// Default shader name for when no material is assigned.
		/// </summary>
		public string DefaultShaderName = "Standard";

		/// <summary>
		/// Color used for rendering filled area.
		/// </summary>
		public Color FillColor = Color.gray;

		/// <summary>
		/// If true, local space will be ignored and everything will be handled using world space only.
		/// </summary>
		/// <remarks>
		/// You may have to call <see cref="Refresh"/> when changing the position while this value is true
		/// and then setting it to false.
		/// </remarks>
		public bool UseWorldSpaceOnly = false;

		/// <summary>
		/// Determines if Gizmos should be drawn. Does nothing outside of the Unity Editor.
		/// </summary>
		[Header("Gizmos")] public bool DrawGizmos = true;

		/// <summary>
		/// Size of the Gizmo spheres for debugging purposes.
		/// Set to 0f to disable.
		/// </summary>
		public float GizmoSphereSize = 0.5f;

		/// <summary>
		/// Gizmo color.
		/// </summary>
		public Color GizmoColor = Color.magenta;

		/// <summary>
		/// Returns if awake was called.
		/// </summary>
		private bool _isAwakeCalled = false;

		/// <summary>Material created by this component.</summary>
		private Material _ownedMaterial = null!;

		/// <summary>
		/// Awake.
		/// </summary>
		private void Awake()
		{
			if (FillMesh == null)
				FillMesh = new();
			_isAwakeCalled = true;
		}

		/// <summary>
		/// Start.
		/// </summary>
		private void Start()
		{
			if (RefreshOnStart)
				Refresh();
		}

		/// <summary>Release the mesh and material created by this component.</summary>
		private void OnDestroy()
		{
			GeometryResources.DestroyOwned(FillMesh);
			GeometryResources.DestroyOwned(_ownedMaterial);
		}

		/// <summary>
		/// On draw Gizmos.
		/// </summary>
		private void OnDrawGizmosSelected()
		{
			if (!DrawGizmos || Vertices == null || Vertices.Count < 3)
				return;

			// Optional: Set a custom color for the wireframe
			Gizmos.color = GizmoColor;

			List<Vector3> vertices = VerticesInWorldSpace().ToList();
			int vertexCount = Vertices.Count;
			for (int i = 0; i < vertexCount; i++)
			{
				Vector3 currentVertex = vertices[i];

				// Draw line between each pair of vertices if applicable.
				if (vertexCount > 1)
				{
					Vector3 nextVertex = vertices[(i + 1) % vertexCount]; // Loop back to the first vertex to close the shape.
					Gizmos.DrawLine(currentVertex, nextVertex);
				}

				// Draw vertex if applicable.
				if (GizmoSphereSize > 0f)
					Gizmos.DrawWireSphere(currentVertex, GizmoSphereSize);
			}
		}

		/// <summary>
		/// Transforms local vertices using the complete transform, or returns world-space input unchanged.
		/// </summary>
		/// <returns>The vertices in world space.</returns>
		public IEnumerable<Vector3> VerticesInWorldSpace()
		{
			if (UseWorldSpaceOnly)
				return Vertices;

			return Vertices.Select(vertex => transform.TransformPoint(vertex));
		}

		/// <summary>
		/// Returns a new default material.
		/// </summary>
		protected virtual Material CreateDefaultMaterial()
		{
			return new Material(Shader.Find(DefaultShaderName));
		}

		/// <summary>
		/// Rerender/Redraw the filled area.
		/// </summary>
		public virtual void Refresh()
		{
			if (FillMesh == null)
				FillMesh = new Mesh();
			GetComponent<MeshFilter>().sharedMesh = FillMesh;
			DrawMesh(VerticesInWorldSpace());
			MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

			GeometryResources.DestroyOwned(_ownedMaterial);
			_ownedMaterial = CreateDefaultMaterial();
			meshRenderer.sharedMaterial = _ownedMaterial;
			_ownedMaterial.color = FillColor;
		}

		/// <summary>
		/// Creates a local-space mesh from a simple planar polygon in world space.
		/// </summary>
		protected virtual void DrawMesh(IEnumerable<Vector3> vertices)
		{
			FillMesh.Clear();

			Vector3[] localVertices = vertices.Select(vertex => transform.InverseTransformPoint(vertex)).ToArray();
			FillMesh.indexFormat = localVertices.Length > ushort.MaxValue
				? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
			FillMesh.vertices = localVertices;
			FillMesh.triangles = PolygonTriangulator.Triangulate(localVertices);

			// Optionally, update the normals of the mesh.
			FillMesh.RecalculateNormals();
		}

		/// <summary>
		/// On validate. For debugging purposes only.
		/// </summary>
		private void OnValidate()
		{
			if (_isAwakeCalled && FillMesh && Application.isPlaying)
				DrawMesh(VerticesInWorldSpace());
		}

		/// <summary>Triangulates a simple planar polygon while preserving its winding.</summary>
		private static class PolygonTriangulator
		{
			/// <summary>Returns triangle indices. Degenerate or untriangulatable input returns no triangles.</summary>
			public static int[] Triangulate(IReadOnlyList<Vector3> vertices)
			{
				List<int> remaining = new();
				for (int i = 0; i < vertices.Count; i++)
				{
					if (i == 0 || !vertices[i].Equals(vertices[i - 1]))
						remaining.Add(i);
				}
				if (remaining.Count > 1 && vertices[remaining[0]].Equals(vertices[remaining[remaining.Count - 1]]))
					remaining.RemoveAt(remaining.Count - 1);
				if (remaining.Count < 3)
					return System.Array.Empty<int>();

				Vector3 origin = vertices[remaining[0]];
				double normalX = 0, normalY = 0, normalZ = 0;
				for (int i = 0; i < remaining.Count; i++)
				{
					Vector3 first = vertices[remaining[i]];
					Vector3 second = vertices[remaining[(i + 1) % remaining.Count]];
					normalX += Cross(origin, first, second, 0);
					normalY += Cross(origin, first, second, 1);
					normalZ += Cross(origin, first, second, 2);
				}
				int axis = System.Math.Abs(normalX) > System.Math.Abs(normalY) ? 0 : 1;
				double area = axis == 0 ? normalX : normalY;
				if (System.Math.Abs(normalZ) > System.Math.Abs(area))
				{
					axis = 2;
					area = normalZ;
				}
				if (area == 0 || double.IsNaN(area) || double.IsInfinity(area))
					return System.Array.Empty<int>();

				double winding = area > 0 ? 1 : -1;
				List<int> triangles = new((remaining.Count - 2) * 3);
				while (remaining.Count > 2)
				{
					bool clipped = false;
					for (int i = 0; i < remaining.Count; i++)
					{
						int previous = remaining[(i + remaining.Count - 1) % remaining.Count];
						int current = remaining[i];
						int next = remaining[(i + 1) % remaining.Count];
						double cross = Cross(vertices[previous], vertices[current], vertices[next], axis) * winding;
						if (cross < 0)
							continue;
						if (cross == 0)
						{
							remaining.RemoveAt(i);
							clipped = true;
							break;
						}

						bool containsVertex = false;
						foreach (int candidate in remaining)
						{
							if (candidate == previous || candidate == current || candidate == next)
								continue;
							Vector3 point = vertices[candidate];
							if (Cross(vertices[previous], vertices[current], point, axis) * winding >= 0 &&
								Cross(vertices[current], vertices[next], point, axis) * winding >= 0 &&
								Cross(vertices[next], vertices[previous], point, axis) * winding >= 0)
							{
								containsVertex = true;
								break;
							}
						}
						if (containsVertex)
							continue;

						triangles.Add(previous);
						triangles.Add(current);
						triangles.Add(next);
						remaining.RemoveAt(i);
						clipped = true;
						break;
					}
					if (!clipped)
						return System.Array.Empty<int>();
				}
				return triangles.ToArray();
			}

			/// <summary>Computes signed double area after dropping the selected coordinate axis.</summary>
			private static double Cross(Vector3 first, Vector3 second, Vector3 third, int axis)
			{
				int x = (axis + 1) % 3;
				int y = (axis + 2) % 3;
				return ((double)second[x] - first[x]) * ((double)third[y] - first[y])
					- ((double)second[y] - first[y]) * ((double)third[x] - first[x]);
			}
		}
	}
}
