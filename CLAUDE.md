# Project rules for Claude

## What this is

SensorsPayloadDecoder turns the raw LoRaWAN payload bytes of two sensors into objects: the
[Bosch parking lot sensor](https://www.bosch-connectivity.com/de/produkte/parking-lot-sensor/) and
the [Elsys ERS Eye](https://www.elsys.se/en/ers-eye/). The repository is a code example, it is
**not** published as a NuGet package: no `GeneratePackageOnBuild`, no push script, no installer.
Consumers copy the classes or reference the projects.

One solution `src/SensorsPayloadDecoder.sln` with exactly five projects, all `net10.0`:

- `src/SensorsPayloadDecoder.Shared/SensorsPayloadDecoder.Shared.csproj`: `ByteExtensions`
  (`IsBitSet`, `SetBit`, `UnsetBit`, `ToggleBit`, `ToBinaryString`) and `StringExtensions`
  (`HexToBytes`). Referenced by both decoders, references nothing itself.
- `src/SensorsPayloadDecoder.Bosch/SensorsPayloadDecoder.Bosch.csproj`: `BoschParkingSensorDecoder`
  with its `MessageResult`, `MessageType`, `ConfirmableStatus`, `DataRateConfiguration`,
  `ParkingSpaceStatus` and `ResetCause`.
- `src/SensorsPayloadDecoder.Elsys.ErsEye/SensorsPayloadDecoder.Elsys.ErsEye.csproj`:
  `ElsysHumidityPayloadDecoder` with its `MessageResult`, `Constants`, `Acceleration`, `Coordinate`,
  `IrTemperature` and `Sound`.
- `src/SensorsPayloadDecoder.Bosch.Tests/SensorsPayloadDecoder.Bosch.Tests.csproj`: MSTest, one test
  class per Bosch message type.
- `src/SensorsPayloadDecoder.Elsys.ErsEye.Tests/SensorsPayloadDecoder.Elsys.ErsEye.Tests.csproj`:
  MSTest, `BasicDecodingTests` over eight Elsys frames.

The two decoders do not know each other, the only thing they share is
`SensorsPayloadDecoder.Shared`. Each one brings its own `MessageResult` in its own namespace, the
name collision is intentional, do not merge the two types.

Every project has a `GlobalUsings.cs`, the two decoder projects have exactly one entry each
(`System.Globalization` in Shared, `SensorsPayloadDecoder.Shared` in Bosch) and
`SensorsPayloadDecoder.Elsys.ErsEye/GlobalUsings.cs` holds nothing but the pragma pair.

`doc/` holds vendor material that is not compiled: datasheets and certificates as PDF under
`doc/Bosch` and `doc/Elsys`, plus `doc/Elsys/Elsys-Decoder.js`. That JavaScript file is the
reference decoder published by Elsys and `ElsysHumidityPayloadDecoder` is a line by line port of it.
When the Elsys decoding is in question, that file is the source of truth, check against it before
changing anything.

Repository root: `README.md` (the only user documentation, with the usage sample), `Changelog.md`,
`License.txt` (MIT), `.gitignore` and `.gitattributes`. `src/.editorconfig` sits one level down.
There is no `Updating.md`, no `HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/SensorsPayloadDecoder.sln
```

```powershell
dotnet test src/SensorsPayloadDecoder.sln
```

- Single target framework `net10.0` in all five projects, no multi-targeting, no
  `RuntimeIdentifiers`. Nothing in the code is Windows specific.
- All build properties live directly in the five `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in all projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.9-1` for the first
  commit after tag `1.0.8`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/SensorsPayloadDecoder.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest in the two test projects, which follow the same package set as the sibling
  repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`, `MSTest.TestFramework`,
  `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 41 tests (33 Bosch, 8 Elsys),
  they need no network, no fixture file and no hardware. Never claim a test run happened without
  running it.
- There is no demo project and no application to start. The tests are the only way to verify a
  behaviour change, so a change to a decoder needs a test that would have failed before it.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions. The
  bodies are indented by four extra spaces after `///`, which is a ReSharper style, keep it.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). The decoders are static throughout, so
  the rule rarely has anything to bite on.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- Members inside a type are sorted alphabetically, `Constants` and the two `MessageResult` types
  follow that strictly. Insert a new member at its alphabetical place.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Both decoders are plain classes with nothing but static members.** `DecodePayload` is called as
  `BoschParkingSensorDecoder.DecodePayload(...)` and `ElsysHumidityPayloadDecoder.DecodePayload(...)`.
  The types are deliberately not `static class`, so `new ElsysHumidityPayloadDecoder()` still
  compiles, but the instance carries no state and calling through it is a compiler error.
- **Two types named `MessageResult`.** `SensorsPayloadDecoder.Bosch.MessageResult` and
  `SensorsPayloadDecoder.Elsys.ErsEye.MessageResult` have nothing in common except the name. Code
  that uses both decoders needs an alias.
- **`Array.Reverse` on big-endian machines.** Both `DecodePayload` methods reverse the payload when
  `BitConverter.IsLittleEndian` is `false`. On every mainstream platform that branch never runs, and
  it would be wrong if it did: it reverses the whole frame instead of the individual multi byte
  fields, and it mutates the array the caller passed in. Left as is because no machine here can
  exercise it.
- **Bare `Exception` for a wrong length.** A payload of the wrong size produces
  `throw new Exception("The uplink heartbeat message must contain exactly 1 byte.")`, an empty
  payload produces an `ArgumentNullException` even though it is not null. Both are part of the
  public behaviour and the tests assert on the exact message, so a "better" exception type is an API
  break, not a cleanup.
- **Heartbeat and parking status decode identically.** `DecodeUplinkHeartbeatMessage` and
  `DecodeUplinkParkingStatusMessage` are the same three lines, only the error message differs. The
  Bosch interface specification lists them as two messages, so they stay two methods.
- **The Elsys decoder aborts on the first unknown type byte.** `default: i = data.Count;` ends the
  loop and returns whatever was decoded so far, without any error. That is exactly what the vendor
  decoder does, see `doc/Elsys/Elsys-Decoder.js`.
- **`Constants.DebugType` (`0x3D`) is declared but not handled.** The vendor decoder does not handle
  it either, so a frame with a debug field stops being parsed at that byte.
- **`Constants.C02Type` is spelled with a zero**, `C02` instead of `CO2`, while the property on
  `MessageResult` is spelled `Co2`. Renaming the constant is an API break, it is left alone.
- **Grid eye data is skipped, not decoded.** `Constants.GridEyeType` only advances the index by 65
  bytes, the 65 temperature values are dropped. `MessageResult` has no property for them.
- **The Elsys decoder checks the frame length itself, the vendor decoder does not.** Every case in
  the switch calls `EnsureValueBytesAvailable` before it reads, so a truncated payload throws a
  message naming the type byte, its index and the real length. `doc/Elsys/Elsys-Decoder.js` needs no
  such check because a read behind a JavaScript array yields `undefined` and decodes to zero without
  a word. This is the one place where the port deliberately does not follow the vendor decoder, do
  not "restore" parity here.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/SensorsPayloadDecoder.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`confirmable`, `downlink`, `Elsys`, `Grideye`, `H_00E4mmer`, `uplink`). Leave it alone.
- **`.gitattributes` sets `* text=auto`** and every rule of the Visual Studio template below it is
  commented out. The PDFs under `doc/` are therefore only protected by git's binary heuristic, which
  works because they contain null bytes. A new binary file type needs its own explicit rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-17)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
