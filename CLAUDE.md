# Forge.Next.Formatters.Newtonsoft – notes for AI sessions working on this repository

This repository holds one NuGet package: a Newtonsoft.Json (Json.NET) data formatter for the Forge formatter family.
`NewtonsoftJsonFormatter<T>` implements `IDataFormatter<T>` from `Forge.Next.Formatters`, serializes an object to JSON
and back with Newtonsoft.Json, and returns `ErrorOr` results instead of throwing (only the caller's own cancellation
throws); `ServiceCollectionExtensions` registers it in a `Microsoft.Extensions.DependencyInjection` container. Read in
this order:

1. `README.md`: the user documentation: every public type and member, with examples. It is packed into the NuGet
   package. Its C# samples are compiled and run by the tests (`tests/…/ReadmeSamples`), word for word.
2. This file: the rules that must hold in every change.
3. `AI/README.md`: the knowledge base: how the package came about and what was decided (`AI/HISTORY.md`), the design
   (`AI/DESIGN.md`), how it is verified (`AI/VERIFICATION.md`), and what is still open (`AI/OPEN.md`).
4. `PLANS/RECOMMENDED_WAY_TO_FIX.md`: the plan for fixing the findings of 2026-11-11 (written 2026-11-12, worked
   through on 2026-11-16 for 3.2.0): what was decided and done, item by item.

## Working with Zoltán

- **Language:** Zoltán Juhász owns the package. Zoltán writes in Hungarian; answer in Hungarian. Code, comments, commit
  messages and every document in this repository are in English.
- **Git and publishing are Zoltán's:** Zoltán manages the git repository and publishes the NuGet package. Do not run
  git commands that change the repository, and do not publish, unless asked. The `/commit.changes` command
  (`.claude/commands/commit.changes.md`) is such a request:
  - it writes the commit message from the changes, with no information about the AI or its creator, and commits into
    the current branch, without pushing;
  - before the commit it runs the tests from `tests/`; if one fails, it does not commit and reports the failure;
  - it skips the tests when nothing but the knowledge base changed since the last commit (`AGENTS.md`, `CLAUDE.md`, the
    `AI/` documents, other Markdown files, the instruction and prompt files under `.claude/` and `.github/`), and says
    so in its report.

  `/crt.commit.msg` only writes a commit message into `<branch>.txt` in the solution root; it does not commit.
- **Working style:**
  - one topic at a time;
  - options with a recommendation;
  - facts checked before they are stated;
  - after a work item, report and stop.
- **Keep the knowledge base current:** when a change, a decision or a verification happens, update `AI/` in the same
  step, so the next session can continue from it.
- **No reference to the package's consumers** (Zoltán, 2026-11-11): no name of a product, repository or internal
  decision of a project that uses, or will use, this library, in the code, the documents or this knowledge base.
  Describe a consumer generically ("an application", "a service that stores its data as JSON"). Allowed:
  - the other `Forge.*` projects;
  - the libraries and tools this package uses or documents: Newtonsoft.Json, ErrorOr, the `Microsoft.*` libraries,
    System.Text.Json, xUnit, Shouldly, NSubstitute.

## Invariants (do not break)

1. **The public API is a contract.** It is `INewtonsoftJsonFormatter<T>`, `NewtonsoftJsonFormatter<T>` (with the static
   `CreateDefaultSettings`) and `ServiceCollectionExtensions`.
   - The three stream methods are those of `IDataFormatter<T>` from `Forge.Next.Formatters`: their signatures change
     only with that package, and the `CancellationToken` stays the last parameter.
   - A new parameter is optional, and its default keeps the earlier behaviour.
   - A change that breaks a caller (a removed member, a changed signature, default value or error type) raises at
     least the minor version, and the commit message says what breaks under "Compatibility".
2. **The package references, per target:**

   | Target | Package references |
   | --- | --- |
   | `net48`, `net8.0` | `Forge.Next.Formatters` 3.4.0, `Newtonsoft.Json` 13.0.4, `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0.0 |
   | `net9.0` | the same, with `Microsoft.Extensions.DependencyInjection.Abstractions` 9.0.0 |
   | `net10.0` | the same, with `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.0 |
   | `net11.0` | `Forge.Next.Formatters` 3.4.0, `Newtonsoft.Json` 13.0.4 (the shared framework has the DI abstractions) |

   Everything else comes through `Forge.Next.Formatters`: `Forge.Next.Shared` (`ProtectAsync`) and `ErrorOr`. The DI
   abstractions (`IServiceCollection`, for `ServiceCollectionExtensions`) are referenced directly since 3.2.0, at the
   versions that also come through Forge.Next.Formatters (Forge.Next.Shared's logging abstractions); when Forge.Next.Shared
   raises those, raise these with them, or NuGet reports a downgrade (NU1605). The package's `.nuspec` has one
   dependency group per target, each with exactly the packages of its row. Do not add a package without asking.
   `Forge.Next.Formatters` is a NuGet reference, not a project reference: raising it is a change of its own (3.3.0 in
   3.1.0; 3.4.0 in 3.2.0).
3. **One source for every target.** `net48` is the only target without `NET7_0_OR_GREATER`: there `ReadAsync` calls
   `StreamReader.ReadToEndAsync()` without the token, because the overload that takes a token exists from .NET 7, so
   only the check before the read (made on every target) observes the token. Do not add per-target code for the .NET
   targets unless the API really differs.
4. **The formatter's methods do not throw for the work they do; only the caller's cancellation throws** (since 3.2.0).
   - `WriteAsync`: a `null` `data` or `outputStream` is a `Validation` error whose `Description` is the parameter name
     (`"data"`, `"outputStream"`), returned before anything is serialized or written, even with a cancelled token.
   - `ReadAsync(Stream, …)`: a `null` `inputStream` is a `Validation` error, `"inputStream"`, returned the same way, as
     `SystemJsonFormatter<T>` does since Forge.Next.Formatters 3.4.0.
   - `ReadAsync(Stream, Stream, …)`: always a `Forbidden` error, `"Method not implemented."`.
   - Everything else runs inside Forge.Next.Shared's `ProtectAsync`, with the caller's token and
     `rethrowCancellation: true`, and `includeStackTrace` at its default:
     - an `OperationCanceledException` while the caller's token is cancelled is thrown; each method checks the token
       first, so a cancelled call reads, serializes and writes nothing;
     - any other exception comes back as `Unexpected` errors in the `ToErrorOrError` shape (one per exception in the
       inner-exception chain, code `General.Unexpected`, metadata `type`, `message`, `stackTrace`): malformed JSON,
       any Json.NET or stream exception, an `OperationCanceledException` that is not the caller's.

   The README documents these errors and the cancellation. The tests check each of them, on every target.
5. **The default settings are part of the contract.** `CreateDefaultSettings()` returns a new `JsonSerializerSettings`
   on every call (`DateFormatHandling.IsoDateFormat`, `DefaultValueHandling.Populate`, `Formatting.None`,
   `NullValueHandling.Include`, `PreserveReferencesHandling.Objects`), and every formatter starts with its own instance.
   A changed default changes the JSON the formatter writes (the `$id`/`$ref` metadata, the `null` members) and how it
   reads: treat it as a breaking change.
6. **The caller's streams are left open.** Neither method closes, flushes or rewinds a stream. `ReadAsync` reads from
   the current position to the end through a `StreamReader` with `leaveOpen: true` (UTF-8, byte order marks detected);
   `WriteAsync` writes the UTF-8 bytes of the JSON, without a byte order mark.
7. **The registration helpers add one service.** `AddForgeNewtonsoftJsonFormatterAsScoped` and
   `AddForgeNewtonsoftJsonFormatterAsSingleton` add exactly one descriptor, the open generic
   `INewtonsoftJsonFormatter<>` → `NewtonsoftJsonFormatter<>` with their lifetime, and return the same collection.
   `IDataFormatter<>` is not registered.

## Conventions

- **Code style:**
  - explicit types (no `var`), file-scoped namespaces; in the library one type per file, named after the type;
  - `LangVersion` 12 for every target, `Nullable` and `ImplicitUsings` on;
  - `ConfigureAwait(false)` on every `await` in the library;
  - Json.NET is imported as `using global::Newtonsoft.Json;`: inside the namespace `Forge.Next.Formatters.Newtonsoft` a
    bare `Newtonsoft` names this package's own namespace. The parent namespace `Forge.Next.Formatters` brings
    `IDataFormatter<T>` and `Consts` without a `using`;
  - XML documentation on every public member (`GenerateDocumentationFile`, no `DocumentationFile`): each target writes
    its own file under `obj/`, and the package takes it into `lib/<target>/`. One shared file in the project folder
    made the parallel target builds race (empty or truncated files, CS0016; fixed in 3.2.0).
- **Tests** (`tests/Forge.Next.Formatters.Newtonsoft.Tests`, every target of the library, `LangVersion` 12.0):
  - xUnit 2 with its `Assert`; `Microsoft.Extensions.DependencyInjection` 10.0.0 for a real container on every target,
    as in Forge.Next.Formatters' tests; Shouldly and NSubstitute are referenced but not used;
  - one test class per tested class (`<Class>Tests`); test methods named after the member, the condition (when there is
    one) and the outcome, with a `Test` suffix (`WriteAsync_NullData_ReturnsValidationError_Test`); an XML summary and
    Arrange / Act / Assert comments (see `prompts/init_tests.txt`); the test types (DTOs, helper streams) in files of
    their own;
  - `ReadmeSamples/`: the README's C# samples, word for word, run as tests, with the README's types in files of their
    own. `ReadmeSamplesTests.Readme_EveryCompiledBlock_AppearsWordForWord_Test` compares every `csharp` block of the
    README with these files (trimmed lines, using directives left out); a block preceded by `<!-- not compiled: … -->`
    is skipped.
- **Before handing over a change:**
  - a 0-warning build of the solution, all five targets;
  - all tests;
  - when a target was added or a dependency changed: the package's `.nuspec` dependency groups checked against the
    table above (see `AI/VERIFICATION.md`);
  - a package is checked with a Release build into a folder outside the repository
    (`-p:PackageOutputPath=<folder>\`), so `artifacts/` stays as it is. `artifacts/` and `*.nupkg` are git-ignored:
    `git status` does not show a change there; compare the files.
- **Documentation:** every public change is reflected in `README.md` in the same step: the signature, an example, and
  the header lines (package version, target frameworks, package dependencies). A changed or new C# sample changes in
  `tests/…/ReadmeSamples` too, word for word, with explicit types as in the code. When the `Forge.Next.Formatters`
  reference is raised, the README samples that call its API (`DataFormatterExtensions`) are compiled by the tests.
- **Release:**
  1. Raise `AssemblyVersion` in `Forge.Next.Formatters.Newtonsoft/Forge.Next.Formatters.Newtonsoft.csproj` (`Version`
     and `FileVersion` follow it).
  2. Set the same version in the README's "Package version" line.
  3. After the release commit, run `dotnet build -c Release`; it writes the package to `artifacts/`
     (`GeneratePackageOnBuild` in Release only, `PackageOutputPath` `../artifacts/`), and its `.nuspec` records the
     commit checked out. A Release build overwrites the package of the current version there, so build a published
     version again only on purpose (the 3.1.0 package was overwritten that way on 2026-11-16). To check a package
     without touching `artifacts/`, build the library project with `-p:PackageOutputPath=<another folder>\`.
  4. Zoltán publishes it.
