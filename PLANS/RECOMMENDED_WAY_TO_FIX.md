# Recommended way to fix the open findings

Written on 2026-11-12 by a Claude Code session for the Claude Code session that fixes these items here, locally, with
Zoltán. It turns the findings of `AI/OPEN.md` (found and verified on 2026-11-11, see `AI/VERIFICATION.md`) into an order
of work. Read `CLAUDE.md` and `AI/` first. The invariants of `CLAUDE.md` still hold; an item that changes one says so,
and needs Zoltán's decision.

## How to work through it

- One item at a time, in the order of "Order of work" below. After an item, report and stop until Zoltán names the next
  one.
- An item marked **Decision** needs Zoltán's answer before any code: ask with the options and the recommendation given
  here, one question at a time. Check the facts again first: line numbers move, member names rarely do.
- Every change: a 0-warning build of all five targets, all tests, and for a package change the package check of
  `AI/VERIFICATION.md`, always with `-p:PackageOutputPath=<a folder outside the repository>\`, so `artifacts/` stays
  as it is.
- In the same step: a public change into `README.md`, a decision into `AI/HISTORY.md`, a check into
  `AI/VERIFICATION.md`; a closed item leaves `AI/OPEN.md`, and its box here gets ticked with the date.
- No git command that writes unless Zoltán asks (`/commit.changes`). No name of a product or project that uses this
  package (`CLAUDE.md`).
- This package depends on Forge.Next.Formatters, which has its own plan. B1 is one decision for both packages.
  Forge.Next.Formatters 3.4.0 has done its part of it (its B3) and has a `net11.0` build; this package references 3.4.0
  since 2026-11-16.

## Releases

**One release** (Zoltán, 2026-11-15): the A items and the B items Zoltán accepts ship together, not as a patch
followed by a minor. A and B now only group the items:
- **A**, without a change of behaviour or of a signature: A1 to A6;
- **B**, changed behaviour, a new dependency or a new target: B1 to B4. With any of them in the release, it is at least
  a minor version (invariant 1 of `CLAUDE.md`). B3 needed a Forge.Next.Formatters build with `net11.0`: 3.4.0 has one.

## Order of work

Proposed to Zoltán on 2026-11-15 for the one release; Zoltán did not object. First the decisions B1 to B4, without
code; then the work, so that every file changes once:
1. The project and solution files: A1, A2, A6, and B2 and B3 if accepted.
2. B1, and B4 if accepted, in the code.
3. A4: the tests on every target, written for the behaviour after B1.
4. A3: the README in its final state (the error tables, the dependencies, the version).
5. A5: the README samples as tests.
6. The release: the package check, then Zoltán commits; the Release build into `artifacts/` after the commit, so the
   `.nuspec` records the release commit (a build records the commit checked out, `HEAD`).

All decided (2026-11-16): B1 (a), B2 (a), B3 (a), B4 (a), the version 3.2.0; Forge.Next.Formatters raised to 3.4.0 at
Zoltán's request.

**Done on 2026-11-16, steps 1 to 5 and the package check of step 6**, without a stop after each item, at Zoltán's
request: every item below is ticked. Left: Zoltán's commit, the Release build after it, and the publishing
(`AI/OPEN.md`).

**The version: 3.2.0** (Zoltán, 2026-11-16), raised at once in `AssemblyVersion` and the README's "Package version",
so a Release build no longer writes over the 3.1.0 package in `artifacts/`. That package was overwritten anyway on
2026-11-16 by a Release build of the working copy (`AI/OPEN.md`); do not publish it. Which versions are published was
not checked.

## Release A

### A1. One XML documentation file per target [x] 2026-11-16

- **Problem:** `<DocumentationFile>Forge.Next.Formatters.Newtonsoft.xml</DocumentationFile>` makes the four target
  builds, which run in parallel, write one file in the project folder, and each target copies whatever is there into
  its output. 3.0.0 and 3.1.0 are whole only because the four targets document the same members; in
  Forge.Next.Formatters and Forge.Next.Shared the same setting shipped empty, truncated and other targets' files.
- **Fix:** remove the `DocumentationFile` line (keep `GenerateDocumentationFile`) and the
  `<None Remove="Forge.Next.Formatters.Newtonsoft.xml" />` item; remove the file's entry from `.gitignore`, and delete
  the ignored file in the project folder. Each target then writes its own file under `obj/`.
- **Check:** a Release build into a temporary folder, twice; every `lib/<target>/Forge.Next.Formatters.Newtonsoft.xml`
  parses as XML.
- **Now also a build failure:** with five targets, a parallel build of 2026-11-16 failed with CS0016 (the file in use).
  Until A1 is done, build with `-m:1`; after it, check that the parallel build passes.
- **Done:** as above; two parallel builds and two Release builds passed, every packed XML parses.

### A2. The license in the package [x] 2026-11-16

- **Problem:** `<licenses>` is not a NuGet property, so the `.nuspec` has no license element (3.0.0, 3.1.0 and the build
  of 2026-11-11).
- **Fix:** `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>` instead, as Forge.Next.Shared has.
- **Check:** the package's `.nuspec` has `<license type="expression">Apache-2.0</license>`.
- **Done:** it has.

### A3. The README tells the truth [x] 2026-11-16

The README has not changed since 3.0.0 (the list in `AI/OPEN.md`):
- the recipes "Compress JSON with GZip" and "Persist an object to a compressed file", and "Why this library", use
  `Read` and `Write`; Forge.Next.Formatters 3.3.0 names them `ReadAsync` and `WriteAsync`. Renaming is not enough for
  the stream recipe: `formatter.WriteAsync(person, buffer)` and `formatter.ReadAsync(buffer)` bind to the formatter's
  own methods and do not compress. Use `compress: true` and `decompress: true`, or call through
  `DataFormatterExtensions`; the `FileInfo` calls reach the extensions as they are (the probe in `AI/VERIFICATION.md`);
- "Package version" names 3.0.0 (done 2026-11-16: 3.2.0);
- "Package dependencies": the package depends on Forge.Next.Formatters and Newtonsoft.Json only, and Forge.Next.Shared
  comes through Forge.Next.Formatters;
- the error tables: an error from an exception is `Unexpected`, with the metadata `type`, `message` and `stackTrace`;
  and "honor the `CancellationToken`" means that a cancellation comes back as such an error (until B1).
- **Done**, for 3.2.0 after B1 and B4: the header lines, `ReadAsync` / `WriteAsync` everywhere, `compress: true` /
  `decompress: true` with a note on the binding, the `Validation` error for `inputStream`, the `Unexpected` shape, the
  cancellation, a note on the stack trace; the samples with explicit types (A5).

### A4. Tests on every target, and for the behaviour without one [x] 2026-11-16

- **Problem:** the test project targets `net10.0` only, so no test runs the `net48` branch of `ReadAsync`, which checks
  the token once before the read.
- **Fix:** `<TargetFrameworks>net48;net8.0;net9.0;net10.0;net11.0</TargetFrameworks>` in the test project, and
  `<LangVersion>12.0</LangVersion>`: on `net48` the default is C# 7.3, and the test code uses file-scoped namespaces.
  The test packages have .NET Framework builds (`Microsoft.NET.Test.Sdk` 18.11.0 `net462`, `xunit.runner.visualstudio`
  4.0.1 `net472`, `Microsoft.Extensions.DependencyInjection` 10.0.0 `net462`; seen in the NuGet cache on 2026-11-15).
  Report what does not compile for `net48`.
- **New tests**, for what the probe of 2026-11-11 saw once:
  - JSON `null` and an empty input;
  - a cancellation;
  - no byte order mark on write, and its detection on read;
  - the caller's streams left open and not rewound;
  - the cycle round trip with the default settings;
  - the composition with `DataFormatterExtensions`, with and without compression.
- **Also:** move the test DTO `NewtonsoftJsonSampleData` into a file of its own, as the library has one type per file.
- **Done:** everything compiled for `net48` once `LangVersion` was set; nothing else was needed.
  `Microsoft.Extensions.DependencyInjection` stays 10.0.0 on every target, as in Forge.Next.Formatters' tests. 34 tests
  after A4 (17 before), among them B1 and B4, and an inner cancellation that stays an error.

### A5. The README's samples compile [x] 2026-11-16

- **Problem:** no sample is compiled anywhere, and two of them do not compile against Forge.Next.Formatters 3.3.0.
- **Fix:** a test class that holds each sample's code as it stands in the README after A3, run as tests, so a rename in
  Forge.Next.Formatters breaks the build here. Keep the samples and the class word for word the same; say so in a
  comment in both places.
- **Done:** `tests/…/ReadmeSamples`, 19 tests: the samples word for word, the README's types in files of their own,
  and a test that compares every `csharp` block of the README with these files, so "word for word" is checked, not
  only promised (the README's comment at the top says so). Three blocks are marked `<!-- not compiled: … -->`. The
  README samples use explicit types, as the code style asks.

### A6. The solution items [x] 2026-11-16

- List `CLAUDE.md`, the `AI/` documents, `PLANS/` and `.claude/commands/` as solution items, as the solution files of
  Forge.Next.Shared and Forge.Next.LocalWebShell do.
- **Done.**

## Release B

### B1. Cancellation and the stack trace [x] 2026-11-16 (Decision, one for this package and Forge.Next.Formatters)

- **Problem:** `ProtectAsync` is called without the token, `rethrowCancellation` and `includeStackTrace`. A cancellation
  comes back as an `Unexpected` error instead of an `OperationCanceledException`, and every error from an exception
  carries the stack trace. Forge.Next.Formatters' `SystemJsonFormatter<T>` does the same, so both packages change
  together or not at all.
- **Recommended:**
  - pass the token and `rethrowCancellation: true`, so the caller's own cancellation throws as .NET expects; a minor
    version, and the README's error tables;
  - leave `includeStackTrace` at its default, with the README note of A3.
- **Decided** (Zoltán, 2026-11-16): the recommendation, option (a). `includeStackTrace: false` (c) and leaving it as it
  is (b) were declined. Forge.Next.Formatters B3 follows the same decision.
- **Checked on 2026-11-15:** Forge.Next.Shared 3.3.0 has one `ProtectAsync`, with the parameters `errorType`,
  `configureAwait`, `rethrowCancellation`, `includeStackTrace` and `cancellationToken`. `rethrowCancellation` rethrows
  only when the token passed to `ProtectAsync` has requested cancellation, so an inner timeout stays an error. Pass
  `cancellationToken: cancellationToken, rethrowCancellation: true`.
- **Done:** as Forge.Next.Formatters 3.4.0 does it (the lambda uses the method's token, as there). Both methods check
  the token first, before the read and before the serialization, on every target.
- **Also changes:** invariant 4 of `CLAUDE.md` (a cancellation leaves the list of `Unexpected` errors), `AI/DESIGN.md`
  ("Cancellation").
- **Tests:** a cancelled token throws `OperationCanceledException` from every method, on every target (the `net48`
  branch included).

### B2. A direct reference for the DI abstractions [x] 2026-11-16 (Decision: a new package reference)

- `ServiceCollectionExtensions` uses `Microsoft.Extensions.DependencyInjection.Abstractions`, which arrives only through
  Forge.Next.Formatters, Forge.Next.Shared and `Microsoft.Extensions.Logging.Abstractions`. A direct reference makes it
  explicit and survives a change in those packages.
- Pick the versions per target as Forge.Next.Shared picks its logging abstractions: 8.0.0 for `net48` and `net8.0`,
  9.0.0 for `net9.0`, 10.0.0 for `net10.0` (the versions that come through Forge.Next.Formatters 3.4.0, the restore of
  2026-11-16). One version for every target would be lower than the transitive one on `net9.0` and `net10.0`. On
  `net11.0` no reference: the shared framework has the assembly. Check the `.nuspec` dependency groups afterwards, and
  the table in `CLAUDE.md`.
- **Decided** (Zoltán, 2026-11-16): option (a), the direct references per target as above. Declined: no direct
  reference (the type also comes through Forge.Next.Formatters, whose own public API needs it).
- **When done:** conditional `ItemGroup`s; invariant 2 of `CLAUDE.md` becomes "the same two references on every target,
  and the DI abstractions on `net48` to `net10.0`" with its table, and the `.nuspec` groups: three packages on `net48`
  to `net10.0`, two on `net11.0`. `AI/DESIGN.md` ("The targets"). A Forge.Next.Shared that asks for newer abstractions
  makes NuGet report a downgrade (NU1605) here: then raise these versions with it.
- **Done:** as above; the `.nuspec` groups checked.

### B3. A `net11.0` target [x] 2026-11-16 (Decision)

- Forge.Next.Shared 3.3.1 and Forge.Next.LocalWebShell 1.1.0 have one.
- **Decided** (Zoltán, 2026-11-16): option (a), the target now. Zoltán added it to the project file on 2026-11-15, and
  on 2026-11-16 had Forge.Next.Formatters raised to 3.4.0, which has a `net11.0` build.
- **Done:** the project file, `CLAUDE.md` (five targets), `AI/DESIGN.md`, the README's "Target frameworks". Built (0
  warnings with `-m:1`, see A1) and packed into a temporary folder: five `lib/` folders, five dependency groups.
- **Left to A4:** the test project on `net11.0` (done with A4).

### B4. A `null` input stream [x] 2026-11-16 (Decision)

- **Found on 2026-11-16:** Forge.Next.Formatters 3.4.0's `SystemJsonFormatter<T>.ReadAsync` returns a `Validation`
  error with the description `inputStream` for a `null` stream, checked before any work. This formatter's `ReadAsync`
  lets the `StreamReader` throw, an `Unexpected` error (`ArgumentNullException`). The README note "Like
  `SystemJsonFormatter<T>` … does not pre-validate a `null` stream" is now wrong.
- **Recommended:** the same check, `Error.Validation(description: nameof(inputStream))` before `ProtectAsync`, as
  `WriteAsync` does; the release is a minor version anyway. Changes invariant 4 of `CLAUDE.md`, the README note and
  error tables, `AI/DESIGN.md`; the test `ReadAsync_NullInputStream_ReturnsError_Test` asserts the type and the
  description.
- **The other option:** leave it, and say in the README that the two formatters differ here.
- **Decided** (Zoltán, 2026-11-16): the recommendation, option (a). `SystemJsonFormatter.cs:28` in Forge.Next.Formatters
  3.4.0 is the model: `if (inputStream is null) return Task.FromResult((ErrorOr<T?>)Error.Validation(description:
  nameof(inputStream)));`, before `ProtectAsync`, so it also comes before a cancellation (as in `WriteAsync`).
- **Done:** the test is `ReadAsync_NullInputStream_ReturnsValidationError_Test`, and one more with a cancelled token.
