#nullable enable

using System.Runtime.CompilerServices;
using UnityEngine;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="Transform"/>.Translate() extensions.
	/// </summary>
	public static class TransformTranslateExtensions
	{
		/// <summary>
		/// Translates this transform along the X axis in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateX(this Transform transform, float x)
		{
			transform.Translate(x, 0, 0, Space.World);
		}

		/// <summary>
		/// Translates this transform along the X axis in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateXLocal(this Transform transform, float x)
		{
			transform.Translate(x, 0, 0, Space.Self);
		}

		/// <summary>
		/// Translates this transform along the X and Y axes in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateXY(this Transform transform, float x, float y)
		{
			transform.Translate(x, y, 0, Space.World);
		}

		/// <summary>
		/// Translates this transform along the X and Y axes in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateXYLocal(this Transform transform, float x, float y)
		{
			transform.Translate(x, y, 0, Space.Self);
		}

		/// <summary>
		/// Translates this transform along the X and Z axes in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateXZ(this Transform transform, float x, float z)
		{
			transform.Translate(x, 0, z, Space.World);
		}

		/// <summary>
		/// Translates this transform along the X and Z axes in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateXZLocal(this Transform transform, float x, float z)
		{
			transform.Translate(x, 0, z, Space.Self);
		}

		/// <summary>
		/// Translates this transform along the Y axis in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateY(this Transform transform, float y)
		{
			transform.Translate(0, y, 0, Space.World);
		}

		/// <summary>
		/// Translates this transform along the Y axis in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateYLocal(this Transform transform, float y)
		{
			transform.Translate(0, y, 0, Space.Self);
		}

		/// <summary>
		/// Translates this transform along the Y and Z axes in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateYZ(this Transform transform, float y, float z)
		{
			transform.Translate(0, y, z, Space.World);
		}

		/// <summary>
		/// Translates this transform along the Y and Z axes in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateYZLocal(this Transform transform, float y, float z)
		{
			transform.Translate(0, y, z, Space.Self);
		}

		/// <summary>
		/// Translates this transform along the Z axis in world space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateZ(this Transform transform, float z)
		{
			transform.Translate(0, 0, z, Space.World);
		}

		/// <summary>
		/// Translates this transform along the Z axis in local space.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TranslateZLocal(this Transform transform, float z)
		{
			transform.Translate(0, 0, z, Space.Self);
		}
	}
}
