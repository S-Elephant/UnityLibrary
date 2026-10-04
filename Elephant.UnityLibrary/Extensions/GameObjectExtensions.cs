#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="GameObject"/> extensions.
	/// </summary>
	public static class GameObjectExtensions
	{
		/// <summary>
		/// Adds a component of type <typeparamref name="TComponent"/> if it doesn't already exist on the GameObject.
		/// </summary>
		/// <typeparam name="TComponent">Type of component to add. Must inherit from Component.</typeparam>
		/// <param name="gameObject">GameObject to check and add to.</param>
		/// <returns>Existing or newly added component.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject is null.</exception>
		public static TComponent AddComponentIfMissing<TComponent>(this GameObject gameObject)
			where TComponent : Component
		{
			if (gameObject == null)
				throw new System.ArgumentNullException(nameof(gameObject));

			TComponent existing = gameObject.GetComponent<TComponent>();
			return existing ?? gameObject.AddComponent<TComponent>();
		}

		/// <summary>
		/// Adds a component of type <typeparamref name="TComponent"/> if it doesn't already
		/// exist on its children (recursively).
		/// </summary>
		/// <typeparam name="TComponent">Type of component to add.</typeparam>
		/// <param name="gameObject">GameObject to check and add to.</param>
		/// <param name="includeInactive">If true, searches inactive children.</param>
		/// <returns>Existing or newly added component.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject is null.</exception>
		public static TComponent AddComponentIfMissingInChildrenRecursive<TComponent>(this GameObject gameObject, bool includeInactive = false)
			where TComponent : Component
		{
			if (gameObject == null)
				throw new System.ArgumentNullException(nameof(gameObject));

			TComponent existing = gameObject.GetComponent<TComponent>();
			if (existing != null)
				return existing;

			existing = gameObject.GetComponentInChildren<TComponent>(includeInactive);
			return existing ?? gameObject.AddComponent<TComponent>();
		}

		/// <summary>
		/// Returns a list of all immediate child GameObjects of the specified <paramref name="parent"/> in order.
		/// </summary>
		/// <param name="parent">Parent GameObject whose immediate children are to be retrieved.</param>
		/// <returns>List of immediate child GameObjects in order.</returns>
		public static List<GameObject> ChildGameObjects(this GameObject parent)
		{
			List<GameObject> children = new(parent.transform.childCount);
			for (int childIndex = 0; childIndex < parent.transform.childCount; childIndex++)
				children.Add(parent.transform.GetChild(childIndex).gameObject);

			return children;
		}

		/// <summary>
		/// Returns a list of all immediate child Transforms of the specified <paramref name="parent"/> in order.
		/// </summary>
		/// <param name="parent">Parent GameObject whose immediate children are to be retrieved.</param>
		/// <returns>List of immediate child Transforms in order.</returns>
		public static List<Transform> Children(this GameObject parent)
		{
			List<Transform> children = new(parent.transform.childCount);
			for (int childIndex = 0; childIndex < parent.transform.childCount; childIndex++)
				children.Add(parent.transform.GetChild(childIndex));

			return children;
		}

		/// <summary>
		/// Sets <paramref name="gameObject"/> to inactive and then destroys it.
		/// Destroy() does not immediately remove the object; it schedules the
		/// object to be destroyed at the end of the current frame.
		/// If you want the object to be removed instantly, you can use DestroyImmediate(),
		/// though this is generally discouraged unless absolutely necessary.
		/// This extension method deactivates the object and then schedules it to be destroyed.
		/// </summary>
		/// <param name="gameObject">GameObject to deactivate and destroy.</param>
		/// <param name="t">Optional delay in seconds before destruction.</param>
		public static void DeactivateAndDestroy(this GameObject gameObject, float t = 0f)
		{
			gameObject.SetActive(false);
			Object.Destroy(gameObject, t);
		}

		/// <summary>
		/// Destroys all children of the specified <paramref name="parent"/>.
		/// The parent itself remains untouched.
		/// </summary>
		/// <param name="parent">Parent GameObject whose children will be destroyed.</param>
		/// <param name="t">Optional delay in seconds before destruction.</param>
		public static void DeactivateAndDestroyAllChildren(this GameObject parent, float t = 0f)
		{
			for (int i = parent.transform.childCount - 1; i >= 0; i--)
				parent.transform.GetChild(i).gameObject.DeactivateAndDestroy(t);
		}

		/// <summary>
		/// Sets <paramref name="gameObject"/> to inactive and then destroys it immediately.
		/// DestroyImmediate() removes the object instantly, which is generally discouraged
		/// unless absolutely necessary.
		/// </summary>
		/// <param name="gameObject">GameObject to deactivate and destroy.</param>
		public static void DeactivateAndDestroyImmediately(this GameObject gameObject)
		{
			gameObject.SetActive(false);
			Object.DestroyImmediate(gameObject);
		}

		/// <summary>
		/// Destroys all children of the specified <paramref name="parent"/>.
		/// The parent itself remains untouched.
		/// </summary>
		/// <param name="parent">Parent GameObject whose children will be destroyed.</param>
		/// <param name="t">Optional delay in seconds before destruction.</param>
		public static void DestroyAllChildren(this GameObject parent, float t = 0f)
		{
			for (int i = parent.transform.childCount - 1; i >= 0; i--)
				Object.Destroy(parent.transform.GetChild(i).gameObject, t);
		}

		/// <summary>
		/// Searches the <paramref name="startObject"/> and its parents hierarchy recursively
		/// for a component containing a method with the specified method name.
		/// </summary>
		/// <param name="startObject">GameObject to start searching from. Cannot be null.</param>
		/// <param name="methodName">Name of the method to find (case-insensitive).</param>
		/// <param name="bindingFlags">Optional binding flags for the method search. Defaults to Instance, NonPublic, and Public.</param>
		/// <returns>A tuple containing the MethodInfo and Component if found; otherwise, (null, null).</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when startObject or methodName is null.</exception>
		/// <exception cref="System.ArgumentException">Thrown when methodName is empty or whitespace.</exception>
		/// <remarks>
		/// This method searches the current GameObject first, then walks up the parent hierarchy.
		/// It skips missing script components (null components) and finds methods on any MonoBehaviour.
		/// The search is case-insensitive for convenience when dealing with Unity events and messages.
		/// </remarks>
		public static (MethodInfo? MethodInfo, Component? Component) FindMethodInSelfAndParentsRecursive(this GameObject startObject,
			string methodName,
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
		{
			if (startObject == null)
				throw new System.ArgumentNullException(nameof(startObject));

			if (string.IsNullOrWhiteSpace(methodName))
				throw new System.ArgumentException("Method name cannot be null or whitespace.", nameof(methodName));

			Transform current = startObject.transform;

			while (current != null)
			{
				foreach (MonoBehaviour component in current.GetComponents<MonoBehaviour>())
				{
					if (component == null)
						continue; // Skip missing scripts.

					System.Type type = component.GetType();

					// Case-insensitive search using GetMethods with StringComparison
					// Note: GetMethod doesn't support case-insensitive search directly,
					// so we use GetMethods() and filter with LINQ.
					MethodInfo? method = type
						.GetMethods(bindingFlags)
						.FirstOrDefault(m => string.Equals(m.Name, methodName, System.StringComparison.OrdinalIgnoreCase));

					if (method != null)
						return (method, component);
				}

				current = current.parent;
			}

			return (null, null);
		}

		/// <summary>
		/// Finds the first child GameObject by name.
		/// </summary>
		/// <param name="parent">Parent GameObject.</param>
		/// <param name="childName">Name of the child GameObject to find. Returns null if this is null or empty.</param>
		/// <param name="findRecursive">Optional: whether to search recursively through all children.</param>
		/// <param name="isCaseSensitive">Optional: whether the name search should be case sensitive.</param>
		/// <param name="includeInactive">Optional: whether to include inactive GameObjects in the search.</param>
		/// <returns>First child GameObject if found or null if not found.</returns>
		public static GameObject? FirstChildByName(this GameObject parent, string childName, bool findRecursive = false, bool isCaseSensitive = true, bool includeInactive = true)
		{
			if (string.IsNullOrEmpty(childName))
				return null;

			foreach (Transform child in parent.transform)
			{
				if (child.gameObject.activeSelf || includeInactive)
				{
					if ((isCaseSensitive && child.name == childName) ||
						(!isCaseSensitive && child.name.Equals(childName, System.StringComparison.OrdinalIgnoreCase)))
					{
						return child.gameObject;
					}

					if (findRecursive)
					{
						GameObject? foundChild = FirstChildByName(child.gameObject, childName, true, isCaseSensitive, includeInactive);
						if (foundChild != null)
							return foundChild;
					}
				}
			}

			// No match found.
			return null;
		}

		/// <summary>
		/// Finds the first child GameObject by partial name.
		/// </summary>
		/// <param name="parent">Parent GameObject.</param>
		/// <param name="childName">Name of the child GameObject to find. Returns null if this is null or empty.</param>
		/// <param name="findRecursive">Optional: whether to search recursively through all children.</param>
		/// <param name="isCaseSensitive">Optional: whether the name search should be case sensitive.</param>
		/// <param name="includeInactive">Optional: whether to include inactive GameObjects in the search.</param>
		/// <returns>First child GameObject if found or null if not found.</returns>
		public static GameObject? FirstChildByPartialName(this GameObject parent, string childName, bool findRecursive = false, bool isCaseSensitive = true, bool includeInactive = true)
		{
			if (string.IsNullOrEmpty(childName))
				return null;

			foreach (Transform child in parent.transform)
			{
				if (child.gameObject.activeSelf || includeInactive)
				{
					if ((isCaseSensitive && child.name.Contains(childName)) ||
						(!isCaseSensitive && child.name.IndexOf(childName, System.StringComparison.OrdinalIgnoreCase) >= 0))
					{
						return child.gameObject;
					}

					if (findRecursive)
					{
						GameObject? foundChild = FirstChildByPartialName(child.gameObject, childName, true, isCaseSensitive, includeInactive);
						if (foundChild != null)
							return foundChild;
					}
				}
			}

			// No match found.
			return null;
		}

		/// <summary>
		/// Returns the full hierarchy path of the GameObject.
		/// </summary>
		/// <param name="gameObject">GameObject.</param>
		/// <param name="separator">Separator between path elements. Default is "/".</param>
		/// <param name="includeLeadingSeparator">If true, includes a leading separator.</param>
		/// <param name="maxDepth">Maximum number of hierarchy levels to include. 0 returns only this GameObject, -1 means no limit. Default is -1.</param>
		/// <returns>A string representing the path (e.g., "Parent/Child/GameObject").</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject or separator is null. Empty separator is allowed.</exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string FullHierarchyPath(this GameObject gameObject, string separator = "/", bool includeLeadingSeparator = false, int maxDepth = -1)
		{
			return gameObject.transform.FullHierarchyPath(separator, includeLeadingSeparator, maxDepth);
		}

		/// <summary>
		/// Gets a component of type <typeparamref name="TCompoment"/> from the parents (and optionally itself) up to a maximum depth.
		/// </summary>
		/// <typeparam name="TCompoment">The type of component to find.</typeparam>
		/// <param name="gameObject">The GameObject to start searching from.</param>
		/// <param name="maxDepth">
		/// Maximum number of parent levels to search.
		/// If includeSelf is true then 0 = itself, -1 = infinite.
		/// If includeSelf is false then 0 = parent, -1 = infinite.
		/// </param>
		/// <param name="includeSelf">If true, includes the GameObject itself in the search; if false, starts from the parent.</param>
		/// <param name="includeInactive">If true, includes inactive GameObjects in the search; if false, only considers active GameObjects.</param>
		/// <returns>The component if found; otherwise, null.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="gameObject"/> is null.</exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TCompoment? GetComponentInParents<TCompoment>(this GameObject gameObject, int maxDepth = -1, bool includeSelf = true, bool includeInactive = false)
			where TCompoment : Component
		{
			return gameObject.transform.GetComponentInParents<TCompoment>(maxDepth, includeSelf, includeInactive);
		}

		/// <summary>
		/// Checks if the GameObject or any of its parents have the specified tag.
		/// Excludes siblings; only checks the GameObject itself and its parent hierarchy.
		/// </summary>
		/// <param name="startGameObject">GameObject to check.</param>
		/// <param name="tag">Case-sensitive tag to search for.</param>
		/// <param name="includeSelf">If true, checks the GameObject itself; if false, only checks parents.</param>
		/// <returns>True if the tag is found; otherwise, false.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="startGameObject"/> is null.</exception>
		/// <exception cref="System.ArgumentException">Thrown when <paramref name="tag"/> is null or empty.</exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTagInParents(this GameObject startGameObject, string tag, bool includeSelf = false)
		{
			return startGameObject.transform.HasTagInParents(tag, includeSelf);
		}

		/// <summary>
		/// Checks if the GameObject or any of its parents have any of the specified tags.
		/// Excludes siblings; only checks the GameObject itself and its parent hierarchy.
		/// </summary>
		/// <param name="startGameObject">GameObject to check.</param>
		/// <param name="includeSelf">If true, checks the GameObject itself; if false, only checks parents.</param>
		/// <param name="tags">Case-sensitive tags to search for. Returns false if it's empty.</param>
		/// <returns>True if any of the tags are found; otherwise, false.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="startGameObject"/> is null.</exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAnyTagsInParents(this GameObject startGameObject, bool includeSelf = false, params string[] tags)
		{
			return startGameObject.transform.HasAnyTagsInParents(includeSelf, tags);
		}

		/// <summary>
		/// Replaces the layer of all descendants of the <paramref name="gameObject"/> recursively.
		/// </summary>
		/// <param name="gameObject">GameObject.</param>
		/// <param name="newLayerId">New layer ID to set.</param>
		/// <param name="layerIdToReplace">Layer ID to replace. If -1, replaces all layers. Default is -1.</param>
		/// <param name="maxDepth">Maximum depth to traverse. If -1, traverses all descendants. Default is -1.</param>
		/// <param name="includeSelf">If true, includes the GameObject itself. Default is true.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="gameObject"/> is null.</exception>
		public static void ReplaceAllLayersInChildren(this GameObject gameObject, int newLayerId, int layerIdToReplace = -1, int maxDepth = -1, bool includeSelf = true)
		{
			gameObject.transform.ReplaceAllLayersInChildren(newLayerId, layerIdToReplace, maxDepth, includeSelf);
		}

		/// <summary>
		/// Sets its childs to static or not static, up to a maximum depth.
		/// </summary>
		/// <param name="gameObject">GameObject.</param>
		/// <param name="makeItStatic">True to make static; false to make non-static.</param>
		/// <param name="maxDepth">
		/// Maximum number of children to traverse.
		/// If <paramref name="includeSelf"/> is true then 0 = itself, 1 = the children of the first child.
		/// If <paramref name="includeSelf"/> is false then 0 = the children of its first child.</param>
		/// <param name="includeSelf">If true, includes the GameObject itself. Default is true.</param>
		/// <param name="includeInactive">If true, includes inactive GameObjects. Default is true.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject is null.</exception>
		public static void SetChildrenStatic(this GameObject gameObject, bool makeItStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true)
		{
			gameObject.transform.SetChildrenStatic(makeItStatic, maxDepth, includeSelf, includeInactive);
		}

		/// <summary>
		/// Sets its parents to static or not static, up to a maximum depth.
		/// </summary>
		/// <param name="gameObject">GameObject.</param>
		/// <param name="isStatic">True to make static; false to make non-static.</param>
		/// <param name="maxDepth">
		/// Maximum number of parents to traverse.
		/// If <paramref name="includeSelf"/> is true then 0 = itself, 1 = the parents of the first parent.
		/// If <paramref name="includeSelf"/> is false then 0 = the children of its first parent.</param>
		/// <param name="includeSelf">If true, includes the GameObject itself. Default is true.</param>
		/// <param name="includeInactive">If true, includes inactive GameObjects. Default is true.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject is null.</exception>
		public static void SetParentsStatic(this GameObject gameObject, bool isStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true)
		{
			gameObject.transform.SetParentsStatic(isStatic, maxDepth, includeSelf, includeInactive);
		}
	}
}
