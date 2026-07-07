using Elephant.UnityLibrary.Common;

namespace UnityLibraryTests.StringOperationsTests
{
	/// <summary>
	/// <see cref="StringOperations.CountUnicodeCharacters"/> tests.
	/// </summary>
	public class CountUnicodeCharactersTests
	{
		#region Normal Cases

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should return correct count for ASCII string.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenAsciiString_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "Hello World";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(11, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should return correct count for string with numbers.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenStringHasNumbers_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "ABC123";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(6, result);
		}

		#endregion

		#region Unicode and Emoji Cases

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count emoji as single characters.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasEmoji_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "😀😁😂🤣😊";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(5, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count combined emoji correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasCombinedEmoji_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "👨‍👩‍👧‍👦"; // Family emoji (7 code units, but 1 grapheme)

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			// Note: This counts code points, not graphemes.
			// The family emoji is composed of multiple code points.
			// This test verifies the code point count, not grapheme count.
			Assert.Equal(7, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count Unicode characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasUnicode_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "Hello 世界";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(8, result); // H,e,l,l,o, ,世,界 = 8
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count Greek characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasGreek_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "Hello Σωκράτης";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(14, result); // Hello (5) + space (1) + Σωκράτης (8) = 14
		}

		#endregion

		#region Surrogate Pair Cases

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should correctly count surrogate pairs as single characters.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasSurrogatePairs_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "A😀B😁C";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			// A, 😀, B, 😁, C = 5 characters
			Assert.Equal(5, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count multiple surrogate pairs correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasMultipleSurrogatePairs_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "😀😁😂🤣😊";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(5, result);
		}

		#endregion

		#region Edge Cases - Empty and Whitespace

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should return 0 for empty string.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputIsEmpty_ReturnsZero()
		{
			// Arrange.
			string input = "";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(0, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should return correct count for whitespace.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputIsWhitespace_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "   ";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(3, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count tab characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasTabs_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "Hello\tWorld";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(11, result); // Hello (5) + tab (1) + World (5) = 11
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count newline characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasNewlines_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "Line1\nLine2\nLine3";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(17, result); // Line1(5) + \n(1) + Line2(5) + \n(1) + Line3(5) = 17
		}

		#endregion

		#region Special Characters

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count special characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasSpecialCharacters_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "!@#$%^&*()";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(10, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count currency symbols correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasCurrencySymbols_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "$€£¥₩";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(5, result);
		}

		#endregion

		#region Case Sensitivity

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should count lowercase and uppercase characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputHasMixedCase_ReturnsCorrectCount()
		{
			// Arrange.
			string input = "AbCdEfG";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(7, result);
		}

		#endregion

		#region Null Handling

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should throw ArgumentNullException when input is null.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputIsNull_ThrowsArgumentNullException()
		{
			// Arrange.
			string? input = null;

			// Act & Assert.
			Assert.Throws<ArgumentNullException>(() => StringOperations.CountUnicodeCharacters(input!));
		}

		#endregion

		#region Performance / Large Strings

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should handle large strings efficiently.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputIsLarge_ReturnsCorrectCount()
		{
			// Arrange.
			string input = new string('a', 10000);

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(10000, result);
		}

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should handle large strings with surrogate pairs.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenInputIsLargeWithEmoji_ReturnsCorrectCount()
		{
			// Arrange.
			string input = string.Concat(Enumerable.Repeat("😀", 1000));

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);

			// Assert.
			Assert.Equal(1000, result);
		}

		#endregion

		#region StringInfo Comparison (Verification)

		/// <summary>
		/// <see cref="StringOperations.CountUnicodeCharacters(string)"/> should match StringInfo's TextElementCount for simple cases.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void CountUnicodeCharacters_WhenSimpleString_MatchesStringInfoTextElementCount()
		{
			// Arrange.
			string input = "Hello World 😀";

			// Act.
			int result = StringOperations.CountUnicodeCharacters(input);
			int stringInfoCount = new System.Globalization.StringInfo(input).LengthInTextElements;

			// Assert.
			Assert.Equal(stringInfoCount, result);
		}

		#endregion
	}
}