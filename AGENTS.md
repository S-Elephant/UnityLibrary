# Agent guidelines

## Scope and layout

- Root rules apply repository-wide; folder-level `AGENTS.md` files apply only to their folder and descendants.
- Never create commits or pull requests (PRs).
- This is a Unity utility DLL library, not a game project.
- Runtime: `Elephant.UnityLibrary/`; editor tools: `Elephant.UnityLibrary.EditorOnly/`; xUnit tests: `Tests/UnityLibraryTests/`. Follow the test folder's `AGENTS.md` when editing the test project.
- Use existing feature folders and match namespaces to nearby code and folder structure.

## Compatibility

- Library projects use C# 9, targeting `netstandard2.1` and `net48`, with Unity 2022.3.7f1 as the baseline. Use newer Unity APIs or change targets/dependencies only when the task requires it.
- Keep editor dependencies out of new runtime code; guard editor-specific runtime branches with `UNITY_EDITOR`.
- Preserve public APIs unless the task requires a breaking change. Preserve serialized field names/defaults and obsolete APIs with their migration guidance.

## Code style

- Follow `.editorconfig` and StyleCop. Use four-column tabs, block-scoped namespaces, braces on separate lines, and using directives before namespaces.
- Avoid adding `using System;` because its types can conflict with Unity types. Prefer fully qualified names such as `System.Exception` instead.
- Use explicit types for local variables, `foreach` variables, and `out` declarations. Use `var` only for anonymous types or unusually long nested generic types, such as a `KeyValuePair` containing lists or dictionaries. An obvious initializer alone is not a reason to use `var`.
- Use PascalCase for types/methods/properties and camelCase for parameters/locals. Match nearby field naming and nullable conventions.
- Add XML summaries for every type and member, including enum values and non-public members. Keep comments/documentation sentences short; explain edge cases, units, and non-obvious behavior.
- Reuse existing helpers/constants; keep changes task-focused and avoid unrelated formatting.

## Unity behavior

- Respect Unity object lifetime and null semantics; release owned resources and remove event subscriptions when appropriate.
- Avoid repeated component lookups and allocations in frame loops.
- Preserve CoRoutine cancellation and scene-unload behavior.
- Use existing `SettingsEditor` menu prefixes and record Undo for editor actions that modify scene objects.

## Validation

- Run checks from the repository root. For code changes:
  - `dotnet build Elephant.UnityLibrary.sln`
  - `dotnet test Tests/UnityLibraryTests/UnityLibraryTests.csproj`
- Validate lifecycle/editor behavior in Unity when needed; a .NET build alone does not verify it.
- Report failed or unavailable checks and their cause.
- Documentation-only changes do not require builds or tests.

## Documentation and delivery

- Follow [Semantic Versioning](https://semver.org/): increase the major version for breaking public API changes, including removal of deprecated APIs; and the minor version for backward-compatible features or deprecations.
- Bump the patch version only when the user explicitly requests it. For backward-compatible bug fixes without a requested patch bump, inform the user that a patch bump may be required before release. If the current version has not been released yet, fixes may remain part of that version without a patch bump.
- Keep release versions aligned in the runtime and editor library projects. Set `Version` to `major.minor.patch` and both `AssemblyVersion` and `FileVersion` to `major.minor.patch.0`. After a version change, rebuild Debug and Release and verify the assembly and file versions of the output DLLs for both target frameworks.
- Document breaking changes and migration steps in `README.md` under `Upgrade instructions`.
- Update `README.md` for public usage/setup changes; keep examples consistent with the current API.
- Preserve unrelated user changes; do not edit generated build output or IDE state.
- After all tasks, perform a code review of all uncommitted changes for correctness and unintended edits before the final response. Summarize changes and validation results.

## Skills

- Any new or updated skills must be compatible with both Claude and ChatGPT/Codex. Use the shared `SKILL.md` format with `name` and `description` frontmatter, portable instructions, and relative resource links. Avoid requiring vendor-specific tools or syntax. Verify each platform's discovery or installation requirements separately.
