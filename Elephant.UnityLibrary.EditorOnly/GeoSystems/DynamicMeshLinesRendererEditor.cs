using Elephant.UnityLibrary.GeoSystems.Renderers;
using UnityEditor;
using UnityEngine;

namespace Elephant.UnityLibrary.EditorOnly.GeoSystems
{
	/// <summary>
	/// Custom Unity Editor script for <see cref="DynamicMeshLinesRenderer"/>.
	/// </summary>
	[CustomEditor(typeof(DynamicMeshLinesRenderer))]
	public class DynamicMeshLinesRendererEditor : Editor
	{
		/// <inheritdoc/>
		public override void OnInspectorGUI()
		{
			DrawDefaultInspector();

			DynamicMeshLinesRenderer script = (DynamicMeshLinesRenderer)target;

			if (GUILayout.Button("Refresh"))
			{
				if (Application.isPlaying)
				{
					script.Refresh();
					return;
				}

				const string undoName = "Refresh geometry";
				Undo.IncrementCurrentGroup();
				int undoGroup = Undo.GetCurrentGroup();
				Undo.SetCurrentGroupName(undoName);
				Undo.RegisterCompleteObjectUndo(script, undoName);
				try
				{
					script.RefreshInEditor(Undo.DestroyObjectImmediate, resource => Undo.RegisterCreatedObjectUndo(resource, undoName));
					PrefabUtility.RecordPrefabInstancePropertyModifications(script);
					EditorUtility.SetDirty(script);
				}
				finally
				{
					Undo.CollapseUndoOperations(undoGroup);
				}
			}
		}
	}
}
