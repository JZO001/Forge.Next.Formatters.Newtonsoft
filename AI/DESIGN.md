# Design

## The parts

All three types are public; `NewtonsoftJsonFormatter<T>` is not sealed.

| File | Namespace | Role |
| --- | --- | --- |
| `INewtonsoftJsonFormatter.cs` | `Forge.Next.Formatters.Newtonsoft` | The interface: `IDataFormatter<T>` plus `JsonSerializerSettings SerializerSettings { get; set; }` |
| `NewtonsoftJsonFormatter.cs` | `Forge.Next.Formatters.Newtonsoft` | The implementation on `JsonConvert`; the static `CreateDefaultSettings()` |
| `ServiceCollectionExtensions.cs` | `Forge.Next.Formatters.Newtonsoft` | `AddForgeNewtonsoftJsonFormatterAsScoped` / `…AsSingleton`: the open generic `INewtonsoftJsonFormatter<>` → `NewtonsoftJsonFormatter<>` |

From `Forge.Next.Formatters` the package uses `IDataFormatter<T>` and `Consts.DefaultBufferSize` (8192, the
`StreamReader`'s buffer); from `Forge.Next.Shared`, `ProtectAsync`; from
`Microsoft.Extensions.DependencyInjection.Abstractions`, `IServiceCollection` and `AddScoped` / `AddSingleton` with
types.

**`ReadAsync(Stream, CancellationToken)`:** a `null` input stream is a `Validation` error, `"inputStream"`, before any
work (since 3.2.0). Then, inside `ProtectAsync`:
1. `cancellationToken.ThrowIfCancellationRequested()`;
2. a `StreamReader` over the input (UTF-8, byte order marks detected, buffer `Consts.DefaultBufferSize`,
   `leaveOpen: true`) reads from the current position to the end, with the token on `net8.0` and up;
3. `JsonConvert.DeserializeObject<T>(json, SerializerSettings)`.

JSON `null` and an empty stream give a successful result whose value is `null`.

**`WriteAsync(T, Stream, CancellationToken)`:** the two `null` checks; then, inside `ProtectAsync`, the token check,
`JsonConvert.SerializeObject(data, SerializerSettings)`, `Encoding.UTF8.GetBytes` (no byte order mark), and one
`Stream.WriteAsync(bytes, 0, length, cancellationToken)`. The whole JSON is held in memory, as a string and as bytes,
before the write.

**`ReadAsync(Stream, Stream, CancellationToken)`:** returns `Forbidden`, `"Method not implemented."`, without touching
the streams.

**Cancellation** (since 3.2.0): `ProtectAsync` gets the caller's token and `rethrowCancellation: true`, so an
`OperationCanceledException` thrown while that token is cancelled reaches the caller; one thrown while it is not (an inner
timeout, a stream's own cancellation) is an `Unexpected` error. Both methods check the token before their work, because
`JsonConvert` does not take it: a cancelled call reads, serializes and writes nothing. After the check,
`StreamReader.ReadToEndAsync` (on `net8.0` and up) and `Stream.WriteAsync` get the token. The `null` checks come first,
so a `null` argument with a cancelled token is still a `Validation` error. Before 3.2.0 `ProtectAsync` was called without
the token, and a cancellation came back as an `Unexpected` error.

**Errors from exceptions:** Forge.Next.Shared's `ToErrorOrError` with `ProtectAsync`'s default `includeStackTrace`:
`ErrorType.Unexpected` (code `General.Unexpected`), the exception's message as the description, one error per exception
in the inner-exception chain, outermost first, with the metadata `type` (the assembly-qualified type name), `message`
and `stackTrace` (the stack trace is included; the README says not to hand it to an untrusted party).

The tests cover each behaviour above on every target (`VERIFICATION.md`).

## The targets

| Target | `NET7_0_OR_GREATER` | Newtonsoft.Json build | Through `Forge.Next.Formatters` 3.4.0 (the restore of 2026-11-16) |
| --- | --- | --- | --- |
| `net48` | no | `lib/net45` | `Forge.Next.Shared` 3.3.2, `ErrorOr` 2.1.1, `SoapFormatter` 1.1.9, `Microsoft.Extensions.Logging.Abstractions` and `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0.0, `System.Text.Json` 8.0.6, and nine .NET Framework support packages (`Microsoft.Bcl.AsyncInterfaces`, `System.Memory` …) |
| `net8.0` | yes | `lib/net6.0` | `Forge.Next.Shared` 3.3.2, `ErrorOr` 2.1.1, `SoapFormatter` 1.1.9, the two `Microsoft.Extensions.*.Abstractions` 8.0.0 |
| `net9.0` | yes | `lib/net6.0` | the same, with the abstractions 9.0.0 |
| `net10.0` | yes | `lib/net6.0` | the same, with the abstractions 10.0.0 |
| `net11.0` | yes | `lib/net6.0` | `Forge.Next.Shared` 3.3.2, `ErrorOr` 2.1.1, `SoapFormatter` 1.1.9; no `Microsoft.Extensions.*` package |

The direct references (see `CLAUDE.md`, invariant 2): `Forge.Next.Formatters` 3.4.0 and `Newtonsoft.Json` 13.0.4 on
every target, and since 3.2.0 `Microsoft.Extensions.DependencyInjection.Abstractions`, which `ServiceCollectionExtensions`
uses, on `net48` to `net10.0` (8.0.0, 8.0.0, 9.0.0, 10.0.0), in conditional `ItemGroup`s. These are the versions that
also arrive through `Microsoft.Extensions.Logging.Abstractions`, a dependency of Forge.Next.Shared, so the resolved
packages above do not change. On `net11.0` Forge.Next.Shared 3.3.2 has no logging-abstractions reference, the assembly
comes from the shared framework (`Microsoft.NETCore.App.Ref` 11.0.0), and this package has no reference either.

**What differs on `net48`:** `ReadAsync` calls `ReadToEndAsync()` without the token (`#if NET7_0_OR_GREATER`), so only
the check before the read observes it; a cancellation during the read is not.

## Why each choice was made

- **A Json.NET counterpart of `SystemJsonFormatter<T>`** (README): it implements the same `IDataFormatter<T>`, so it
  composes with the helpers of `Forge.Next.Formatters` (`DataFormatterExtensions`, GZip) like the built-in formatters,
  and serves where Json.NET is needed: its attributes and converters, `PreserveReferencesHandling`, `TypeNameHandling`,
  models already annotated for Json.NET.
- **The same shape as `SystemJsonFormatter<T>`** (Forge.Next.Formatters 3.4.0; the README says so for the `null` input
  stream and the two-stream `ReadAsync`): the same `null` checks (`data`, `outputStream`, and since 3.2.0
  `inputStream`), the same `Forbidden` for the two-stream `ReadAsync`, the same `ProtectAsync` wrapping with the token
  and `rethrowCancellation: true` (since 3.2.0; Zoltán's decisions B1 and B4 of 2026-11-16, `HISTORY.md`).
- **Cancellation throws** (B1): .NET code expects `OperationCanceledException` for a cancellation it requested, not a
  result to inspect; only the caller's own cancellation is thrown, so an inner timeout stays an error.
- **Synchronous (de)serialization, asynchronous stream I/O** (the XML documentation, the 3.0.0 commit message):
  Newtonsoft.Json has no native asynchronous (de)serialization.
- **`ErrorOr` for failures** (README): expected failures are values, not exceptions; `ProtectAsync` is the bridge from
  code that throws.
- **A direct reference for the DI abstractions** (B2, Zoltán, 2026-11-16): the dependency of
  `ServiceCollectionExtensions` is explicit and does not rest on Forge.Next.Shared's logging abstractions; the price is
  to follow their versions (NU1605).
- **The README samples run as tests** (A5): the README is packed into the package and is its documentation, and two of
  its samples had stopped compiling when Forge.Next.Formatters renamed its extension methods; now such a rename breaks
  this build.
- **A fresh settings instance on every `CreateDefaultSettings()` call** (XML documentation): a caller can change it
  without affecting other formatters.
- **`PreserveReferencesHandling.Objects` by default** (README): shared and circular references round-trip. Every
  object then carries `$id` metadata (a repeated one a `$ref`); the README shows how to turn it off for a reader that
  does not understand it.
- **`net48` among the targets** (README, "Why this library"): Json.NET users on .NET Framework 4.8.
- **Two lifetimes** (README, "Dependency injection"): a singleton when the settings are fixed for the whole
  application, scoped when they are configured per scope. A singleton's settings are shared, so a change at run time is
  global.
