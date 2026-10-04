using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>Safe initialization of extensible frame throttlers.</summary>
	public class FrameThrottlerTests
	{
		/// <summary>Construction cannot call an override on a partially initialized subclass.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Constructor_RandomDelay_DoesNotInvokeOverride()
		{
			// Arrange & Act.
			DerivedThrottler throttler = new();

			// Assert.
			Assert.Equal(0, throttler.RandomDelayCalls);
		}

		/// <summary>The initial delay is applied once and subsequent intervals retain their timing.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void ShouldExecute_RandomDelay_InitializesOnceAndPreservesIntervals()
		{
			// Arrange.
			DerivedThrottler throttler = new();

			// Act.
			bool[] executions = Enumerable.Range(0, 4).Select(_ => AdvanceFrame(throttler)).ToArray();

			// Assert.
			Assert.Equal(new[] { true, false, false, true }, executions);
			Assert.Equal(1, throttler.RandomDelayCalls);
			Assert.Equal(1.5f, throttler.LastIntervalDeltaTime);
		}

		/// <summary>Reset before use cancels random initialization and waits a complete interval.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Reset_BeforeFirstCheck_CancelsRandomDelay()
		{
			// Arrange.
			DerivedThrottler throttler = new();

			// Act.
			throttler.Reset();
			bool[] executions = Enumerable.Range(0, 3).Select(_ => AdvanceFrame(throttler)).ToArray();

			// Assert.
			Assert.Equal(new[] { false, false, true }, executions);
			Assert.Equal(0, throttler.RandomDelayCalls);
		}

		/// <summary>Supplies frame time without requiring a running Unity engine.</summary>
		private static bool AdvanceFrame(FrameThrottler throttler)
		{
			System.Reflection.MethodInfo advance = typeof(FrameThrottler).GetMethod("AdvanceFrame",
				System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
				null, new[] { typeof(float) }, null)!;
			return (bool)advance.Invoke(throttler, new object[] { 0.5f })!;
		}

		/// <summary>Records calls to the overridable random-delay hook.</summary>
		private sealed class DerivedThrottler : FrameThrottler
		{
			/// <summary>Number of calls to the random-delay override.</summary>
			public int RandomDelayCalls { get; private set; }

			/// <summary>Requests random initialization from the base constructor.</summary>
			public DerivedThrottler()
				: base(3, true)
			{
			}

			/// <inheritdoc/>
			protected override int RandomDelay(int maxDelay)
			{
				RandomDelayCalls++;
				return maxDelay;
			}
		}
	}
}
