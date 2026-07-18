using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Elephant.UnityLibrary.Other
{
	/// <summary>
	/// Provides <see cref="Gizmos"/> utility methods.
	/// </summary>
	public static class GizmosUtils
	{
		#region 2D

		/// <summary>
		/// Renders a 2D rectangle using <see cref="Gizmos"/>.
		/// Does not render invalid <paramref name="rect"/>s.
		/// </summary>
		/// <param name="rect"><see cref="Rect"/> to draw in world coordinates.</param>
		/// <param name="color">Color to use for drawing the rectangle outline. The original <see cref="Gizmos.color"/> is restored after rendering the <paramref name="rect"/>.</param>
		/// <param name="z">Z-coordinate to draw the <paramref name="rect"/> onto. Defaults to 0f.</param>
		/// <remarks>
		/// This method is intended for use in OnDrawGizmos() or OnDrawGizmosSelected() methods.
		/// The rectangle is drawn at Z = 0 in world space. For 3D positioning, adjust the Rect values accordingly.
		/// The rectangle is drawn as an outline using four separate line segments.
		/// </remarks>
		public static void DrawRectangle2D(Rect rect, Color color, float z = 0f)
		{
			// Don't draw an invalid rectangle.
			if (rect.width <= float.Epsilon || rect.height <= float.Epsilon)
				return;

			Color originalColor = Gizmos.color;
			Gizmos.color = color;

			// Calculate corners.
			Vector3 bottomLeft = new(rect.x, rect.y, z);
			Vector3 bottomRight = new(rect.x + rect.width, rect.y, z);
			Vector3 topRight = new(rect.x + rect.width, rect.y + rect.height, z);
			Vector3 topLeft = new(rect.x, rect.y + rect.height, z);

			// Draw outline.
			Gizmos.DrawLine(bottomLeft, bottomRight);
			Gizmos.DrawLine(bottomRight, topRight);
			Gizmos.DrawLine(topRight, topLeft);
			Gizmos.DrawLine(topLeft, bottomLeft);

			Gizmos.color = originalColor;
		}

		/// <inheritdoc cref="DrawRectangle2D(Rect, Color, float)"/>
		public static void DrawRectangle2D(Rect? rect, Color color, float z = 0f)
		{
			// Don't draw null.
			if (rect == null)
				return;

			DrawRectangle2D(rect.Value, color, z);
		}

		#endregion

		#region 3D

		#region Private helpers

		/// <summary>Number of segments in the generated cylinder mesh.</summary>
		private const int CylinderSegmentCount = 32;

		/// <summary>Cached unit cylinder mesh.</summary>
		private static Mesh _cylinderMesh = null!;

		/// <summary>Gets the cached unit cylinder mesh.</summary>
		private static Mesh CylinderMesh
		{
			get
			{
				if (_cylinderMesh == null)
					_cylinderMesh = CreateCylinderMesh();

				return _cylinderMesh;
			}
		}

		/// <summary>Creates a unit cylinder aligned with the Y-axis.</summary>
		/// <returns>Generated cylinder mesh.</returns>
		private static Mesh CreateCylinderMesh()
		{
			int ringVertexCount = CylinderSegmentCount * 2;
			int topCenterIndex = ringVertexCount;
			int bottomCenterIndex = topCenterIndex + 1;

			Vector3[] vertices = new Vector3[ringVertexCount + 2];
			int[] triangles = new int[CylinderSegmentCount * 12];

			vertices[topCenterIndex] = new Vector3(0f, 0.5f, 0f);
			vertices[bottomCenterIndex] = new Vector3(0f, -0.5f, 0f);

			for (int segmentIndex = 0;
				 segmentIndex < CylinderSegmentCount;
				 segmentIndex++)
			{
				float angle =
					segmentIndex / (float)CylinderSegmentCount * Mathf.PI * 2f;
				float xPosition = Mathf.Cos(angle) * 0.5f;
				float zPosition = Mathf.Sin(angle) * 0.5f;

				int topIndex = segmentIndex;
				int bottomIndex = segmentIndex + CylinderSegmentCount;
				int nextTopIndex = (segmentIndex + 1) % CylinderSegmentCount;
				int nextBottomIndex = nextTopIndex + CylinderSegmentCount;
				int triangleIndex = segmentIndex * 12;

				vertices[topIndex] = new Vector3(xPosition, 0.5f, zPosition);
				vertices[bottomIndex] = new Vector3(xPosition, -0.5f, zPosition);

				triangles[triangleIndex] = topIndex;
				triangles[triangleIndex + 1] = nextTopIndex;
				triangles[triangleIndex + 2] = bottomIndex;

				triangles[triangleIndex + 3] = nextTopIndex;
				triangles[triangleIndex + 4] = nextBottomIndex;
				triangles[triangleIndex + 5] = bottomIndex;

				triangles[triangleIndex + 6] = topCenterIndex;
				triangles[triangleIndex + 7] = nextTopIndex;
				triangles[triangleIndex + 8] = topIndex;

				triangles[triangleIndex + 9] = bottomCenterIndex;
				triangles[triangleIndex + 10] = bottomIndex;
				triangles[triangleIndex + 11] = nextBottomIndex;
			}

			Mesh cylinderMesh = new()
			{
				name = "GizmosUtils Cylinder",
				hideFlags = HideFlags.HideAndDontSave,
				vertices = vertices,
				triangles = triangles,
			};

			cylinderMesh.RecalculateNormals();
			cylinderMesh.RecalculateBounds();

			return cylinderMesh;
		}

		#endregion

		#region Solid

		/// <summary>Draws a solid capsule collider.</summary>
		/// <param name="capsuleCollider">Capsule collider to draw.</param>
		public static void DrawCapsuleCollider(CapsuleCollider capsuleCollider)
		{
			Transform capsuleTransform = capsuleCollider.transform;
			Vector3 absoluteScale = new(
				Mathf.Abs(capsuleTransform.lossyScale.x),
				Mathf.Abs(capsuleTransform.lossyScale.y),
				Mathf.Abs(capsuleTransform.lossyScale.z));

			Vector3 localAxis;
			float axisScale;
			float radialScale;

			switch (capsuleCollider.direction)
			{
				case 0:
					localAxis = Vector3.right;
					axisScale = absoluteScale.x;
					radialScale = Mathf.Max(absoluteScale.y, absoluteScale.z);
					break;

				case 2:
					localAxis = Vector3.forward;
					axisScale = absoluteScale.z;
					radialScale = Mathf.Max(absoluteScale.x, absoluteScale.y);
					break;

				default:
					localAxis = Vector3.up;
					axisScale = absoluteScale.y;
					radialScale = Mathf.Max(absoluteScale.x, absoluteScale.z);
					break;
			}

			Vector3 worldCenter = capsuleTransform.TransformPoint(capsuleCollider.center);
			Vector3 worldAxis = capsuleTransform.TransformDirection(localAxis).normalized;
			float worldRadius = capsuleCollider.radius * radialScale;
			float worldHeight = Mathf.Max(
				capsuleCollider.height * axisScale,
				worldRadius * 2f);
			float cylinderHalfHeight = (worldHeight * 0.5f) - worldRadius;

			Vector3 firstCapCenter = worldCenter + (worldAxis * cylinderHalfHeight);
			Vector3 secondCapCenter = worldCenter - (worldAxis * cylinderHalfHeight);

			Gizmos.DrawSphere(firstCapCenter, worldRadius);
			Gizmos.DrawSphere(secondCapCenter, worldRadius);

			if (cylinderHalfHeight <= Mathf.Epsilon)
				return;

			Vector3 midpoint = (firstCapCenter + secondCapCenter) * 0.5f;
			Quaternion rotation = Quaternion.FromToRotation(Vector3.up, worldAxis);
			Vector3 scale = new(
				worldRadius * 2f,
				cylinderHalfHeight * 2f,
				worldRadius * 2f);

			Gizmos.DrawMesh(CylinderMesh, midpoint, rotation, scale);
		}

		/// <summary>
		/// Draw the <paramref name="colliders"/> using the global <see cref="Gizmos.color"/>.
		/// </summary>
		/// <param name="colliders">Collider(s) to draw.</param>
		public static void DrawColliders(params Collider[] colliders)
		{
			foreach (Collider col in colliders)
			{
				switch (col)
				{
					case BoxCollider boxCollider:
						Gizmos.DrawCube(boxCollider.transform.position + boxCollider.center, Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale));
						break;
					case CapsuleCollider capsuleCollider:
						DrawCapsuleCollider(capsuleCollider);
						break;
					case SphereCollider sphereCollider:
						float maxScale = Mathf.Max(
							Mathf.Abs(sphereCollider.transform.lossyScale.x),
							Mathf.Abs(sphereCollider.transform.lossyScale.y),
							Mathf.Abs(sphereCollider.transform.lossyScale.z));
						Gizmos.DrawSphere(sphereCollider.transform.position + sphereCollider.center, sphereCollider.radius * maxScale);
						break;
					case MeshCollider meshCollider:
						Mesh meshToDraw = meshCollider.sharedMesh;
						if (meshToDraw != null)
						{
							Gizmos.DrawMesh(
								meshToDraw,
								meshCollider.transform.position,
								meshCollider.transform.rotation,
								meshCollider.transform.lossyScale);
						}
						else
						{
							Gizmos.DrawCube(meshCollider.bounds.center, meshCollider.bounds.size);
						}
						break;
					case WheelCollider wheelCollider:
						DrawWheelCollider(wheelCollider);
						break;
					default:
						Gizmos.DrawCube(col.bounds.center, col.bounds.size); // Fallback: draw bounds.
						break;
				}
			}
		}

		/// <inheritdoc cref="DrawColliders(Collider[])"/>
		public static void DrawColliders(IEnumerable<Collider> colliders)
		{
			DrawColliders(colliders.ToArray());
		}

		/// <summary>
		/// Draw the <paramref name="colliders"/> using the <paramref name="color"/>.
		/// Original <see cref="Gizmos.color"/> is restored afterwards.
		/// </summary>
		/// <param name="color"><see cref="Gizmos"/> color to use.</param>
		/// <param name="colliders">Collider(s) to draw.</param>
		public static void DrawColliders(Color color, params Collider[] colliders)
		{
			Color originalGizmosColor = Gizmos.color;
			Gizmos.color = color;

			DrawColliders(colliders);

			Gizmos.color = originalGizmosColor;
		}

		/// <inheritdoc cref="DrawColliders(Color, Collider[])"/>
		public static void DrawColliders(Color color, IEnumerable<Collider> colliders)
		{
			DrawColliders(color, colliders.ToArray());
		}

		/// <summary>
		/// Draw the <paramref name="colliders"/> using the <see cref="Gizmos"/> global color with a custom alpha value.
		/// Original <see cref="Gizmos.color"/> is restored afterwards.
		/// </summary>
		/// <param name="alpha">
		/// Global <see cref="Gizmos"/> alpha color.
		/// A value of 0f means fully opaque and 1f means fully transparent.
		/// </param>
		/// <param name="colliders">Collider(s) to draw.</param>
		public static void DrawColliders(float alpha, params Collider[] colliders)
		{
			DrawColliders(new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, alpha), colliders);
		}

		/// <inheritdoc cref="DrawColliders(float, Collider[])"/>
		public static void DrawColliders(float alpha, IEnumerable<Collider> colliders)
		{
			DrawColliders(alpha, colliders.ToArray());
		}

		/// <summary>Draws a solid wheel collider approximation.</summary>
		/// <param name="wheelCollider">Wheel collider to draw.</param>
		public static void DrawWheelCollider(WheelCollider wheelCollider)
		{
			Transform wheelTransform = wheelCollider.transform;
			Vector3 scale = wheelTransform.lossyScale;
			float radialScale = Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z));
			float worldRadius = wheelCollider.radius * radialScale;

			// WheelCollider has no width, so use a proportional visualization width.
			float worldWidth = worldRadius * 0.5f;
			Vector3 worldCenter = wheelTransform.TransformPoint(wheelCollider.center);
			Quaternion rotation = Quaternion.FromToRotation(
				Vector3.up,
				wheelTransform.right);

			Gizmos.DrawMesh(
				CylinderMesh,
				worldCenter,
				rotation,
				new Vector3(worldRadius * 2f, worldWidth, worldRadius * 2f));
		}

		#endregion

		#region Wired

		/// <summary>Draws a capsule collider gizmo in world space by using lines and wire spheres.</summary>
		/// <param name="capsuleCollider">CapsuleCollider to draw.</param>
		/// <param name="gizmoColor">
		/// Optional gizmo color to use or null to use the global Gizmo color.
		/// Note that the original global Gizmo color is preserved.
		/// </param>
		public static void DrawWireCapsuleCollider(CapsuleCollider capsuleCollider, Color? gizmoColor = null)
		{
			Transform capsuleTransform = capsuleCollider.transform;
			Vector3 scale = capsuleTransform.lossyScale;
			Vector3 absoluteScale = new(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
			Vector3 localAxis;
			Vector3 localSideAxis;
			Vector3 localForwardAxis;
			float axisScale;
			float radialScale;

			switch (capsuleCollider.direction)
			{
				case 0:
					localAxis = Vector3.right;
					localSideAxis = Vector3.up;
					localForwardAxis = Vector3.forward;
					axisScale = absoluteScale.x;
					radialScale = Mathf.Max(absoluteScale.y, absoluteScale.z);
					break;
				case 2:
					localAxis = Vector3.forward;
					localSideAxis = Vector3.right;
					localForwardAxis = Vector3.up;
					axisScale = absoluteScale.z;
					radialScale = Mathf.Max(absoluteScale.x, absoluteScale.y);
					break;
				default:
					localAxis = Vector3.up;
					localSideAxis = Vector3.right;
					localForwardAxis = Vector3.forward;
					axisScale = absoluteScale.y;
					radialScale = Mathf.Max(absoluteScale.x, absoluteScale.z);
					break;
			}

			Vector3 worldCenter = capsuleTransform.TransformPoint(capsuleCollider.center);
			Vector3 worldAxis = capsuleTransform.TransformDirection(localAxis).normalized;
			Vector3 worldSideAxis = capsuleTransform.TransformDirection(localSideAxis).normalized;
			Vector3 worldForwardAxis = capsuleTransform.TransformDirection(localForwardAxis).normalized;
			float worldRadius = capsuleCollider.radius * radialScale;
			float worldHeight = capsuleCollider.height * axisScale;
			float cylinderHalfHeight = Mathf.Max(0f, (worldHeight * 0.5f) - worldRadius);
			Vector3 firstCapCenter = worldCenter + (worldAxis * cylinderHalfHeight);
			Vector3 secondCapCenter = worldCenter - (worldAxis * cylinderHalfHeight);

			// Gizmo color.
			Color? originalColor = Gizmos.color;
			if (gizmoColor != null)
				Gizmos.color = gizmoColor.Value;

			// Draw.
			Gizmos.DrawWireSphere(firstCapCenter, worldRadius);
			Gizmos.DrawWireSphere(secondCapCenter, worldRadius);
			Gizmos.DrawLine(firstCapCenter + (worldSideAxis * worldRadius), secondCapCenter + (worldSideAxis * worldRadius));
			Gizmos.DrawLine(firstCapCenter - (worldSideAxis * worldRadius), secondCapCenter - (worldSideAxis * worldRadius));
			Gizmos.DrawLine(firstCapCenter + (worldForwardAxis * worldRadius), secondCapCenter + (worldForwardAxis * worldRadius));
			Gizmos.DrawLine(firstCapCenter - (worldForwardAxis * worldRadius), secondCapCenter - (worldForwardAxis * worldRadius));

			// Gizmo color.
			if (gizmoColor != null)
				Gizmos.color = (Color)originalColor;
		}

		/// <summary>
		/// Draw the <paramref name="colliders"/> using the global <see cref="Gizmos.color"/>.
		/// </summary>
		/// <param name="colliders">Collider(s) to draw.</param>
		public static void DrawWireColliders(params Collider[] colliders)
		{
			foreach (Collider col in colliders)
			{
				switch (col)
				{
					case BoxCollider boxCollider:
						Gizmos.DrawWireCube(boxCollider.transform.position + boxCollider.center, Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale));
						break;
					case CapsuleCollider capsuleCollider:
						GizmosUtils.DrawWireCapsuleCollider(capsuleCollider);
						break;
					case SphereCollider sphereCollider:
						float maxScale = Mathf.Max(
							Mathf.Abs(sphereCollider.transform.lossyScale.x),
							Mathf.Abs(sphereCollider.transform.lossyScale.y),
							Mathf.Abs(sphereCollider.transform.lossyScale.z));
						Gizmos.DrawWireSphere(sphereCollider.transform.position + sphereCollider.center, sphereCollider.radius * maxScale);
						break;
					case MeshCollider meshCollider:
						Mesh meshToDraw = meshCollider.sharedMesh;
						if (meshToDraw != null)
						{
							Gizmos.DrawWireMesh(
								meshToDraw,
								meshCollider.transform.position,
								meshCollider.transform.rotation,
								meshCollider.transform.lossyScale);
						}
						else
						{
							Gizmos.DrawWireCube(meshCollider.bounds.center, meshCollider.bounds.size); // Fallback: draw bounds.
						}
						break;
					case WheelCollider wheelCollider:
						DrawWireWheelCollider(wheelCollider);
						break;
					default:
						Gizmos.DrawWireCube(col.bounds.center, col.bounds.size); // Fallback: draw bounds.
						break;
				}
			}
		}

		/// <inheritdoc cref="DrawWireColliders(Collider[])"/>
		public static void DrawWireColliders(IEnumerable<Collider> colliders)
		{
			DrawWireColliders(colliders.ToArray());
		}

		/// <summary>
		/// Draw the <paramref name="colliders"/> using the <paramref name="color"/>.
		/// Original <see cref="Gizmos.color"/> is restored afterwards.
		/// </summary>
		/// <param name="color"><see cref="Gizmos"/> color to use.</param>
		/// <param name="colliders">Collider(s) to draw.</param>
		public static void DrawWireColliders(Color color, params Collider[] colliders)
		{
			Color originalGizmosColor = Gizmos.color;
			Gizmos.color = color;

			DrawWireColliders(colliders);

			Gizmos.color = originalGizmosColor;
		}

		/// <inheritdoc cref="DrawWireColliders(Color, Collider[])"/>
		public static void DrawWireColliders(Color color, IEnumerable<Collider> colliders)
		{
			DrawWireColliders(color, colliders.ToArray());
		}

		/// <summary>Draws a wireframe wheel collider and its suspension travel.</summary>
		/// <param name="wheelCollider">Wheel collider to draw.</param>
		private static void DrawWireWheelCollider(WheelCollider wheelCollider)
		{
			const int segmentCount = 32;
			const float widthToRadiusRatio = 0.5f;

			Transform wheelTransform = wheelCollider.transform;
			Vector3 absoluteScale = new(
				Mathf.Abs(wheelTransform.lossyScale.x),
				Mathf.Abs(wheelTransform.lossyScale.y),
				Mathf.Abs(wheelTransform.lossyScale.z));

			Vector3 worldCenter = wheelTransform.TransformPoint(wheelCollider.center);
			Vector3 worldAxle = wheelTransform.right.normalized;
			Vector3 worldUp = wheelTransform.up.normalized;
			Vector3 worldForward = wheelTransform.forward.normalized;

			float worldRadius =
				wheelCollider.radius * Mathf.Max(absoluteScale.y, absoluteScale.z);
			float worldWidth = worldRadius * widthToRadiusRatio;
			float halfWidth = worldWidth * 0.5f;

			Vector3 firstSideCenter = worldCenter + (worldAxle * halfWidth);
			Vector3 secondSideCenter = worldCenter - (worldAxle * halfWidth);

			for (int segmentIndex = 0; segmentIndex < segmentCount; segmentIndex++)
			{
				float firstAngle =
					segmentIndex / (float)segmentCount * Mathf.PI * 2f;
				float secondAngle =
					(segmentIndex + 1) / (float)segmentCount * Mathf.PI * 2f;

				Vector3 firstRadius =
					((worldUp * Mathf.Cos(firstAngle)) +
					 (worldForward * Mathf.Sin(firstAngle))) *
					worldRadius;

				Vector3 secondRadius =
					((worldUp * Mathf.Cos(secondAngle)) +
					 (worldForward * Mathf.Sin(secondAngle))) *
					worldRadius;

				Gizmos.DrawLine(
					firstSideCenter + firstRadius,
					firstSideCenter + secondRadius);

				Gizmos.DrawLine(
					secondSideCenter + firstRadius,
					secondSideCenter + secondRadius);

				if (segmentIndex % (segmentCount / 4) == 0)
				{
					Gizmos.DrawLine(
						firstSideCenter + firstRadius,
						secondSideCenter + firstRadius);
				}
			}

			float worldSuspensionDistance =
				wheelCollider.suspensionDistance * absoluteScale.y;

			Gizmos.DrawLine(
				worldCenter - (worldUp * worldSuspensionDistance * 0.5f),
				worldCenter + (worldUp * worldSuspensionDistance * 0.5f));
		}

		#endregion

		#endregion
	}
}
