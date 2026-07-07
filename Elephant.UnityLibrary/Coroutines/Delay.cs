using System;
using System.Collections;
using UnityEngine;

namespace Elephant.UnityLibrary.Coroutines
{
	/// <inheritdoc cref="DelayExecute(MonoBehaviour, Action, float)"/>
	public static class Delay
	{
		/// <summary>
		/// Starts a coroutine that executes an action after an optional delay.
		/// </summary>
		/// <param name="monoBehaviour">MonoBehaviour to run the coroutine on.</param>
		/// <param name="action">Aaction to execute.</param>
		/// <param name="delay">Delay in seconds before executing the action. Default is 0.</param>
		/// <returns>Started coroutine reference for optional cancellation.</returns>
		public static Coroutine DelayExecute(this MonoBehaviour monoBehaviour, Action action, float delay = 0)
		{
			if (monoBehaviour == null)
				throw new ArgumentNullException(nameof(monoBehaviour));

			if (action == null)
				throw new ArgumentNullException(nameof(action));

			// Local coroutine function to handle the delay and action execution.
			IEnumerator Coroutine()
			{
				if (delay > 0)
					yield return new WaitForSeconds(delay); // Wait.

				action();
			}

			// Start the coroutine and return the reference.
			return monoBehaviour.StartCoroutine(Coroutine());
		}
	}
}
