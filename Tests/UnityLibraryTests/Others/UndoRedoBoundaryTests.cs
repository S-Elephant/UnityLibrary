using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>History clearing, failure, and no-op contracts.</summary>
	public class UndoRedoBoundaryTests
	{
		/// <summary>Rejected redo requests preserve both histories and the current state.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void RedoXTimes_InsufficientHistory_ThrowsWithoutMutation()
		{
			// Arrange.
			UndoRedo<int> history = new(new[] { 10, 20, 30 });
			history.Undo();

			// Act & Assert.
			Assert.Throws<System.InvalidOperationException>(() => history.RedoXTimes(2));
			Assert.Equal(20, history.CurrentState);
			Assert.Equal(1, history.UndoCount);
			Assert.Equal(1, history.RedoCount);
			Assert.Equal(30, history.Redo());
			Assert.Equal(10, history.UndoAll());
		}

		/// <summary>Nonpositive step counts leave existing undo and redo histories intact.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(0)]
		[InlineData(-1)]
		[InlineData(int.MinValue)]
		public void UndoRedoXTimes_NonpositiveCount_DoesNotMutate(int count)
		{
			// Arrange.
			UndoRedo<int> history = new(new[] { 10, 20, 30 });
			history.Undo();

			// Act.
			int afterUndo = history.UndoXTimes(count);
			int afterRedo = history.RedoXTimes(count);

			// Assert.
			Assert.Equal(20, afterUndo);
			Assert.Equal(20, afterRedo);
			Assert.Equal(1, history.UndoCount);
			Assert.Equal(1, history.RedoCount);
			Assert.False(history.CanUndoUsingAmount(count));
			Assert.False(history.CanRedoUsingAmount(count));
		}

		/// <summary>Clearing discards both stacks and optionally replaces the current state.</summary>
		[Theory, SpeedVeryFast, UnitTest]
		[InlineData(null)]
		[InlineData("replacement")]
		public void Clear_WithBothHistories_DiscardsHistory(string? replacement)
		{
			// Arrange.
			UndoRedo<string> history = new(new[] { "first", "second", "third" });
			history.Undo();

			// Act.
			history.Clear(replacement);

			// Assert.
			Assert.Equal(replacement, history.CurrentState);
			Assert.Equal(replacement != null, history.HasState);
			Assert.Equal(0, history.UndoCount);
			Assert.Equal(0, history.RedoCount);
			Assert.False(history.CanUndo);
			Assert.False(history.CanRedo);
		}

		/// <summary>Saving no states preserves the current state and redo history.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void SaveStates_EmptySequence_PreservesRedoHistory()
		{
			// Arrange.
			UndoRedo<int> history = new(new[] { 10, 20 });
			history.Undo();

			// Act.
			history.SaveStates(System.Array.Empty<int>());

			// Assert.
			Assert.Equal(10, history.CurrentState);
			Assert.Equal(0, history.UndoCount);
			Assert.Equal(1, history.RedoCount);
			Assert.Equal(20, history.Redo());
		}

		/// <summary>An empty reference history can save, undo to null, and redo.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void SaveState_EmptyHistory_RoundTripsNullState()
		{
			// Arrange.
			UndoRedo<string> history = new(System.Array.Empty<string>());

			// Act.
			history.SaveState("first");
			string? undone = history.Undo();
			bool hasUndoneState = history.HasState;
			string? redone = history.Redo();

			// Assert.
			Assert.Null(undone);
			Assert.False(hasUndoneState);
			Assert.Equal("first", redone);
			Assert.True(history.HasState);
		}

		/// <summary>Missing history is ignored only when explicitly requested.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void UndoRedo_NoHistory_RespectsIgnoreError()
		{
			// Arrange.
			UndoRedo<string> history = new("initial");

			// Act.
			string? afterUndo = history.Undo(ignoreError: true);
			string? afterRedo = history.Redo(ignoreError: true);

			// Assert.
			Assert.Equal("initial", afterUndo);
			Assert.Equal("initial", afterRedo);
			Assert.Throws<System.InvalidOperationException>(() => history.Undo());
			Assert.Throws<System.InvalidOperationException>(() => history.Redo());
			Assert.Equal("initial", history.CurrentState);
			Assert.Equal(0, history.UndoCount);
			Assert.Equal(0, history.RedoCount);
		}
	}
}
