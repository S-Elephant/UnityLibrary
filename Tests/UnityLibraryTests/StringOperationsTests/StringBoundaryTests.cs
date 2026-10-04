using Elephant.UnityLibrary.Common;

namespace UnityLibraryTests.StringOperationsTests
{
	/// <summary>Empty strings and unmatched UTF-16 surrogate boundaries.</summary>
	public class StringBoundaryTests
	{
		/// <summary>Empty strings can be enclosed like other strings.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void EncloseByIfNotAlready_EmptyString_ReturnsTwoEnclosers()
		{
			// Arrange.
			string source = string.Empty;

			// Act.
			string result = StringOperations.EncloseByIfNotAlready(source, '"');

			// Assert.
			Assert.Equal("\"\"", result);
		}

		/// <summary>Unmatched surrogates count as one code unit and remain individually sliceable.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_UnmatchedLowSurrogate_PreservesCountAndSlicing()
		{
			// Arrange.
			string source = "A" + (char)0xDC00;

			// Act.
			int count = StringOperations.CountUnicodeCharacters(source);
			string last = source.TakeLast(1);

			// Assert.
			Assert.Equal(2, count);
			Assert.Equal(new string((char)0xDC00, 1), last);
		}
	}
}
