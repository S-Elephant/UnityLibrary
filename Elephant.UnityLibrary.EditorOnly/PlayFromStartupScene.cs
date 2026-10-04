#nullable enable

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Elephant.UnityLibrary.EditorOnly
{
	/// <summary>
	/// Configures playing from a designated start scene and restoring the original editor scene.
	/// </summary>
	/// <remarks>The play mode handler remains active while the window is closed.</remarks>
	[InitializeOnLoad]
	public class PlayFromStartupScene : EditorWindow
	{
		/// <summary>Serializable wrapper that survives Play Mode domain reloads.</summary>
		[System.Serializable]
		private sealed class SavedSceneSetup
		{
			/// <summary>Scenes in their original hierarchy order.</summary>
			public SavedScene[] Scenes = System.Array.Empty<SavedScene>();
		}

		/// <summary>Serializable fields corresponding to a scene setup entry.</summary>
		[System.Serializable]
		private sealed class SavedScene
		{
			/// <summary>Project-relative scene asset path.</summary>
			public string Path = string.Empty;

			/// <summary>Whether the scene was loaded.</summary>
			public bool IsLoaded;

			/// <summary>Whether the scene was active.</summary>
			public bool IsActive;
		}

		/// <summary>
		/// Menu item path for the configuration window.
		/// </summary>
		private const string PlayFromStartSceneMenuItemPrefix = SettingsEditor.MenuPrefix + "Play from start scene window";

		/// <summary>
		/// <see cref="_isEnabled"/> <see cref="EditorPrefs"/> key.
		/// </summary>
		private const string PrefIsEnabled = "Elephant_PlayFromStartScene_IsEnabled";

		/// <summary>
		/// <see cref="StartScenePath"/> <see cref="EditorPrefs"/> key.
		/// </summary>
		private const string PrefStartScene = "Elephant_PlayFromStartScene_StartScenePath";

		/// <summary>
		/// Session key containing all original editor scenes.
		/// </summary>
		private const string SessionSceneSetup = "Elephant_PlayFromStartScene_SceneSetup";

		/// <summary>
		/// Session key tracking a successful scene switch across domain reloads.
		/// </summary>
		private const string SessionPendingRestoration = "Elephant_PlayFromStartScene_PendingRestoration";

		/// <summary>
		/// Determines whether entering Play Mode should switch to the start scene.
		/// </summary>
		private static bool _isEnabled = false;

		/// <summary>
		/// Cached scene asset displayed in the window.
		/// </summary>
		private SceneAsset? _startScene;

		/// <summary>
		/// Cached configured scene path, including paths to missing assets.
		/// </summary>
		private string _startScenePath = string.Empty;

		/// <summary>
		/// Project-relative path to the configured start scene.
		/// </summary>
		private static string StartScenePath
		{
			get => EditorPrefs.GetString(ProjectKey(PrefStartScene), string.Empty);
			set => EditorPrefs.SetString(ProjectKey(PrefStartScene), value);
		}

		/// <summary>
		/// Makes preferences and restoration state specific to this project.
		/// </summary>
		private static string ProjectKey(string key)
		{
			return key + "_" + Application.dataPath;
		}

		/// <summary>
		/// Registers the play mode handler independently of the configuration window.
		/// </summary>
		static PlayFromStartupScene()
		{
			_isEnabled = EditorPrefs.GetBool(ProjectKey(PrefIsEnabled), false);
			EditorApplication.playModeStateChanged -= OnPlayModeChanged;
			EditorApplication.playModeStateChanged += OnPlayModeChanged;
		}

		/// <summary>
		/// Opens or focuses the configuration window.
		/// </summary>
		[MenuItem(PlayFromStartSceneMenuItemPrefix)]
		public static void ShowWindow()
		{
			GetWindow<PlayFromStartupScene>("Play from start scene");
		}

		/// <summary>
		/// Loads saved settings and subscribes the window to play mode repaints.
		/// </summary>
		private void OnEnable()
		{
			RefreshSettings();
			EditorApplication.playModeStateChanged += RepaintOnPlayModeChanged;
		}

		/// <summary>
		/// Removes the window's repaint subscription.
		/// </summary>
		private void OnDisable()
		{
			EditorApplication.playModeStateChanged -= RepaintOnPlayModeChanged;
		}

		/// <summary>
		/// Refreshes settings when the window regains focus.
		/// </summary>
		private void OnFocus()
		{
			RefreshSettings();
		}

		/// <summary>
		/// Refreshes the cached scene after assets are moved or deleted.
		/// </summary>
		private void OnProjectChange()
		{
			RefreshSettings();
		}

		/// <summary>
		/// Reads saved settings without loading assets on every GUI repaint.
		/// </summary>
		private void RefreshSettings()
		{
			_isEnabled = EditorPrefs.GetBool(ProjectKey(PrefIsEnabled), false);
			_startScenePath = StartScenePath;
			_startScene = LoadSceneAsset(_startScenePath);
			Repaint();
		}

		/// <summary>
		/// Repaints controls when their Play Mode availability changes.
		/// </summary>
		/// <param name="state">The current play mode change.</param>
		private void RepaintOnPlayModeChanged(PlayModeStateChange state)
		{
			Repaint();
		}

		/// <summary>
		/// Displays saved settings and scene validation.
		/// </summary>
		private void OnGUI()
		{
			bool isPlayingOrChangingPlayMode = EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode;
			using (new EditorGUI.DisabledScope(isPlayingOrChangingPlayMode))
			{
				EditorGUI.BeginChangeCheck();
				bool isEnabled = EditorGUILayout.Toggle("Is enabled", _isEnabled);
				if (EditorGUI.EndChangeCheck())
				{
					_isEnabled = isEnabled;
					EditorPrefs.SetBool(ProjectKey(PrefIsEnabled), _isEnabled);
				}

				EditorGUI.BeginChangeCheck();
				SceneAsset? startScene = (SceneAsset?)EditorGUILayout.ObjectField("Start scene", _startScene, typeof(SceneAsset), false);
				if (EditorGUI.EndChangeCheck())
				{
					_startScene = startScene;
					_startScenePath = startScene != null ? AssetDatabase.GetAssetPath(startScene) : string.Empty;
					StartScenePath = _startScenePath;
				}
			}

			EditorGUILayout.LabelField("Scene path", string.IsNullOrEmpty(_startScenePath) ? "(None)" : _startScenePath);

			if (_startScene == null)
			{
				EditorGUILayout.HelpBox(
					"Select a valid start scene. While enabled, Play Mode is cancelled if the scene is missing.",
					MessageType.Warning);
			}

			if (isPlayingOrChangingPlayMode)
			{
				EditorGUILayout.HelpBox("Settings can be changed after returning to Edit Mode.", MessageType.Info);
			}
		}

		/// <summary>
		/// Resolves a scene path to an asset in the current project.
		/// </summary>
		/// <param name="scenePath">The project-relative scene path.</param>
		/// <returns>The scene asset, or null for an empty or invalid path.</returns>
		private static SceneAsset? LoadSceneAsset(string scenePath)
		{
			return string.IsNullOrEmpty(scenePath) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
		}

		/// <summary>
		/// Switches scenes when entering Play Mode and restores the original on return.
		/// </summary>
		/// <param name="state">The current play mode change.</param>
		private static void OnPlayModeChanged(PlayModeStateChange state)
		{
			switch (state)
			{
				case PlayModeStateChange.ExitingEditMode:
					ClearPendingRestoration();
					if (_isEnabled)
					{
						OpenStartScene();
					}

					break;
				case PlayModeStateChange.EnteredEditMode:
					RestoreEditorScene();
					break;
			}
		}

		/// <summary>
		/// Validates and opens the start scene after the user accepts the save prompt.
		/// </summary>
		private static void OpenStartScene()
		{
			string startScenePath = StartScenePath;
			if (LoadSceneAsset(startScenePath) == null)
			{
				CancelPlay("Cannot play from the start scene because it is missing or invalid. Select a scene in the Play from start scene window.");
				return;
			}

			if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
			{
				CancelPlay();
				return;
			}

			SceneSetup[] setup = EditorSceneManager.GetSceneManagerSetup();
			SavedSceneSetup saved = new() { Scenes = new SavedScene[setup.Length] };
			for (int i = 0; i < setup.Length; i++)
			{
				if (LoadSceneAsset(setup[i].path) == null)
				{
					CancelPlay("Save all open editor scenes before playing from the start scene so they can be restored afterwards.");
					return;
				}

				saved.Scenes[i] = new SavedScene { Path = setup[i].path, IsLoaded = setup[i].isLoaded, IsActive = setup[i].isActive };
			}

			if (setup.Length == 1 && setup[0].path == startScenePath)
			{
				return;
			}

			SessionState.SetString(ProjectKey(SessionSceneSetup), JsonUtility.ToJson(saved));
			SessionState.SetBool(ProjectKey(SessionPendingRestoration), true);
			try
			{
				Scene startScene = EditorSceneManager.OpenScene(startScenePath);
				if (!startScene.IsValid() || !startScene.isLoaded)
				{
					CancelPlay("Unable to open the configured start scene: " + startScenePath);
					return;
				}
			}
			catch (System.Exception exception)
			{
				CancelPlay("Unable to open the configured start scene: " + exception.Message);
			}
		}

		/// <summary>
		/// Restores the original scene only after a successful startup-scene switch.
		/// </summary>
		private static void RestoreEditorScene()
		{
			if (!SessionState.GetBool(ProjectKey(SessionPendingRestoration), false))
			{
				return;
			}

			try
			{
				SavedSceneSetup saved = JsonUtility.FromJson<SavedSceneSetup>(SessionState.GetString(ProjectKey(SessionSceneSetup), string.Empty));
				if (saved == null || saved.Scenes == null || saved.Scenes.Length == 0)
				{
					Debug.LogWarning("Unable to restore the original editor scene setup because the saved setup is missing.");
					return;
				}

				SceneSetup[] setup = new SceneSetup[saved.Scenes.Length];
				for (int i = 0; i < setup.Length; i++)
				{
					SavedScene scene = saved.Scenes[i];
					if (LoadSceneAsset(scene.Path) == null)
					{
						Debug.LogWarning("Unable to restore the original editor scene because it is missing: " + scene.Path);
						return;
					}

					setup[i] = new SceneSetup { path = scene.Path, isLoaded = scene.IsLoaded, isActive = scene.IsActive };
				}

				EditorSceneManager.RestoreSceneManagerSetup(setup);
			}
			catch (System.Exception exception)
			{
				Debug.LogWarning("Unable to open the original editor scene: " + exception.Message);
			}
			finally
			{
				ClearPendingRestoration();
			}
		}

		/// <summary>
		/// Cancels entering Play Mode without leaving a pending scene restoration.
		/// </summary>
		/// <param name="warning">An optional explanation to log.</param>
		private static void CancelPlay(string? warning = null)
		{
			EditorApplication.isPlaying = false;
			RestoreEditorScene();
			ClearPendingRestoration();
			if (!string.IsNullOrEmpty(warning))
			{
				Debug.LogWarning(warning);
			}
		}

		/// <summary>
		/// Clears session state and the consumed original scene path.
		/// </summary>
		private static void ClearPendingRestoration()
		{
			SessionState.EraseBool(ProjectKey(SessionPendingRestoration));
			SessionState.EraseString(ProjectKey(SessionSceneSetup));
		}
	}
}
