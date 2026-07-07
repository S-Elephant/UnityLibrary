#nullable enable

using System.Runtime.CompilerServices;
using UnityEngine;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="Transform"/> rotation extensions.
	/// </summary>
	public static class TransformRotationExtensions
	{
		/// <summary>
		/// Resets the local rotation of this transform to <see cref="Quaternion.identity"/>.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ResetLocalRotation(this Transform transform)
		{
			transform.localRotation = Quaternion.identity;
		}

		/// <summary>
		/// Resets the rotation of this transform to <see cref="Quaternion.identity"/>.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ResetRotation(this Transform transform)
		{
			transform.rotation = Quaternion.identity;
		}

		/// <summary>
		/// Rotates this transform around the X axis in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundLocalX(this Transform transform, float angle)
		{
			transform.Rotate(angle, 0, 0, Space.Self);
		}

		/// <summary>
		/// Rotates this transform around the X and Y axes in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundLocalXY(this Transform transform, float xAngle, float yAngle)
		{
			transform.Rotate(xAngle, yAngle, 0, Space.Self);
		}

		/// <summary>
		/// Rotates this transform around the X and Z axes in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundLocalXZ(this Transform transform, float xAngle, float zAngle)
		{
			transform.Rotate(xAngle, 0, zAngle, Space.Self);
		}

		/// <summary>
		/// Rotates this transform around the Y axis in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundLocalY(this Transform transform, float angle)
		{
			transform.Rotate(0, angle, 0, Space.Self);
		}

		/// <summary>
		/// Rotates this transform around the Y and Z axes in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundLocalYZ(this Transform transform, float yAngle, float zAngle)
		{
			transform.Rotate(0, yAngle, zAngle, Space.Self);
		}

		/// <summary>
		/// Rotates this transform around the Z axis in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundLocalZ(this Transform transform, float angle)
		{
			transform.Rotate(0, 0, angle, Space.Self);
		}

		/// <summary>
		/// Rotates this transform around the X axis in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundX(this Transform transform, float angle)
		{
			transform.Rotate(angle, 0, 0, Space.World);
		}

		/// <summary>
		/// Rotates this transform around the X and Y axes in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundXY(this Transform transform, float xAngle, float yAngle)
		{
			transform.Rotate(xAngle, yAngle, 0, Space.World);
		}

		/// <summary>
		/// Rotates this transform around the X and Z axes in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundXZ(this Transform transform, float xAngle, float zAngle)
		{
			transform.Rotate(xAngle, 0, zAngle, Space.World);
		}

		/// <summary>
		/// Rotates this transform around the Y axis in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundY(this Transform transform, float angle)
		{
			transform.Rotate(0, angle, 0, Space.World);
		}

		/// <summary>
		/// Rotates this transform around the Y and Z axes in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundYZ(this Transform transform, float yAngle, float zAngle)
		{
			transform.Rotate(0, yAngle, zAngle, Space.World);
		}

		/// <summary>
		/// Rotates this transform around the Z axis in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RotateAroundZ(this Transform transform, float angle)
		{
			transform.Rotate(0, 0, angle, Space.World);
		}
	}
}
