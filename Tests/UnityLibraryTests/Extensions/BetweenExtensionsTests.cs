using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>Inclusive and exclusive range boundaries.</summary>
	public class BetweenExtensionsTests
	{
		/// <summary>All range variants honor their specified endpoint inclusion.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(-1, 0, 10, false, false, false, false)]
		[InlineData(0, 0, 10, true, false, true, false)]
		[InlineData(5, 0, 10, true, true, true, true)]
		[InlineData(10, 0, 10, true, true, false, false)]
		[InlineData(11, 0, 10, false, false, false, false)]
		[InlineData(5, 5, 5, true, false, false, false)]
		[InlineData(5, 10, 0, false, false, false, false)]
		[InlineData(int.MinValue, int.MinValue, int.MaxValue, true, false, true, false)]
		[InlineData(int.MaxValue, int.MinValue, int.MaxValue, true, true, false, false)]
		public void IsBetween_IntegerBoundaries_RespectsInclusion(int value, int min, int max, bool inclusive, bool exclusiveInclusive, bool inclusiveExclusive, bool exclusive)
		{
			// Arrange & Act.
			bool defaultResult = value.IsBetween(min, max);
			bool ii = value.IsBetweenII(min, max);
			bool ei = value.IsBetweenEI(min, max);
			bool ie = value.IsBetweenIE(min, max);
			bool ee = value.IsBetweenEE(min, max);

			// Assert.
			Assert.Equal(inclusive, defaultResult);
			Assert.Equal(inclusive, ii);
			Assert.Equal(exclusiveInclusive, ei);
			Assert.Equal(inclusiveExclusive, ie);
			Assert.Equal(exclusive, ee);
		}

		/// <summary>Generic comparisons also support nonnumeric comparable values.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void IsBetween_DateTimeInsideRange_ReturnsTrue()
		{
			// Arrange.
			System.DateTime min = new(2026, 1, 1);
			System.DateTime value = new(2026, 1, 2);
			System.DateTime max = new(2026, 1, 3);

			// Act.
			bool result = value.IsBetweenEE(min, max);

			// Assert.
			Assert.True(result);
		}
	}
}
