#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Elephant.UnityLibrary.Common
{
	/// <summary>
	/// String operations.
	/// </summary>
	public static class StringOperations
	{
		/// <summary>
		/// Returns a new string with the first character being capitalized.
		/// This will not lower everything else and it will not capitalize the first character of every string.
		/// If <paramref name="stringToCapitalize"/> is an empty string then it will return just that.
		/// </summary>
		public static string CapitalizeFirstChar(string stringToCapitalize)
		{
			if (stringToCapitalize.Length > 1)
				return char.ToUpper(stringToCapitalize[0]) + stringToCapitalize.Substring(1);

			return stringToCapitalize.ToUpper();
		}

		/// <summary>
		/// Returns a new string with the first character being capitalized.
		/// This will not lower everything else and it will not capitalize the first character of every string.
		/// If <paramref name="stringToCapitalize"/> is null or an empty string then it will return just that.
		/// </summary>
		public static string? CapitalizeFirstCharNullable(string? stringToCapitalize)
		{
			if (stringToCapitalize == null)
				return null;

			return CapitalizeFirstChar(stringToCapitalize);
		}

		/// <summary>
		/// Converts the given string value to a boolean representation.
		/// </summary>
		/// <param name="value">The string value to convert.</param>
		/// <returns>
		/// Returns <c>true</c> if the string value represents true ("true", "1"), <c>false</c> if the string value represents false ("false", "0" or an empty string), otherwise <c>false</c>.
		/// Null values are considered to be false.
		/// </returns>
		public static bool ConvertToBool(string? value)
		{
			// Null is considered to be false.
			if (value == null)
				return false;

			// Try to parse "true" and "false" strings.
			if (bool.TryParse(value, out bool result))
				return result;

			// Try to parse "1" and "0" strings.
			if (value == "1" || value == "0")
				return value == "1";

			// Empty string.
			if (string.IsNullOrEmpty(value))
				return false;

			// If none of the above, return false.
			return false;
		}

		/// <summary>
		/// Counts the number of Unicode characters (code points) in a string.
		/// </summary>
		/// <param name="value">String to count characters in.</param>
		/// <returns>Number of Unicode characters in the string.</returns>
		public static int CountUnicodeCharacters(string value)
		{
			// Sanity check.
			if (value == null)
				throw new ArgumentNullException(nameof(value));

			int count = 0;
			for (int i = 0; i < value.Length; i++)
			{
				// Count a valid surrogate pair once and unmatched code units individually.
				if (char.IsHighSurrogate(value[i]) && i + 1 < value.Length && char.IsLowSurrogate(value[i + 1]))
					i++;
				count++;
			}
			return count;
		}

		/// <summary>
		/// Encloses <paramref name="value"/> with <paramref name="encloser"/>. Will do nothing if it's already encased in <paramref name="encloser"/>.
		/// </summary>
		public static string EncloseByIfNotAlready(string value, char encloser)
		{
			if (value.Length == 0)
				return new string(encloser, 2);

			if (value[0] != encloser)
			{
				if (value.Last() != encloser)
					return $"{encloser}{value}{encloser}";
				return encloser + value;
			}

			if (value.Last() != encloser)
				return value + encloser;

			return value;
		}

		/// <summary>
		/// Join strings together using a separator.
		/// There's no leading and no trailing separator.
		/// When joining, it will prevent double adjoining separators at the join-spots.
		/// </summary>
		/// <param name="separatorChar">The separator character.</param>
		/// <param name="stringsToCombine">The strings to combine.</param>
		/// <returns>The joined string or an empty string if there was nothing to join.</returns>
		public static string Join(char separatorChar, params string?[] stringsToCombine)
		{
			if (!stringsToCombine.Any())
				return string.Empty;

			List<string> strippedStringsToCombine = new();
			for (int i = 0; i < stringsToCombine.Length; i++)
			{
				if (stringsToCombine[i] != null)
#pragma warning disable SA1011 // Closing square brackets should be spaced correctly
					strippedStringsToCombine.Add(stringsToCombine[i]!.Trim(separatorChar));
#pragma warning restore SA1011 // Closing square brackets should be spaced correctly
			}

			return string.Join(separatorChar.ToString(), strippedStringsToCombine);
		}

		/// <summary>
		/// Join strings together using a separator.
		/// There's a leading separator but no trailing separator.
		/// When joining, it will prevent double adjoining separators at the join-spots.
		/// </summary>
		/// <param name="separatorChar">The separator character.</param>
		/// <param name="stringsToCombine">The strings to combine.</param>
		/// <returns>The joined string or just a separator if there was nothing to join.</returns>
		public static string JoinWithLeading(char separatorChar, params string?[] stringsToCombine)
		{
			return $"{separatorChar}{Join(separatorChar, stringsToCombine)}";
		}

		/// <summary>
		/// Join strings together using a separator.
		/// There's no leading separator but there's a trailing separator.
		/// When joining, it will prevent double adjoining separators at the join-spots.
		/// </summary>
		/// <param name="separatorChar">The separator character.</param>
		/// <param name="stringsToCombine">The strings to combine.</param>
		/// <returns>The joined string or just a separator if there was nothing to join.</returns>
		public static string JoinWithTrailing(char separatorChar, params string?[] stringsToCombine)
		{
			return $"{Join(separatorChar, stringsToCombine)}{separatorChar}";
		}

		/// <summary>
		/// Join strings together using a separator.
		/// There's both a leading and a trailing separator.
		/// When joining, it will prevent double adjoining separators at the join-spots.
		/// </summary>
		/// <param name="separatorChar">The separator character.</param>
		/// <param name="stringsToCombine">The strings to combine.</param>
		/// <returns>The joined string or a double separator if there was nothing to join.</returns>
		public static string JoinWithLeadingAndTrailing(char separatorChar, params string?[] stringsToCombine)
		{
			return $"{separatorChar}{Join(separatorChar, stringsToCombine)}{separatorChar}";
		}

		/// <summary>
		/// Remove <paramref name="substringToRemove"/> from <paramref name="source"/>.
		/// Does nothing if <paramref name="source"/> does not contain the <paramref name="substringToRemove"/>.
		/// Is case-sensitive and removes only the first occurrence.
		/// </summary>
		public static string RemoveSubstringFromString(string source, string substringToRemove)
		{
			int index = source.IndexOf(substringToRemove, StringComparison.Ordinal);

			return index < 0 ? source : source.Remove(index, substringToRemove.Length);
		}

		/// <summary>
		/// Removes all <paramref name="substringsToRemove"/> from <paramref name="source"/>.
		/// Does nothing if <paramref name="source"/> does not contain the <paramref name="substringsToRemove"/>.
		/// Is case-sensitive and removes only the first occurrence for each <paramref name="substringsToRemove"/> item.
		/// </summary>
		public static string RemoveSubstringsFromString(string source, IEnumerable<string> substringsToRemove)
		{
			foreach (string substringToRemove in substringsToRemove)
				source = RemoveSubstringFromString(source, substringToRemove);

			return source;
		}

		/// <summary>
		/// All new line delimiters.
		/// </summary>
		private static readonly string[] NewLineDelimiters = { "\r\n", "\n", "\r" };

		/// <summary>
		/// Split by new line.
		/// </summary>
		/// <param name="value">The value to split.</param>
		/// <param name="stringSplitOptions"><see cref="StringSplitOptions"/></param>
		/// <returns><paramref name="value"/> split by new lines using <paramref name="stringSplitOptions"/>.</returns>
		public static IEnumerable<string> SplitByNewLine(string value, StringSplitOptions stringSplitOptions = StringSplitOptions.None)
		{
			return value.Split(NewLineDelimiters, stringSplitOptions);
		}

		/// <summary>
		/// Takes the first N characters from a string.
		/// </summary>
		/// <param name="value">Input string to take characters from.</param>
		/// <param name="length">Number of characters to take from the start.</param>
		/// <returns>
		/// First <paramref name="length"/> characters of the string.
		/// Returns the full string if <paramref name="length"/> exceeds the string length.
		/// Returns the original string if null or empty.
		/// </returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="length"/> is negative.</exception>
		public static string TakeFirst(this string value, int length)
		{
			if (string.IsNullOrEmpty(value))
				return value;

			if (length < 0)
				throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");

			// Count actual Unicode characters and find the end index
			int charCount = 0;
			int index = 0;

			while (index < value.Length && charCount < length)
			{
				// Check if this is a high surrogate (start of surrogate pair)
				if (char.IsHighSurrogate(value[index]) && index + 1 < value.Length && char.IsLowSurrogate(value[index + 1]))
				{
					index += 2; // Skip the entire surrogate pair
				}
				else
				{
					index += 1; // Skip single character
				}
				charCount++;
			}

			return value.Substring(0, index);
		}

		/// <summary>
		/// Takes the last N characters from a string.
		/// </summary>
		/// <param name="value">Input string to take characters from.</param>
		/// <param name="length">Number of characters to take from the end.</param>
		/// <returns>
		/// last <paramref name="length"/> characters of the string.
		/// Returns the full string if <paramref name="length"/> exceeds the string length.
		/// Returns the original string if null or empty.
		/// </returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="length"/> is negative.</exception>
		public static string TakeLast(this string value, int length)
		{
			// Handle null/empty gracefully
			if (string.IsNullOrEmpty(value))
				return value;

			if (length < 0)
				throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");

			// Count total Unicode characters (code points)
			int totalChars = CountUnicodeCharacters(value);

			// If length exceeds total characters, return full string
			if (length >= totalChars)
				return value;

			// Walk from the end to find the start position
			int charsFound = 0;
			int index = value.Length;

			while (index > 0 && charsFound < length)
			{
				index--;

				// Check if we're at a low surrogate (second half of a surrogate pair)
				if (char.IsLowSurrogate(value[index]) && index > 0 && char.IsHighSurrogate(value[index - 1]))
				{
					index--; // Skip the high surrogate too
				}
				charsFound++;
			}

			return value.Substring(index);
		}

		/// <summary>
		/// Title-cases <paramref name="stringToTitleCase"/>.
		/// If <paramref name="stringToTitleCase"/> is an empty string then it will return just that.
		/// </summary>
		/// <param name="stringToTitleCase">String to title-case.</param>
		/// <returns>Title-cased string. For example: Turns "the LONG white dog." into "The Long White Dog.".</returns>
		/// <example>Turns "the long white dog." into "The Long White Dog.".</example>
		public static string ToTitleCase(string stringToTitleCase)
		{
			return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(stringToTitleCase.ToLower());
		}

		/// <summary>
		/// Title-cases <paramref name="stringToTitleCase"/>.
		/// If <paramref name="stringToTitleCase"/> is null or an empty string then it will return just that.
		/// </summary>
		/// <param name="stringToTitleCase">String to title-case.</param>
		/// <returns>Title-cased string. For example: Turns "the LONG white dog." into "The Long White Dog.". Returns null if <paramref name="stringToTitleCase"/> is null.</returns>
		/// <example>Turns "the long white dog." into "The Long White Dog.".</example>
		public static string? ToTitleCaseNullable(string? stringToTitleCase)
		{
			if (stringToTitleCase == null)
				return null;

			return ToTitleCase(stringToTitleCase);
		}
	}
}
