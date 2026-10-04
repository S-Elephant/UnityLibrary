using Elephant.UnityLibrary.Coroutines;

namespace UnityLibraryTests.Coroutines
{
	/// <summary>Completion identities remain isolated when coroutine names are reused.</summary>
	public class CoroutineRunTests
	{
		/// <summary>An older completion cannot identify itself as the replacement run.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void Begin_ReusedName_InvalidatesOnlyPreviousRun()
		{
			// Arrange.
			System.Type type = typeof(CoroutineStarter).GetNestedType("CoroutineRunRegistry", System.Reflection.BindingFlags.NonPublic)!;
			object registry = System.Activator.CreateInstance(type, true)!;
			System.Reflection.MethodInfo begin = type.GetMethod("Begin")!;
			System.Reflection.MethodInfo isCurrent = type.GetMethod("IsCurrent")!;
			object oldRun = begin.Invoke(registry, new object[] { "shared" })!;
			object unrelatedRun = begin.Invoke(registry, new object[] { "other" })!;

			// Act.
			object replacement = begin.Invoke(registry, new object[] { "shared" })!;

			// Assert.
			Assert.False((bool)isCurrent.Invoke(registry, new[] { "shared", oldRun })!);
			Assert.True((bool)isCurrent.Invoke(registry, new[] { "shared", replacement })!);
			Assert.True((bool)isCurrent.Invoke(registry, new[] { "other", unrelatedRun })!);

			// Act.
			type.GetMethod("Remove")!.Invoke(registry, new object[] { "shared" });

			// Assert.
			Assert.False((bool)isCurrent.Invoke(registry, new[] { "shared", replacement })!);
			Assert.True((bool)isCurrent.Invoke(registry, new[] { "other", unrelatedRun })!);
		}
	}
}
