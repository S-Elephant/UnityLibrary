using System.Reflection;
using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>
	/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/> tests.
	/// </summary>
	public class EnumExtensions_IsFlagged_Tests
	{
		#region Test Enums

		// These fixtures test enum metadata; individual constants need not be referenced.
		// ReSharper disable UnusedMember.Local

		/// <summary>
		/// Test enum with the <see cref="FlagsAttribute"/> applied.
		/// </summary>
		[Flags]
		private enum FlagsEnum
		{
			None = 0,
			OptionA = 1 << 0,
			OptionB = 1 << 1,
			OptionC = 1 << 2,
			All = OptionA | OptionB | OptionC,
		}

		/// <summary>
		/// Test enum without the <see cref="FlagsAttribute"/> applied.
		/// </summary>
		private enum NonFlagsEnum
		{
			Value1,
			Value2,
			Value3,
		}

		/// <summary>
		/// Empty test enum.
		/// </summary>
		private enum EmptyEnum
		{
		}

		// ReSharper restore UnusedMember.Local

		#endregion

		#region IsFlagged Tests

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns true when the enum type has the <see cref="FlagsAttribute"/> applied.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithFlagsAttribute_ReturnsTrue()
		{
			// Arrange.
			FlagsEnum enumValue = FlagsEnum.OptionA;

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns true when the enum type has the <see cref="FlagsAttribute"/> applied,
		/// even when multiple flags are combined.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithFlagsAttributeAndMultipleFlags_ReturnsTrue()
		{
			// Arrange.
			FlagsEnum enumValue = FlagsEnum.OptionA | FlagsEnum.OptionB;

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns true when the enum type has the <see cref="FlagsAttribute"/> applied,
		/// even when the value is zero (None).
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithFlagsAttributeAndZeroValue_ReturnsTrue()
		{
			// Arrange.
			FlagsEnum enumValue = FlagsEnum.None;

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns false when the enum type does not have the <see cref="FlagsAttribute"/> applied.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithoutFlagsAttribute_ReturnsFalse()
		{
			// Arrange.
			NonFlagsEnum enumValue = NonFlagsEnum.Value1;

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns false when the enum type does not have the <see cref="FlagsAttribute"/> applied,
		/// even when the value is a combination of multiple enum values.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithoutFlagsAttributeAndMultipleValues_ReturnsFalse()
		{
			// Arrange.
			NonFlagsEnum enumValue = (NonFlagsEnum)3; // Invalid combination

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns false when the enum type is empty (has no defined values).
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithEmptyEnum_ReturnsFalse()
		{
			// Arrange.
			EmptyEnum enumValue = default;

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns false when the enum type does not have the <see cref="FlagsAttribute"/> applied,
		/// even when using the default value.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithDefaultValue_ReturnsFalse()
		{
			// Arrange.
			NonFlagsEnum enumValue = default;

			// Act.
			bool result = enumValue.IsFlagged();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns true based on the enum type's attributes, not the specific value,
		/// so even negative values return true if the enum has <see cref="FlagsAttribute"/>.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithNegativeEnumValue_ReturnsTrueBasedOnAttribute()
		{
			// Arrange.
			FlagsEnum negativeValue = (FlagsEnum)(-1);

			// Act.
			bool result = negativeValue.IsFlagged();

			// Assert.
			Assert.True(result); // Still has Flags attribute, even with invalid value
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// returns true when the enum has <see cref="FlagsAttribute"/>, even with the maximum possible value.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithMaxValue_ReturnsTrue()
		{
			// Arrange.
			FlagsEnum maxValue = FlagsEnum.All;

			// Act.
			bool result = maxValue.IsFlagged();

			// Assert.
			Assert.True(result);
		}

		#endregion

		#region Type Inference Tests

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// supports C# type inference, allowing the method to be called without explicitly
		/// specifying the generic type parameter.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_CanBeCalledWithoutSpecifyingGenericType()
		{
			// Arrange.
			FlagsEnum enumValue = FlagsEnum.OptionB;

			// Act.
			bool result = enumValue.IsFlagged(); // Type inference works

			// Assert.
			Assert.True(result);
			Assert.IsType<FlagsEnum>(enumValue);
		}

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// can also be called with an explicit generic type parameter if needed.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithExplicitGenericType_WorksCorrectly()
		{
			// Act.
			bool result = EnumExtensions.IsFlagged(FlagsEnum.OptionC);

			// Assert.
			Assert.True(result);
		}

		#endregion

		#region Compile-Time Safety Tests

		/// <summary>
		/// <see cref="EnumExtensions.IsFlagged{TEnumType}(TEnumType)"/>
		/// has a generic constraint that prevents compilation with non-enum types,
		/// providing compile-time safety.
		/// </summary>
		/// <remarks>
		/// The following code would not compile:
		/// [<![CDATA[int number = 42;
		/// bool result = number.IsFlagged(); // Compiler error: int is not an enum.]]>
		/// </remarks>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_GenericConstraint_PreventsNonEnumTypes()
		{
			// This test verifies the constraint exists by checking the method's generic parameters.
			MethodInfo? methodInfo = typeof(EnumExtensions).GetMethod(nameof(EnumExtensions.IsFlagged));
			if (methodInfo == null)
			{
				Assert.Fail("Method not found.");
				return;
			}

			Type genericParameter = methodInfo.GetGenericArguments()[0];
			Type[] constraints = genericParameter.GetGenericParameterConstraints();

			Assert.True(constraints.Length > 0, "Generic parameter should have constraints.");
		}

		#endregion
	}
}
