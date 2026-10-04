using UnityEngine;

namespace Elephant.UnityLibrary.Networks
{
	/// <summary>
	/// Provides utilities for checking network connectivity status.
	/// </summary>
	public static class NetworkStatus
	{
		/// <summary>
		/// Simulates no internet connection in the Unity Editor. Ignored in players.
		/// </summary>
		public static bool TestOverrideInternetConnectionToUnavailable = false;

		/// <summary>
		/// Checks if the device has an active internet connection.
		/// </summary>
		/// <returns>
		/// True if internet is reachable (either via mobile data or WiFi),
		/// false if there's no connection or if TestOverrideInternetConnectionToUnavailable is true inside of Unity Editor.
		/// </returns>
		public static bool HasReachableInternetConnection()
		{
			if (Application.isEditor && TestOverrideInternetConnectionToUnavailable)
			{
				return false;
			}

			return Application.internetReachability != NetworkReachability.NotReachable;
		}
	}
}
