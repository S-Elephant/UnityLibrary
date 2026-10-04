#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="IEnumerable{T}"/> extensions.
	/// </summary>
	public static class EnumerableExtensions
	{
		/// <summary>
		/// Thread-local random number generator.
		/// Each thread gets its own instance to avoid contention and improve performance.
		/// </summary>
		private static readonly ThreadLocal<System.Random> _threadRandom = new(() => new System.Random());

		/// <summary>
		/// Return random element(s).
		/// </summary>
		public static IEnumerable<T> GetRandom<T>(this IEnumerable<T> source, int count)
		{
			return source.Shuffle().Take(count);
		}

		/// <summary>
		/// Return random element.
		/// </summary>
		/// <exception cref="System.InvalidOperationException">Thrown if <paramref name="source"/> is empty.</exception>
		/// <exception cref="System.ArgumentNullException">Thrown if <paramref name="source"/> is null.</exception>
		public static T GetRandom<T>(this IEnumerable<T> source)
		{
			if (source == null)
				throw new System.ArgumentNullException(nameof(source));

			if (source is IList<T> list)
			{
				if (list.Count == 0)
					throw new System.InvalidOperationException("Sequence contains no elements.");
				return list[_threadRandom.Value.Next(list.Count)];
			}

			using IEnumerator<T> enumerator = source.GetEnumerator();
			if (!enumerator.MoveNext())
				throw new System.InvalidOperationException("Sequence contains no elements.");

			T result = enumerator.Current;
			int count = 1;
			while (enumerator.MoveNext())
			{
				count++;
				if (_threadRandom.Value.Next(count) == 0)
					result = enumerator.Current;
			}
			return result;
		}

		/// <summary>
		/// Shuffle the elements.
		/// Leaves the source unchanged and shuffles a copy when enumerated.
		/// </summary>
		/// <returns>A shuffled sequence.</returns>
		public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
		{
			if (source == null)
				throw new System.ArgumentNullException(nameof(source));
			return ShuffleIterator(source, null);
		}

		/// <summary>
		/// Shuffle the elements using a seed. Repeated enumeration gives the same order for the same source.
		/// Leaves the source unchanged and shuffles a copy when enumerated.
		/// </summary>
		/// <returns>A shuffled sequence.</returns>
		public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source, int seed)
		{
			if (source == null)
				throw new System.ArgumentNullException(nameof(source));
			return ShuffleIterator(source, seed);
		}

		/// <summary>
		/// Shuffles a copy with Fisher-Yates in linear time.
		/// </summary>
		private static IEnumerable<T> ShuffleIterator<T>(IEnumerable<T> source, int? seed)
		{
			System.Random random = seed.HasValue ? new System.Random(seed.Value) : _threadRandom.Value;
			T[] items = source.ToArray();
			for (int i = items.Length - 1; i > 0; i--)
			{
				int index = random.Next(i + 1);
				T item = items[index];
				items[index] = items[i];
				items[i] = item;
			}
			foreach (T item in items)
				yield return item;
		}

		/// <summary>
		/// Determines if the <paramref name="source"/> is empty.
		/// </summary>
		/// <returns>True if empty.</returns>
		public static bool IsEmpty<TSource>(this IEnumerable<TSource> source)
		{
			return !source.Any();
		}

		/// <summary>
		/// Return true if ALL of <paramref name="values"/> are contained in <paramref name="source"/>.
		/// Returns true if <paramref name="values"/> is empty.
		/// </summary>
		public static bool ContainsAll<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> values)
		{
			if (values == null)
				throw new System.ArgumentNullException(nameof(values));
			using IEnumerator<TSource> enumerator = values.GetEnumerator();
			if (!enumerator.MoveNext())
				return true;

			HashSet<TSource> sourceSet = new(source);
			do
			{
				if (!sourceSet.Contains(enumerator.Current))
					return false;
			}
			while (enumerator.MoveNext());
			return true;
		}

		/// <summary>
		/// Return true if NONE of <paramref name="values"/> are contained in <paramref name="source"/>.
		/// Returns true if either <paramref name="source"/> or <paramref name="values"/> is empty.
		/// </summary>
		public static bool ContainsNone<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> values)
		{
			return !new HashSet<TSource>(source).Overlaps(values);
		}

		/// <summary>
		/// Determines if the <paramref name="source"/> is empty.
		/// </summary>
		/// <returns>True if empty.</returns>
		public static bool None<TSource>(this IEnumerable<TSource> source)
		{
			return !source.Any();
		}

		/// <summary>
		/// Determines whether no elements of a sequence satisfy a condition. This is the same as !source.Any(..).
		/// </summary>
		/// <typeparam name="TSource">An <see cref="IEnumerable{TSource}"/> whose elements to apply the predicate to.</typeparam>
		/// <param name="source">Source.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <returns>True if the source sequence is empty or none of its elements passes the test in the specified predicate; otherwise, false.</returns>
		public static bool None<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return !source.Any(predicate);
		}

		/// <summary>
		/// Return true if the first item of <paramref name="source"/> equals <paramref name="itemToCompare"/>.
		/// </summary>
		/// <typeparam name="TSource">An <see cref="IEnumerable{TSource}"/> whose elements to apply the predicate to.</typeparam>
		/// <param name="source">Source.</param>
		/// <param name="itemToCompare">Item to compare with the first item.</param>
		/// <returns>True if the first element equals the item.</returns>
		/// <exception cref="System.InvalidOperationException">Thrown when the source is empty.</exception>
		public static bool IsFirst<TSource>(this IEnumerable<TSource> source, TSource itemToCompare)
		{
			return EqualityComparer<TSource>.Default.Equals(source.First(), itemToCompare);
		}

		/// <summary>
		/// Return true if the last item of <paramref name="source"/> equals <paramref name="itemToCompare"/>.
		/// </summary>
		/// <typeparam name="TSource">An <see cref="IEnumerable{TSource}"/> whose elements to apply the predicate to.</typeparam>
		/// <param name="source">Source.</param>
		/// <param name="itemToCompare">Item to compare with the last item.</param>
		/// <returns>True if the last element equals the item.</returns>
		/// <exception cref="System.InvalidOperationException">Thrown when the source is empty.</exception>
		public static bool IsLast<TSource>(this IEnumerable<TSource> source, TSource itemToCompare)
		{
			return EqualityComparer<TSource>.Default.Equals(source.Last(), itemToCompare);
		}

		/// <summary>
		/// Return true if EVERY item in <paramref name="source"/> is unique or if it is empty or null.
		/// If every item must always be unique then consider using a <see cref="HashSet{T}"/>.
		/// </summary>
		/// <typeparam name="TSource">IEnumerable type.</typeparam>
		/// <param name="source">Source list.</param>
		/// <returns>True if EVERY item in <paramref name="source"/> is unique or if it is empty or null.</returns>
		public static bool AreAllItemsUnique<TSource>(this IEnumerable<TSource>? source)
		{
			if (source == null)
				return true;

			HashSet<TSource> seen = new();
			foreach (TSource item in source)
			{
				if (!seen.Add(item))
					return false;
			}
			return true;
		}
	}
}
