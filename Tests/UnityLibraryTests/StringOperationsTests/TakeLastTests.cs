using Elephant.UnityLibrary.Common;

namespace UnityLibraryTests.StringOperationsTests
{
	/// <summary>
	/// <see cref="StringOperations.TakeLast"/> tests.
	/// </summary>
	public class TakeLastTests
	{
		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return the last N characters when string length exceeds N.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenStringLongerThanLength_ReturnsLastNCharacters()
		{
			// Arrange.
			string input = "Hello World";
			int length = 5;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("World", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return null when input is null.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputIsNull_ReturnsNull()
		{
			// Arrange.
			string? input = null;
			int length = 5;

			// Act.
			string result = StringOperations.TakeLast(input!, length);

			// Assert.
			Assert.Null(result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should throw ArgumentOutOfRangeException when length is negative.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenLengthIsNegative_ThrowsArgumentOutOfRangeException()
		{
			// Arrange.
			string input = "Hello";
			int length = -1;

			// Act & Assert.
			Assert.Throws<ArgumentOutOfRangeException>(() => StringOperations.TakeLast(input, length));
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return the full string when length equals string length.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenLengthEqualsStringLength_ReturnsFullString()
		{
			// Arrange.
			string input = "Hello";
			int length = 5;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("Hello", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return the full string when length exceeds string length.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenLengthExceedsStringLength_ReturnsFullString()
		{
			// Arrange.
			string input = "Hello";
			int length = 10;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("Hello", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return empty string when length is 0.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenLengthIsZero_ReturnsEmptyString()
		{
			// Arrange.
			string input = "Hello World";
			int length = 0;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return last character when length is 1.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenLengthIsOne_ReturnsLastCharacter()
		{
			// Arrange.
			string input = "Hello";
			int length = 1;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("o", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return empty string when input is empty.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputIsEmpty_ReturnsEmptyString()
		{
			// Arrange.
			string input = "";
			int length = 5;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should return whitespace when input is whitespace.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputIsWhitespace_ReturnsWhitespace()
		{
			// Arrange.
			string input = "   ";
			int length = 2;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("  ", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should handle unicode characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputHasUnicode_ReturnsLastNUnicodeCharacters()
		{
			// Arrange.
			string input = "Hello 世界";
			int length = 3;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal(" 世界", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should handle emoji characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputHasEmoji_ReturnsLastNCharacters()
		{
			// Arrange.
			string input = "😀😁😂🤣😊";
			int length = 3;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("😂🤣😊", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should handle strings with newlines correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputHasNewlines_ReturnsLastNCharacters()
		{
			// Arrange.
			string input = "Line1\nLine2\nLine3";
			int length = 7;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("2\nLine3", result);  // Fixed: 7 characters.
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should handle strings with tabs correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputHasTabs_ReturnsLastNCharacters()
		{
			// Arrange.
			string input = "Hello\tWorld";
			int length = 6;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal("\tWorld", result);  // 6 characters (tab + 5 letters).
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should be idempotent when called multiple times.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenCalledMultipleTimes_ReturnsSameResult()
		{
			// Arrange.
			string input = "Hello World";
			int length = 5;

			// Act.
			string result1 = StringOperations.TakeLast(input, length);
			string result2 = StringOperations.TakeLast(result1, length);
			string result3 = StringOperations.TakeLast(result2, length);

			// Assert.
			Assert.Equal("World", result1);
			Assert.Equal("World", result2);
			Assert.Equal("World", result3);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should handle large strings efficiently.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenInputIsLarge_ReturnsLastNCharacters()
		{
			// Arrange.
			string input = new string('a', 10000);
			int length = 5000;

			// Act.
			string result = StringOperations.TakeLast(input, length);

			// Assert.
			Assert.Equal(length, result.Length);
			Assert.All(result, c => Assert.Equal('a', c));
		}

		/// <summary>
		/// <see cref="StringOperations.TakeLast(string, int)"/> should throw ArgumentOutOfRangeException with correct parameter name when length is negative.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeLast_WhenLengthIsNegative_ThrowsArgumentOutOfRangeExceptionWithCorrectParamName()
		{
			// Arrange.
			string input = "Hello";
			int length = -1;

			// Act.
			Action act = () => StringOperations.TakeLast(input, length);

			// Assert.
			var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
			Assert.Equal("length", exception.ParamName);
		}
	}
}