using UnityEngine;

namespace Elephant.UnityLibrary.Other
{
	/// <summary>
	/// Provides <see cref="Gizmos"/> utility methods.
	/// </summary>
	public static class GizmosUtils
	{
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
	}
}
