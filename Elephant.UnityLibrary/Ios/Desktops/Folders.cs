#nullable enable

using System.Diagnostics;
using System.IO;

namespace Elephant.UnityLibrary.Ios.Desktops
{
	/// <summary>
	/// Folder helper(s) for desktop operating systems.
	/// </summary>
	public static class Folders
	{
		/// <summary>Attempts to open a folder in the current operating system's file manager.</summary>
		/// <param name="folderPath">
		/// Absolute or relative folder path to open. Relative paths are resolved against the process's current working
		/// directory—not the DLL's directory. Directory separators must be valid for the current operating system.
		/// Windows accepts backslashes and forward slashes, while macOS and Linux conventionally use forward slashes.
		/// </param>
		/// <param name="errorMessage">Error message if something went wrong or null if all went well.</param>
		/// <param name="normalizeSlashes">Whether to convert backslashes to the current operating system's directory separator.</param>
		/// <returns>True if the file-manager process was started.</returns>
		/// <remarks>May NOT work for mobile OS variants.</remarks>
		public static bool TryOpenFolderInOs(string? folderPath, out string? errorMessage, bool normalizeSlashes = true)
		{
			if (folderPath == null || string.IsNullOrWhiteSpace(folderPath))
			{
				errorMessage = "Folder path is null, empty or white-space.";
				return false;
			}

			try
			{
				if (normalizeSlashes)
					folderPath = folderPath.Replace('\\', Path.DirectorySeparatorChar);

				string absoluteFolderPath = Path.GetFullPath(folderPath);
				if (!Directory.Exists(absoluteFolderPath))
				{
					errorMessage = $"\"{folderPath}\" doesn't exist.";
					return false;
				}

				ProcessStartInfo processStartInfo = new()
				{
					FileName = absoluteFolderPath,
					UseShellExecute = true,
				};

				using (Process? process = Process.Start(processStartInfo))
				{
					if (process == null)
					{
						errorMessage = "File manager process is null.";
						return false;
					}
					else
					{
						errorMessage = null;
						return true;
					}
				}
			}
			catch (System.Exception exception)
			{
				errorMessage = exception.Message;
				return false;
			}
		}
	}
}
