# Forge.Next.Formatters.Newtonsoft

**The power of Newtonsoft.Json. The simplicity of a unified formatter. No exceptions for expected failures.**

[![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET 9](https://img.shields.io/badge/.NET-9-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET Framework 4.8](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=flat&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/framework/)
[![C#](https://img.shields.io/badge/Language-C%23-239120?style=flat)](https://learn.microsoft.com/dotnet/csharp/)

[![NuGet version](https://img.shields.io/nuget/v/Forge.Next.Formatters.Newtonsoft?style=flat&logo=nuget&logoColor=white)](https://www.nuget.org/packages/Forge.Next.Formatters.Newtonsoft)
[![NuGet downloads](https://img.shields.io/nuget/dt/Forge.Next.Formatters.Newtonsoft?style=flat&logo=nuget&logoColor=white)](https://www.nuget.org/packages/Forge.Next.Formatters.Newtonsoft)
[![License](https://img.shields.io/github/license/JZO001/Forge.Next.Formatters.Newtonsoft?style=flat)](https://github.com/JZO001/Forge.Next.Formatters.Newtonsoft)
[![GitHub stars](https://img.shields.io/github/stars/JZO001/Forge.Next.Formatters.Newtonsoft?style=flat&logo=github)](https://github.com/JZO001/Forge.Next.Formatters.Newtonsoft/stargazers)

[![ErrorOr Integration](https://img.shields.io/badge/ErrorOr-Integration-E67E22?style=flat)](https://github.com/amantinband/error-or)
[![JSON Newtonsoft.Json](https://img.shields.io/badge/JSON-Newtonsoft.Json-555555?style=flat)](https://www.newtonsoft.com/json)

Strongly typed JSON serialization and deserialization for .NET, powered by Json.NET and designed
around the ErrorOr result pattern, with an asynchronous API and cancellation support.

Forge.Next.Formatters.Newtonsoft is a C# library that integrates
[`Newtonsoft.Json`](https://www.newtonsoft.com/json) (Json.NET) with the unified
`IDataFormatter<T>` contract from [`Forge.Next.Formatters`](https://github.com/JZO001/Forge.Next.Formatters).
It is the Json.NET counterpart of `SystemJsonFormatter<T>`, offering configurable serializer settings,
custom JSON converters, object reference preservation, stream-based I/O and integration with
Microsoft dependency injection.

Expected failures are returned as [`ErrorOr<T>`](https://github.com/amantinband/error-or) results
rather than thrown as exceptions. Caller-requested cancellation still propagates as
`OperationCanceledException`. Stream I/O is asynchronous where supported; Json.NET serialization
and deserialization themselves are synchronous.

- **Package version:** `3.2.0` — [View on NuGet](https://www.nuget.org/packages/Forge.Next.Formatters.Newtonsoft)
- **Target frameworks:** `net48`, `net8.0`, `net9.0`, `net10.0`, `net11.0`
- **License:** Apache-2.0
- **Package dependencies:** [`Forge.Next.Formatters`](https://www.nuget.org/packages/Forge.Next.Formatters) 3.4.0, [`Newtonsoft.Json`](https://www.nuget.org/packages/Newtonsoft.Json) 13.0.4, and on `net48` to `net10.0` [`Microsoft.Extensions.DependencyInjection.Abstractions`](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions) (8.0.0 on `net48` and `net8.0`, 9.0.0 on `net9.0`, 10.0.0 on `net10.0`; on `net11.0` it is part of the shared framework). [`Forge.Next.Shared`](https://www.nuget.org/packages/Forge.Next.Shared) and [`ErrorOr`](https://www.nuget.org/packages/ErrorOr) come through `Forge.Next.Formatters`.
- **Repository:** <https://github.com/JZO001/Forge.Next.Formatters.Newtonsoft>

<!-- The C# samples of this README are compiled and run by the tests in
     tests/Forge.Next.Formatters.Newtonsoft.Tests/ReadmeSamples, word for word. ReadmeSamplesTests checks that every
     csharp block below appears there unchanged, so change a sample in both places. A block marked "not compiled"
     right before it is skipped. -->

---

## Table of contents

- [When to use Forge.Next.Formatters.Newtonsoft](#when-to-use-forgenextformattersnewtonsoft)
- [Installation](#installation)
- [Why this library](#why-this-library)
- [Core concepts](#core-concepts)
  - [The `IDataFormatter<T>` contract](#the-idataformattert-contract)
  - [Working with `ErrorOr<T>` results](#working-with-erroror-results)
  - [The default `JsonSerializerSettings`](#the-default-jsonserializersettings)
  - [`PreserveReferencesHandling` and the `$id` metadata](#preservereferenceshandling-and-the-id-metadata)
  - [A note about streams and `Position`](#a-note-about-streams-and-position)
  - [System.Text.Json vs. Newtonsoft.Json](#systemtextjson-vs-newtonsoftjson)
- [Interfaces](#interfaces)
- [Classes and public members](#classes-and-public-members)
  - [`INewtonsoftJsonFormatter<T>`](#inewtonsoftjsonformattert)
  - [`NewtonsoftJsonFormatter<T>`](#newtonsoftjsonformattert)
  - [`ServiceCollectionExtensions`](#servicecollectionextensions)
- [Dependency injection](#dependency-injection)
- [Recipes](#recipes)
  - [Customize the serializer settings](#customize-the-serializer-settings)
  - [Round-trip circular object references](#round-trip-circular-object-references)
  - [Use a custom `JsonConverter`](#use-a-custom-jsonconverter)
  - [Compress JSON with GZip](#compress-json-with-gzip)
  - [Persist an object to a compressed file](#persist-an-object-to-a-compressed-file)
- [Error handling reference](#error-handling-reference)
- [Keywords](#keywords)
- [Support the Project](#support-the-project)
- [License](#license)

---

## When to use Forge.Next.Formatters.Newtonsoft

This library is a great fit for:

- .NET applications that already rely on Newtonsoft.Json (Json.NET), including existing annotated models.
- Projects requiring strongly typed JSON serialization and deserialization through a generic formatter API.
- Applications using the Result Pattern or `ErrorOr<T>` for predictable, result-based error handling.
- ASP.NET Core applications, worker services and other .NET applications using dependency injection.
- Legacy .NET Framework 4.8 applications and applications transitioning to modern .NET.
- Serializing complex object graphs with shared or circular references using Json.NET reference tracking.
- Stream-based JSON input/output and object persistence to files.
- Applications combining JSON serialization with GZip compression through the Forge.Next.Formatters extension methods.
- Projects requiring custom `JsonConverter` implementations, contract resolvers or `JsonSerializerSettings`.
- Applications seeking a consistent serialization abstraction across Newtonsoft.Json and System.Text.Json.

---

## Installation

Install the package from NuGet:

```bash
dotnet add package Forge.Next.Formatters.Newtonsoft
```

Then import the namespaces you need (the formatter, the `Newtonsoft.Json` settings types, and — when
you want to inspect results — the `ErrorOr` namespace):

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Newtonsoft.Json;
using ErrorOr;
```

---

## Why this library

`Forge.Next.Formatters` already ships a JSON formatter (`SystemJsonFormatter<T>`) built on
`System.Text.Json`. This package adds a drop-in alternative built on **Newtonsoft.Json**, for the
cases where you need Json.NET specifically:

- **Json.NET features** — `[JsonProperty]`, `[JsonIgnore]`, custom `JsonConverter`s,
  `PreserveReferencesHandling`, `TypeNameHandling`, `DefaultValueHandling`, and the large ecosystem of
  Json.NET-based converters and contracts.
- **Existing Json.NET models** — types already annotated for Newtonsoft.Json serialize identically.
- **`net48` support** — the formatter targets `net48` in addition to `net8.0`/`net9.0`/`net10.0`/`net11.0`.

The formatter implements the same `IDataFormatter<T>` contract as every other Forge formatter, so it
composes with the helpers in `Forge.Next.Formatters` (for example the GZip-aware
`DataFormatterExtensions.ReadAsync` / `WriteAsync`) exactly like the built-in formatters do.

| Formatter | Payload type `T` | Engine | What it does |
|-----------|------------------|--------|--------------|
| `NewtonsoftJsonFormatter<T>` | `T` | Newtonsoft.Json | JSON serialization / deserialization |

All operations are asynchronous and return an `ErrorOr<...>` value, so failures (a `null` argument,
malformed JSON, an unmatched type, …) are surfaced as data instead of exceptions. A cancellation you
request through the `CancellationToken` is thrown as `OperationCanceledException`, as .NET code expects.

---

## Core concepts

### The `IDataFormatter<T>` contract

`NewtonsoftJsonFormatter<T>` implements `IDataFormatter<T>` (from `Forge.Next.Formatters`), which has
exactly three methods:

<!-- not compiled: a listing of the Forge.Next.Formatters interface -->
```csharp
public interface IDataFormatter<T>
{
    // Read/decode the whole input stream and return the produced object.
    Task<ErrorOr<T?>> ReadAsync(Stream inputStream, CancellationToken cancellationToken = default);

    // Read/decode the input stream and write the produced bytes to the output stream.
    Task<ErrorOr<Success>> ReadAsync(Stream inputStream, Stream outputStream, CancellationToken cancellationToken = default);

    // Write/encode the object into the output stream.
    Task<ErrorOr<Success>> WriteAsync(T data, Stream outputStream, CancellationToken cancellationToken = default);
}
```

For this serialization formatter:

- `WriteAsync` **serializes** the object to JSON and writes it to the output stream.
- `ReadAsync(inputStream)` **deserializes** the JSON from the input stream into a `T`.

> **Note:** As with the other serialization formatters in the Forge family, the second overload —
> `ReadAsync(inputStream, outputStream, …)` — is intentionally **not implemented** and always returns
> a `Forbidden` error with the description `"Method not implemented."`.

### Working with `ErrorOr<T>` results

None of the public methods throw for an *expected* failure. Instead they return an `ErrorOr<T>`. The
two patterns you will use most:

```csharp
ErrorOr<Person?> result = await formatter.ReadAsync(stream);

// 1) Imperative check
if (result.IsError)
{
    Error error = result.FirstError;
    Console.WriteLine($"Failed: {error.Type} - {error.Description}");
}
else
{
    Person? value = result.Value;
    // use value...
}

// 2) Functional Match (from the ErrorOr package)
string message = result.Match(
    value => $"Got {value?.Name}",
    errors => $"Failed: {errors[0].Description}");
```

The formatter produces three kinds of errors:

| Error type | When |
|------------|------|
| `Validation` | `WriteAsync` was called with a `null` `data` or `null` `outputStream`, or `ReadAsync(inputStream)` with a `null` `inputStream` (since 3.2.0). The `Description` is the offending parameter name — `"data"`, `"outputStream"` or `"inputStream"`. Checked before any work, so it comes even with a cancelled token. |
| `Forbidden` | The unimplemented `ReadAsync(inputStream, outputStream)` overload. `Description` is `"Method not implemented."`. |
| `Unexpected` | Any exception raised inside the operation (malformed JSON, a type mismatch, a stream that fails, …) is caught and returned instead of propagating: one `Unexpected` error per exception in the inner-exception chain, outermost first, with the code `General.Unexpected`, the exception's message as the `Description`, and the metadata `type` (the exception's assembly-qualified type name), `message` and `stackTrace`. |

Internally the "catch the exception and turn it into an errored result" behavior is provided by the
`ProtectAsync` wrapper from `Forge.Next.Shared`, which every operation runs inside. You never call it
directly; it is the reason malformed JSON becomes `result.IsError == true` rather than a thrown
`JsonException`.

**Cancellation is not an error.** When the `CancellationToken` you pass is cancelled, the method throws
`OperationCanceledException` (since 3.2.0; before, the cancellation came back as an `Unexpected` error).
An `OperationCanceledException` that does not come from your token — an inner timeout, for example — is
still returned as an `Unexpected` error.

> Like `SystemJsonFormatter<T>` (since Forge.Next.Formatters 3.4.0), the single-stream
> `ReadAsync(inputStream)` checks for a `null` stream first and returns a `Validation` error; before
> 3.2.0 the `null` surfaced as an `Unexpected` error. The `stackTrace` metadata of an `Unexpected` error
> is the exception's stack trace: log it, but do not hand it to an untrusted party as it is.

### The default `JsonSerializerSettings`

Every `NewtonsoftJsonFormatter<T>` starts with a fresh `JsonSerializerSettings` instance produced by
[`CreateDefaultSettings()`](#newtonsoftjsonformattert):

```csharp
new JsonSerializerSettings
{
    DateFormatHandling         = DateFormatHandling.IsoDateFormat,
    DefaultValueHandling       = DefaultValueHandling.Populate,
    Formatting                 = Formatting.None,
    NullValueHandling          = NullValueHandling.Include,
    PreserveReferencesHandling = PreserveReferencesHandling.Objects
};
```

| Setting | Value | Effect |
|---------|-------|--------|
| `DateFormatHandling` | `IsoDateFormat` | Dates are written/read in ISO 8601 (`2026-07-12T10:20:30Z`). |
| `DefaultValueHandling` | `Populate` | On deserialization, members absent from the JSON are set to their default value. |
| `Formatting` | `None` | Compact output, no indentation. |
| `NullValueHandling` | `Include` | `null` members are written to the JSON. |
| `PreserveReferencesHandling` | `Objects` | Object references are tracked with `$id`/`$ref` metadata so shared/circular references round-trip. |

You can replace the whole `SerializerSettings` object, or start from the defaults and tweak
individual properties — see [Customize the serializer settings](#customize-the-serializer-settings).

### `PreserveReferencesHandling` and the `$id` metadata

Because the default settings enable `PreserveReferencesHandling.Objects`, the serialized JSON contains
Json.NET reference-tracking metadata (`"$id"`, and `"$ref"` for repeated references):

```json
{"$id":"1","Name":"Ada","Age":36}
```

This is expected. It lets object graphs with shared or circular references round-trip correctly (see
[Round-trip circular object references](#round-trip-circular-object-references)). If you are producing
JSON for a third party that does not understand `$id`/`$ref`, turn the feature off:

```csharp
NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>
{
    SerializerSettings = new JsonSerializerSettings
    {
        PreserveReferencesHandling = PreserveReferencesHandling.None
    }
};
```

### A note about streams and `Position`

`WriteAsync` writes to the output stream you supply and **does not close it**; `ReadAsync` likewise
reads the input stream without closing it (its internal `StreamReader` is created with
`leaveOpen: true`). When you write into a `MemoryStream` and then read it back with the same (or
another) formatter, rewind it first:

```csharp
using MemoryStream buffer = new MemoryStream();
await formatter.WriteAsync(person, buffer);

buffer.Position = 0;                     // <-- rewind before reading
ErrorOr<Person?> read = await formatter.ReadAsync(buffer);
```

### System.Text.Json vs. Newtonsoft.Json

`NewtonsoftJsonFormatter<T>` is API-compatible with `SystemJsonFormatter<T>` — both implement
`IDataFormatter<T>` and expose a settings/options property — but they are configured with different
types:

| | `SystemJsonFormatter<T>` | `NewtonsoftJsonFormatter<T>` |
|---|---|---|
| Engine | `System.Text.Json` | `Newtonsoft.Json` |
| Interface | `ISystemJsonFormatter<T>` | `INewtonsoftJsonFormatter<T>` |
| Configuration property | `JsonSerializerOptions SerializerOptions` | `JsonSerializerSettings SerializerSettings` |
| Default configuration | `JsonSerializerOptions.Default` | [`CreateDefaultSettings()`](#the-default-jsonserializersettings) |
| DI (scoped) | `AddForgeFormattersAsScoped()` | `AddForgeNewtonsoftJsonFormatterAsScoped()` |

Newtonsoft.Json has no native asynchronous (de)serialization, so in this formatter the **stream I/O**
is performed asynchronously while the **(de)serialization itself is synchronous**. The public methods
are still `async` and honor the `CancellationToken`: a cancelled token throws
`OperationCanceledException`. Json.NET itself does not take the token, so `ReadAsync` checks it before
the read and passes it to the stream read, and `WriteAsync` checks it before serializing and passes it to
the stream write. On `net48` the stream read does not take the token (that overload exists from .NET 7),
so there only the check before the read observes it.

---

## Interfaces

The formatter is registered and injected through its interface:

| Interface | Extends | Adds | Implemented by |
|-----------|---------|------|----------------|
| `IDataFormatter<T>` | — | `ReadAsync` (×2), `WriteAsync` | *(all Forge formatters)* |
| `INewtonsoftJsonFormatter<T>` | `IDataFormatter<T>` | `SerializerSettings` | `NewtonsoftJsonFormatter<T>` |

Program against `INewtonsoftJsonFormatter<T>` (it is what the
[`AddForgeNewtonsoftJsonFormatter…`](#servicecollectionextensions) methods register) and let the
container hand you the concrete implementation.

---

## Classes and public members

### `INewtonsoftJsonFormatter<T>`

The abstraction for the Newtonsoft.Json formatter. Extends `IDataFormatter<T>` and adds the Json.NET
configuration surface.

<!-- not compiled: a listing of this package's interface -->
```csharp
public interface INewtonsoftJsonFormatter<T> : IDataFormatter<T>
{
    JsonSerializerSettings SerializerSettings { get; set; }
}
```

**Public members**

- `JsonSerializerSettings SerializerSettings { get; set; }` — the Json.NET settings used for both
  serialization and deserialization.
- Inherited from `IDataFormatter<T>`: `ReadAsync(Stream, …)`, `ReadAsync(Stream, Stream, …)`,
  `WriteAsync(T, Stream, …)`.

**Example — depend on the interface**

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Newtonsoft.Json;
using ErrorOr;

public sealed class ProfileSerializer
{
    private readonly INewtonsoftJsonFormatter<Person> _formatter;

    // Injected by the DI container (see "Dependency injection").
    public ProfileSerializer(INewtonsoftJsonFormatter<Person> formatter)
    {
        _formatter = formatter;

        // The settings are configurable through the interface:
        _formatter.SerializerSettings.Formatting = Formatting.Indented;
    }

    public async Task<byte[]> SaveAsync(Person person, CancellationToken ct)
    {
        using MemoryStream buffer = new MemoryStream();
        ErrorOr<Success> result = await _formatter.WriteAsync(person, buffer, ct);
        if (result.IsError)
            throw new InvalidOperationException(result.FirstError.Description);

        return buffer.ToArray();
    }
}
```

---

### `NewtonsoftJsonFormatter<T>`

Serializes / deserializes an object of type `T` to JSON using `Newtonsoft.Json.JsonConvert`.
Implements `INewtonsoftJsonFormatter<T> : IDataFormatter<T>`.

> `T` can be any type Json.NET can serialize (public types with public read/write members,
> Json.NET-annotated types, collections, etc.).

**Public members**

- `JsonSerializerSettings SerializerSettings { get; set; }` — the settings passed to `JsonConvert`
  (default: the value of [`CreateDefaultSettings()`](#the-default-jsonserializersettings)).
- `static JsonSerializerSettings CreateDefaultSettings()` — creates a **new** `JsonSerializerSettings`
  instance carrying the documented defaults. A fresh instance is returned on every call, so callers may
  mutate it without affecting other formatter instances.
- `Task<ErrorOr<T?>> ReadAsync(Stream inputStream, CancellationToken)` — deserialize `T` from the JSON
  in `inputStream`, from its current position to its end. Returns a `Validation` error when
  `inputStream` is `null`; JSON `null` and an empty stream give a successful result whose value is
  `null`. Throws `OperationCanceledException` when the token is cancelled.
- `Task<ErrorOr<Success>> ReadAsync(Stream inputStream, Stream outputStream, CancellationToken)` —
  **not implemented**; always returns a `Forbidden` error (`"Method not implemented."`).
- `Task<ErrorOr<Success>> WriteAsync(T data, Stream outputStream, CancellationToken)` — serialize
  `data` to JSON and write it to `outputStream` as UTF-8, without a byte order mark. Returns a
  `Validation` error when `data` or `outputStream` is `null`. Throws `OperationCanceledException` when
  the token is cancelled; nothing is written then.

#### `SerializerSettings`

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Newtonsoft.Json;

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();

// Inspect the defaults...
Formatting f = formatter.SerializerSettings.Formatting; // Formatting.None

// ...or replace them wholesale.
formatter.SerializerSettings = new JsonSerializerSettings
{
    Formatting = Formatting.Indented,
    NullValueHandling = NullValueHandling.Ignore
};
```

#### `CreateDefaultSettings()`

Use this when you want the library defaults as a starting point and then adjust a few properties:

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Newtonsoft.Json;

JsonSerializerSettings settings = NewtonsoftJsonFormatter<Person>.CreateDefaultSettings();
settings.Formatting = Formatting.Indented; // keep the other defaults, change only formatting

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person> { SerializerSettings = settings };
```

#### `WriteAsync` / `ReadAsync` — full round-trip

The samples of this README use this type:

```csharp
public class Person
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}
```

```csharp
using Forge.Next.Formatters.Newtonsoft;
using ErrorOr;

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
Person person = new Person { Name = "Ada", Age = 36 };

// Serialize to JSON
using MemoryStream json = new MemoryStream();
ErrorOr<Success> write = await formatter.WriteAsync(person, json);
if (write.IsError) throw new InvalidOperationException(write.FirstError.Description);

// Deserialize (rewind first!)
json.Position = 0;
ErrorOr<Person?> read = await formatter.ReadAsync(json);
Person restored = read.Value!;   // Name = "Ada", Age = 36
```

#### `ReadAsync(inputStream, outputStream)` — not implemented

```csharp
ErrorOr<Success> forbidden = await formatter.ReadAsync(new MemoryStream(), new MemoryStream());
// forbidden.IsError == true
// forbidden.FirstError.Type == ErrorType.Forbidden
// forbidden.FirstError.Description == "Method not implemented."
```

#### `WriteAsync` / `ReadAsync` — validation of `null` arguments

```csharp
using ErrorOr;

// null data -> Validation error, Description = "data"
ErrorOr<Success> nullData = await formatter.WriteAsync(null!, new MemoryStream());
// nullData.FirstError.Type == ErrorType.Validation, Description == "data"

// null output stream -> Validation error, Description = "outputStream"
ErrorOr<Success> nullOut = await formatter.WriteAsync(new Person(), null!);
// nullOut.FirstError.Type == ErrorType.Validation, Description == "outputStream"

// null input stream -> Validation error, Description = "inputStream" (since 3.2.0)
ErrorOr<Person?> nullIn = await formatter.ReadAsync(null!);
// nullIn.FirstError.Type == ErrorType.Validation, Description == "inputStream"
```

---

### `ServiceCollectionExtensions`

Registers the Newtonsoft.Json formatter with the Microsoft dependency-injection container. Two entry
points are provided that differ only in the registered lifetime. Both register the **open generic**
`INewtonsoftJsonFormatter<>` → `NewtonsoftJsonFormatter<>`, so you can resolve it for any `T`.

**Public members**

- `IServiceCollection AddForgeNewtonsoftJsonFormatterAsScoped(this IServiceCollection services)` —
  registers the formatter as **scoped** and returns the same collection.
- `IServiceCollection AddForgeNewtonsoftJsonFormatterAsSingleton(this IServiceCollection services)` —
  registers the formatter as a **singleton** and returns the same collection.

  | Service | Implementation | `…AsScoped` | `…AsSingleton` |
  |---------|----------------|-------------|----------------|
  | `INewtonsoftJsonFormatter<>` | `NewtonsoftJsonFormatter<>` | Scoped | Singleton |

**Example**

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Microsoft.Extensions.DependencyInjection;

ServiceCollection services = new ServiceCollection();
services.AddForgeNewtonsoftJsonFormatterAsScoped(); // or AddForgeNewtonsoftJsonFormatterAsSingleton()

using ServiceProvider provider = services.BuildServiceProvider();
using IServiceScope scope = provider.CreateScope();

INewtonsoftJsonFormatter<Person> json = scope.ServiceProvider.GetRequiredService<INewtonsoftJsonFormatter<Person>>();
// json is a NewtonsoftJsonFormatter<Person>
```

---

## Dependency injection

The `AddForgeNewtonsoftJsonFormatter…` methods are designed for ASP.NET Core / generic-host
applications. Register once at startup and inject `INewtonsoftJsonFormatter<T>` where you need it. Pick
`…AsSingleton` when the formatter's configuration is fixed for the whole application, or `…AsScoped`
when you configure per-scope state (for example a per-request `SerializerSettings`).

<!-- not compiled: it needs an ASP.NET Core application -->
```csharp
using Forge.Next.Formatters.Newtonsoft;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddForgeNewtonsoftJsonFormatterAsSingleton();
// It composes with the base package too:
// builder.Services.AddForgeFormattersAsScoped();

WebApplication app = builder.Build();
```

```csharp
using Forge.Next.Formatters.Newtonsoft;
using ErrorOr;

public sealed class DocumentStore
{
    private readonly INewtonsoftJsonFormatter<Document> _json;

    // The formatter is injected by the container.
    public DocumentStore(INewtonsoftJsonFormatter<Document> json) => _json = json;

    public async Task<byte[]> SerializeAsync(Document doc, CancellationToken ct)
    {
        using MemoryStream buffer = new MemoryStream();
        ErrorOr<Success> result = await _json.WriteAsync(doc, buffer, ct);
        if (result.IsError)
            throw new InvalidOperationException(result.FirstError.Description);

        return buffer.ToArray();
    }
}
```

> The formatter's default `SerializerSettings` enable `PreserveReferencesHandling.Objects`. If a
> singleton formatter is shared across the whole app and you mutate its `SerializerSettings` at
> runtime, that change is global. Prefer configuring the settings once at registration time, or use a
> scoped lifetime when you need per-scope configuration.

---

## Recipes

### Customize the serializer settings

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>
{
    SerializerSettings = new JsonSerializerSettings
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore,
        ContractResolver = new CamelCasePropertyNamesContractResolver()
    }
};

using MemoryStream buffer = new MemoryStream();
await formatter.WriteAsync(new Person { Name = "Ada", Age = 36 }, buffer);
// JSON is indented and uses camelCased property names ("name", "age").
```

### Round-trip circular object references

The default `PreserveReferencesHandling.Objects` lets object graphs with shared or circular references
serialize and deserialize correctly.

```csharp
public class Node
{
    public string Name { get; set; } = string.Empty;
    public Node? Next { get; set; }
}
```

```csharp
using Forge.Next.Formatters.Newtonsoft;
using ErrorOr;

Node a = new Node { Name = "A" };
Node b = new Node { Name = "B" };
a.Next = b;
b.Next = a;                      // circular reference

NewtonsoftJsonFormatter<Node> formatter = new NewtonsoftJsonFormatter<Node>(); // defaults preserve references

using MemoryStream buffer = new MemoryStream();
await formatter.WriteAsync(a, buffer);               // does not loop forever

buffer.Position = 0;
ErrorOr<Node?> read = await formatter.ReadAsync(buffer);
Node restored = read.Value!;
// restored.Next!.Next is the same instance as restored (cycle rebuilt via $ref)
```

### Use a custom `JsonConverter`

```csharp
using Forge.Next.Formatters.Newtonsoft;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

NewtonsoftJsonFormatter<Order> formatter = new NewtonsoftJsonFormatter<Order>();

// Serialize enums as strings, for example.
formatter.SerializerSettings.Converters.Add(new StringEnumConverter());

using MemoryStream buffer = new MemoryStream();
await formatter.WriteAsync(new Order { Status = OrderStatus.Shipped }, buffer);
// "Status":"Shipped" instead of "Status":2
```

### Compress JSON with GZip

Because `NewtonsoftJsonFormatter<T>` is an `IDataFormatter<T>`, the GZip-aware extension methods from
`Forge.Next.Formatters` (`DataFormatterExtensions.WriteAsync` / `ReadAsync`) work on it directly.

> On a stream, name `compress` / `decompress` in the call. `formatter.WriteAsync(person, buffer)` and
> `formatter.ReadAsync(buffer)` are the formatter's own methods (plain JSON, no compression): C# picks an
> instance method before an extension method. The `FileInfo` overloads exist only as extension methods.

```csharp
using Forge.Next.Formatters;            // DataFormatterExtensions
using Forge.Next.Formatters.Newtonsoft; // NewtonsoftJsonFormatter<T>
using ErrorOr;

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
Person person = new Person { Name = "Ada", Age = 36 };

// Serialize to JSON AND GZip-compress into a stream.
using MemoryStream buffer = new MemoryStream();
await formatter.WriteAsync(person, buffer, compress: true);    // extension method from the base package

// Read back: GZip-decompress AND deserialize.
buffer.Position = 0;
ErrorOr<Person?> read = await formatter.ReadAsync(buffer, decompress: true);
Person restored = read.Value!;
```

### Persist an object to a compressed file

```csharp
using Forge.Next.Formatters;            // DataFormatterExtensions
using Forge.Next.Formatters.Newtonsoft;
using ErrorOr;

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
FileInfo file = new FileInfo("people/ada.json.gz");
file.Directory!.Create();

Person person = new Person { Name = "Ada", Age = 36 };

// Serialize to JSON, GZip-compress, and write to the file in one call.
ErrorOr<Success> saved = await formatter.WriteAsync(person, file);   // compress: true (default)

// Load: decompress and deserialize in one call.
ErrorOr<Person?> loaded = await formatter.ReadAsync(file);           // decompress: true (default)
Person restored = loaded.Value!;
```

---

## Error handling reference

Every method returns an `ErrorOr<...>`; inspect it instead of catching exceptions. The one exception to
expect is your own cancellation, an `OperationCanceledException`.

```csharp
using Forge.Next.Formatters.Newtonsoft;
using ErrorOr;

NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();

// null data -> Validation error, Description = parameter name
ErrorOr<Success> nullData = await formatter.WriteAsync(null!, new MemoryStream());
// nullData.IsError == true
// nullData.FirstError.Type == ErrorType.Validation
// nullData.FirstError.Description == "data"

// Unimplemented stream-to-stream read -> Forbidden
ErrorOr<Success> forbidden = await formatter.ReadAsync(new MemoryStream(), new MemoryStream());
// forbidden.FirstError.Type == ErrorType.Forbidden
// forbidden.FirstError.Description == "Method not implemented."

// Malformed JSON -> Unexpected error (not an exception)
using MemoryStream garbage = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("this is not json"));
ErrorOr<Person?> corrupt = await formatter.ReadAsync(garbage);
// corrupt.IsError == true
// corrupt.FirstError.Type == ErrorType.Unexpected
// corrupt.FirstError.Metadata!["type"] names the exception (Newtonsoft.Json.JsonReaderException, …)

// Your own cancellation -> OperationCanceledException (not an error)
using CancellationTokenSource cts = new CancellationTokenSource();
cts.Cancel();
try
{
    await formatter.ReadAsync(new MemoryStream(), cts.Token);
}
catch (OperationCanceledException)
{
    // the read was cancelled by the caller
}
```

Handy `ErrorOr<T>` members:

- `IsError` — `true` when the operation failed.
- `Value` — the successful result (only valid when `IsError` is `false`).
- `FirstError` — the first `Error`; use `.Type`, `.Code`, `.Description`.
- `Errors` — the full list of `Error` values.
- `Match(...)` / `MatchFirst(...)` / `Switch(...)` — functional handling.

---

## Keywords

Forge Patterns and Practices, Forge.Next, C#, .NET, .NET 8, .NET 9, .NET 10, .NET 11, .NET Framework
4.8, NuGet package, ErrorOr, result pattern, result-based error handling, functional error handling,
C# JSON serialization library, Newtonsoft.Json, Json.NET, JSON serialization and deserialization,
strongly typed JSON, generic JSON formatter, IDataFormatter, NewtonsoftJsonFormatter,
System.Text.Json alternative, JsonSerializerSettings, custom JSON converters, JsonConverter,
contract resolver, object reference preservation, circular references, complex object graphs,
stream-based I/O, asynchronous stream I/O, cancellation token support, GZip compressed JSON, JSON
file persistence, Microsoft dependency injection, ASP.NET Core, legacy .NET applications.

---

## Support the Project

**Forge.Next.Formatters.Newtonsoft** is developed and maintained independently and provided free of charge.

If this library saves you development time, helps your business, or makes your daily work easier, please consider giving the repository a ⭐ on GitHub.

- ⭐ [Star the repository](https://github.com/JZO001/Forge.Next.Formatters.Newtonsoft/stargazers)
- 💬 Share your feedback and experiences
- 🐛 [Report bugs and suggest improvements](https://github.com/JZO001/Forge.Next.Formatters.Newtonsoft/issues)
- 📢 Recommend the library to other developers
- ☕ Consider sponsoring its continued development

Even a simple GitHub star is a meaningful way to say thank you.

**Open source is free to use, but it is not free to create and maintain.**

---

## License

Copyright © Zoltan Juhasz. Licensed under the [Apache License 2.0](LICENSE).
