#nullable enable
namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// Extensions that 'Wrap' (as in, after they overflow below or above their threshold, they will start over again on the other side).
	/// </summary>
	public static class WrapExtensions
	{
		/// <summary>
		/// Keeps the value between <paramref name="min"/> and <paramref name="max"/>. If it exceeds max then it'll start over at min again (keeping the overflow value).
		/// </summary>
		/// <example>
		/// A value: 26, min: 5, max: 10, results in a value of 6 (5 because of the min-value plus 1 from the overflow).
		/// </example>
		/// <param name="value">The value to Wrap.</param>
		/// <param name="max">The maximum value (inclusive).</param>
		/// <param name="min">The minimum value (inclusive).</param>
		/// <returns>
		/// The recycled value.
		/// If <paramref name="min"/> is greater than or equal to <paramref name="max"/> then it will always return <paramref name="min"/>.
		/// </returns>
		public static int Wrap(this int value, int max, int min = 0)
		{
			if (min >= max || value < min)
				return min;

			if (value <= max)
				return value;

			long delta = (long)max - min;
			return (int)(min + 1L + ((long)value - min - 1L) % delta);
		}

		/// <summary>
		/// Keeps the value between 1 and <paramref name="max"/>. If it exceeds max then it'll start over at min again (keeping the overflow value).
		/// </summary>
		/// <param name="value">The value to Wrap.</param>
		/// <param name="max">The maximum value (inclusive).</param>
		/// <returns>
		/// The recycled value.
		/// If <paramref name="max"/> is less than or equal to 1 then it will always return 1.
		/// </returns>
		public static int RecycleOne(this int value, int max)
		{
			if (max <= 1 || value < 1)
				return 1;

			return value.Wrap(max, 1);
		}

		/// <summary>
		/// Keeps the value between <paramref name="min"/> and <paramref name="max"/>. If it exceeds max then it'll start over at min again (keeping the overflow value).
		/// </summary>
		/// <example>
		/// A value: 26, min: 5, max: 10, results in a value of 6 (5 because of the min-value plus 1 from the overflow).
		/// </example>
		/// <param name="value">The value to Wrap.</param>
		/// <param name="max">The maximum value (inclusive).</param>
		/// <param name="min">The minimum value (inclusive).</param>
		/// <returns>
		/// The recycled value.
		/// If <paramref name="min"/> is greater than or equal to <paramref name="max"/> then <paramref name="min"/> will be returned.
		/// If <paramref name="value"/> is null then null will be returned.
		/// </returns>
		public static int? Wrap(this int? value, int max, int min = 0)
		{
			if (value == null)
				return null;

			return value.Value.Wrap(max, min);
		}

		/// <summary>
		/// Keeps the value between 1 and <paramref name="max"/>. If it exceeds max then it'll start over at min again (keeping the overflow value).
		/// </summary>
		/// <param name="value">The value to Wrap.</param>
		/// <param name="max">The maximum value (inclusive).</param>
		/// <returns>
		/// The recycled value.
		/// If <paramref name="value"/> is null then null will be returned.
		/// If <paramref name="max"/> is <![CDATA[<=]]> 1 then 1 will be returned.
		/// </returns>
		public static int? RecycleOne(this int? value, int max)
		{
			if (value == null)
				return null;

			return value.Value.RecycleOne(max);
		}
	}
}