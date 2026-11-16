# History and decisions

Newest last. Each entry: what was asked or decided, by whom, and why. The entries before 2026-11-11 are reconstructed
from the commit messages and the diffs; where these give no reason, the entry states only what changed.

## 2026-07-12 – 3.0.0: the formatter

The first commit (`a7c2345`, tagged `v3.0.0.0`), multi-targeting `net48`, `net8.0`, `net9.0` and `net10.0`:
- `INewtonsoftJsonFormatter<T>`: `IDataFormatter<T>` of `Forge.Next.Formatters` plus a settable
  `JsonSerializerSettings SerializerSettings`;
- `NewtonsoftJsonFormatter<T>` on `JsonConvert`. The commit message gives the reason for its shape: Newtonsoft.Json has
  no native asynchronous (de)serialization, so the (de)serialization is synchronous and only the stream I/O is
  asynchronous; all work is wrapped in `ProtectAsync`, so exceptions come back as `ErrorOr` errors.
  `CreateDefaultSettings()` returns a fresh instance on every call, so a caller can change it without affecting other
  formatters (its XML documentation). `ReadAsync(Stream, Stream)` is not implemented (`Forbidden`); `WriteAsync` returns
  `Validation` errors for a `null` `data` or output stream;
- `ServiceCollectionExtensions`: `AddForgeNewtonsoftJsonFormatterAsScoped` and `…AsSingleton` for the open generic;
- the package references `Forge.Next.Formatters` 3.2.1 and `Newtonsoft.Json` 13.0.4. The commit message also names
  `Forge.Next.Shared` 3.1.1, but the project file has no such reference: Forge.Next.Shared comes through
  Forge.Next.Formatters, whose 3.2.1 package asks for 3.1.0;
- the test project (`net10.0`, xUnit; Shouldly and NSubstitute referenced) with 17 tests; the README as a full API
  reference; the prompts that asked for the README and the tests (`prompts/`); the `/crt.commit.msg` command and its
  `.github/prompts` twin; a `.gitignore` that ignores `artifacts/`, `*.nupkg` and the generated
  `Forge.Next.Formatters.Newtonsoft.xml`.

The package of this version is `artifacts/Forge.Next.Formatters.Newtonsoft.3.0.0.nupkg` (built 2026-07-12).

## 2026-11-02 – 3.1.0: Forge.Next.Formatters 3.3.0

The commit `2f4525e` (message `v3.1.0`, no tag): `AssemblyVersion` 3.0.0.0 → 3.1.0.0, and `Forge.Next.Formatters`
3.2.1 → 3.3.0. The test project moved to Microsoft.NET.Test.Sdk 18.11.0, NSubstitute 6.2.0 and
xunit.runner.visualstudio 4.0.1. No change to the source, the test code or the README. The reasons are not recorded.

What came with Forge.Next.Formatters 3.3.0 (seen in its repository and in its package):
- it asks for `Forge.Next.Shared` 3.3.0 (3.2.1 asked for 3.1.0), whose `ProtectAsync` has the optional
  `rethrowCancellation` and `includeStackTrace`; this package does not pass them, and their defaults keep the earlier
  behaviour;
- its `DataFormatterExtensions` methods are named `ReadAsync` and `WriteAsync`; in 3.2.1 they were `Read` and `Write`.
  The README still calls `Read` and `Write` (see `OPEN.md`).

The package of this version is `artifacts/Forge.Next.Formatters.Newtonsoft.3.1.0.nupkg` (built 2026-11-02).

## 2026-11-11 – The package icon: the Forge mark

Zoltán chose a new icon for the Forge packages: the Forge mark, a hexagon with a smaller, filled hexagon inside, the two
joined by three lines, on a dark rounded tile, so it reads on a light and on a dark ground. `logo.png` is now this mark,
128 by 128 pixels (NuGet's advice), in place of the earlier logo, which looked much like the Jedi Order's emblem
(Lucasfilm), a trademark risk. In this repository `logo.png` was replaced on 2026-11-11; the change is not committed
yet. Both the old and the new file are the same as in Forge.Next.Shared. The project packs `logo.png` as before. The
packages built so far (3.0.0 and 3.1.0 in `artifacts/`) keep the old icon; the next version carries the new one.

## 2026-11-11 – The knowledge base

Zoltán asked for a knowledge base like the ones in Forge.Next.Shared and Forge.Next.LocalWebShell; this is it:
`CLAUDE.md` in the repository root and the five files in `AI/`, in the shape of Forge.Next.Shared's. No other file was
changed. What was found (a README out of date, no license in the package, untested targets and behaviours) is in
`OPEN.md`; the build, the tests, the package contents and a behaviour probe are in `VERIFICATION.md`. The rule on naming
projects came over in its clarified form: the projects that use this library are not named; the other `Forge.*`
projects and the libraries the package uses may be.

## 2026-11-15 – One release for the open findings

Zoltán decided that the fixes of `PLANS/RECOMMENDED_WAY_TO_FIX.md` ship in one release, not as a patch (A1 to A6)
followed by a minor (B1 to B3) as the plan proposed. No reason was given. The release carries the A items and the B items
Zoltán accepts; with any B item in it, it is at least a minor version (`CLAUDE.md`, invariant 1). Which B items go in,
and the version number, are not decided yet.

Because everything ships at once, the order of the work changed: first the decisions on B1 to B3, then the work, so that
the README and the tests are written once, for the final behaviour (the plan's "Order of work"). Proposed on the same
day; Zoltán did not object.

## 2026-11-16 – Cancellation throws (B1)

Zoltán chose the plan's recommendation for B1: `ProtectAsync` gets the caller's token and `rethrowCancellation: true`,
so a cancellation the caller requested throws `OperationCanceledException`, as .NET code expects, instead of coming back
as an `Unexpected` error; an inner timeout stays an error. `includeStackTrace` stays at its default, so the errors keep
the `stackTrace` metadata. Declined: leaving the behaviour as it is, and dropping the stack trace as well (a further
change of the errors' shape). It changes what callers get, so the release is at least a minor version. The decision is
one for this package and Forge.Next.Formatters (its plan, B3), so `SystemJsonFormatter<T>` and this formatter behave the
same; the knowledge base of Forge.Next.Formatters is not updated from here. Not implemented yet.

## 2026-11-16 – A `net11.0` target (B3) and Forge.Next.Formatters 3.4.0

Zoltán added `net11.0` to the project's `TargetFrameworks` on 2026-11-15 and confirmed on 2026-11-16 that it was
meant: option (a) of the plan's B3, the target in this release. In the same answer Zoltán asked to raise
Forge.Next.Formatters from 3.3.0 to 3.4.0, which has a `net11.0` build, so the plan's condition for B3 is met. The only
change in the project file is the version of that reference; `CLAUDE.md` (invariant 2, the five targets), `AI/DESIGN.md`
and the README's "Target frameworks" follow.

What comes with Forge.Next.Formatters 3.4.0 (its package, restored from nuget.org, and its repository):
- a `net11.0` build, and Forge.Next.Shared 3.3.2 instead of 3.3.0; on `net11.0` Forge.Next.Shared has no
  logging-abstractions reference, so `Microsoft.Extensions.DependencyInjection.Abstractions` comes from the shared
  framework there;
- its B3: every formatter passes the token to `ProtectAsync` with `rethrowCancellation: true`, the same as B1 here;
- `SystemJsonFormatter<T>.ReadAsync` returns a `Validation` error for a `null` stream; this formatter does not, and the
  README says the two behave the same (the plan's B4, a decision);
- no public signature changed in `IDataFormatter<T>`, `DataFormatterExtensions` or `Consts` (its sources, 3.3.0 to
  3.4.0), so the README examples need no change beyond A3;
- the published 3.4.0 records commit `e461121`; the last 3.4.0 commit there, `a11dc80` (its clean-ups C2, C4 to C6),
  came after the package was built.

**Compatibility:** an application that uses this package gets Forge.Next.Formatters 3.4.0 and Forge.Next.Shared 3.3.2
with it, and their changes of behaviour (a cancellation throws in the Forge.Next.Formatters formatters, the `null`
check of `SystemJsonFormatter<T>`).

## 2026-11-16 – `LangVersion` stays 12.0

The working copy of the project file had `LangVersion` `latest` instead of `12.0` (changed outside an AI session).
Zoltán: back to 12.0 unless `latest` has a benefit. None was found: the code compiles with C# 12, the other Forge
projects use 12.0, `latest` changes with every SDK, and on `net48` most newer language features need types the
framework does not have. Back to `12.0`, as `CLAUDE.md` says.

## 2026-11-16 – The next version is 3.2.0

Zoltán chose 3.2.0 for the one release, raised at once: `AssemblyVersion` 3.2.0.0 and the README's "Package version".
A minor version, because B1 changes what callers get on a cancellation and B3 adds a target (`CLAUDE.md`, invariant 1);
Forge.Next.Formatters took a minor version (3.3.0 → 3.4.0) for the same change of cancellation. 4.0.0 was the other
option, declined. Raised now, not at the release, because a Release build of the working copy had just overwritten the
3.1.0 package in `artifacts/` (`OPEN.md`); with 3.2.0 a Release build writes a 3.2.0 package, which the release build
replaces on purpose.

## 2026-11-16 – A direct reference for the DI abstractions (B2)

Zoltán chose option (a) of the plan's B2: `ServiceCollectionExtensions` uses `IServiceCollection`, so the package
references `Microsoft.Extensions.DependencyInjection.Abstractions` itself, per target, at the versions that come through
Forge.Next.Formatters 3.4.0 today: 8.0.0 on `net48` and `net8.0`, 9.0.0 on `net9.0`, 10.0.0 on `net10.0`; none on
`net11.0`, where the shared framework has it. The dependency is then explicit, and does not rest on Forge.Next.Shared's
logging abstractions. Declined: no direct reference, with the reason that Forge.Next.Formatters' own public API
(`AddForgeFormattersAs…(IServiceCollection)`) needs the type anyway. The cost, accepted: invariant 2 changes
(conditional references), and a newer abstractions version in Forge.Next.Shared must be followed here, or NuGet reports a
downgrade (NU1605). Not implemented yet (the plan's order of work, step 1).

## 2026-11-16 – A `null` input stream is a `Validation` error (B4)

Zoltán chose the plan's recommendation for B4: `ReadAsync(Stream, …)` checks its stream before any work and returns
`Error.Validation(description: "inputStream")` for a `null`, as `SystemJsonFormatter<T>` does since
Forge.Next.Formatters 3.4.0 and as `WriteAsync` does for its two parameters. Until now the `StreamReader` threw and the
caller got an `Unexpected` error (`ArgumentNullException`). The reason: the two JSON formatters keep the same shape, as
the README promises. Declined: leaving it, with a README note that the two differ. **Compatibility:** a caller that
passes a `null` stream gets a `Validation` error instead of an `Unexpected` one; part of 3.2.0. Not implemented yet.

With this, every decision of the plan is made; the work follows its order of work.

## 2026-11-16 – 3.2.0: the plan worked through

Zoltán asked the session to work through the plan without stopping after each item. Done, in the plan's order of
work (each item's details are in the plan; the checks in `VERIFICATION.md`):
- **A1:** no `DocumentationFile`, no `None Remove` for it, no `.gitignore` entry; the old file in the project folder
  deleted. Each target writes its XML under `obj/`; the parallel build passes again.
- **A2:** `PackageLicenseExpression` `Apache-2.0` instead of the `<licenses>` element NuGet does not know.
- **A6:** the solution file lists `CLAUDE.md`, `AI/`, `PLANS/` and `.claude/commands/`, in the shape of
  Forge.Next.Shared's.
- **B2:** `Microsoft.Extensions.DependencyInjection.Abstractions` per target in conditional `ItemGroup`s, with a
  comment on the versions and on `net11.0`, in the shape of Forge.Next.Shared's logging references.
- **B1:** `ProtectAsync` with `rethrowCancellation: true` and the caller's token, in the shape of Forge.Next.Formatters
  3.4.0 (the lambda uses the method's token, as there). **The session's own call:** both methods check the token first,
  inside `ProtectAsync`: `WriteAsync` before serializing, `ReadAsync` before reading on every target (before, only on
  `net48`). `JsonConvert` takes no token, so without the check a cancelled write still serialized; Forge.Next.Formatters'
  XML and SOAP formatters check the same way. The `<exception cref="OperationCanceledException">` documentation as there.
- **B4:** the `null` check of `inputStream`, word for word as in `SystemJsonFormatter<T>`, with its documentation.
- **A4:** the test project on the five targets with `LangVersion` 12.0. **The session's own call:**
  `Microsoft.Extensions.DependencyInjection` stays 10.0.0 on every target, as in Forge.Next.Formatters' tests, instead
  of per-target versions (proposed on 2026-11-15, not asked). New tests for every behaviour of the 2026-11-11 probe and
  for B1 and B4, among them an inner `OperationCanceledException` (`InnerCancellationStream`) that must stay an error,
  and `DataFormatterExtensionsTests` for the GZip and file composition; the test DTOs in files of their own.
- **A3:** the README tells the 3.2.0 truth: the header (version, targets, dependencies), the error table with
  `Validation` for `inputStream` and the `Unexpected` shape, the cancellation, the stack-trace note, the GZip recipe with
  `compress: true` / `decompress: true` and a note on why, the `FileInfo` recipe on `WriteAsync` / `ReadAsync`, and
  the error reference with the `Unexpected` metadata and a cancellation.
- **A5:** `tests/…/ReadmeSamples`: each README sample word for word in a test, and
  `Readme_EveryCompiledBlock_AppearsWordForWord_Test`, which compares every `csharp` block of the README with these
  files, so a change in one place only fails the build of the tests; checked by changing one README line on purpose. Three
  blocks are marked `<!-- not compiled: … -->` (the two interface listings, and the ASP.NET Core host, which needs a
  web application). **The session's own call**, under Zoltán's "go on without stopping": the README samples use
  explicit types instead of `var` (the plan's recommendation, never asked), so the copies follow the code style; and the
  `Person` and `Node` declarations stand in blocks of their own, because a type cannot stand inside a test method.
  Zoltán may reverse either.

Zoltán committed it on 2026-11-16 (`/commit.changes`, subject `v3.2.0`, after the tests passed on the five targets),
together with the icon, the commit command and the knowledge base. The Release build after the commit and publishing
are Zoltán's (`OPEN.md`).
