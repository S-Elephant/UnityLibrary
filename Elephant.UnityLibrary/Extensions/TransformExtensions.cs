#nullable enable

using System.Collections.Generic;
using UnityEngine;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="Transform"/> extensions.
	/// </summary>
	public static class TransformExtensions
	{
		/// <summary>
		/// Activate all children of a Transform by setting them active.
		/// ISN'T recursive; it only affects the immediate children of the Transform.
		/// </summary>
		/// <param name="startTransform">Transform whose children to show.</param>
		/// <param name="activateSelf">Whether to activate the <paramref name="startTransform"/> itself.</param>
		/// <returns>Original <paramref name="startTransform"/> for fluent method chaining.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the <paramref name="startTransform"/> is null.</exception>
		public static Transform ActivateAllChildren(this Transform startTransform, bool activateSelf = false)
		{
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			// Activate self if requested.
			if (activateSelf)
				startTransform.gameObject.SetActive(true);

			for (int i = 0; i < startTransform.childCount; i++)
			{
				Transform child = startTransform.GetChild(i);
				child.gameObject.SetActive(true);
			}

			return startTransform;
		}

		/// <summary>
		/// Activate all children of a Transform by setting them active.
		/// Is recursive; it affects all descendants of the Transform.
		/// </summary>
		/// <param name="startTransform">Transform whose children to show.</param>
		/// <param name="activateSelf">Whether to activate the <paramref name="startTransform"/> itself.</param>
		/// <returns>Original <paramref name="startTransform"/> for fluent method chaining.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the <paramref name="startTransform"/> is null.</exception>
		public static Transform ActivateAllChildrenRecursive(this Transform startTransform, bool activateSelf = false)
		{
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			// Activate self if requested.
			if (activateSelf)
				startTransform.gameObject.SetActive(true);

			foreach (Transform child in startTransform.GetComponentsInChildren<Transform>(true))
			{
				if (child != startTransform)
					child.gameObject.SetActive(true);
			}

			return startTransform;
		}

		/// <summary>
		/// Activates the Transform and all its parent Transforms by setting them active,
		/// moving up the hierarchy until the root is reached.
		/// DOESN'T affect siblings or other children the parents may have.
		/// </summary>
		/// <param name="startTransform">Transform to activate along with its parents.</param>
		/// <param name="activateSelf">Whether to activate the <paramref name="startTransform"/> itself.</param>
		/// <returns>Original <paramref name="startTransform"/> for fluent method chaining.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the <paramref name="startTransform"/> is null.</exception>
		public static Transform ActivateAllParents(this Transform startTransform, bool activateSelf = false)
		{
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			// Activate self if requested.
			if (activateSelf)
				startTransform.gameObject.SetActive(true);

			// Activate all parents.
			Transform? current = startTransform.parent;
			while (current != null)
			{
				current.gameObject.SetActive(true);
				current = current.parent;
			}

			return startTransform;
		}

		/// <summary>
		/// Returns a list of all immediate child GameObjects of the specified <paramref name="parent"/> in order.
		/// </summary>
		/// <param name="parent">Parent Transform whose immediate children are to be retrieved.</param>
		/// <returns>List of immediate child GameObjects in order.</returns>
		public static List<GameObject> ChildGameObjects(this Transform parent)
		{
			List<GameObject> children = new(parent.childCount);
			for (int childIndex = 0; childIndex < parent.childCount; childIndex++)
				children.Add(parent.GetChild(childIndex).gameObject);

			return children;
		}

		/// <summary>
		/// Returns a list of all immediate child Transforms of the specified <paramref name="parent"/> in order.
		/// </summary>
		/// <param name="parent">Parent Transform whose immediate children are to be retrieved.</param>
		/// <returns>List of immediate child Transforms in order.</returns>
		public static List<Transform> Children(this Transform parent)
		{
			List<Transform> children = new(parent.childCount);
			for (int childIndex = 0; childIndex < parent.childCount; childIndex++)
				children.Add(parent.GetChild(childIndex));

			return children;
		}

		/// <summary>
		/// Deactivates all children of a Transform by setting them inactive.
		/// ISN'T recursive; it only affects the immediate children of the Transform.
		/// </summary>
		/// <param name="startTransform">Transform whose children to hide.</param>
		/// <param name="deactivateSelf">Whether to deactivate the <paramref name="startTransform"/> itself.</param>
		/// <returns>Original <paramref name="startTransform"/> for fluent method chaining.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the <paramref name="startTransform"/> is null.</exception>
		public static Transform DeactivateAllChildren(this Transform startTransform, bool deactivateSelf = false)
		{
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			// Deactivate self if requested.
			if (deactivateSelf)
				startTransform.gameObject.SetActive(false);

			for (int i = 0; i < startTransform.childCount; i++)
			{
				Transform child = startTransform.GetChild(i);
				child.gameObject.SetActive(false);
			}

			return startTransform;
		}

		/// <summary>
		/// Deactivates all children of a Transform by setting them inactive.
		/// Is recursive; it affects all descendants of the Transform.
		/// </summary>
		/// <param name="startTransform">Transform whose children to hide.</param>
		/// <param name="deactivateSelf">Whether to deactivate the <paramref name="startTransform"/> itself.</param>
		/// <returns>Original <paramref name="startTransform"/> for fluent method chaining.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the <paramref name="startTransform"/> is null.</exception>
		public static Transform DeactivateAllChildrenRecursive(this Transform startTransform, bool deactivateSelf = false)
		{
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			// Deactivate self if requested.
			if (deactivateSelf)
				startTransform.gameObject.SetActive(false);

			foreach (Transform child in startTransform.GetComponentsInChildren<Transform>(true))
			{
				if (child != startTransform)
					child.gameObject.SetActive(false);
			}

			return startTransform;
		}

		/// <summary>
		/// Sets the GameObject of <paramref name="transform"/> to inactive and then destroys it.
		/// Destroy() does not immediately remove the object; it schedules the
		/// object to be destroyed at the end of the current frame.
		/// If you want the object to be removed instantly, you can use DestroyImmediate(),
		/// though this is generally discouraged unless absolutely necessary.
		/// This extension method Deactivates the object and then schedules it to be destroyed.
		/// </summary>
		/// <param name="transform">Transform to deactivate and destroy.</param>
		/// <param name="t">Optional delay in seconds before destruction.</param>
		public static void DeactivateAndDestroy(this Transform transform, float t = 0f)
		{
			transform.gameObject.SetActive(false);
			Object.Destroy(transform.gameObject, t);
		}

		/// <summary>
		/// Destroys all children of the specified <paramref name="parent"/>.
		/// The parent itself remains untouched.
		/// </summary>
		/// <param name="parent">Parent Transform whose children will be destroyed.</param>
		/// <param name="t">Optional delay in seconds before destruction.</param>
		public static void DeactivateAndDestroyAllChildren(this Transform parent, float t = 0f)
		{
			for (int i = parent.childCount - 1; i >= 0; i--)
				parent.GetChild(i).gameObject.DeactivateAndDestroy(t);
		}

		/// <summary>
		/// Destroys all children of the specified <paramref name="parent"/>.
		/// The parent itself remains untouched.
		/// </summary>
		/// <param name="parent">Parent Transform whose children will be destroyed.</param>
		/// <param name="t">Optional delay in seconds before destruction.</param>
		public static void DestroyAllChildren(this Transform parent, float t = 0f)
		{
			for (int i = parent.childCount - 1; i >= 0; i--)
				Object.Destroy(parent.GetChild(i), t);
		}

		/// <summary>
		/// Finds the first child Transform by name.
		/// </summary>
		/// <param name="parent">Parent Transform.</param>
		/// <param name="childName">Name of the child GameObject to find.</param>
		/// <param name="findRecursive">Optional: whether to search recursively through all children.</param>
		/// <param name="isCaseSensitive">Optional: whether the name search should be case sensitive.</param>
		/// <param name="includeInactive">Optional: whether to include inactive Transforms in the search.</param>
		/// <returns>First child Transform if found or null if not found.</returns>
		public static Transform? FirstChildByName(this Transform parent, string childName, bool findRecursive = false, bool isCaseSensitive = true, bool includeInactive = true)
		{
			if (childName == string.Empty)
				return null;

			foreach (Transform child in parent)
			{
				if (child.gameObject.activeSelf || includeInactive)
				{
					if ((isCaseSensitive && child.name == childName) ||
						(!isCaseSensitive && child.name.Equals(childName, System.StringComparison.OrdinalIgnoreCase)))
					{
						return child;
					}

					if (findRecursive)
					{
						Transform? foundChild = FirstChildByName(child, childName, true, isCaseSensitive, includeInactive);
						if (foundChild != null)
							return foundChild;
					}
				}
			}

			// No match found.
			return null;
		}

		/// <summary>
		/// Returns the full hierarchy path of the Transform.
		/// </summary>
		/// <param name="transform">Transform.</param>
		/// <param name="separator">Separator between path elements. Default is "/".</param>
		/// <param name="includeLeadingSeparator">If true, includes a leading separator.</param>
		/// <param name="maxDepth">Maximum number of hierarchy levels to include. 0 returns only this transform, -1 means no limit. Default is -1.</param>
		/// <returns>A string representing the path (e.g., "Parent/Child/Transform").</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when transform or separator is null. Empty separator is allowed.</exception>
		public static string FullHierarchyPath(this Transform transform, string separator = "/", bool includeLeadingSeparator = false, int maxDepth = -1)
		{
			// Sanity checks.
			if (transform == null)
				throw new System.ArgumentNullException(nameof(transform));
			if (separator == null)
				throw new System.ArgumentNullException(nameof(separator));

			// If maxDepth == 0, return only this transform's name.
			if (maxDepth == 0)
				return includeLeadingSeparator ? separator + transform.name : transform.name;

			// Use List to collect names, then join (more efficient than recursive string concatenation).
			List<string> names = new();
			Transform current = transform;
			int depth = 0;

			while (current != null && (maxDepth == -1 || depth < maxDepth))
			{
				names.Add(current.name);
				current = current.parent;
				depth++;
			}

			// Reverse and join.
			names.Reverse();
			string path = string.Join(separator, names);

			return includeLeadingSeparator ? separator + path : path;
		}

		/// <summary>
		/// Gets a component of type <typeparamref name="TCompoment"/> from the parents (and optionally itself) up to a maximum depth.
		/// </summary>
		/// <typeparam name="TCompoment">The type of component to find.</typeparam>
		/// <param name="transform">The Transform to start searching from.</param>
		/// <param name="maxDepth">
		/// Maximum number of parent levels to search.
		/// If includeSelf is true then 0 = itself, -1 = infinite.
		/// If includeSelf is false then 0 = parent, -1 = infinite.
		/// </param>
		/// <param name="includeSelf">If true, includes the Transform itself in the search; if false, starts from the parent.</param>
		/// <param name="includeInactive">If true, includes inactive GameObjects in the search; if false, only considers active GameObjects.</param>
		/// <returns>The component if found; otherwise, null.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="transform"/> is null.</exception>
		public static TCompoment? GetComponentInParents<TCompoment>(this Transform transform, int maxDepth = -1, bool includeSelf = true, bool includeInactive = false)
			where TCompoment : Component
		{
			// Sanity check.
			if (transform == null)
				throw new System.ArgumentNullException(nameof(transform));

			Transform current = includeSelf ? transform : transform.parent;
			int depth = 0;

			while (current != null && (maxDepth == -1 || depth <= maxDepth))
			{
				if (includeInactive || current.gameObject.activeInHierarchy)
				{
					TCompoment component = current.GetComponent<TCompoment>();
					if (component != null)
						return component;
				}

				current = current.parent;
				depth++;
			}

			return null;
		}

		/// <summary>
		/// Checks if the Transform or any of its parents have the specified tag.
		/// Excludes siblings; only checks the Transform itself and its parent hierarchy.
		/// </summary>
		/// <param name="startTransform">Transform to check.</param>
		/// <param name="tag">Case-sensitive tag to search for.</param>
		/// <param name="includeSelf">If true, checks the Transform itself; if false, only checks parents.</param>
		/// <returns>True if the tag is found; otherwise, false.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="startTransform"/> is null.</exception>
		/// <exception cref="System.ArgumentException">Thrown when <paramref name="tag"/> is null or empty.</exception>
		public static bool HasTagInParents(this Transform startTransform, string tag, bool includeSelf = false)
		{
			// Sanity checks.
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));
			if (string.IsNullOrEmpty(tag))
				throw new System.ArgumentException("Tag cannot be null or empty.", nameof(tag));

			// Start from the appropriate point.
			Transform? current = includeSelf ? startTransform : startTransform.parent;

			while (current != null)
			{
				if (current.CompareTag(tag))
					return true;

				current = current.parent;
			}

			return false;
		}

		/// <summary>
		/// Checks if the Transform or any of its parents have any of the specified tags.
		/// Excludes siblings; only checks the Transform itself and its parent hierarchy.
		/// </summary>
		/// <param name="startTransform">Transform to check.</param>
		/// <param name="includeSelf">If true, checks the Transform itself; if false, only checks parents.</param>
		/// <param name="tags">Case-sensitive tags to search for. Returns false if it's empty.</param>
		/// <returns>True if any of the tags are found; otherwise, false.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="startTransform"/> is null.</exception>
		/// <exception cref="System.ArgumentException">Thrown when <paramref name="tags"/> is null.</exception>
		public static bool HasAnyTagsInParents(this Transform startTransform, bool includeSelf = false, params string[] tags)
		{
			// Sanity checks.
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));
			if (tags == null || tags.Length == 0)
				throw new System.ArgumentException("At least one tag must be provided.", nameof(tags));
			if (tags == null)
				throw new System.ArgumentException("Tags cannot be null.", nameof(tags));

			// If there are no tags then return false immediately.
			if (tags.Length == 0)
				return false;

			// Start from the appropriate point.
			Transform? current = includeSelf ? startTransform : startTransform.parent;

			while (current != null)
			{
				// Check if current Transform has any of the tags.
				foreach (string tag in tags)
				{
					if (current.CompareTag(tag))
						return true;
				}

				current = current.parent;
			}

			return false;
		}

		/// <summary>
		/// Replaces the layer of all descendants of the <paramref name="startTransform"/> recursively.
		/// </summary>
		/// <param name="startTransform">Transform.</param>
		/// <param name="newLayerId">New layer ID to set.</param>
		/// <param name="layerIdToReplace">Layer ID to replace. If -1, replaces all layers. Default is -1.</param>
		/// <param name="maxDepth">Maximum depth to traverse. If -1, traverses all descendants. Default is -1.</param>
		/// <param name="includeSelf">If true, includes the Transform itself. Default is true.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when startTransform is null.</exception>
		public static void ReplaceAllLayersInChildren(this Transform startTransform, int newLayerId, int layerIdToReplace = -1, int maxDepth = -1, bool includeSelf = true)
		{
			// Sanity check.
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			ReplaceAllLayersInChildrenRecursive(startTransform, newLayerId, layerIdToReplace, maxDepth, 0, includeSelf);
		}

		/// <summary>
		/// Recursively replaces the layer of a Transform and its descendants up to a maximum depth.
		/// </summary>
		/// <param name="current">The current Transform to process. Can be null.</param>
		/// <param name="newLayerId">New layer ID to set.</param>
		/// <param name="layerIdToReplace">Layer ID to replace. If -1, replaces all layers. Default is -1.</param>
		/// <param name="maxDepth">Maximum depth to traverse. If -1, traverses all descendants. Default is -1.</param>
		/// <param name="currentDepth">Current depth in the hierarchy (0 = root of the search).</param>
		/// <param name="includeSelf">If true, includes the Transform itself. Default is true.</param>
		private static void ReplaceAllLayersInChildrenRecursive(Transform? current, int newLayerId, int layerIdToReplace, int maxDepth, int currentDepth, bool includeSelf)
		{
			if (current == null)
				return;

			// Process current.
			if (includeSelf || currentDepth > 0)
			{
				if (layerIdToReplace == -1 || current.gameObject.layer == layerIdToReplace)
					current.gameObject.layer = newLayerId;
			}

			// Stop if maxDepth reached.
			if (maxDepth != -1 && currentDepth >= maxDepth)
				return;

			// Recurse into children.
			for (int i = 0; i < current.childCount; i++)
			{
				ReplaceAllLayersInChildrenRecursive(current.GetChild(i), newLayerId, layerIdToReplace, maxDepth, currentDepth + 1, true);
			}
		}

		/// <summary>
		/// Reset the local position, local rotation, and local scale of the <paramref name="transform"/> to their default values.
		/// </summary>
		public static void ResetAllLocal(this Transform transform)
		{
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}

		/// <summary>
		/// Reset the position, rotation, and scale of the <paramref name="transform"/> to their default values.
		/// </summary>
		public static void ResetAll(this Transform transform)
		{
			transform.position = Vector3.zero;
			transform.rotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}

		/// <summary>
		/// Sets its childs to static or not static, up to a maximum depth.
		/// </summary>
		/// <param name="startTransform">Transform.</param>
		/// <param name="makeItStatic">True to make static; false to make non-static.</param>
		/// <param name="maxDepth">
		/// Maximum number of children to traverse.
		/// If <paramref name="includeSelf"/> is true then 0 = itself, 1 = the children of the first child.
		/// If <paramref name="includeSelf"/> is false then 0 = the children of its first child.</param>
		/// <param name="includeSelf">If true, includes the GameObject itself. Default is true.</param>
		/// <param name="includeInactive">If true, includes inactive GameObjects. Default is true.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject is null.</exception>
		public static void SetChildrenStatic(this Transform startTransform, bool makeItStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true)
		{
			// Sanity check.
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			// Get all descendants.
			Transform[] allTransforms = startTransform.GetComponentsInChildren<Transform>(includeInactive);

			foreach (Transform t in allTransforms)
			{
				// Skip self if not includeSelf.
				if (!includeSelf && t == startTransform)
					continue;

				// Calculate depth.
				int depth = 0;
				Transform current = t;
				while (current != startTransform && current != null)
				{
					depth++;
					current = current.parent;
				}

				// Skip if depth exceeds maxDepth.
				if (maxDepth != -1 && depth > maxDepth)
					continue;

				t.gameObject.isStatic = makeItStatic;
			}
		}

		/// <summary>
		/// Sets its parents to static or not static, up to a maximum depth.
		/// </summary>
		/// <param name="startTransform">Transform.</param>
		/// <param name="isStatic">True to make static; false to make non-static.</param>
		/// <param name="maxDepth">
		/// Maximum number of parents to traverse.
		/// If <paramref name="includeSelf"/> is true then 0 = itself, 1 = the parents of the first parent.
		/// If <paramref name="includeSelf"/> is false then 0 = the children of its first parent.</param>
		/// <param name="includeSelf">If true, includes the GameObject itself. Default is true.</param>
		/// <param name="includeInactive">If true, includes inactive GameObjects. Default is true.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when gameObject is null.</exception>
		public static void SetParentsStatic(this Transform startTransform, bool isStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true)
		{
			if (startTransform == null)
				throw new System.ArgumentNullException(nameof(startTransform));

			Transform current = includeSelf ? startTransform : startTransform.parent;
			int depth = 0;

			while (current != null && (maxDepth == -1 || depth <= maxDepth))
			{
				if (includeInactive || current.gameObject.activeInHierarchy)
				{
					current.gameObject.isStatic = isStatic;
				}

				current = current.parent;
				depth++;
			}
		}
	}
}
