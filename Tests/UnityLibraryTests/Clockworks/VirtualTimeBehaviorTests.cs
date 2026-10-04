using Elephant.UnityLibrary.Clockworks;

namespace UnityLibraryTests.Clockworks
{
	/// <summary>Time scaling, season notifications, and fractional time contracts.</summary>
	public class VirtualTimeBehaviorTests
	{
		/// <summary>Updates apply the configured scale, including pause and reverse time.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, 0, 0f)]
		[InlineData(30f, 0, 15f)]
		[InlineData(120f, 1, 0f)]
		[InlineData(-30f, 59, 45f)]
		public void UpdateTime_TimeScale_ControlsElapsedTime(float scale, int expectedMinute, float expectedSecond)
		{
			// Arrange.
			VirtualTimeManager clock = new(timeScale: scale, hour: 12);

			// Act.
			clock.UpdateTime(0.5f);

			// Assert.
			Assert.Equal(scale < 0 ? 11 : 12, clock.Hour);
			Assert.Equal(expectedMinute, clock.Minute);
			Assert.Equal(expectedSecond, clock.Second, 0.000001f);
		}

		/// <summary>Crossing a season boundary notifies once, in old-to-new order.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(3, 20, SeasonType.Winter, SeasonType.Spring)]
		[InlineData(6, 20, SeasonType.Spring, SeasonType.Summer)]
		[InlineData(9, 21, SeasonType.Summer, SeasonType.Fall)]
		[InlineData(12, 20, SeasonType.Fall, SeasonType.Winter)]
		public void UpdateTime_SeasonBoundary_NotifiesOnce(int month, int day, SeasonType oldSeason, SeasonType newSeason)
		{
			// Arrange.
			VirtualTimeManager clock = new(timeScale: 1f, month: month, day: day, hour: 23, minute: 59, second: 59.5f);
			List<(SeasonType Old, SeasonType New, int Day)> notifications = new();
			clock.OnSeasonChanged += (oldValue, newValue) => notifications.Add((oldValue, newValue, clock.Day));

			// Act.
			clock.UpdateTime(0.5f);
			clock.UpdateTime(0.5f);

			// Assert.
			Assert.Equal((oldSeason, newSeason, day + 1), Assert.Single(notifications));
			Assert.Equal(newSeason, clock.CurrentSeason());
			Assert.Equal(0.5f, clock.Second);
		}

		/// <summary>Setting time backwards emits a season change after updating the date.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void SetTime_BackwardSeasonChange_NotifiesWithUpdatedState()
		{
			// Arrange.
			VirtualTimeManager clock = new(month: 7, day: 1);
			List<(SeasonType Old, SeasonType New)> notifications = new();
			List<int> observedYears = new();
			clock.OnSeasonChanged += (oldValue, newValue) =>
			{
				notifications.Add((oldValue, newValue));
				observedYears.Add(clock.Year);
			};

			// Act.
			clock.SetTime(2023, 1, 2, 3, 4, 5.5f);

			// Assert.
			Assert.Equal((SeasonType.Summer, SeasonType.Winter), Assert.Single(notifications));
			Assert.Equal(2023, Assert.Single(observedYears));
			Assert.Equal((2023, 1, 2, 3, 4, 5.5f), (clock.Year, clock.Month, clock.Day, clock.Hour, clock.Minute, clock.Second));
		}

		/// <summary>Changing the date within a season emits no notification.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void SetTime_SameSeason_DoesNotNotify()
		{
			// Arrange.
			VirtualTimeManager clock = new();
			int notifications = 0;
			clock.OnSeasonChanged += (_, _) => notifications++;

			// Act.
			clock.SetTime(2025, 2, 10, 12, 0);

			// Assert.
			Assert.Equal(0, notifications);
			Assert.Equal((2025, 2, 10), (clock.Year, clock.Month, clock.Day));
		}

		/// <summary>Manual arithmetic crossing a season boundary stays silent.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(false)]
		[InlineData(true)]
		public void AddTime_ManualSeasonChange_DoesNotNotify(bool useDays)
		{
			// Arrange.
			VirtualTimeManager clock = new(month: 3, day: 20, hour: 23, minute: 59, second: 59f);
			int notifications = 0;
			clock.OnSeasonChanged += (_, _) => notifications++;

			// Act.
			if (useDays)
			{
				clock.AddDays(1);
			}
			else
			{
				clock.AddSeconds(1);
			}
			clock.UpdateTime(0);

			// Assert.
			Assert.Equal(SeasonType.Spring, clock.CurrentSeason());
			Assert.Equal(0, notifications);
		}

		/// <summary>Fractional seconds survive borrowing across a year boundary.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void SubtractSeconds_FractionalYearBoundary_PreservesFraction()
		{
			// Arrange.
			VirtualTimeManager clock = new(second: 0.25f);

			// Act.
			clock.SubtractSeconds(0.5f);

			// Assert.
			Assert.Equal((2023, 12, 31, 23, 59, 59.75f), (clock.Year, clock.Month, clock.Day, clock.Hour, clock.Minute, clock.Second));
		}

		/// <summary>Month arithmetic crosses multiple years in either direction.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(25, 2026, 2)]
		[InlineData(-25, 2021, 12)]
		public void AddMonths_MultipleYears_RollsAndReverses(int months, int expectedYear, int expectedMonth)
		{
			// Arrange.
			VirtualTimeManager clock = new(day: 15);

			// Act.
			clock.AddMonths(months);
			(int Year, int Month, int Day) advanced = (clock.Year, clock.Month, clock.Day);
			clock.SubtractMonths(months);

			// Assert.
			Assert.Equal((expectedYear, expectedMonth, 15), advanced);
			Assert.Equal((2024, 1, 15), (clock.Year, clock.Month, clock.Day));
		}

		/// <summary>Time formatting handles midnight, noon, and zero padding.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0, 5, "00:05", "12:05 AM")]
		[InlineData(11, 59, "11:59", "11:59 AM")]
		[InlineData(12, 0, "12:00", "12:00 PM")]
		[InlineData(13, 7, "13:07", "01:07 PM")]
		[InlineData(23, 59, "23:59", "11:59 PM")]
		public void ToTimeFormat_MeridiemBoundaries_FormatsCorrectly(int hour, int minute, string expected24, string expected12)
		{
			// Arrange.
			VirtualTimeManager clock = new(hour: hour, minute: minute);

			// Act.
			string time24 = clock.ToTime24HourFormat();
			string time12 = clock.ToTime12HourFormat();

			// Assert.
			Assert.Equal(expected24, time24);
			Assert.Equal(expected12, time12);
		}

		/// <summary>Current daylight intensity includes minutes and seconds.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void CurrentLightIntensity_FractionalHour_InterpolatesWithinHour()
		{
			// Arrange.
			VirtualTimeManager clock = new(hour: 9, minute: 30, second: 30f) { IntensityMin = 0.2f, IntensityMax = 0.8f };

			// Act.
			float hours = VirtualTimeManager.ConvertToTotalHours(9, 30, 30f);
			float intensity = clock.CurrentLightIntensity();

			// Assert.
			Assert.Equal(9.508333f, hours, 0.00001f);
			Assert.Equal(0.5508333f, intensity, 0.00001f);
		}
	}
}
