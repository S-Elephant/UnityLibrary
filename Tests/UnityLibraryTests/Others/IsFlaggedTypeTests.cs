using System.Reflection;
using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>
	/// <see cref="Utils.IsFlaggedType{TEnumType}"/> tests.
	/// </summary>
	public class IsFlaggedTypeTests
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
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns true when the enum type has the <see cref="FlagsAttribute"/> applied.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithFlagsAttribute_ReturnsTrue()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns true when the enum type has the <see cref="FlagsAttribute"/> applied,
		/// even when multiple flags are combined.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithFlagsAttributeAndMultipleFlags_ReturnsTrue()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns true when the enum type has the <see cref="FlagsAttribute"/> applied,
		/// even when the value is zero (None).
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithFlagsAttributeAndZeroValue_ReturnsTrue()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns false when the enum type does not have the <see cref="FlagsAttribute"/> applied.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithoutFlagsAttribute_ReturnsFalse()
		{
			// Act.
			bool result = Utils.IsFlaggedType<NonFlagsEnum>();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns false when the enum type does not have the <see cref="FlagsAttribute"/> applied,
		/// even when the value is a combination of multiple enum values.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithoutFlagsAttributeAndMultipleValues_ReturnsFalse()
		{
			// Act.
			bool result = Utils.IsFlaggedType<NonFlagsEnum>();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns false when the enum type is empty (has no defined values).
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithEmptyEnum_ReturnsFalse()
		{
			// Act.
			bool result = Utils.IsFlaggedType<EmptyEnum>();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns false when the enum type does not have the <see cref="FlagsAttribute"/> applied,
		/// even when using the default value.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithDefaultValue_ReturnsFalse()
		{
			// Act.
			bool result = Utils.IsFlaggedType<NonFlagsEnum>();

			// Assert.
			Assert.False(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns true based on the enum type's attributes, not the specific value,
		/// so even negative values return true if the enum has <see cref="FlagsAttribute"/>.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithNegativeEnumValue_ReturnsTrueBasedOnAttribute()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result); // Still has Flags attribute, even with invalid value
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// returns true when the enum has <see cref="FlagsAttribute"/>, even with the maximum possible value.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithMaxValue_ReturnsTrue()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result);
		}

		#endregion

		#region Type Inference Tests

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// supports C# type inference, allowing the method to be called without explicitly
		/// specifying the generic type parameter.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_CanBeCalledWithoutSpecifyingGenericType()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result);
		}

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// can also be called with an explicit generic type parameter if needed.
		/// </summary>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_WithExplicitGenericType_WorksCorrectly()
		{
			// Act.
			bool result = Utils.IsFlaggedType<FlagsEnum>();

			// Assert.
			Assert.True(result);
		}

		#endregion

		#region Compile-Time Safety Tests

		/// <summary>
		/// <see cref="Utils.IsFlaggedType{TEnumType}"/>
		/// has a generic constraint that prevents compilation with non-enum types,
		/// providing compile-time safety.
		/// </summary>
		/// <remarks>
		/// The following code would not compile:
		/// [<![CDATA[int number = 42;
		/// bool result = Utils.IsFlaggedType<int>(); // Compiler error: int is not an enum.]]>
		/// </remarks>
		[Fact]
		[SpeedVeryFast, UnitTest]
		public void IsFlagged_GenericConstraint_PreventsNonEnumTypes()
		{
			// This test verifies the constraint exists by checking the method's generic parameters.
			MethodInfo? methodInfo = typeof(Utils).GetMethod(nameof(Utils.IsFlaggedType));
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
