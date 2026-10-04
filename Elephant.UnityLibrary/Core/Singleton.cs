using UnityEngine;

namespace Elephant.UnityLibrary.Core
{
	/// <summary>
	/// Simple Singleton implementation for MonoBehaviour classes.
	/// </summary>
	[DefaultExecutionOrder(-10000)] // Causes this script to run very early.
	public class Singleton<TSingleton> : MonoBehaviour
		where TSingleton : MonoBehaviour
	{
		/// <inheritdoc cref="Instance"/>
		private protected static TSingleton _instance = null!;

		/// <summary>
		/// Is true if the singleton instance was assigned at least once.
		/// </summary>
		// Each closed singleton type needs its own assignment history.
		// ReSharper disable once StaticMemberInGenericType
		private static bool wasAssignedOnce;

		/// <summary>
		/// Behavior to apply when another singleton instance is
		/// loaded while <see cref="Instance"/> isn't null.
		/// </summary>
		public SingletonDuplicateBehaviorType SingletonDuplicateBehavior = SingletonDuplicateBehaviorType.KeepOldInstance;

		/// <summary>
		/// Singleton instance.
		/// </summary>
		public static TSingleton Instance
		{
			[System.Diagnostics.DebuggerStepThrough]
			get
			{
				if (_instance == null)
				{
					// No instance present, this shouldn't happen! Try to find one in the scene.
					_instance = FindFirstObjectByType<TSingleton>();

					if (_instance == null)
					{
						if (wasAssignedOnce)
						{
							// No instance found, it's still null. It was assigned before but now it's gone, this is a critical error!
							Debug.LogError($"The singleton instance of {typeof(TSingleton)} is no longer available in the scene.");
							return null!;
						}
						else
						{
							// No instance found, it's still null. It was also never assigned before, this is a critical error!
							wasAssignedOnce = true;
							Debug.LogError($"[CRITICAL] An instance of type {typeof(TSingleton)} is needed in the scene but there's none. Ignoring.");
							return null!;
						}
					}

					Debug.LogWarning($"Singleton: No instance of {typeof(TSingleton)} was found in the scene. An instance was assigned from \"{_instance.gameObject.name}\". This shouldn't happen.");
				}

				return _instance;
			}
		}

		/// <summary>
		/// Returns true if the singleton instance exists, false otherwise.
		/// </summary>
		public static bool HasInstance => _instance != null;

		/// <summary>Awake.</summary>
		protected virtual void Awake()
		{
			if (_instance == null)
			{
				_instance = (TSingleton)(MonoBehaviour)this;
				wasAssignedOnce = true;
			}
			else
			{
				HandleDuplicateInstance();
			}
		}

		/// <summary>On destroy.</summary>
		protected virtual void OnDestroy()
		{
			if (_instance != (TSingleton)(MonoBehaviour)this)
			{
				return;
			}

			try
			{
				_instance = null!;
				wasAssignedOnce = false;
			}
			catch
			{
				// Ignore.
			}
		}

		/// <summary>
		/// Applies the configured behavior for a newly loaded duplicate singleton instance.
		/// </summary>
		private void HandleDuplicateInstance()
		{
			switch (SingletonDuplicateBehavior)
			{
				case SingletonDuplicateBehaviorType.KeepOldInstance:
					// Do nothing.
					break;
				case SingletonDuplicateBehaviorType.KeepOldInstanceAndLogError:
					Debug.LogError($"Singleton: Multiple instances of {typeof(TSingleton)} detected! Aborted assigning new singleton instance. The current instance is on {_instance.gameObject.name}.");
					break;
				case SingletonDuplicateBehaviorType.UseNewInstance:
					_instance = (TSingleton)(MonoBehaviour)this;
					break;
				case SingletonDuplicateBehaviorType.RemoveBothInstances:
					TSingleton oldInstance = _instance;
					_instance = null!;
					wasAssignedOnce = false;
					Destroy(oldInstance);
					Destroy(this);
					break;
				default:
					Debug.LogError($"Singleton: Unknown duplicate behavior type {SingletonDuplicateBehavior}. Aborted assigning new singleton instance.");
					break;
			}
		}
	}
}
