using Elephant.UnityLibrary.Extensions;

namespace UnityLibraryTests.Extensions
{
	/// <summary>Flag operations preserve signed and unsigned high bits.</summary>
	public class SignedEnumFlagsTests
	{
		/// <summary>Signed flags using the sign bit and an all-bits mask.</summary>
		[Flags]
		private enum SignedFlags : long
		{
			/// <summary>No flags.</summary>
			None = 0,

			/// <summary>Low bit.</summary>
			Low = 1,

			/// <summary>Sign bit.</summary>
			High = long.MinValue,

			/// <summary>Every bit.</summary>
			All = -1,
		}

		/// <summary>Unsigned flags can use values above long.MaxValue.</summary>
		[Flags]
		private enum UnsignedFlags : ulong
		{
			/// <summary>Low bit.</summary>
			Low = 1,

			/// <summary>High bit.</summary>
			High = 1UL << 63,
		}

		/// <summary>Negative enum values retain all bits during flag operations.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FlagOperations_SignedHighBit_PreserveBits()
		{
			// Arrange.
			SignedFlags value = SignedFlags.High;

			// Act.
			SignedFlags added = value.AddFlags(SignedFlags.Low);
			SignedFlags removed = added.RemoveFlags(SignedFlags.High);
			SignedFlags toggled = SignedFlags.All.ToggleFlags(SignedFlags.All);

			// Assert.
			Assert.Equal(SignedFlags.High | SignedFlags.Low, added);
			Assert.Equal(SignedFlags.Low, removed);
			Assert.Equal(SignedFlags.None, toggled);
		}

		/// <summary>Unsigned high bits retain their original meaning.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void FlagOperations_UnsignedHighBit_PreserveBits()
		{
			// Arrange.
			UnsignedFlags value = UnsignedFlags.High;

			// Act.
			UnsignedFlags result = value.AddFlags(UnsignedFlags.Low).RemoveFlags(UnsignedFlags.Low);

			// Assert.
			Assert.Equal(value, result);
		}
	}
}
