using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>
	/// <see cref="EnumExtensions"/> tests.
	/// </summary>
	public class EnumExtensionsTests
	{
		#region Test Enums

		// These fixtures test enum metadata; individual constants need not be referenced.
		// ReSharper disable UnusedMember.Local

		/// <summary>
		/// Flags enum for testing purposes.
		/// </summary>
		[Flags]
		private enum FlagsEnum
		{
			None = 0,
			A = 1 << 0,
			B = 1 << 1,
			C = 1 << 2,
			D = 1 << 3,
			All = A | B | C | D,
		}

		/// <summary>
		/// Non-flags enum for testing purposes.
		/// </summary>
		private enum NonFlagsEnum
		{
			Value1,
			Value2,
			Value3,
		}

		// ReSharper restore UnusedMember.Local

		#endregion

		#region AddFlags Tests

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// adds a single flag to the enum value.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void AddFlags_SingleFlag_AddsFlag()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A;

			// Act.
			FlagsEnum result = value.AddFlags(FlagsEnum.B);

			// Assert.
			Assert.Equal(FlagsEnum.A | FlagsEnum.B, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// adds multiple flags to the enum value when combined with bitwise OR.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void AddFlags_MultipleFlagsCombined_AddsAllFlags()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A;

			// Act.
			FlagsEnum result = value.AddFlags(FlagsEnum.B | FlagsEnum.C | FlagsEnum.D);

			// Assert..
			Assert.Equal(FlagsEnum.All, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// returns the same value when adding None (zero).
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void AddFlags_AddingNone_ReturnsSameValue()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A;

			// Act.
			FlagsEnum result = value.AddFlags(FlagsEnum.None);

			// Assert.
			Assert.Equal(value, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// adding a flag that is already set leaves the value unchanged.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void AddFlags_FlagAlreadySet_ValueUnchanged()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A | FlagsEnum.B;

			// Act.
			FlagsEnum result = value.AddFlags(FlagsEnum.A);

			// Assert.
			Assert.Equal(value, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// throws <see cref="ArgumentException"/> when the enum type does not have the Flags attribute.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void AddFlags_NonFlagsEnum_ThrowsArgumentException()
		{
			// Arrange.
			NonFlagsEnum value = NonFlagsEnum.Value1;

			// Act & Assert.
			ArgumentException ex = Assert.Throws<ArgumentException>(() => value.AddFlags(NonFlagsEnum.Value2));
			Assert.Contains("must have the FlagsAttribute", ex.Message);
		}

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// works with zero value enum (None) and adds flags.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void AddFlags_ZeroValue_AddsFlags()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.None;

			// Act.
			FlagsEnum result = value.AddFlags(FlagsEnum.A | FlagsEnum.B);

			// Assert.
			Assert.Equal(FlagsEnum.A | FlagsEnum.B, result);
		}

		#endregion

		#region RemoveFlags Tests

		/// <summary>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// removes a single flag from the enum value.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void RemoveFlags_SingleFlag_RemovesFlag()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A | FlagsEnum.B;

			// Act.
			FlagsEnum result = value.RemoveFlags(FlagsEnum.A);

			// Assert.
			Assert.Equal(FlagsEnum.B, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// removes multiple flags from the enum value when combined with bitwise OR.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void RemoveFlags_MultipleFlagsCombined_RemovesAllFlags()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.All;

			// Act.
			FlagsEnum result = value.RemoveFlags(FlagsEnum.A | FlagsEnum.B | FlagsEnum.C);

			// Assert.
			Assert.Equal(FlagsEnum.D, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// removing a flag that is not set leaves the value unchanged.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void RemoveFlags_FlagNotSet_ValueUnchanged()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A;

			// Act.
			FlagsEnum result = value.RemoveFlags(FlagsEnum.B);

			// Assert.
			Assert.Equal(value, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// removing None (zero) leaves the value unchanged.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void RemoveFlags_RemovingNone_ReturnsSameValue()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A | FlagsEnum.B;

			// Act.
			FlagsEnum result = value.RemoveFlags(FlagsEnum.None);

			// Assert.
			Assert.Equal(value, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// removing all flags results in None (zero).
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void RemoveFlags_RemoveAllFlags_ReturnsNone()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.All;

			// Act.
			FlagsEnum result = value.RemoveFlags(FlagsEnum.All);

			// Assert.
			Assert.Equal(FlagsEnum.None, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// throws <see cref="ArgumentException"/> when the enum type does not have the Flags attribute.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void RemoveFlags_NonFlagsEnum_ThrowsArgumentException()
		{
			// Arrange.
			NonFlagsEnum value = NonFlagsEnum.Value1;

			// Act & Assert.
			ArgumentException ex = Assert.Throws<ArgumentException>(() => value.RemoveFlags(NonFlagsEnum.Value2));
			Assert.Contains("must have the FlagsAttribute", ex.Message);
		}

		#endregion

		#region ToggleFlags Tests

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// toggles a single flag that is set, removing it.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_SingleFlagSet_RemovesFlag()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A | FlagsEnum.B;

			// Act.
			FlagsEnum result = value.ToggleFlags(FlagsEnum.A);

			// Assert.
			Assert.Equal(FlagsEnum.B, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// toggles a single flag that is not set, adding it.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_SingleFlagNotSet_AddsFlag()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A;

			// Act.
			FlagsEnum result = value.ToggleFlags(FlagsEnum.B);

			// Assert.
			Assert.Equal(FlagsEnum.A | FlagsEnum.B, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// toggles multiple flags when combined with bitwise OR.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_MultipleFlagsCombined_TogglesAllFlags()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A | FlagsEnum.C;

			// Act.
			FlagsEnum result = value.ToggleFlags(FlagsEnum.A | FlagsEnum.B | FlagsEnum.D);

			// Assert.
			// A was set -> removed, B was not set -> added, D was not set -> added, C stays
			Assert.Equal(FlagsEnum.B | FlagsEnum.C | FlagsEnum.D, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// toggling None (zero) leaves the value unchanged.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_TogglingNone_ReturnsSameValue()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A | FlagsEnum.B;

			// Act.
			FlagsEnum result = value.ToggleFlags(FlagsEnum.None);

			// Assert.
			Assert.Equal(value, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// toggling All flags inverts all set flags.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_ToggleAll_ReturnsNone()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.All;

			// Act.
			FlagsEnum result = value.ToggleFlags(FlagsEnum.All);

			// Assert.
			Assert.Equal(FlagsEnum.None, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// toggling All flags when value is None sets All.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_ToggleAllOnNone_ReturnsAll()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.None;

			// Act.
			FlagsEnum result = value.ToggleFlags(FlagsEnum.All);

			// Assert.
			Assert.Equal(FlagsEnum.All, result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// throws <see cref="ArgumentException"/> when the enum type does not have the Flags attribute.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void ToggleFlags_NonFlagsEnum_ThrowsArgumentException()
		{
			// Arrange.
			NonFlagsEnum value = NonFlagsEnum.Value1;

			// Act & Assert.
			ArgumentException ex = Assert.Throws<ArgumentException>(() => value.ToggleFlags(NonFlagsEnum.Value2));
			Assert.Contains("must have the FlagsAttribute", ex.Message);
		}

		#endregion

		#region Chain Operations Tests

		/// <summary>
		/// <see cref="EnumExtensions.AddFlags{TEnum}(TEnum, TEnum)"/>
		/// <see cref="EnumExtensions.RemoveFlags{TEnum}(TEnum, TEnum)"/>
		/// and <see cref="EnumExtensions.ToggleFlags{TEnum}(TEnum, TEnum)"/>
		/// can be chained together.
		/// </summary>
		[Fact]
		[Trait("Speed", "VeryFast")]
		public void FlagsOperations_Chained_ProducesExpectedResult()
		{
			// Arrange.
			FlagsEnum value = FlagsEnum.A;

			// Act.
			FlagsEnum result = value
				.AddFlags(FlagsEnum.B | FlagsEnum.C)
				.RemoveFlags(FlagsEnum.A)
				.ToggleFlags(FlagsEnum.D);

			// Assert.
			// Start: A
			// Add B|C -> A|B|C
			// Remove A -> B|C
			// Toggle D -> B|C|D
			Assert.Equal(FlagsEnum.B | FlagsEnum.C | FlagsEnum.D, result);
		}

		#endregion
	}
}
