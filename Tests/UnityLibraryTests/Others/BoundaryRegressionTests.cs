using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>Numeric formatter and range boundaries.</summary>
	public class BoundaryRegressionTests
	{
		/// <summary>The formatter supports the entire long range without saturating the largest suffix.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(long.MinValue, 1, "-9223.3q")]
		[InlineData(long.MaxValue, 1, "9223.3q")]
		[InlineData(long.MinValue, 15, "-9223.372036854775808q")]
		[InlineData(long.MaxValue, 15, "9223.372036854775807q")]
		[InlineData(1_000_000_000_000_000_000L, 1, "1000q")]
		public void Format_LongExtremes_PreservesMagnitude(long value, int decimals, string expected)
		{
			// Arrange.
			NumberFormatter formatter = new();

			// Act.
			string result = formatter.Format(value, maxDecimals: decimals);

			// Assert.
			Assert.Equal(expected, result);
		}

		/// <summary>Integer range percentage calculations cannot overflow intermediate subtraction.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, int.MinValue)]
		[InlineData(1f, int.MaxValue)]
		[InlineData(-1f, int.MinValue)]
		[InlineData(2f, int.MaxValue)]
		public void Percentage_FullIntegerRange_ClampsToEndpoints(float percentage, int expected)
		{
			// Arrange.
			IntRangeValue range = new(0, int.MinValue, int.MaxValue);
			float before = range.Percentage;

			// Act.
			range.Percentage = percentage;

			// Assert.
			Assert.Equal(0.5f, before, 0.0001f);
			Assert.Equal(expected, range.Value);
		}

		/// <summary>Null equality checks do not dereference missing range values.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Equality_NullRange_IsNullSafe()
		{
			// Arrange.
			IntRangeValue? missing = null;
			IntRangeValue? alsoMissing = null;
			IntRangeValue present = new(1, 0, 2);

			// Act.
			bool equal = present == missing!;
			bool bothMissing = missing! == alsoMissing!;

			// Assert.
			Assert.False(equal);
			Assert.True(bothMissing);
		}
	}
}
