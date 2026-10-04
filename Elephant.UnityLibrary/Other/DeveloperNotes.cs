using UnityEngine;

// Preserve the existing public component namespace for consumers.
// ReSharper disable once CheckNamespace
namespace Elephant.UnityLibrary
{
	/// <summary>
	/// Is used for adding developer notes in the Unity Inspector.
	/// </summary>
	/// <remarks>Is intended for editor-use only and will self-destruct in non-editor builds in the Awake().</remarks>
	public class DeveloperNotes : MonoBehaviour
	{
		/// <summary>
		/// Developer notes. Included in the DLL and serialized player data.
		/// </summary>
		[TextArea] public string Notes = string.Empty;

		/// <summary>
		/// Awake.
		/// </summary>
		private void Awake()
		{
			if (!Application.isEditor)
			{
				Destroy(this);
			}
		}
	}
}
