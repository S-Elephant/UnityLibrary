using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>Collection behavior and single-pass enumeration regressions.</summary>
	public class CollectionRegressionTests
	{
		/// <summary>Seeded shuffling is reproducible and leaves the source unchanged.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Shuffle_SeededSequence_IsRepeatableAndPreservesSource()
		{
			// Arrange.
			int[] source = Enumerable.Range(0, 100).ToArray();
			IEnumerable<int> shuffled = EnumerableExtensions.Shuffle(source, 42);

			// Act.
			// Enumerate twice to verify the seeded sequence is repeatable.
			// ReSharper disable PossibleMultipleEnumeration
			int[] first = shuffled.ToArray();
			int[] second = shuffled.ToArray();
			// ReSharper restore PossibleMultipleEnumeration

			// Assert.
			Assert.Equal(first, second);
			Assert.Equal(source, first.OrderBy(value => value));
			Assert.Equal(Enumerable.Range(0, 100), source);
		}

		/// <summary>List shuffling mutates the same list without losing elements.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0)]
		[InlineData(1)]
		[InlineData(2)]
		[InlineData(100)]
		public void Shuffle_List_PreservesElementsAndInstance(int count)
		{
			// Arrange.
			List<int> list = Enumerable.Range(0, count).ToList();

			// Act.
			IList<int> result = list.Shuffle();

			// Assert.
			Assert.Same(list, result);
			Assert.Equal(Enumerable.Range(0, count), list.OrderBy(value => value));
		}

		/// <summary>ContainsAll consumes the source only once.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ContainsAll_SingleUseSource_FindsEveryRequestedValue()
		{
			// Arrange.
			int enumerations = 0;
			IEnumerable<int> Source()
			{
				if (++enumerations > 1)
					throw new InvalidOperationException("Source can only be enumerated once.");
				yield return 1;
				yield return 2;
			}

			// Act.
			bool result = Source().ContainsAll(new[] { 2, 1, 2 });

			// Assert.
			Assert.True(result);
			Assert.Equal(1, enumerations);
		}

		/// <summary>Checking for no required values does not enumerate the source.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ContainsAll_EmptyValues_DoesNotEnumerateSource()
		{
			// Arrange.
			IEnumerable<int> source = Enumerable.Range(0, 1).Select<int, int>(_ => throw new InvalidOperationException("Unnecessary enumeration."));

			// Act.
			bool result = source.ContainsAll(Array.Empty<int>());

			// Assert.
			Assert.True(result);
		}

		/// <summary>Uniqueness checks stop as soon as a duplicate is found.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void AreAllItemsUnique_DuplicatePrefix_DoesNotReadRemainingItems()
		{
			// Arrange.
			IEnumerable<int> Source()
			{
				yield return 1;
				yield return 1;
				throw new InvalidOperationException("Unnecessary enumeration.");
			}

			// Act.
			bool result = Source().AreAllItemsUnique();

			// Assert.
			Assert.False(result);
		}

		/// <summary>Random selection works with an iterator without mutating a collection.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void GetRandom_Iterator_ReturnsSourceElement()
		{
			// Arrange.
			IEnumerable<int> source = Enumerable.Range(10, 10).Where(value => value % 2 == 0);

			// Act.
			int result = source.GetRandom();

			// Assert.
			Assert.Contains(result, new[] { 10, 12, 14, 16, 18 });
		}

		/// <summary>Rough equality and inequality are complementary at the tolerance boundary.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, 0f)]
		[InlineData(1f, 1f)]
		[InlineData(1.1f, 1f)]
		public void AreRoughlyUnequal_ToleranceBoundary_ComplementsEquality(float value, float tolerance)
		{
			// Arrange & Act.
			bool equal = value.AreRoughlyEqual(0f, tolerance);
			bool unequal = value.AreRoughlyUnequal(0f, tolerance);

			// Assert.
			Assert.NotEqual(equal, unequal);
		}
	}
}
