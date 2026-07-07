using Elephant.UnityLibrary.Common;

namespace UnityLibraryTests.StringOperationsTests
{
	/// <summary>
	/// <see cref="StringOperations.TakeFirst"/> tests.
	/// </summary>
	public class TakeFirstTests
	{
		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return the first N characters when string length exceeds N.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenStringLongerThanLength_ReturnsFirstNCharacters()
		{
			// Arrange.
			string input = "Hello World";
			int length = 5;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("Hello", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return null when input is null.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenInputIsNull_ReturnsNull()
		{
			// Arrange.
			string? input = null;
			int length = 5;

			// Act.
			string result = StringOperations.TakeFirst(input!, length);

			// Assert.
			Assert.Null(result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should throw ArgumentOutOfRangeException when length is negative.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenLengthIsNegative_ThrowsArgumentOutOfRangeException()
		{
			// Arrange.
			string input = "Hello";
			int length = -1;

			// Act.
			Action act = () => StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Throws<ArgumentOutOfRangeException>(() => StringOperations.TakeFirst(input, length));
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return the full string when length equals string length.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenLengthEqualsStringLength_ReturnsFullString()
		{
			// Arrange.
			string input = "Hello";
			int length = 5;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("Hello", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return the full string when length exceeds string length.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenLengthExceedsStringLength_ReturnsFullString()
		{
			// Arrange.
			string input = "Hello";
			int length = 10;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("Hello", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return empty string when length is 0.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenLengthIsZero_ReturnsEmptyString()
		{
			// Arrange.
			string input = "Hello World";
			int length = 0;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return first character when length is 1.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenLengthIsOne_ReturnsFirstCharacter()
		{
			// Arrange.
			string input = "Hello";
			int length = 1;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("H", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return empty string when input is empty.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenInputIsEmpty_ReturnsEmptyString()
		{
			// Arrange.
			string input = "";
			int length = 5;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should return empty string when input is whitespace.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenInputIsWhitespace_ReturnsWhitespace()
		{
			// Arrange.
			string input = "   ";
			int length = 2;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("  ", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should handle unicode characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenInputHasUnicode_ReturnsFirstNUnicodeCharacters()
		{
			// Arrange.
			string input = "Hello 世界";
			int length = 6;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("Hello ", result);
		}

		/// <summary>
		/// <see cref="StringOperations.TakeFirst(string, int)"/> should handle emoji characters correctly.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void TakeFirst_WhenInputHasEmoji_ReturnsFirstNCharacters()
		{
			// Arrange.
			string input = "😀😁😂🤣😊";
			int length = 3;

			// Act.
			string result = StringOperations.TakeFirst(input, length);

			// Assert.
			Assert.Equal("😀😁😂", result);
		}
	}
}
