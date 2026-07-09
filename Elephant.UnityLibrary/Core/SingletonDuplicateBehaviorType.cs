namespace Elephant.UnityLibrary.Core
{
	/// <summary>
	/// Behaviors available when another singleton instance is loaded.
	/// </summary>
	public enum SingletonDuplicateBehaviorType
	{
		/// <summary>
		/// Keeps the existing singleton instance.
		/// </summary>
		KeepOldInstance,

		/// <summary>
		/// Keeps the existing singleton instance and logs an error.
		/// </summary>
		KeepOldInstanceAndLogError,

		/// <summary>
		/// Uses the newly loaded singleton instance.
		/// </summary>
		UseNewInstance,

		/// <summary>
		/// Removes both singleton instances.
		/// </summary>
		RemoveBothInstances,
	}
}