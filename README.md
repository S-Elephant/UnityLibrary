

# Table of Contents

1. [About](#about)
2. [Installation](#installation)
3. [Coroutine Starter](#coroutinestarter)
4. [Menus and Windows](#menus-and-windows)
5. [Loggers](#loggers)
6. [Extensions](#extensions)
7. [Audio](#audio)
8. [Unity Objects](#unity-objects)
9. [Geo Systems](#geo-systems)
10. [Math](#math)
11. [Networks](#networks)
12. [Securities](#securities)
13. [String Operations](#string-operations)
14. [Spatial Algorithms](#spatial-algorithms)
15. [Pathfinding](#pathfinding)
16. [UGUI](#ugui)
17. [FAQ](#faq)
18. [Other](#other)
19. [For Developers](#for-developers)
20. [Version History](#version-history)
21. [I/O](#io)
22. [Upgrade Instructions](#upgrade-instructions)

# About

A Unity utility DLL library with runtime helpers and a separate editor tools assembly. The baseline is **Unity 2022.3.7f1 (LTS)**. The library uses C# 9 and targets `netstandard2.1` and `net48`.

# Installation

Choose either source files or compiled DLLs; importing both creates duplicate types.

- **Source:** Copy the feature folders from `Elephant.UnityLibrary/` into a folder under `Assets/`. Put the contents of `Elephant.UnityLibrary.EditorOnly/` under an `Editor` folder, such as `Assets/Elephant/Editor/`.
  - Include `Properties/AssemblyInfo.cs` with the runtime source for the geometry Inspector's internal Undo bridge. It supports Unity's default `Assembly-CSharp-Editor` assembly. If using custom assembly definitions, grant `InternalsVisibleTo` to your editor assembly's name instead.
- **DLLs:** Use the build output for the target framework that matches your Unity project's API Compatibility Level. Place `Elephant.UnityLibrary.dll` under `Assets/Plugins/`. Place `Elephant.UnityLibrary.EditorOnly.dll` under `Assets/Plugins/Editor/` and ensure its Plugin Inspector settings enable only the Editor platform.
- Use the same DLL pair for Windows, macOS, and Linux editors. Platform and editor/player behavior are selected at runtime; no `UNITY_EDITOR` or OS-specific compilation symbols are needed to build these DLLs. Keep the editor DLL enabled only for the Editor.
- Do not copy this repository's reference assemblies (`UnityEngine.dll` and `UnityEditor.dll`), test project, or build folders into `Assets/`.

The deprecated localization assembly was removed in version 5.0.0. See the [4.x to 5.x upgrade instructions](#upgrade-instructions) before upgrading a project that uses it.

# CoroutineStarter

Allows you to start coroutines from non-MonoBehaviour code and optionally manage and track them. Supports cancellation by category or tag and an optional completion callback. Example screenshot:

![CoroutineStarter screenshot](ReadmeResources/CoroutineStarter.jpg)

## Example

Place these members in a MonoBehaviour attached to a GameObject. Import `System.Collections`, `UnityEngine`, and `Elephant.UnityLibrary.Coroutines`.

```csharp
private IEnumerator WaitMe(float seconds)
{
	yield return new WaitForSeconds(seconds);
	Debug.Log($"Done waiting for {seconds} seconds.");
}

private void SomeOptionalCallback()
{
	Debug.Log("Finished.");
}

private void Awake()
{
	CoroutineStarter.Instance.StartCoroutineTracked(
		() => WaitMe(2f), "Debug", "Example", onComplete: SomeOptionalCallback);
}

private void OnDisable()
{
	CoroutineStarter.Instance.StopTrackedCoroutines("Debug", "Example");
}
```

Use `StopTrackedCoroutines("Debug")` to stop all tracked coroutines in the main category. Completion callbacks run after normal completion.

Reusing a coroutine name with `stopExisting: false` leaves the older coroutine running and tracks the replacement. The older coroutine's completion callback still runs, but its completion does not remove the replacement from tracking.

## Methods, properties and functions

```c#
// Events.
public event EventHandler<CoroutineValue>? OnStartTrackingCoroutine;
public event EventHandler<CoroutineValue>? OnStopTrackingCoroutine;

// Methods and properties.
CoroutineStarter.UncategorizedValue // Used as a default value when no main- or sub-category is specified.
CoroutineStarter.Instance // Access the CoroutineStarter singleton instance.
CoroutineStarter.Instance.StopAllTrackedOnUnloadScene // If true, will stop and untrack all coroutines when the scene is being unloaded. Defaults to false.
CoroutineStarter.Instance.MainCategoriesToStopOnUnloadScene // All main-categories to stop and untrack when the scene is being unloaded. Defaults to none.
CoroutineStarter.TotalTrackedCoroutinesStarted;
CoroutineStarter.TotalTrackedCoroutinesStopped;

// Public functions.
public virtual Coroutine StartCoroutineTracked(Func<IEnumerator> routine, string mainCategory = UncategorizedValue, string subCategory = UncategorizedValue, [CallerMemberName] string callerName = "", Action? onComplete = null, params string[] tags);

public virtual Coroutine StartCoroutineNamedTracked(Func<IEnumerator> routine, string? coroutineName = null, string mainCategory = UncategorizedValue, string subCategory = UncategorizedValue, bool stopExisting = true, [CallerMemberName] string callerName = "", Action? onComplete = null, params string[] tags);

public virtual bool StopTrackedCoroutine(string coroutineName);

public virtual bool StopTracking(string coroutineName);

public virtual int StopAllTrackedCoroutines();

public new void StopAllCoroutines();

public virtual List<string> StopTrackedCoroutines(string? mainCategory = null, string? subCategory = null, List<string>? tags = null);
```

# Menus and Windows

They are located under `Tools > Elephant`.

![Play from start scene](ReadmeResources/PlayFromStartScene.jpg)

![Bulk object transformer](ReadmeResources/BulkObjectTransformer.jpg)

![Time scale editor](ReadmeResources/TimeScaleEditor.jpg)

# Loggers

## Example implementation of the non-static variant

```csharp
using Elephant.UnityLibrary.Logging;
using UnityEngine;

public class PokemonLogger : ConsoleLogger
{
	public PokemonLogger() : base("Pokemon")
	{
#if !DEBUG
		FilterLogType = LogType.Warning;
#endif
	}
}

public class LoggingExample : MonoBehaviour
{
	private readonly PokemonLogger _logger = new();

	private void Awake()
	{
		Debug.unityLogger.filterLogType = LogType.Log;
		Debug.unityLogger.logEnabled = true;
		_logger.Log("A yellow mouse entered your code. Prepare for an epic battle!");
	}
}
```

Override `IsLogTypeAllowed(LogType logType)` to add your own logging conditions.

# Extensions

## Between

```c#
public static bool IsBetween<T>(this T value, T min, T max)	where T : IComparable<T>
public static bool IsBetweenII<T>(this T value, T min, T max) where T : IComparable<T>
public static bool IsBetweenEI<T>(this T value, T min, T max) where T : IComparable<T>
public static bool IsBetweenIE<T>(this T value, T min, T max) where T : IComparable<T>
public static bool IsBetweenEE<T>(this T value, T min, T max) where T : IComparable<T>
```

## Color

```c#
public static Color Alpha(this Color color, float alpha)
public static Color Alpha(this Color color, Color colorAlpha)
public static Color Darken(this Color color, float blendFactor)
public static Color Hue(this Color color, float hue)
public static Color Lighten(this Color color, float blendFactor)
public static Color Saturate(this Color color, float saturation)
```

## Enumerable

```c#
// Return random element(s).
public static IEnumerable<T> GetRandom<T>(this IEnumerable<T> source, int count);

// Return random element.
public static T GetRandom<T>(this IEnumerable<T> source);

// Shuffle a copy of the elements. Leaves the source unchanged.
public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source);

// Shuffle a copy using a seed. Leaves the source unchanged.
public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source, int seed)

// Determines if the source is empty.
public static bool IsEmpty<TSource>(this IEnumerable<TSource> source);

// Return true if ALL of values are contained in source.
// Returns true if values is empty.
public static bool ContainsAll<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> values);

// Return true if NONE of values are contained in source.
// Returns true if either source or values is empty.
public static bool ContainsNone<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> values);

// Determines if the <paramref name="source"/> is empty.
public static bool None<TSource>(this IEnumerable<TSource> source);

// Determines whether no elements of a sequence satisfy a condition. This is the same as !source.Any(..).
public static bool None<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);

// Return true if the first item of source equals itemToCompare.
public static bool IsFirst<TSource>(this IEnumerable<TSource> source, TSource itemToCompare);

// Return true if the last item of source equals itemToCompare.
public static bool IsLast<TSource>(this IEnumerable<TSource> source, TSource itemToCompare);

// Return true if EVERY item in source is unique or if it is empty or null.
public static bool AreAllItemsUnique<TSource>(this IEnumerable<TSource>? source);
```

## Enum

```c#
// Adds the specified flags to the enum value.
public static TEnum AddFlags<TEnum>(this TEnum value, TEnum flags);

// Returns true if the enum type has the [Flags] attribute applied.
public static bool IsFlagged<TEnumType>(this TEnumType value);

// Removes the specified flags from the enum value.
public static TEnum RemoveFlags<TEnum>(this TEnum value, TEnum flags);

// Toggles the specified flags on the enum value.
public static TEnum ToggleFlags<TEnum>(this TEnum value, TEnum flags);
```


## Float

```c#
// Determines if two float values are approximately equal within the specified tolerance.
public static bool AreRoughlyEqual(this float value, float other, float tolerance = MathConstants.SafeGameTolerance)

// Determines if two float values are approximately unequal within the specified tolerance.
public static bool AreRoughlyUnequal(this float value, float other, float tolerance = MathConstants.SafeGameTolerance)

// Returns true if value is roughly zero.
public static bool IsRoughlyZero(this float value, float tolerance = MathConstants.SafeGameTolerance)

// Returns true if value is roughly non-zero.
public static bool IsNotRoughlyZero(this float value, float tolerance = MathConstants.SafeGameTolerance)
```

## GameObject

```c#
// Adds a component if it doesn't already exist on the GameObject.
public static TComponent AddComponentIfMissing<TComponent>(this GameObject gameObject);

// Adds a component of type <typeparamref name="TComponent"/> if it doesn't already exist on its children.
public static TComponent AddComponentIfMissingInChildrenRecursive<TComponent>(this GameObject gameObject, bool includeInactive = false);

// Returns a list of all immediate child GameObjects in order.
public static List<GameObject> ChildGameObjects(this GameObject parent);

// Returns a list of all immediate child Transforms in order.
public static List<Transform> Children(this GameObject parent);

// Sets GameObject to inactive and then destroys it.
public static void DeactivateAndDestroy(this GameObject gameObject, float t = 0f);

// Sets only the children of the GameObject to inactive and then destroys them.
public static void DeactivateAndDestroyAllChildren(this GameObject parent, float t = 0f);

// Destroys only the children of the GameObject.
public static void DestroyAllChildren(this GameObject parent, float t = 0f);

// Deactivates the gameObject and then destroys it immediately.
public static void DeactivateAndDestroyImmediately(this GameObject gameObject);

// Finds the first child GameObject by name.
public static GameObject? FirstChildByName(this GameObject parent, string childName, bool findRecursive = false, bool isCaseSensitive = true, bool includeInactive = true);

// Finds the first child GameObject by partial name.
public static GameObject? FirstChildByPartialName(this GameObject parent, string childName, bool findRecursive = false, bool isCaseSensitive = true, bool includeInactive = true);

// Returns the full hierarchy path of the GameObject.
public static string FullHierarchyPath(this GameObject gameObject, string separator = "/", bool includeLeadingSeparator = false, int maxDepth = -1);

// Gets a component from the parents (and optionally itself) up to a maximum depth.
public static TCompoment? GetComponentInParents<TCompoment>(this GameObject gameObject, int maxDepth = -1, bool includeSelf = true, bool includeInactive = false);

// Checks if the GameObject or any of its parents have the specified tag. Excludes siblings; only checks the Transform itself and its parent hierarchy.
public static bool HasTagInParents(this GameObject startGameObject, string tag, bool includeSelf = false);

// Checks if the GameObject or any of its parents have any of the specified tags. Excludes siblings; only checks the Transform itself and its parent hierarchy.
public static bool HasAnyTagsInParents(this GameObject startGameObject, bool includeSelf = false, params string[] tags);

// Replaces the layer of all descendants recursively.
public static void ReplaceAllLayersInChildren(this GameObject gameObject, int newLayerId, int layerIdToReplace = -1, int maxDepth = -1, bool includeSelf = true);

// Sets its children to static or not static, up to a maximum depth.
public static void SetChildrenStatic(this GameObject gameObject, bool makeItStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true);

/// Sets its parents to static or not static, up to a maximum depth.
public static void SetParentsStatic(this GameObject gameObject, bool isStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true);
```

## General

```c#
// Returns the orthographic camera bounds in world space.
public static Bounds OrthographicBounds(this Camera camera);

// Searches recursively for a child transform with the specified name within the descendants of the given parent transform.
public static Transform FindRecursively(this Transform parent, string name);
```

## List

```c#
// Shuffle the elements. Modifies the source list. Return value is for fluent method chaining.
public static IList<T> Shuffle<T>(this IList<T> list);

// Add itemToAdd only if it doesn't already exist in list. Modifies the source list. Return value is for fluent method chaining.
public static List<T> AddUnique<T>(this List<T> list, T itemToAdd);

// Add items but only those that don't already exist in list. Modifies the source list. Return value is for fluent method chaining.
public static List<T> AddRangeUnique<T>(this List<T> list, IEnumerable<T> items);

// Add the item to the source list unless it already exists in that list in which case it will remove it instead. Modifies the source list. May modify the source list. Return value is for fluent method chaining.
public static IList<TSource> AddOrRemoveIfExists<TSource>(this IList<TSource> list, TSource item);

// Add the item to the <paramref name="list"/> unless it already exists in that list in which case it will remove it instead.
// If <paramref name="list"/> is null then nothing happens. May modify the source list. Return value is for fluent method chaining.
public static IList<TSource>? AddOrRemoveIfExistsNullable<TSource>(this IList<TSource>? list, TSource item);

// Return random element and remove it from the source list.
public static T GetRandomAndRemove<T>(this List<T> source);
```

## Rect

```c#
// Calculates the combined Axis-Aligned Bounding Box (AABB) from a collection
// of Rect objects. This method determines the minimum and maximum extents of
// the collection and returns a Rect that encompasses all the Rect objects within
// it. If the collection is null or empty, a Rect with zero position and size is
// returned.
public static Rect Combine(this IEnumerable<Rect>? rects);
```

## Transform

```c#
// Activate all children of a Transform by setting them active.
public static Transform ActivateAllChildren(this Transform transform, bool activateSelf = false);

// Activate all children of a Transform by setting them active. Is recursive; it affects all descendants of the Transform.
public static Transform ActivateAllChildrenRecursive(this Transform startTransform, bool activateSelf = false);

// Activates the Transform and all its parent Transforms by setting them active, moving up the hierarchy until the root is reached.
public static Transform ActivateAllParents(this Transform startTransform, bool activateSelf = false);

// Returns a list of all immediate child GameObjects in order.
public static List<GameObject> ChildGameObjects(this Transform parent);

// Returns a list of all immediate child Transforms in order.
public static List<Transform> Children(this Transform parent);

// Deactivates all children of a Transform by setting them inactive.
public static Transform DeactivateAllChildren(this Transform transform, bool deactivateSelf = false);

// Deactivates all children of a Transform by setting them inactive. Is recursive; it affects all descendants of the Transform.
public static Transform DeactivateAllChildrenRecursive(this Transform transform, bool deactivateSelf = false);

// Sets GameObject of this Transform to inactive and then destroys it.
public static void DeactivateAndDestroy(this Transform transform, float t = 0f);

// Sets only the children of the GameObject to inactive and then destroys them.
public static void DeactivateAndDestroyAllChildren(this Transform parent, float t = 0f);

// Destroys only the children of the GameObject.
public static void DestroyAllChildren(this Transform parent, float t = 0f);

// Finds the first child Transform by name.
public static Transform? FirstChildByName(this Transform parent, string childName, bool findRecursive = false, bool isCaseSensitive = true, bool includeInactive = true);

// Scale flip extensions.
public static void FlipX(this Transform transform);
public static void FlipY(this Transform transform);
public static void FlipZ(this Transform transform);
public static void FlipXY(this Transform transform);
public static void FlipXZ(this Transform transform);
public static void FlipYZ(this Transform transform);

// Returns the full hierarchy path of the Transform.
public static string FullHierarchyPath(this Transform transform, string separator = "/", bool includeLeadingSeparator = false, int maxDepth = -1);

// Gets a component from the parents (and optionally itself) up to a maximum depth.
public static TCompoment? GetComponentInParents<TCompoment>(this Transform transform, int maxDepth = -1, bool includeSelf = true, bool includeInactive = false);

// Checks if the Transform or any of its parents have the specified tag. Excludes siblings; only checks the Transform itself and its parent hierarchy.
public static bool HasTagInParents(this Transform startTransform, string tag, bool includeSelf = false);

// Checks if the Transform or any of its parents have any of the specified tags. Excludes siblings; only checks the Transform itself and its parent hierarchy.
public static bool HasAnyTagsInParents(this Transform startTransform, bool includeSelf = false, params string[] tags);

// Replaces the layer of all descendants recursively.
public static void ReplaceAllLayersInChildren(this Transform startTransform, int newLayerId, int layerIdToReplace = -1, int maxDepth = -1, bool includeSelf = true);

// Reset extensions.
public static void ResetLocalPosition(this Transform transform);
public static void ResetLocalRotation(this Transform transform);
public static void ResetLocalScale(this Transform transform);
public static void ResetPosition(this Transform transform);
public static void ResetRotation(this Transform transform);

// Rotation extensions.
public static void RotateAroundLocalX(this Transform transform, float angle);
public static void RotateAroundLocalXY(this Transform transform, float xAngle, float yAngle);
public static void RotateAroundLocalXZ(this Transform transform, float xAngle, float zAngle);
public static void RotateAroundLocalY(this Transform transform, float angle);
public static void RotateAroundLocalYZ(this Transform transform, float yAngle, float zAngle);
public static void RotateAroundLocalZ(this Transform transform, float angle);
public static void RotateAroundX(this Transform transform, float angle);
public static void RotateAroundXY(this Transform transform, float xAngle, float yAngle);
public static void RotateAroundXZ(this Transform transform, float xAngle, float zAngle);
public static void RotateAroundY(this Transform transform, float angle);
public static void RotateAroundYZ(this Transform transform, float yAngle, float zAngle);
public static void RotateAroundZ(this Transform transform, float angle);


// Sets its children to static or not static, up to a maximum depth.
public static void SetChildrenStatic(this Transform startTransform, bool makeItStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true);

/// Sets its parents to static or not static, up to a maximum depth.
public static void SetParentsStatic(this Transform startTransform, bool isStatic, int maxDepth = -1, bool includeSelf = true, bool includeInactive = true);

// Reset the position, rotation, and scale to their default values.
public static void ResetAll(this Transform transform);

// Reset the local position, local rotation, and local scale to their default values.
public static void ResetAllLocal(this Transform transform);

// Set extensions.
public static void SetLocalX(this Transform transform, float x);
public static void SetLocalXY(this Transform transform, float x, float y);
public static void SetLocalXZ(this Transform transform, float x, float z);
public static void SetLocalY(this Transform transform, float y);
public static void SetLocalYZ(this Transform transform, float y, float z);
public static void SetLocalZ(this Transform transform, float z);
public static void SetX(this Transform transform, float x);
public static void SetXY(this Transform transform, float x, float y);
public static void SetXZ(this Transform transform, float x, float z);
public static void SetY(this Transform transform, float y);
public static void SetYZ(this Transform transform, float y, float z);
public static void SetZ(this Transform transform, float z);

// Scale extensions.
public static void SetLocalScaleX(this Transform transform, float x);
public static void SetLocalScaleXY(this Transform transform, float x, float y);
public static void SetLocalScaleXZ(this Transform transform, float x, float z);
public static void SetLocalScaleY(this Transform transform, float y);
public static void SetLocalScaleYZ(this Transform transform, float y, float z);
public static void SetLocalScaleZ(this Transform transform, float z);
public static void SetScaleX(this Transform transform, float x);
public static void SetScaleXY(this Transform transform, float x, float y);
public static void SetScaleXZ(this Transform transform, float x, float z);
public static void SetScaleY(this Transform transform, float y);
public static void SetScaleYZ(this Transform transform, float y, float z);
public static void SetScaleZ(this Transform transform, float z);

// Translate extensions.
public static void TranslateX(this Transform transform, float x);
public static void TranslateXLocal(this Transform transform, float x);
public static void TranslateXY(this Transform transform, float x, float y);
public static void TranslateXYLocal(this Transform transform, float x, float y);
public static void TranslateXZ(this Transform transform, float x, float z);
public static void TranslateXZLocal(this Transform transform, float x, float z);
public static void TranslateY(this Transform transform, float y);
public static void TranslateYLocal(this Transform transform, float y);
public static void TranslateYZ(this Transform transform, float y, float z);
public static void TranslateYZLocal(this Transform transform, float y, float z);
public static void TranslateZ(this Transform transform, float z);
public static void TranslateZLocal(this Transform transform, float z);
```

## Vector

```c#
// Convert 3D vector3 into the correct 2D Vector2. The Vector3.y value is discarded.
public static Vector2 To2d(this Vector3 vector3);

// Convert 2D vector2 into the correct 3D Vector3.
// The Vector3.y value is set to 0f and the vector2.y value is set to the Vector3.z value.
public static Vector3 To3d(this Vector2 vector2);

// Returns the normalized direction from one vector to another.
public static Vector2 DirectionTo(this Vector2 from, Vector2 to);

// Returns the normalized direction from one vector to another.
public static Vector3 DirectionTo(this Vector3 from, Vector3 to);

// Conversions below map each component directly: x to x, y to y, z to z, and w to w, using 0f for any components that do not exist.
public static Vector2 ToVector2(this Vector3 vector3);
public static Vector2 ToVector2(this Vector4 vector4);
public static Vector3 ToVector3(this Vector2 vector2, float z = 0f);
public static Vector3 ToVector3(this Vector4 vector4);
public static Vector4 ToVector4(this Vector2 vector2, float z = 0f, float w = 0f);
public static Vector4 ToVector4(this Vector3 vector3, float w = 0f);
```




## Wrapping

```c#
// Keeps the value between min and max. If it exceeds max then it'll start over at min again (keeping the overflow value).
public static int Wrap(this int value, int max, int min = 0);

// Keeps the value between 1 and max. If it exceeds max then it'll start over at min again (keeping the overflow value).
public static int RecycleOne(this int value, int max);

// Keeps the value between min and max. If it exceeds max then it'll start over at min again (keeping the overflow value).
public static int? Wrap(this int? value, int max, int min = 0);

// Keeps the value between 1 and max. If it exceeds max then it'll start over at min again (keeping the overflow value).
public static int? RecycleOne(this int? value, int max);
```



# Audio

AudioMgr2D class can be used either directly or by inheriting from it. It has among others volume controls and can play random music. Here's an example using inheritance:

```c#
public class AudioService : AudioMgr2D
{
    private SettingsService _settingsService = null!;
  
    public AudioService Initialize(SettingsService settingsService)
    {
        _settingsService = settingsService;
        ApplyAudioConfig(_settingsService.Data.AudioSettings.ToAudioConfig());
        return this;
    }
  
    public void SaveSettingsToDisk()
    {
        _settingsService.Data.AudioSettings = MyAudioSettings.FromAudioConfig(ToConfig());
        _settingsService.SaveToDisk();
    }
  
    public void PlayButtonClickSfx() => PlaySfx("Sfx_Click");
    public void PlayLevelCompleteSfx() => PlaySfx("Sfx_LevelComplete");
}
```



# Unity Objects

## Camera

- FlyCam
- ResolutionIndependentCamera
- ScaleCameraWithScreenResolution

## Core

- Singleton
- SingletonNonPersistent

## Debugging (Editor only)

- RenderNormals (for testing normals, shadows, etc.)
  - RenderNormalsData

![Render normals example](ReadmeResources/RenderNormalsExample.jpg)
![Render normals inspector](ReadmeResources/RenderNormalsInspector.jpg)

## Editor

- AutoOpenAndFocusConsole (included in the editor tools assembly).

## Various

See [Other](#other) for additional utilities.


# Geo Systems

Provides geometry helpers and outline renderers for polygons and multipolygons.

![Complex polygon example](ReadmeResources/ComplexPolygonExample.jpg)

<p float="left">
  <img src="ReadmeResources/ComplexPolygonExample2.jpg" width="48%" />
  <img src="ReadmeResources/ComplexPolygonExampleInspector.jpg" width="48%" />
</p>

## Geometry object Classes

- **GeometryVertex**
  - Is just a coordinate.
- **GeometryLine**
  - Contains 2 vertices.
- **Ring**
  - Contains 0 or more lines.
- **Polygon**
  - Contains 0 or 1 exterior ring and 0 or more interior rings.
- **MultiPolygon**
  - Contains zero or more polygons.

## Geometry renderers

- **DynamicMeshLinesRenderer**
  - **DynamicMeshLinesRendererEditor** (editor only)
    - Inspector refresh in Edit Mode replaces generated objects and resources immediately and supports Undo.
- **GeometryFillRenderer**
  - Fills simple planar polygons, including concave outlines. Holes and self-intersecting outlines are unsupported. Local vertices use the full object transform; world-space vertices are converted to mesh-local coordinates.
- **MultiPolygonRenderer**

## Helpers

### WktPolygonParser

```c#
// Parse a WKT string representing either a POLYGON or a MULTIPOLYGON.
public static List<List<List<Vector2>>> ParseWkt(string? wkt);

// Splits a multi-polygon string into polygon strings.
public static List<string> SplitMultiPolygonIntoPolygons(string multiPolygonContent)

// Returns true if the geometry is truly a multi-polygon (instead of a regular polygon).
public static bool IsMultiPolygon(List<List<List<Vector2>>> geometry)

// Convert geometry into either a POLYGON or MULTIPOLYGON WKT string.
public static string ToWktString(List<List<List<Vector2>>> geometry, bool forceAsMultiPolygon = false, string defaultValue = EmptyMultiPolygon)
```

### WktPolygonUtils

```c#
/// Calculate bounds of a multi-polygon its points.
public static (Vector2 MinBounds, Vector2 MaxBounds) PointsToBounds(List<List<List<Vector2>>> geometry);

// Calculate center vector from min- and max bounds.
public static Vector2 CenterFromBounds(Vector2 minBounds, Vector2 maxBounds);

// Rotates a complex geometry consisting of multiple polygons.
public static List<List<List<Vector2>>> RotatePoints(List<List<List<Vector2>>> geometry, float degrees, Vector2 origin)

// Rotates a geometry represented by a WKT (Well-Known Text) string.
public static List<List<List<Vector2>>> RotateWktStringAsPoints(string wktString, float degrees, Vector2 origin);

// Rotates a geometry represented by a WKT string and returns the result as a WKT string.
public static string RotateWktString(string wktString, float degrees, Vector2 origin)

// Normalizes the degrees to be within 0 to 359.99999.
public static float NormalizeDegrees(float degrees);

// Translate (=move its position) the wktString.
public static string Translate(string wktString, Vector2 translation);

// Translate (=move its position) the geometry.
public static List<List<List<Vector2>>> Translate(List<List<List<Vector2>>> geometry, Vector2 translation);

// Calculates the area of a polygonal ring using the Shoelace formula.
// Uses double-precision intermediate calculations; input and output use floats.
public static float CalculateRingArea(List<Vector2> ring);

// Calculates the area of a multi-polygon using the Shoelace formula.
// Uses double-precision intermediate calculations; input and output use floats.
public static float CalculateSurfaceArea(List<List<List<Vector2>>> multipolygon);
```

# Math

```c#
RectGeometry.CalcMaxRectsInRect(Rect containerRect, Rect rectSize)
```

# Networks

```c#
// Available in the DLL; the override affects only the Unity Editor and is ignored in players.
NetworkStatus.TestOverrideInternetConnectionToUnavailable
NetworkStatus.HasReachableInternetConnection()
```

# Securities

`NumericObfuscator` class that can obfuscate and deobfuscate `decimals`, `doubles`, `floats`, `ints`, `longs` which provides basic protection against memory hacking.

# String Operations

```c#
StringOperations.CapitalizeFirstChar(string stringToCapitalize)
StringOperations.CapitalizeFirstCharNullable(string? stringToCapitalize)
StringOperations.ConvertToBool(string? value) // Accepts: "true", "True", "false", "False", 1, 0, "", <null>
StringOperations.CountUnicodeCharacters(string value)
StringOperations.EncloseByIfNotAlready(string value, char encloser)
StringOperations.Join(char separatorChar, params string?[] stringsToCombine)
StringOperations.JoinWithLeading(char separatorChar, params string?[] stringsToCombine)
StringOperations.JoinWithTrailing(char separatorChar, params string?[] stringsToCombine)
StringOperations.JoinWithLeadingAndTrailing(char separatorChar, params string?[] stringsToCombine)
StringOperations.RemoveSubstringFromString(string source, string substringToRemove)
StringOperations.RemoveSubstringsFromString(string source, IEnumerable<string> substringsToRemove)
StringOperations.SplitByNewLine(string value, StringSplitOptions stringSplitOptions = StringSplitOptions.None)
StringOperations.TakeFirst(this string value, int length)
StringOperations.TakeLast(this string value, int length)
StringOperations.ToTitleCase(string stringToTitleCase)
StringOperations.ToTitleCaseNullable(string? stringToTitleCase)
```

# Spatial Algorithms

Examples of spatial 2D algorithms include Bounding Volume Hierarchies (BVH), Delaunay Triangulation, Quadtree, Spatial Hashing, and Sweep and Prune.

| Algorithm                             | Use Case                                          | How It Works                                                 | Benefits                                                     | Drawbacks                                                  |
| ------------------------------------- | ------------------------------------------------- | ------------------------------------------------------------ | ------------------------------------------------------------ | ---------------------------------------------------------- |
| **Bounding Volume Hierarchies (BVH)** | Managing hierarchical bounds of objects.          | Objects are grouped into bounding boxes, forming a tree structure. Spatial queries are answered by testing for intersections with bounding boxes. | Good for optimizing collision detection. Fewer object checks due to hierarchy. | Tree may need to be rebalanced as objects move.            |
| **Delaunay Triangulation**            | Optimizing networks or graphs in 2D.              | Creates a mesh of triangles between points in a 2D plane, ensuring no point is inside the circumcircle of any triangle. | Useful for pathfinding, terrain generation, and minimizing overlap in connections. | More complex to implement and maintain than other methods. |
| **Quadtree**                          | Organizing objects into hierarchical grids in 2D. | The 2D space is recursively subdivided into four quadrants. Each node can have up to four children. If a region has too many objects, it's subdivided. | Efficient for collision detection, range queries, and nearest-neighbor searches. Reduces need to check every object. | Performance can degrade if objects are clustered.          |
| **Spatial Hashing**                   | Managing many objects in a 2D space.              | A 2D grid is created, hashing each object into a specific cell based on its spatial location. Objects in the same or neighboring cells are checked for interactions. | Fast lookup for nearby objects. More memory efficient than a quadtree in certain scenarios. | Requires tuning of the grid size based on distribution.    |
| **Sweep and Prune**                   | Dynamic environments for collision detection.     | Objects are sorted along a single axis, overlaps between objects are computed, then checked on a second axis. | Efficient for detecting collisions between moving objects.   | Less efficient in highly clustered environments.           |



## Spatial Hashing

```c#
using System.Collections.Generic;
using UnityEngine;

public class StarSpatialObject : SpatialObject2d
{
	public Star Star; // Your Star class or whatever you need here.

	public StarSpatialObject(Vector2 position, float radius, Star star)
		: base(position, radius)
	{
		Star = star;
	}
}

public class StarManager
{
    public void Foo()
    {
        // Create an instance of the spatial hash with a specified cell size.
        SpatialHash2D spatialHash2D = new SpatialHash2D(100f);

        // Create some stars.
        Star starA = new Star(/* initialize parameters. */);
        Star starB = new Star(/* initialize parameters. */);
        Star starC = new Star(/* initialize parameters. */);

        // Create spatial objects for each star.
        StarSpatialObject starSpatialObjectA = new StarSpatialObject(starA.Position, Star.StarSize / 2f, starA);
        StarSpatialObject starSpatialObjectB = new StarSpatialObject(starB.Position, Star.StarSize / 2f, starB);
        StarSpatialObject starSpatialObjectC = new StarSpatialObject(starC.Position, Star.StarSize / 2f, starC);

        // Add stars to the spatial hash.
        spatialHash2D.AddObject(starSpatialObjectA);
        spatialHash2D.AddObject(starSpatialObjectB);
        spatialHash2D.AddObject(starSpatialObjectC);

        // Example: Find nearby stars for starA.
        List<StarSpatialObject> nearbyStars = spatialHash2D.FindObjectsInNeighbors(starSpatialObjectA.GridPos, true);
        
		// Example: Check if the line between starA and starC overlaps with any other spatial objects.
		if (spatialHash2D.LineOverlapsObjects(starA.Position, starC.Position, Star.StarSize / 2f, new List<ISpatialObject2d> { starSpatialLookup[starA], starSpatialLookup[starC] }))
		{
		    // Do something.
		}
    }
}
```
### Example result
A quickly put together example of a star map generated (it generates very fast) entirely with this spatial hashing, featuring randomly placed stars, connections, and checks to ensure that neither stars nor their connections overlap (though overlapping connections are acceptable in this example):

![StarSystem](ReadmeResources/StarSystem.jpg)

# Pathfinding

## A-star (A*) 2D

```c#
private List<List<IGridCell2D>> _grid = new(); // Populate columns, then rows, with cells implementing IGridCell2D.
private const int GridWidth = 50;
private const int GridHeight = 50;
private Vector2Int _playerIndex = new Vector2Int(1, 1);

private void TryToMovePlayer(Vector2Int destinationIndex)
{
	IAStar2D pathfinder = new AStar2D();
	List<Vector2Int> path = pathfinder.FindPath(_grid, GridWidth, GridHeight, _playerIndex, destinationIndex);
	if (path.Any())
	{
	    // Do something with the path. Example:
	    MovePlayerAlongPath(path);
	}
    else
    {
        Debug.Log($"No path from {_playerIndex} to {destinationIndex} found.");
    }
}
```

# I/O

```c#
public static bool TryOpenFolderInOs(string? folderPath, out string? errorMessage, bool normalizeSlashes = true);
```



# UGUI

Unity's uGUI is the built-in system for creating and managing user interfaces in Unity games and is the older alternative to the UI Toolkit and is able to use prefabs and custom scripts.

## Size Limiter

![Size Limiter](ReadmeResources/SizeLimiter.jpg)

## CanvasGroupFader

Fades a `CanvasGroup` in/out with optional easing and optional automatic `interactable` toggling.


# FAQ

### Q: I don't see any logs in the console.

### A: Ensure that the following settings have been set somewhere prior to logging:

```c#
// Anywhere prior to logging:
// Allows all console log types globally.
Debug.unityLogger.filterLogType = LogType.Log;
// Allows console logging globally.
Debug.unityLogger.logEnabled = true;
    
// IConsoleLogger (or the static version if you use it):
// Allows all log types.
FilterLogType = LogType.Log;
// Allows logging.
LogEnabled = true;
```

# Other

- **Billboard**: A MonoBehaviour that always faces the assigned camera and that is unlike the `BillboardRenderer`, compatible with a `SpriteRenderer`.
- **CooldownTimer**: Manages a cooldown timer that can be updated, reset, and checked for readiness.
- **DeveloperNotes**: A MonoBehaviour for developer notes in the Inspector. The component destroys itself in player `Awake()`. Its `Notes` field remains in the DLL and serialized player data; this is not build-time stripping.
- **FloatRangeValue**: A serializable float with a min, max, value and percentage.
- **GizmosUtils**: Gizmos utilities.
- **IntRangeValue**: A serializable int with a min, max, value and percentage.
- **Mail**: An e-mail wrapper compatible with PC, Android and iOS.
- **NumberFormatter**: Formats large numbers into a more human-readable format (or shorter format) using customizable suffixes like: 'k', 'm', 'b', and 't'.
  Note that values are truncated instead of rounded.
- **PrefabInstantiator**: Contains alternative ways to instantiate prefabs.
- **PrefabReference**: A simple MonoBehaviour with a prefab reference.
- **ScenePreloader**: Preloads scenes to reduce user loading times.
- **SimpleDontDestroyOnLoad**: Marks the GameObject that this is attached to as persistent across scene loads.
- **UndoRedo**: A complete generic undo and redo manager.
- **Utils**: Utility library.

# For Developers

If you need updated versions of the **UnityEditor.dll** and **UnityEngine.dll** files for when editing this project directly, they can be found in the following locations:

- Windows: `<Unity Installation Path>\Editor\Data\Managed\`
  - Example: C:\Program Files\Unity\Hub\Editor\2022.3.7f1\Editor\Data\Managed\UnityEditor.dll

- MacOS: /Applications/Unity/Unity.app/Contents/Managed/

Build and test from the repository root with the .NET SDK installed:

```text
dotnet build Elephant.UnityLibrary.sln
dotnet test Tests/UnityLibraryTests/UnityLibraryTests.csproj
```

The test project targets .NET 8. The reference DLLs allow compilation and managed utility tests; they do not provide a running Unity Editor. Validate scene lifecycles, coroutines, audio playback, and editor actions in a Unity project.

# Version History

There isn't any. I currently don't keep a version history for this project.

# Upgrade instructions

## Version 4.x &rarr; version 5.x

Version 5 removes the deprecated `Elephant.UnityLibrary.Localizations` assembly and its public `LocalizationManager` API.

Only if your project uses localization:

1. Migrate to [Unity Localization](https://docs.unity3d.com/Packages/com.unity.localization@1.4/manual/index.html) (`com.unity.localization`). Create locales and String Tables, and migrate the translations from your existing CSV files. The old `Resources/Localizations/Localization_<language>.csv` files are not migrated automatically.
2. Replace `LocalizationManager` subclasses and calls to `Instance`, `SetLanguage()`, `Localize()`, `CurrentLanguageKey`, and `OnLanguageChanged` with your new localization implementation. Remove `using Elephant.UnityLibrary.Localizations;` and any assembly definition or project references to the removed assembly.
3. Replace `LocalizationManager` components and derived components in scenes and prefabs before removing their old scripts or DLL. Check for missing scripts after migration.
4. Remove `Elephant.UnityLibrary.Localizations.dll` and its accompanying files, or the old localization source folder, from your Unity project. Keep the original translation data until the migration has been verified.

Update both `Elephant.UnityLibrary.dll` and `Elephant.UnityLibrary.EditorOnly.dll` together to 5.0.0, and rebuild any assemblies that depend on them.

Additional behavior fixes in this release:

- Precompiled DLLs select editor/player behavior at runtime for `FpsCounter`, `DeveloperNotes`, and `NetworkStatus`. The Resources-folder menu selects the running editor's OS. These behaviors no longer depend on Unity compilation symbols when building the DLLs.
- Range equality operators safely handle null operands. `FloatRangeValue` operators still compare exactly, while `Equals()` uses `Tolerance`. Its constant hash preserves hash-collection lookups for approximately equal ranges, at the cost of linear lookup time. Avoid changing range values or `Tolerance` while using them as keys.
- `FrameThrottler` calls an overridden `RandomDelay()` on the first execution check instead of from its constructor. This lets the subclass finish initialization before the override runs. Calling `Reset()` before the first check cancels the initial random delay.

## Version 3.x &rarr; version 4.x

- `CoroutineStarter` namespace moved from `Elephant.UnityLibrary.Other` &rarr; `Elephant.UnityLibrary.Coroutines`. Update your usings to reflect this.
- Removed the List `AddIfNotExists()`. Use `AddUnique()` instead.
