using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>
	/// <see cref="Elephant.UnityLibrary.Extensions.EnumerableExtensions"/> tests.
	/// </summary>
	public class EnumerableExtensionsTests
	{
		/// <summary>
		/// <see cref="Elephant.UnityLibrary.Extensions.EnumerableExtensions.GetRandom{T}(IEnumerable{T})"/>
		/// throws an <see cref="InvalidOperationException"/> if used on an empty enumerable.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void EmptyGetRandomThrows()
		{
			// Arrange.
#pragma warning disable SA1010 // Opening square brackets should be spaced correctly. False positive.
			IEnumerable<int> emptyEnumerable = [];
#pragma warning restore SA1010 // Opening square brackets should be spaced correctly.

			// Act & Assert.
			Assert.Throws<InvalidOperationException>(() => emptyEnumerable.GetRandom());
		}

		/// <summary>
		/// <see cref="Elephant.UnityLibrary.Extensions.EnumerableExtensions.GetRandom{T}(IEnumerable{T})"/>
		/// throws an <see cref="InvalidOperationException"/> if used on a null value.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void NullGetRandomThrows()
		{
			// Arrange.
			IEnumerable<int>? emptyEnumerable = null;

			// Act & Assert.
			Assert.Throws<ArgumentNullException>(() => emptyEnumerable!.GetRandom());
		}
	}
}
