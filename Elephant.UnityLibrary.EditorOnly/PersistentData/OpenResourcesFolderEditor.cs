using UnityEditor;

namespace Elephant.UnityLibrary.EditorOnly.PersistentData
{
	/// <summary>
	/// Open resources folder menu option.
	/// </summary>
	public class OpenResourcesFolderEditor
	{
		/// <summary>
		/// The relative path to the Resources folder.
		/// </summary>
		private const string ResourcesFolder = "Resources";

		/// <summary>
		/// Menu item in Unity Editor to open the specified Resources subfolder in the host platform's file manager.
		/// </summary>
		[MenuItem(SettingsEditor.MenuPrefix + "Open Resources folder")]
		public static void OpenFolder()
		{
			string fullPath = System.IO.Path.Combine(UnityEngine.Application.dataPath, ResourcesFolder);

			// Select the host platform when the menu item runs.
			switch (UnityEngine.Application.platform)
			{
				case UnityEngine.RuntimePlatform.WindowsEditor:
					OpenInExplorer(fullPath.Replace("/", "\\"));
					break;
				case UnityEngine.RuntimePlatform.OSXEditor:
					OpenInFinder(fullPath.Replace("\\", "/"));
					break;
				case UnityEngine.RuntimePlatform.LinuxEditor:
					OpenInFileManager(fullPath.Replace("\\", "/"));
					break;
			}
		}

		/// <summary>
		/// Opens the specified path in Windows Explorer.
		/// </summary>
		/// <param name="path">The full path to the folder to be opened.</param>
		private static void OpenInExplorer(string path)
		{
			if (System.IO.Directory.Exists(path))
				System.Diagnostics.Process.Start("explorer.exe", path);
			else
				UnityEngine.Debug.LogError($"The following path does not exist: \"{path}\". Aborting.");
		}

		/// <summary>
		/// Opens the specified path in macOS Finder.
		/// </summary>
		/// <param name="path">The full path to the folder to be opened.</param>
		private static void OpenInFinder(string path)
		{
			if (System.IO.Directory.Exists(path))
				System.Diagnostics.Process.Start("open", path);
			else
				UnityEngine.Debug.LogError($"The following path does not exist: \"{path}\". Aborting.");
		}

		/// <summary>
		/// Opens the specified path in the default Linux file manager.
		/// </summary>
		/// <param name="path">The full path to the folder to be opened.</param>
		private static void OpenInFileManager(string path)
		{
			if (System.IO.Directory.Exists(path))
				System.Diagnostics.Process.Start("xdg-open", path);
			else
				UnityEngine.Debug.LogError($"The following path does not exist: \"{path}\". Aborting.");
		}
	}
}
