using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>Null-safe range operators and tolerance-based hash consistency.</summary>
	public class RangeEqualityRegressionTests
	{
		/// <summary>Missing ranges compare equally only to another missing range.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(true, true, true)]
		[InlineData(true, false, false)]
		[InlineData(false, true, false)]
		[InlineData(false, false, true)]
		public void FloatEquality_NullOperands_ReturnsExpected(bool leftMissing, bool rightMissing, bool expected)
		{
			// Arrange.
			FloatRangeValue? left = leftMissing ? null : new FloatRangeValue(1f, 0f, 2f);
			FloatRangeValue? right = rightMissing ? null : new FloatRangeValue(1f, 0f, 2f);

			// Act.
			bool equal = left! == right!;
			bool unequal = left! != right!;

			// Assert.
			Assert.Equal(expected, equal);
			Assert.Equal(!expected, unequal);
		}

		/// <summary>A missing range is unequal to a scalar, including zero.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ScalarEquality_NullRanges_ReturnsFalse()
		{
			// Arrange.
			FloatRangeValue? floating = null;
			IntRangeValue? integer = null;

			// Act.
			bool floatEqual = floating! == 0f;
			bool floatUnequal = floating! != 0f;
			bool intEqual = integer! == 0;
			bool intUnequal = integer! != 0;

			// Assert.
			Assert.False(floatEqual);
			Assert.True(floatUnequal);
			Assert.False(intEqual);
			Assert.True(intUnequal);
		}

		/// <summary>Operators retain exact numeric equality rather than approximate equality.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(1f, 1f, true)]
		[InlineData(1f, 1.000001f, false)]
		[InlineData(float.NaN, float.NaN, false)]
		[InlineData(float.PositiveInfinity, float.PositiveInfinity, true)]
		public void FloatEquality_NumericValues_PreservesExactSemantics(float first, float second, bool expected)
		{
			// Arrange.
			FloatRangeValue left = new(first, float.NegativeInfinity, float.PositiveInfinity);
			FloatRangeValue right = new(second, float.NegativeInfinity, float.PositiveInfinity);

			// Act.
			bool equal = left == right;
			bool scalarEqual = left == second;

			// Assert.
			Assert.Equal(expected, equal);
			Assert.Equal(expected, scalarEqual);
			Assert.Equal(!expected, left != right);
		}

		/// <summary>Approximately equal values can be found in hash collections.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void GetHashCode_ApproximatelyEqualRanges_AllowsHashLookup()
		{
			// Arrange.
			FloatRangeValue first = new(0f, -1f, 1f);
			FloatRangeValue second = new(FloatRangeValue.Tolerance / 2f, -1f, 1f);
			HashSet<FloatRangeValue> values = new() { first };

			// Act.
			bool found = values.Contains(second);

			// Assert.
			Assert.True(first.Equals(second));
			Assert.Equal(first.GetHashCode(), second.GetHashCode());
			Assert.True(found);
		}
	}
}
