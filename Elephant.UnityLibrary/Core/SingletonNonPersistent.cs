using UnityEngine;

namespace Elephant.UnityLibrary.Core
{
	/// <summary>
	/// Inherit from this base class to create a singleton.
	/// Example: <![CDATA[public class MyClassName : Singleton<MyClassName> {}]]>
	/// This script will not prevent non singleton constructors from being used in your derived classes. To prevent this, add a protected constructor to each derived class.
	/// When Unity quits it destroys objects in a random order and this can create issues for singletons. So we prevent access to the singleton instance when the application quits to prevent problems.
	/// </summary>
	public class SingletonNonPersistent<T> : MonoBehaviour
		where T : MonoBehaviour
	{
		/// <summary>Tracks shutdown independently for each singleton type.</summary>
		// ReSharper disable once StaticMemberInGenericType
		private static bool _shuttingDown = false;

		/// <summary>Serializes creation independently for each singleton type.</summary>
		// ReSharper disable once StaticMemberInGenericType
		private static readonly object Lock = new();

		/// <summary>
		/// Access singleton instance through this propriety.
		/// </summary>
		private static T _instance;

		/// <summary>Registers this closed singleton type once per domain.</summary>
		static SingletonNonPersistent()
		{
			SingletonSession.Resetting += ResetSession;
		}

		/// <summary>Clears instance and shutdown state before each Play session.</summary>
		private static void ResetSession()
		{
			_instance = null;
			_shuttingDown = false;
		}

		/// <summary>
		/// Access singleton instance through this propriety.
		/// </summary>
		public static T Instance
		{
			get
			{
				if (_shuttingDown)
				{
					Debug.LogWarning("[Singleton] Instance '" + typeof(T) + "' already destroyed. Returning null.");
					return null;
				}

				lock (Lock)
				{
					if (_instance == null)
					{
						// Search for existing instance.
						_instance = (T)FindObjectOfType(typeof(T));

						// Create new instance if one doesn't already exist.
						if (_instance == null)
						{
							// Need to create a new GameObject to attach the singleton to.
							GameObject singletonObject = new();
							_instance = singletonObject.AddComponent<T>();
							singletonObject.name = typeof(T) + "_Singleton";
						}
					}

					return _instance;
				}
			}
		}

		/// <summary>
		/// Application quit.
		/// </summary>
		private void OnApplicationQuit()
		{
			_shuttingDown = true;
		}

		/// <summary>
		/// Destroy.
		/// </summary>
		private void OnDestroy()
		{
			if (_instance == this)
				_instance = null;
		}
	}
}
