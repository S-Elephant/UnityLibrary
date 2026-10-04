# Test project guidelines

Follow the root `AGENTS.md`; these additional rules apply to this folder and descendants.

## Project conventions

- Tests target `net8.0` with nullable references enabled. Use xUnit `Fact`/`Theory` and reuse `GlobalUsings.cs` imports.
- Mirror existing folders/naming; name tests by method, scenario, and expected result.
- Follow applicable category attributes; give each test a speed category matching its execution time.
- Put speed and test category attributes (for example, `[SpeedVeryFast, UnitTest]`) on each test method, never on the test class.
- In every test, label all AAA phases in order: `// Arrange.`, `// Act.`, `// Assert.`. For a line performing multiple phases, use `// Arrange & Act.`, `// Act & Assert.`, or `// Arrange & Act & Assert.`.
- Leave a blank line above each phase comment, except the first immediately after the opening brace.

## Test design

- Test observable behavior and documented contracts; avoid redundant tests that only mirror the implementation.
- Use `Theory`/`InlineData` for related cases; cover relevant boundaries, empty/invalid inputs, and null inputs the API permits or handles.
- Use suitable floating-point tolerances; assert exception types when contractual.
- Keep tests deterministic/independent: avoid network access, real delays, and machine-specific paths; restore shared state after each test.
- Do not change production behavior merely to satisfy a test.

## Validation

- Use `--filter FullyQualifiedName~<test-name>` for focused checks, then run the full test project after they pass.
- Root Unity DLL references do not provide a running Unity Editor.
