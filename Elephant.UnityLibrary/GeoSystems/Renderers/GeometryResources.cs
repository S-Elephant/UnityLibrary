using UnityEngine;

namespace Elephant.UnityLibrary.GeoSystems.Renderers
{
	/// <summary>Releases generated renderer resources in both Play Mode and Edit Mode.</summary>
	internal static class GeometryResources
	{
		/// <summary>Destroys an owned object using the host's current execution mode.</summary>
		internal static void DestroyOwned(Object resource)
		{
			if (resource == null)
				return;
			if (Application.isPlaying)
				Object.Destroy(resource);
			else
				Object.DestroyImmediate(resource);
		}
	}
}
