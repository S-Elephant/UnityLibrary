#nullable enable

using UnityEngine;

namespace Elephant.UnityLibrary.Other
{
	/// <summary>
	/// Marks the GameObject that this attached onto as persistent
	/// across scene loads using DontDestroyOnLoad in the Awake() method.
	/// </summary>
	public class SimpleDontDestroyOnLoad : MonoBehaviour
	{
		/// <summary>
		/// The GameObject to mark as persistent across scene loads.
		/// If null (for any reason, including a destroyed one) then
		/// the GameObject this script is attached to will be used.
		/// </summary>
		[Tooltip("The GameObject to mark as persistent across scene loads.\nIf null (for any reason, including a destroyed one) then the GameObject this script is attached to will be used.")]
		public GameObject? DontDestroyThisGameObject = null;

		/// <summary>
		/// If true, this script will destroy itself after marking the <see cref="DontDestroyThisGameObject"/> as persistent.
		/// </summary>
		[Tooltip("If true, this script will destroy itself after marking the specified GameObject as persistent.")]
		public bool DestroyThisScript = false;

		/// <summary>Awake.</summary>
		private void Awake()
		{
			if (DontDestroyThisGameObject == null)
				DontDestroyThisGameObject = gameObject;

			DontDestroyOnLoad(DontDestroyThisGameObject);

			if (DestroyThisScript)
				Destroy(this);
		}
	}
}
