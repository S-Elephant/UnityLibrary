using System.Runtime.CompilerServices;
using UnityEngine;

namespace Elephant.UnityLibrary.Other
{
	/// <summary>
	/// Use this to prevent execution during every single frame when it's not needed.
	/// TODO: move to library.
	/// </summary>
	/// <example>[<![CDATA[
	///    if (_frameThrottler.ShouldExecute())
	///      // Do something.
	/// ]]></example>
	public class FrameThrottler
	{
		/// <summary>
		/// Number of frames between executions. Always at least 1.
		/// </summary>
		private readonly int _frameInterval;

		/// <summary>
		/// Current frame counter. Incremented each frame; when it reaches <see cref="_frameInterval"/>
		/// the action should execute and the counter is reset.
		/// </summary>
		private int _frameCounter;

		/// <summary>Whether the first execution check must initialize the random delay.</summary>
		private bool _randomDelayPending;

		/// <summary>
		/// Accumulated Time.deltaTime since the last execution (or since creation/reset).
		/// This is reset to zero whenever the throttled action executes.
		/// </summary>
		private float _accumulatedDeltaTime = 0f;

		/// <summary>
		/// The total elapsed time (sum of deltaTime) since this throttler was created or last Reset().
		/// </summary>
		public float ElapsedTimeSinceLast { get; private set; } = 0f;

		/// <summary>
		/// The deltaTime accumulated for the most recent interval when ShouldExecute returned true.
		/// </summary>
		private float _lastIntervalDeltaTime = 0f;

		/// <summary>
		/// Create a frame throttler.
		/// </summary>
		/// <param name="frameInterval">Execute every N frames.</param>
		/// <param name="randomStartDelay">If true, randomizes initial delay between 0 and (frameInterval - 1) frames.
		/// When false, the initial counter is set so the first execution occurs after <paramref name="frameInterval"/> frames.</param>
		public FrameThrottler(int frameInterval, bool randomStartDelay = false)
		{
			_frameInterval = Mathf.Max(1, frameInterval);

			// By default, start at 0 so the first execution happens after _frameInterval calls to ShouldExecute().
			// If randomStartDelay is requested, pick an initial delay in [0, _frameInterval - 1].
			_frameCounter = 0;
			_randomDelayPending = randomStartDelay;
		}

		/// <summary>
		/// Returns a random integer in [0, maxDelay].
		/// Override this to customize the randomization behavior.
		/// </summary>
		protected virtual int RandomDelay(int maxDelay)
		{
			return Random.Range(0, maxDelay + 1);
		}

		/// <summary>
		/// Returns true if the action should execute this frame.
		/// Call this from Update().
		/// </summary>
		public bool ShouldExecute()
		{
			return AdvanceFrame(Time.deltaTime);
		}

		/// <summary>Advances one frame using elapsed seconds supplied by the caller.</summary>
		private bool AdvanceFrame(float deltaTime)
		{
			if (_randomDelayPending)
			{
				_randomDelayPending = false;
				_frameCounter = RandomDelay(_frameInterval - 1);
			}

			// Accumulate time.
			_accumulatedDeltaTime += deltaTime;
			ElapsedTimeSinceLast += deltaTime;

			_frameCounter++;

			if (_frameCounter >= _frameInterval)
			{
				_frameCounter = 0;
				// Record the accumulated delta time for the interval and reset the accumulator.
				_lastIntervalDeltaTime = _accumulatedDeltaTime;
				_accumulatedDeltaTime = 0f;
				ElapsedTimeSinceLast = 0f;
				return true;
			}

			return false;
		}

		/// <summary>
		/// Returns false if the action SHOULDN'T execute this frame.
		/// Call this from Update().
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool ShouldNotExecute()
		{
			return !ShouldExecute();
		}

		/// <summary>
		/// Resets the counter. Next execution will be in frameInterval frames.
		/// </summary>
		public void Reset()
		{
			_randomDelayPending = false;
			_frameCounter = 0;
			_accumulatedDeltaTime = 0f;
			_lastIntervalDeltaTime = 0f;
			ElapsedTimeSinceLast = 0f;
		}

		/// <summary>
		/// Returns the accumulated delta time since the last execution (or since creation/reset).
		/// </summary>
		public float AccumulatedDeltaTime => _accumulatedDeltaTime;

		/// <summary>
		/// Returns the delta time that was accumulated for the most recent interval when
		/// <see cref="ShouldExecute"/> returned true.
		/// </summary>
		public float LastIntervalDeltaTime => _lastIntervalDeltaTime;

		/// <summary>
		/// Total elapsed time (sum of deltaTime) since the throttler was created or last Reset().
		/// </summary>
		public float TotalElapsedTime => ElapsedTimeSinceLast;
	}
}
