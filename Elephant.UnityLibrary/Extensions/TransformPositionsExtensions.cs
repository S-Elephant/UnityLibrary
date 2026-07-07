#nullable enable

using System.Runtime.CompilerServices;
using UnityEngine;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// Transform position extensions.
	/// </summary>
	public static class TransformPositionsExtensions
	{
		/// <summary>
		/// Resets the local position of this transform to (0, 0, 0).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ResetLocalPosition(this Transform transform)
		{
			transform.localPosition = Vector3.zero;
		}

		/// <summary>
		/// Resets the position of this transform to (0, 0, 0).
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ResetPosition(this Transform transform)
		{
			transform.position = Vector3.zero;
		}

		/// <summary>
		/// Sets/Changes only the X position of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalX(this Transform transform, float x)
		{
			transform.localPosition = new Vector3(x, transform.localPosition.y, transform.localPosition.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Y position of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalXY(this Transform transform, float x, float y)
		{
			transform.localPosition = new Vector3(x, y, transform.localPosition.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Z position of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalXZ(this Transform transform, float x, float z)
		{
			transform.localPosition = new Vector3(x, transform.localPosition.y, z);
		}

		/// <summary>
		/// Sets/Changes only the Y position of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalY(this Transform transform, float y)
		{
			transform.localPosition = new Vector3(transform.localPosition.x, y, transform.localPosition.z);
		}

		/// <summary>
		/// Sets/Changes only the Y and Z position of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalYZ(this Transform transform, float y, float z)
		{
			transform.localPosition = new Vector3(transform.localPosition.x, y, z);
		}

		/// <summary>
		/// Sets/Changes only the Z position of this transform in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLocalZ(this Transform transform, float z)
		{
			transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, z);
		}

		/// <summary>
		/// Sets/Changes only the X position of this transform.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetX(this Transform transform, float x)
		{
			transform.position = new Vector3(x, transform.position.y, transform.position.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Y position of this transform.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetXY(this Transform transform, float x, float y)
		{
			transform.position = new Vector3(x, y, transform.position.z);
		}

		/// <summary>
		/// Sets/Changes only the X and Z position of this transform.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetXZ(this Transform transform, float x, float z)
		{
			transform.position = new Vector3(x, transform.position.y, z);
		}

		/// <summary>
		/// Sets/Changes only the Y position of this transform.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetY(this Transform transform, float y)
		{
			transform.position = new Vector3(transform.position.x, y, transform.position.z);
		}

		/// <summary>
		/// Sets/Changes only the Y and Z position of this transform.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetYZ(this Transform transform, float y, float z)
		{
			transform.position = new Vector3(transform.position.x, y, z);
		}

		/// <summary>
		/// Sets/Changes only the Z position of this transform.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetZ(this Transform transform, float z)
		{
			transform.position = new Vector3(transform.position.x, transform.position.y, z);
		}
	}
}
