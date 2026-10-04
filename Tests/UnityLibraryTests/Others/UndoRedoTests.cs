using Elephant.UnityLibrary.Other;

namespace UnityLibraryTests.Others
{
	/// <summary>Undo and redo history boundaries.</summary>
	public class UndoRedoTests
	{
		/// <summary>An initial state is not itself an undo operation.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Constructor_InitialState_HasNoUndoHistory()
		{
			// Arrange & Act.
			UndoRedo<int> history = new(10);

			// Assert.
			Assert.Equal(10, history.CurrentState);
			Assert.False(history.CanUndo);
			Assert.Equal(0, history.UndoCount);
		}

		/// <summary>Initial history can be undone and redone without duplicate states.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Constructor_InitialStates_RoundTripsHistory()
		{
			// Arrange.
			UndoRedo<int> history = new(new[] { 10, 20, 30 });

			// Act.
			int oldest = history.UndoAll();
			int redoCount = history.RedoCount;
			int newest = history.RedoAll();

			// Assert.
			Assert.Equal(10, oldest);
			Assert.Equal(2, redoCount);
			Assert.Equal(30, newest);
			Assert.Equal(2, history.UndoCount);
		}

		/// <summary>Ignoring missing history does only the work that can be performed.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void UndoRedoXTimes_HugeCountWithIgnoreError_StopsAtHistoryBoundary()
		{
			// Arrange.
			UndoRedo<int> history = new(new[] { 10, 20, 30 });

			// Act.
			int oldest = history.UndoXTimes(int.MaxValue, true);
			int newest = history.RedoXTimes(int.MaxValue, true);

			// Assert.
			Assert.Equal(10, oldest);
			Assert.Equal(30, newest);
		}

		/// <summary>Saving a new state after undoing invalidates redo history.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void SaveState_AfterUndo_ClearsRedoHistory()
		{
			// Arrange.
			UndoRedo<string> history = new(new[] { "first", "second" });
			history.Undo();

			// Act.
			history.SaveState("replacement");

			// Assert.
			Assert.False(history.CanRedo);
			Assert.Equal("replacement", history.CurrentState);
			Assert.Equal("first", history.Undo());
		}

		/// <summary>A failed multi-step undo leaves the history unchanged.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void UndoXTimes_InsufficientHistory_ThrowsWithoutMutation()
		{
			// Arrange.
			UndoRedo<int> history = new(new[] { 10, 20 });

			// Act & Assert.
			Assert.Throws<InvalidOperationException>(() => history.UndoXTimes(2));
			Assert.Equal(20, history.CurrentState);
			Assert.Equal(1, history.UndoCount);
		}
	}
}
