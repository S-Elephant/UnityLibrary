using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Elephant.UnityLibrary.Core
{
	/// <summary>
	/// Compares mutable objects by identity rather than their current values.
	/// </summary>
	internal sealed class ReferenceComparer<T> : IEqualityComparer<T>
		where T : class
	{
		/// <summary>
		/// Shared comparer instance.
		/// </summary>
		public static readonly ReferenceComparer<T> Instance = new();

		/// <inheritdoc/>
		public bool Equals(T x, T y) => ReferenceEquals(x, y);

		/// <inheritdoc/>
		public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
	}
}
