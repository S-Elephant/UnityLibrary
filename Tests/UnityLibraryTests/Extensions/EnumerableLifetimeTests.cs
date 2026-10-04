using System.Collections;
using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>Enumerable resource lifetime and collection edge cases.</summary>
	public class EnumerableLifetimeTests
	{
		/// <summary>Random selection consumes a streaming source once and disposes it.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(1)]
		[InlineData(5)]
		public void GetRandom_StreamingSource_EnumeratesOnceAndDisposes(int count)
		{
			// Arrange.
			TrackingEnumerable<int> source = new(Enumerable.Range(10, count));

			// Act.
			int selected = source.GetRandom();

			// Assert.
			Assert.InRange(selected, 10, 10 + count - 1);
			Assert.Equal(1, source.EnumerationCount);
			Assert.Equal(count, source.YieldCount);
			Assert.Equal(1, source.DisposalCount);
		}

		/// <summary>An empty streaming source is disposed even when selection throws.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void GetRandom_EmptyIterator_ThrowsAndDisposes()
		{
			// Arrange.
			TrackingEnumerable<int> source = new(System.Array.Empty<int>());

			// Act & Assert.
			Assert.Throws<System.InvalidOperationException>(() => source.GetRandom());
			Assert.Equal(1, source.EnumerationCount);
			Assert.Equal(1, source.DisposalCount);
		}

		/// <summary>Seeded shuffling defers enumeration and preserves duplicate multiplicities.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Shuffle_IteratorWithDuplicates_IsDeferredAndPreservesElements()
		{
			// Arrange.
			int[] original = { 1, 1, 2, 3, 3 };
			TrackingEnumerable<int> source = new(original);

			// Act.
			IEnumerable<int> shuffled = source.Shuffle(42);
			int enumerationsBeforeReading = source.EnumerationCount;
			int[] result = shuffled.ToArray();

			// Assert.
			Assert.Equal(0, enumerationsBeforeReading);
			Assert.Equal(original, result.OrderBy(value => value));
			Assert.Equal(1, source.EnumerationCount);
			Assert.Equal(1, source.DisposalCount);
		}

		/// <summary>Partial shuffle consumption still releases the source iterator.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Shuffle_ReadFirstOnly_DisposesSource()
		{
			// Arrange.
			TrackingEnumerable<int> source = new(Enumerable.Range(1, 5));

			// Act.
			int first = source.Shuffle(7).First();

			// Assert.
			Assert.InRange(first, 1, 5);
			Assert.Equal(1, source.DisposalCount);
		}

		/// <summary>Sampling caps the requested size without repeating or changing source elements.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(-1, 0)]
		[InlineData(0, 0)]
		[InlineData(1, 1)]
		[InlineData(5, 5)]
		[InlineData(10, 5)]
		public void GetRandom_CountBoundaries_ReturnsBoundedSample(int requested, int expectedCount)
		{
			// Arrange.
			int[] source = { 1, 2, 3, 4, 5 };

			// Act.
			int[] sample = source.GetRandom(requested).ToArray();

			// Assert.
			Assert.Equal(expectedCount, sample.Length);
			Assert.Equal(sample.Length, sample.Distinct().Count());
			Assert.All(sample, value => Assert.Contains(value, source));
			Assert.Equal(new[] { 1, 2, 3, 4, 5 }, source);
		}

		/// <summary>ContainsAll disposes requested values when a missing value stops the search.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ContainsAll_MissingValue_DisposesBothIterators()
		{
			// Arrange.
			TrackingEnumerable<int> source = new(new[] { 1, 2 });
			TrackingEnumerable<int> required = new(new[] { 3, 1 });

			// Act.
			bool result = source.ContainsAll(required);

			// Assert.
			Assert.False(result);
			Assert.Equal(1, source.EnumerationCount);
			Assert.Equal(1, required.YieldCount);
			Assert.Equal(1, source.DisposalCount);
			Assert.Equal(1, required.DisposalCount);
		}

		/// <summary>ContainsNone handles disjoint and overlapping streaming sources.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(2, false)]
		[InlineData(9, true)]
		public void ContainsNone_StreamingSources_EnumeratesOnceAndDisposes(int candidate, bool expected)
		{
			// Arrange.
			TrackingEnumerable<int> source = new(new[] { 1, 2, 3 });
			TrackingEnumerable<int> values = new(new[] { candidate });

			// Act.
			bool result = source.ContainsNone(values);

			// Assert.
			Assert.Equal(expected, result);
			Assert.Equal(1, source.EnumerationCount);
			Assert.Equal(1, values.EnumerationCount);
			Assert.Equal(1, source.DisposalCount);
			Assert.Equal(1, values.DisposalCount);
		}

		/// <summary>Uniqueness detects duplicate null elements and disposes on early exit.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void AreAllItemsUnique_DuplicateNull_DisposesBeforeReadingRemainder()
		{
			// Arrange.
			TrackingEnumerable<string?> source = new(new string?[] { null, null, "unused" });

			// Act.
			bool result = source.AreAllItemsUnique();

			// Assert.
			Assert.False(result);
			Assert.Equal(2, source.YieldCount);
			Assert.Equal(1, source.DisposalCount);
		}

		/// <summary>First and last comparisons support null sequence elements.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void IsFirstAndIsLast_NullEndpoints_UsesNullSafeEquality()
		{
			// Arrange.
			string?[] source = { null, "middle", null };

			// Act.
			bool first = source.IsFirst(null);
			bool last = source.IsLast(null);

			// Assert.
			Assert.True(first);
			Assert.True(last);
			Assert.False(source.IsFirst("middle"));
			Assert.False(source.IsLast("middle"));
		}

		/// <summary>Tracks iterator use without implementing collection fast paths.</summary>
		private sealed class TrackingEnumerable<T> : IEnumerable<T>
		{
			/// <summary>Underlying values to enumerate.</summary>
			private readonly IEnumerable<T> _values;

			/// <summary>Number of enumeration starts.</summary>
			public int EnumerationCount { get; private set; }

			/// <summary>Number of values yielded to consumers.</summary>
			public int YieldCount { get; private set; }

			/// <summary>Number of iterators that exited their protected scope.</summary>
			public int DisposalCount { get; private set; }

			/// <summary>Wraps a source sequence.</summary>
			public TrackingEnumerable(IEnumerable<T> values)
			{
				_values = values;
			}

			/// <summary>Enumerates values and records cleanup, including early disposal.</summary>
			public IEnumerator<T> GetEnumerator()
			{
				EnumerationCount++;
				try
				{
					foreach (T value in _values)
					{
						YieldCount++;
						yield return value;
					}
				}
				finally
				{
					DisposalCount++;
				}
			}

			/// <inheritdoc/>
			IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
		}
	}
}
