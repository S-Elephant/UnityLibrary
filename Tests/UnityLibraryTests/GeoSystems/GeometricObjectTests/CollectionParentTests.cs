using Elephant.UnityLibrary.GeoSystems;

namespace UnityLibraryTests.GeoSystems.GeometricObjectTests
{
	/// <summary>Parent links remain correct without relinking every child on insertion.</summary>
	public class CollectionParentTests
	{
		/// <summary>Appending lines only links each new line once.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void AddLines_LargeCollection_LinksEachChildOnce()
		{
			// Arrange.
			Ring ring = new();
			List<CountingLine> lines = Enumerable.Range(0, 1000).Select(_ => new CountingLine()).ToList();

			// Act.
			foreach (CountingLine line in lines)
				ring.Lines.Add(line);

			// Assert.
			Assert.All(lines, line => Assert.Equal(1, line.ParentAdditions));
			Assert.All(lines, line => Assert.Same(ring, Assert.Single(line.ParentsAsReadonly())));
		}

		/// <summary>Moving and replacing duplicate references retains links until the final occurrence is removed.</summary>
		[Fact, SpeedVeryFast, UnitTest]
		public void EditLines_DuplicateReferences_PreservesRemainingParents()
		{
			// Arrange.
			Ring ring = new();
			GeometryLine shared = new();
			GeometryLine replacement = new();
			ring.Lines.Add(shared);
			ring.Lines.Add(shared);
			ring.Lines.Add(replacement);

			// Act.
			ring.Lines.Move(2, 0);
			ring.Lines[1] = replacement;
			ring.Lines.RemoveAt(0);

			// Assert.
			Assert.Same(ring, Assert.Single(shared.ParentsAsReadonly()));
			Assert.Same(ring, Assert.Single(replacement.ParentsAsReadonly()));

			// Act.
			ring.Lines.RemoveAt(1);
			ring.Lines.Clear();

			// Assert.
			Assert.Empty(shared.ParentsAsReadonly());
			Assert.Empty(replacement.ParentsAsReadonly());
		}

		/// <summary>Counts parent registrations to detect quadratic collection maintenance.</summary>
		private sealed class CountingLine : GeometryLine
		{
			/// <summary>Number of attempted parent registrations.</summary>
			public int ParentAdditions { get; private set; }

			/// <inheritdoc/>
			public override void AddParent(Geometry? parent)
			{
				ParentAdditions++;
				base.AddParent(parent);
			}
		}
	}
}
