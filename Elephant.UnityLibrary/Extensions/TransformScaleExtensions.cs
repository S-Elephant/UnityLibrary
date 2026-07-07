#nullable enable

using System.Runtime.CompilerServices;
using UnityEngine;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="Transform"/> scale extensions.
	/// </summary>
	public static class TransformScaleExtensions
	{
		/// <summary>
		/// Resets the local scale of this transform to (1, 1, 1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ResetLocalScale(this Transform transform)
		{
			transform.localScale = Vector3.one;
		}

		/// <summary>
		/// Flips the X scale of this transform (multiplies by -1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FlipX(this Transform transform)
		{
			transform.SetScaleX(-transform.localScale.x);
		}

		/// <summary>
		/// Flips the Y scale of this transform (multiplies by -1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FlipY(this Transform transform)
		{
			transform.SetScaleY(-transform.localScale.y);
		}

		/// <summary>
		/// Flips the Z scale of this transform (multiplies by -1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FlipZ(this Transform transform)
		{
			transform.SetScaleZ(-transform.localScale.z);
		}

		/// <summary>
		/// Flips the X and Y scale of this transform (multiplies by -1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FlipXY(this Transform transform)
		{
			transform.SetScaleXY(-transform.localScale.x, -transform.localScale.y);
		}

		/// <summary>
		/// Flips the X and Z scale of this transform (multiplies by -1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FlipXZ(this Transform transform)
		{
			transform.SetScaleXZ(-transform.localScale.x, -transform.localScale.z);
		}

		/// <summary>
		/// Flips the Y and Z scale of this transform (multiplies by -1).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FlipYZ(this Transform transform)
		{
			transform.SetScaleYZ(-transform.localScale.y, -transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the X scale of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalScaleX(this Transform transform, float x)
		{
			transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Y scale of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalScaleXY(this Transform transform, float x, float y)
		{
			transform.localScale = new Vector3(x, y, transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Z scale of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalScaleXZ(this Transform transform, float x, float z)
		{
			transform.localScale = new Vector3(x, transform.localScale.y, z);
		}

		/// <summary>
		/// Sets/Changes only the Y scale of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalScaleY(this Transform transform, float y)
		{
			transform.localScale = new Vector3(transform.localScale.x, y, transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the Y and Z scale of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalScaleYZ(this Transform transform, float y, float z)
		{
			transform.localScale = new Vector3(transform.localScale.x, y, z);
		}

		/// <summary>
		/// Sets/Changes only the Z scale of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalScaleZ(this Transform transform, float z)
		{
			transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, z);
		}

		/// <summary>
		/// Sets/Changes only the X scale of this transform (local scale).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScaleX(this Transform transform, float x)
		{
			transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Y scale of this transform (local scale).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScaleXY(this Transform transform, float x, float y)
		{
			transform.localScale = new Vector3(x, y, transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Z scale of this transform (local scale).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScaleXZ(this Transform transform, float x, float z)
		{
			transform.localScale = new Vector3(x, transform.localScale.y, z);
		}

		/// <summary>
		/// Sets/Changes only the Y scale of this transform (local scale).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScaleY(this Transform transform, float y)
		{
			transform.localScale = new Vector3(transform.localScale.x, y, transform.localScale.z);
		}

		/// <summary>
		/// Sets/Changes only the Y and Z scale of this transform (local scale).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScaleYZ(this Transform transform, float y, float z)
		{
			transform.localScale = new Vector3(transform.localScale.x, y, z);
		}

		/// <summary>
		/// Sets/Changes only the Z scale of this transform (local scale).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScaleZ(this Transform transform, float z)
		{
			transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, z);
		}
	}
}
