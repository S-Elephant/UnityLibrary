using UnityEngine;

namespace Elephant.UnityLibrary.Core
{
	/// <summary>Resets registered singleton types when a new runtime session starts.</summary>
	internal static class SingletonSession
	{
		/// <summary>Reset callbacks retained across sessions without domain reload.</summary>
		internal static event System.Action Resetting;

		/// <summary>Runs on a non-generic type so Unity discovers the callback.</summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reset()
		{
			Resetting?.Invoke();
		}
	}
}
