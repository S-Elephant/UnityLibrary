using Elephant.UnityLibrary.Clockworks;

namespace UnityLibraryTests.Clockworks
{
	/// <summary>Calendar boundaries and continuous daylight intensity.</summary>
	public class VirtualTimeManagerTests
	{
		/// <summary>Adding and subtracting zero preserves the default date.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void DayArithmetic_Zero_PreservesDefaultDate()
		{
			// Arrange.
			VirtualTimeManager clock = new();

			// Act.
			clock.AddDays(0);
			clock.SubtractDays(0);

			// Assert.
			Assert.Equal(2024, clock.Year);
			Assert.Equal(1, clock.Month);
			Assert.Equal(1, clock.Day);
			Assert.Equal("01-01-2024", clock.ToDateEuropeanFormat());
			Assert.Equal("01/01/2024", clock.ToDateUsFormat());
		}

		/// <summary>One-based days roll correctly across months and years.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(1, 1, 31, 2024, 2, 1)]
		[InlineData(12, 31, 1, 2025, 1, 1)]
		[InlineData(1, 1, -1, 2023, 12, 31)]
		[InlineData(3, 1, -1, 2024, 2, 28)]
		[InlineData(1, 1, 365, 2025, 1, 1)]
		public void AddDays_Boundary_RollsAndReverses(int month, int day, int days, int yearExpected, int monthExpected, int dayExpected)
		{
			// Arrange.
			VirtualTimeManager clock = new(month: month, day: day);

			// Act.
			clock.AddDays(days);

			// Assert.
			Assert.Equal((yearExpected, monthExpected, dayExpected), (clock.Year, clock.Month, clock.Day));

			// Act.
			clock.SubtractDays(days);

			// Assert.
			Assert.Equal((2024, month, day), (clock.Year, clock.Month, clock.Day));
		}

		/// <summary>Midnight arithmetic preserves the one-based calendar.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void AddSeconds_YearBoundary_RollsAndReverses()
		{
			// Arrange.
			VirtualTimeManager clock = new(month: 12, day: 31, hour: 23, minute: 59, second: 59);

			// Act.
			clock.AddSeconds(1);

			// Assert.
			Assert.Equal((2025, 1, 1, 0, 0, 0f), (clock.Year, clock.Month, clock.Day, clock.Hour, clock.Minute, clock.Second));

			// Act.
			clock.SubtractSeconds(1);

			// Assert.
			Assert.Equal((2024, 12, 31, 23, 59, 59f), (clock.Year, clock.Month, clock.Day, clock.Hour, clock.Minute, clock.Second));
		}

		/// <summary>Season lookup uses the stored one-based calendar day directly.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(3, 20, SeasonType.Winter)]
		[InlineData(3, 21, SeasonType.Spring)]
		[InlineData(6, 21, SeasonType.Summer)]
		[InlineData(9, 22, SeasonType.Fall)]
		[InlineData(12, 21, SeasonType.Winter)]
		public void CurrentSeason_Transition_UsesCalendarDay(int month, int day, SeasonType expected)
		{
			// Arrange.
			VirtualTimeManager clock = new(month: month, day: day);

			// Act.
			SeasonType actual = clock.CurrentSeason();

			// Assert.
			Assert.Equal(expected, actual);
			Assert.Equal(expected, VirtualTimeManager.Season(month, day));
		}

		/// <summary>Night stays at minimum intensity without a sunset spike.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, 0.2f)]
		[InlineData(5.99f, 0.2f)]
		[InlineData(6f, 0.2f)]
		[InlineData(12f, 0.8f)]
		[InlineData(18f, 0.2f)]
		[InlineData(18.1f, 0.2f)]
		[InlineData(23.99f, 0.2f)]
		public void LightIntensity_DayBoundary_HasExpectedIntensity(float hour, float expected)
		{
			// Arrange.
			VirtualTimeManager clock = new() { IntensityMin = 0.2f, IntensityMax = 0.8f };

			// Act.
			float actual = clock.LightIntensity(hour);

			// Assert.
			Assert.Equal(expected, actual, 5);
		}
	}
}
