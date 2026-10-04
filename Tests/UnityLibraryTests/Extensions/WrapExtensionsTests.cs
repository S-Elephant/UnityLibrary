using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>Wrapping preserves documented boundaries without overflow or long loops.</summary>
	public class WrapExtensionsTests
	{
		/// <summary>Wrapping handles normal and extreme integer inputs.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(26, 10, 5, 6)]
		[InlineData(10, 10, 5, 10)]
		[InlineData(4, 10, 5, 5)]
		[InlineData(12, 5, 5, 5)]
		[InlineData(int.MaxValue, 1, 0, 1)]
		[InlineData(int.MaxValue, 0, int.MinValue, -1)]
		[InlineData(int.MaxValue, int.MaxValue, int.MinValue, int.MaxValue)]
		public void Wrap_Boundaries_ReturnsExpected(int value, int max, int min, int expected)
		{
			// Arrange & Act.
			int result = value.Wrap(max, min);
			int? nullableResult = ((int?)value).Wrap(max, min);

			// Assert.
			Assert.Equal(expected, result);
			Assert.Equal(expected, nullableResult);
		}

		/// <summary>One-based wrapping retains nullable behavior.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void RecycleOne_NullAndMaximum_PreservesContract()
		{
			// Arrange.
			int? missing = null;

			// Act.
			int result = int.MaxValue.RecycleOne(2);
			int? nullableResult = missing.RecycleOne(2);

			// Assert.
			Assert.Equal(2, result);
			Assert.Null(nullableResult);
			Assert.Null(missing.Wrap(2));
		}
	}
}
