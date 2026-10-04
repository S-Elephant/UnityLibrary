using Elephant.UnityLibrary.Maths;
using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>Cooldown readiness, elapsed time, and reset contracts.</summary>
	public class CooldownTimerTests
	{
		/// <summary>A new timer is immediately available until reset.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Constructor_DefaultRemainingTime_IsReady()
		{
			// Arrange & Act.
			CooldownTimer timer = new(5f);

			// Assert.
			Assert.Equal(5f, timer.CooldownDuration);
			Assert.Equal(0f, timer.TimeRemaining);
			Assert.True(timer.IsReady());
		}

		/// <summary>Readiness includes the tolerance boundary and expired timers.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(-1f, true)]
		[InlineData(0f, true)]
		[InlineData(MathConstants.SafeGameTolerance, true)]
		[InlineData(MathConstants.SafeGameTolerance * 2f, false)]
		public void IsReady_RemainingTime_RespectsTolerance(float remaining, bool expected)
		{
			// Arrange.
			CooldownTimer timer = new(5f, remaining);

			// Act.
			bool ready = timer.IsReady();

			// Assert.
			Assert.Equal(expected, ready);
			Assert.Equal(remaining, timer.TimeRemaining);
		}

		/// <summary>Elapsed time advances the timer and reports completion.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, 2f, false)]
		[InlineData(0.5f, 1.5f, false)]
		[InlineData(2f, 0f, true)]
		[InlineData(3f, -1f, true)]
		public void Update_ElapsedTime_ReportsReadiness(float elapsed, float expectedRemaining, bool expectedReady)
		{
			// Arrange.
			CooldownTimer timer = new(5f, 2f);

			// Act.
			bool ready = timer.Update(elapsed);

			// Assert.
			Assert.Equal(expectedReady, ready);
			Assert.Equal(expectedRemaining, timer.TimeRemaining, 0.000001f);
			Assert.Equal(5f, timer.CooldownDuration);
		}

		/// <summary>An expired timer stays ready during subsequent updates.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Update_AfterExpiration_StaysReady()
		{
			// Arrange.
			CooldownTimer timer = new(2f, 2f);
			timer.Update(3f);

			// Act.
			bool ready = timer.Update(1f);

			// Assert.
			Assert.True(ready);
		}

		/// <summary>Reset restarts the configured duration.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Reset_PartiallyElapsed_RestartsDuration()
		{
			// Arrange.
			CooldownTimer timer = new(5f, 1f);

			// Act.
			timer.Reset();

			// Assert.
			Assert.Equal(5f, timer.TimeRemaining);
			Assert.Equal(5f, timer.CooldownDuration);
			Assert.False(timer.IsReady());
		}

		/// <summary>A replacement duration persists across later resets.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0f, true)]
		[InlineData(3f, false)]
		public void Reset_NewDuration_IsUsedBySubsequentReset(float duration, bool expectedReady)
		{
			// Arrange.
			CooldownTimer timer = new(5f);

			// Act.
			timer.Reset(duration);
			float firstRemaining = timer.TimeRemaining;
			timer.Update(1f);
			timer.Reset();

			// Assert.
			Assert.Equal(duration, firstRemaining);
			Assert.Equal(duration, timer.CooldownDuration);
			Assert.Equal(duration, timer.TimeRemaining);
			Assert.Equal(expectedReady, timer.IsReady());
		}
	}
}
