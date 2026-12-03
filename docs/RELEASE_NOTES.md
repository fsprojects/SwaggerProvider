#### 4.3.1 - December 3, 2026

- eng: update FSharp.TypeProviders.SDK for better design-time performance (#524)
- eng: update Fantomas to 8.1.3 (#523)
- ci: reschedule the repo-assist workflow

#### 4.3.0 - November 14, 2026

- eng: bump Paket from 10.3.1 to 11.0.1 (#510, #517)
- eng: upgrade Paket to 12.0.0 and refresh NuGet and GitHub dependency locks
- eng: update Fantomas to 8.1.1 (#511, #516, #519, #520)
- eng: bound FSharp.Core and selected server dependencies to preserve the .NET 10 build
- ci: update GitHub Actions dependencies: download-artifact 8.0.2, setup-node 7.1.0, upload-artifact 7.0.2 (#507, #508, #509)
- docs: update Vue and source-map-js dependencies (#505, #506)
- ci: update repo-assist automation, enable Copilot SDK, and refresh workflow locks

#### 4.2.1 - October 6, 2026

- fix: support OpenAPI parameters defined with JSON or plain-text `content`, with correct serialization and escaping for path and cookie values (#501, #502)
- fix: quote string elements when formatting arrays in `formatObject` (#481)
- perf: avoid intermediate array allocation when converting array parameters to strings (#488)
- eng: update Fantomas to 8.0.6 and refresh dependencies
- eng: coordinate runtime/design-time builds to avoid parallel restore races (#502)
- test: add coverage for content-based parameters, in-memory caching, content-type validation, and response-body fallback (#491, #493, #496, #502)

#### 4.2.0 - July 29, 2026

- fix: prevent duplicate `ProvidedTypeDefinition` for named component aliases (#478)
- fix: `formatObject` correctly handles `Option<T>` elements in arrays (#475)
- fix: `formatObject` correctly handles `Option<DateOnly>` and `Option<TimeOnly>` properties (#473)
- fix: encode `byte[]` as base64 instead of calling `ToString()` in `toParam` (#465)
- fix: correct string enum array serialization in `toQueryParams` (#462)
- improve: format `DateOnly`/`TimeOnly` properties with ISO 8601 in `formatObject` (#468)
- perf: replace `UriBuilder`+`ParseQueryString` with `StringBuilder` in query construction (#457)
- refactor: deduplicate `CallAsync` error branch (#460)
- eng: update TypeProviders SDK for thread-safety and performance (#480)
- eng: update global.json SDK baseline from 10.0.201 to 10.0.301 (#470)
- eng: bump GitHub Actions workflows (checkout 6→7.0.1, cache 5→6, setup-dotnet 5→6, setup-node 6→7)
- eng: bump postcss 8.5.10 → 8.5.23 in docs
- test: add missing coverage for `Option<byte[]>`, plain `Guid`, and leading-slash+fragment URLs (#464)
- test: add enum query-param tests (#462)
- test: add stream-array and HTTP-fallback tests (#460)
- test: add 9 query-construction tests (500→509) (#457)

#### 4.1.0 - May 28, 2026

- fix: skip empty `Cookie` header when no cookie parameters are present (#454)
- fix: revert TypeProviders SDK to avoid `InvalidProgramException` in generated property setters
- fix: avoid duplicate quotation variables in generated parameter coercion expressions (#452)
- fix: restore unchecked field access in generated property getters/setters (#452)
- perf: reduce allocations and reflection in generated operation code (#455)
- perf: avoid redundant `allOf` emptiness checks and `Array.IndexOf` in `CallAsync` (#445)
- perf: avoid `obj[]` allocation in `getPropertyNamesAndInfos` (#444)
- perf: add `float32`/`double`/`Guid` fast-paths in `toParam`; replace `String.Format` with interpolation (#443)
- perf: replace `formatObject` array allocation and join with `StringBuilder` (#440)
- refactor: extract `compileSingleRefOrNewObject` helper for single-`$ref` schema collapse (#452)
- refactor: extract `tryResolveSingle` helper in `DefinitionCompiler` (#441)
- refactor: replace remaining `sprintf` in `DefinitionCompiler` with string interpolation (#439)
- eng: update dependencies and GitHub Actions workflows
- eng: change repo-assist schedule from daily to weekly
- test: add OperationCompiler response-type tests for component `$ref`, arrays, async streams, and non-200 2xx responses (+8 tests) (#450, #453)
- test: add request/response/path-level parameter coverage for `text/plain`, octet-stream, and inherited path parameters (+9 tests) (#452)
- test: expand enum, inheritance, composite schema, HTTP method, and runtime helper coverage (+51 tests) (#442, #444, #446, #447, #449)

#### 4.0.0 - May 16, 2026

- improve: surface schema description as XmlDoc on generated object and enum types (#419)
- improve: add `<returns>` XmlDoc tag for operation response descriptions (#420)
- perf: `XmlDoc.escapeXml` fast-path (skip allocations when no XML chars present) (#429)
- perf: `UniqueNameGenerator` precompute lowercase key to avoid repeated allocations (#429)
- perf: string concatenation fast-paths in `combineUrl`/`createHttpRequest`/`formatObject` (#433)
- perf: skip `UriBuilder` allocation in `createHttpRequest` when there are no query params (#433)
- perf: add `string`/`int32`/`int64`/`bool` fast-paths in `toParam`; use `StringBuilder` in `buildXmlDoc` (#435)
- refactor: simplify `validateContentType` — split at `;` and compare base type (#430)
- refactor: replace `Regex.Replace` with `String.Replace` for path parameter substitution (#431)
- eng: relax `FSharp.Core` and `System.Text.Json` version pins to `>= 8` (#427)
- eng: bump `FSharp.Core` 10.1.203 → 10.1.300 and `System.Text.Json` 10.0.7 → 10.0.8 (#436)
- eng: bump `FSharp.Compiler.Service` 43.12.203 → 43.12.204 (#434)
- test: add direct unit tests for `XmlDoc` module (+32 tests) (#422)
- test: cover request body content types and `OperationCompiler` options (+18 tests) (#432)
- test: add `OperationCompiler` tests for multiple path params, PATCH, and auto-generated names (+7 tests) (#431)

#### 4.0.0-beta03 - May 1, 2026

- fix: handle `DateOnly` in `toParam` and `toQueryParams` for correct serialization (#393)
- fix: use `toParam` in `toFormUrlEncodedContent`/`toMultipartFormDataContent` for correct date/time serialization (#395)
- feat: add `TimeOnly` support — `format: time` maps to `System.TimeOnly` when `UseDateOnly=true` (#394)
- feat: generate CLI enum types for top-level named enum schemas (#409)
- improve: surface allowed enum values in generated XmlDoc for operation parameters (#398)
- perf: avoid `FSharpValue.GetUnionFields` in `toParam` via cached tag reader (#399)
- perf: eliminate redundant `GetType()` calls in `toParam` (#410)
- perf: cache `DateOnly`/`TimeOnly` type lookups in `DefinitionCompiler` (#412)
- perf: cache `HttpMethod` lookups in `createHttpRequest`; extract `XmlDoc.combineDescAndEnum` helper (#415)
- refactor: extract `fetchUrlContent` helper to eliminate HTTP fetch duplication (#406)
- eng: bump Microsoft.OpenApi and YamlReader 2.7.2 → 2.7.3 (#396)
- eng: add NuGet ecosystem to Dependabot to track dotnet global tools (#407)
- eng: update global.json SDK from 10.0.102 to 10.0.201 (#414)
- test: extend DateOnly/TimeOnly type-mapping coverage (+7 tests) (#397)
- ci: bump actions/checkout 4→6, actions/upload-pages-artifact 3→5

#### 4.0.0-beta02 - April 18, 2026

- fix: preserve declared properties when schema has both `properties` and `additionalProperties` (#383)
- refactor: `CallAsync` returns `HttpResponseMessage` internally for cleaner response handling (#385)
- eng: remove stale YamlDotNet dependency (removed with v2 parser in #377) (#386)
- test: extend OperationCompiler unit tests (+12 tests for asAsync mode, DELETE/PUT, header params) (#380)
- test: add coverage for cookie params, text/plain response, and default response (+6 tests) (#386)
- docs: update homepage README for v4.0 (remove SwaggerClientProvider references, update targets) (#379)
- docs: improve VitePress site — fix badges, flatten nav, dark theme, add features table (#382)
- ci: bump actions/configure-pages 5→6, deploy-pages 4→5, setup-node 4→6, upload-artifact 7.0.0→7.0.1

#### 4.0.0-beta01 - April 14, 2026

- BREAKING: remove SwaggerClientProvider and v2 compiler, simplify folder structure (#377)
- BREAKING: wrap optional scalar reference types in Option\<T\> (#122) (#357)
- feat: resolve oneOf/anyOf with single $ref to referenced type (#375)
- fix: publish portable PDB debug symbols to NuGet package (#361)
- perf: cache MethodInfo for asyncCast/taskCast to avoid repeated reflection (#374)
- perf: cache property name/metadata lookups in getPropertyValues (#373)
- perf: cache reflection lookups and avoid double seq materialisation (#378)
- docs: improve README with license badge, overview, quick start, and features table (#360)
- test: add DefinitionPath.Parse unit tests and PreferNullable coverage (#370)
- test: extend RuntimeHelpers unit-test coverage (#363)
- eng: add Dependabot for GitHub Actions + v3 OperationCompiler unit tests (#364)
- ci: bump actions/checkout, actions/cache, actions/setup-dotnet, actions/upload-artifact, actions/github-script, github/gh-aw-actions

#### 3.2.0 - April 6, 2026

- feat: add CancellationToken support to OpenApiClientProvider generated methods (closes #212) (#336)
- fix: map `format:date` to `DateOnly` on .NET 6+ targets (closes #240) (#321)
- fix: throw OpenApiException for undocumented HTTP error codes (#354)
- improve: enrich XML documentation for generated API methods (#349)
- improve: add allowed enum values to generated property XmlDoc comments (#353)
- perf: reduce DLL-emit time for large schemas (shared ToString helper + Dictionary lookup) (#356)
- perf: update FSharp.TypeProviders.SDK (O(n^2) to O(n) ILMethodDefs) (#355)
- test: add v3 array/map type-mapping tests and v2 schema compilation tests (#351)
- test: add $ref primitive-type alias tests for v3 DefinitionCompiler (closes #335) (#342)
- hk: update TP SDK and OpenApi reader

#### 3.1.0 - Mar 22, 2026

- feat: Add `IgnoreParseErrors` parameter to OpenApiClientProvider (#300)
- feat: Add `SchemaReaderErrors` property to OpenApiClientProvider (fixes #160) (#327)
- fix: include response body in OpenApiException message (closes #250) (#324)
- fix: unwrap F# `Option<T>` in \`toParam\` for header/path/cookie parameters (closes #140) (#322)
- fix: 2xx response handling in v2 and v3 OperationCompilers (#313)
- fix: `$0` in path parameter values treated as regex back-reference (#310)
- fix: Option types in form data not being unwrapped (issue #214) (#298)
- perf: avoid redundant cache invalidation timers in GetOrAdd (#318)
- perf: increase type provider cache timeout from 30s to 5 minutes (#329)
- hk: update FSharp.TypeProviders.SDK (enum custom attribute bug fix) (#330)
- test: add v3 DefinitionCompiler type-mapping unit tests (#331)
- test: add UniqueNameGenerator unit tests (#319)
- test: add unit tests for RuntimeHelpers module (#295)
- ci: add concurrency group to CI workflow to cancel redundant builds (#309)

#### 3.0.0 - Mar 1, 2026

- feat: Microsoft.OpenApi v2.x with OpenAPI v3.1 Support
- feat: Server-Side Request Forgery (SSRF) protection for IP V4 (#271) and V6 (#272)
- feat: handle text/plain payload types (#276)
- fix: removed dependency on Microsoft.OpenApi.Readers
- fix: error messages when `operationId` is not provided (minimal api) (#277)
- feat: include TP config information in cache key (#283)
- feat: add windows-latest ci (#282)
- feat: Handle allOf with single reference (#284)
- fix: nullable date deserialization for OpenAPI v3 schemas (#287)
- docs: the Serialization documentation to mention use of System.Text.Json rather than Newtonsoft.Json (#288)
- docs: Remove note about TaskBuilder.fs from the OpenApiClientProvider docs (#285)
- feat: Set the "Accept" request header to the specified type (#290)
- feat: Specify a Content-Type header on stream type requests when the payload type is known (#292)
- hk: dependencies update

#### 2.3.2 - Oct 11, 2025

- Added support for `text/*` media type (#270) by @spaasis

#### 2.3.1 - May 13, 2025

- Performance improvement: ProvidedTypes update to the most recent version (#267)

#### 2.3.0 - May 10, 2025

- Added .NET 8 runtime, updated Microsoft.OpenApi (#265)

#### 2.2.3 - Mar 11, 2025

- Update ProvidedTypes.fs to latest version of FSharp.TypeProvider.SDK (#262)

#### 2.2.2 - Jan 23, 2025

- Improvement of design-time error handling (#259)

#### 2.2.1 - Jan 16, 2025

- Added allOf properties to the schema definition (#256)
- Update TypeProvider SDK (#257)

#### 2.2.0 - Jan 6, 2025

- hk: build with .NET 9
- hk: Dependencies update

#### 2.1.3 - Sep 8, 2024

- hk: Dependencies update

#### 2.1.2 - Jun 3, 2024

- fix: Support DateTime/DateTimeOffset as required query parameter, using round-trip format (#244)
- hk: Dependencies update

#### 2.1.1 - Apr 8, 2024

- Minor dependency updates

#### 2.1.0 - Mar 14, 2024

- Build and test with .NET 8.0

#### 2.0.1 - Mar 12, 2024

- fix: update ProvidedTypes.fs (#235)
- FSharp.Data utilities update (#238)
- Updated custom serialization example to SwaggerProvider 2.0 (#239)

#### 2.0.0 - Nov 08, 2023

- F# 6 task{} instead of async{} under thee hood - [#200](https://github.com/fsprojects/SwaggerProvider/pull/200)
- BREAKING: `ProvidedApiClientBase.CallAsync` returns `task` instead of `async`
- BREAKING: `task` CE wrap all exceptions in `AggregateException` (with `OpenApiException` inside)
- Model enums as `string`, `int32` or `boolean` (Fixed [#186](https://github.com/fsprojects/SwaggerProvider/issues/186) )
- Add `Accept` header to all request (Fixed [#196](https://github.com/fsprojects/SwaggerProvider/issues/196))
- Supported requests with `octet-stream` body content [#203](https://github.com/fsprojects/SwaggerProvider/pull/203)
- Added missing properties to OpenApiException [#222](https://github.com/fsprojects/SwaggerProvider/pull/222)
- Changed raise to calling Reraise() extension method to preserve the call stack [#230](https://github.com/fsprojects/SwaggerProvider/pull/230)
- Microsoft.OpenApi (1.6.10)
- FSharp.SystemTextJson (1.2.42)
- Removed the `System.Net.Http` dependency (#221)
- fix: accept "default" as "ok response" fallback (#223)
- Minor performance tweaks (#233)

#### 1.0.2 - Jul 10, 2022

- SharpYaml 2.0.0
- Format code using Fantomas

#### 1.0.1 - Jun 25, 2022

- Dependencies update

#### 1.0.0 - Apr 17, 2022

- Target .NET 6
- Microsoft.OpenApi v1.3.1
- Migration to System.Text.Json [#176](https://github.com/fsprojects/SwaggerProvider/pull/176)
- Fix for 'FS3033: Payload is not supported' [#181](https://github.com/fsprojects/SwaggerProvider/issues/181)
- Drop `net46` support
- Dependencies update

#### 0.12.1 - Apr 9, 2022

- Correctly serialize Guid [] as query parameter [#192](https://github.com/fsprojects/SwaggerProvider/pull/192)

#### 0.12.0 - Dec 22, 2020

- OpenApiProvider: Dictionary support [#174](https://github.com/fsprojects/SwaggerProvider/pull/174)

#### 0.11.0 - Dec 13, 2020

- Relative path fix [#171](https://github.com/fsprojects/SwaggerProvider/pull/171)
- DateTime formatted as round-trip [#170](https://github.com/fsprojects/SwaggerProvider/pull/170)

#### 0.10.7 - July 15, 2020

- Avoid NullReferenceException on rare case that response is nothing. [#162](https://github.com/fsprojects/SwaggerProvider/pull/162)
- Dependencies update

#### 0.10.6 - June 8, 2020

- WebException handling [#161](https://github.com/fsprojects/SwaggerProvider/pull/161)

#### 0.10.5 - June 4, 2020

- Cache, yet one more fix... [#158](https://github.com/fsprojects/SwaggerProvider/pull/158)

#### 0.10.4 - May 31, 2020

- Cache fix part 2 [#155](https://github.com/fsprojects/SwaggerProvider/pull/155)

#### 0.10.3 - May 30, 2020

- Fixed caching [#153](https://github.com/fsprojects/SwaggerProvider/pull/153)
- Dependencies update [#154](https://github.com/fsprojects/SwaggerProvider/pull/154)

#### 0.10.2 - April 5, 2020

- Caching update [#144](https://github.com/fsprojects/SwaggerProvider/pull/144)
- Better autocomplete in IDEs

#### 0.10.1 - April 5, 2020

- Dependencies update [#143](https://github.com/fsprojects/SwaggerProvider/pull/143)

#### 0.10.0 - December 8, 2019

- OpenApiClientProvider
- .NET Core 3.1 support

#### 0.10.0-beta13 - December 8, 2019

- UUID/Guid support [#138](https://github.com/fsprojects/SwaggerProvider/issues/138)

#### 0.10.0-beta12 - November 19, 2019

- Fixed null reference for schemas without Components definitions

#### 0.10.0-beta11 - November 10, 2019

- Delete method incorrectly cased [#120](https://github.com/fsprojects/SwaggerProvider/issues/120)
- File handling - upload/download files as `IO.Stream` [#131](https://github.com/fsprojects/SwaggerProvider/pull/131)
- DateTimeOffset as a default `date-time` type [#133](https://github.com/fsprojects/SwaggerProvider/pull/133)
- Custom OpenApiException instead of HttpRequestException [134](https://github.com/fsprojects/SwaggerProvider/pull/134)

#### 0.10.0-beta10 - November 6, 2019

- Support REST convention with pluralized entities in mode with IgnoreOperationId=true [#121](https://github.com/fsprojects/SwaggerProvider/pull/121)
- Fixed null refs in optional headers [#123](https://github.com/fsprojects/SwaggerProvider/pull/123)

#### 0.10.0-beta09 - November 5, 2019

- TP parameter names are unified [#129](https://github.com/fsprojects/SwaggerProvider/pull/129)

#### 0.10.0-beta08 - November 3, 2019

- Migration to new Type Provider SDK [#88](https://github.com/fsprojects/SwaggerProvider/pull/88) [#125](https://github.com/fsprojects/SwaggerProvider/pull/125)
- SwaggerParser moved to runtime assembly (and exposed as API to library users) - [#90](https://github.com/fsprojects/SwaggerProvider/pull/90)
- Added runtime dependency on YamlDotNet
- Removed dependency on FSharp.Data/JsonValue (replaced by JSON.NET)
- Added full-init constructor for provided types [#91](https://github.com/fsprojects/SwaggerProvider/pull/91)
- Option/Nullable types for not required properties [#93](https://github.com/fsprojects/SwaggerProvider/pull/93)
- `Http.fs` is moved to `SwaggerProvider.Runtime.dll` and `nicePascalName` applied to provided types, because FSI cannot load types with special characters in name (like `[` and `]`) - fix for [#94](https://github.com/fsprojects/SwaggerProvider/issues/94)
- Provide namespaces as nested types [#96](https://github.com/fsprojects/SwaggerProvider/issues/96)
- Added ability to generate multiple clients (one per controller) This feature is turned off by default and is controlled by `IgnoreControllerPrefix` parameter [#45](https://github.com/fsprojects/SwaggerProvider/issues/45#issuecomment-240554229)
- Supported parsing of schemas with inheritance in types defined inside operation parameters
- Added Async & Task-based calls for the Operations [#21](https://github.com/fsprojects/SwaggerProvider/issues/21)
- Do not reference design-time assembly when install from nuget [#104](https://github.com/fsprojects/SwaggerProvider/pull/104)
- Migration to `HttpClient`-based communication [#105](https://github.com/fsprojects/SwaggerProvider/pull/105) [#100](https://github.com/fsprojects/SwaggerProvider/issues/100)
- Fixed null reference in query params [#126](https://github.com/fsprojects/SwaggerProvider/issues/126)
- OpenApiClientProvider [#117](https://github.com/fsprojects/SwaggerProvider/pull/117)

#### 0.8.2 - January 19, 2017

- Fix probing locations [#97](https://github.com/fsprojects/SwaggerProvider/pull/97)

#### 0.8.1 - August 21, 2017

- Removed caching and dependency on FSharp.Configuration context [#84](https://github.com/fsprojects/SwaggerProvider/issues/84)

#### 0.8.0 - August 8, 2017

- Better support for optional parameters [#82](https://github.com/fsprojects/SwaggerProvider/issues/82)

#### 0.7.1 - June 1, 2017

- Newtonsoft.Json v10.0.2

#### 0.7.0 - May 26, 2017

- Supported Mono 5.0.1.1

#### 0.6.1 - April 15, 2017

- `ToString` is overridden for each generated type [#52](https://github.com/fsprojects/SwaggerProvider/issues/52)
- Removed reference from `Swagger.Runtime.dll` to `YamlDotNet.dll`

#### 0.6.0 - April 13, 2017

- Supported `allOf` composition with `properties` definition in the same SchemaObject - <https://github.com/fsprojects/SwaggerProvider/issues/72>
- Supported wrappers around primitive types - <https://github.com/APIs-guru/openapi-directory/issues/98>
- No runtime dependency on YamlDotNet
- NuGet dependency on FSharp.Core

#### 0.5.7 - March 12, 2017

- Improved URL construction [#66](https://github.com/fsprojects/SwaggerProvider/pull/66)

#### 0.5.6 - August 31, 2016

- Added NTLM auth for schema request [#50](https://github.com/fsprojects/SwaggerProvider/issues/50)

#### 0.5.5 - August 20, 2016

- Allow to configure protocol together with host name [#41](https://github.com/fsprojects/SwaggerProvider/issues/41)

#### 0.5.4 - August 19, 2016

- FIXED: SwaggerProvider and byte array [#46](https://github.com/fsprojects/SwaggerProvider/issues/46)

#### 0.5.3 - July 10, 2016

- Supported Newtonsoft.Json v9.0.1
- FIXED: props and fields name collision during quotes compilation [#38](https://github.com/fsprojects/SwaggerProvider/pull/38)

#### 0.5.2 - June 23, 2016

- FIXED: 201 status codes should be used as a return type for operations [#34](https://github.com/fsprojects/SwaggerProvider/issues/34)

#### 0.5.1 - April 30, 2016

- FIXED: Collisions in provided type names [#27](https://github.com/fsprojects/SwaggerProvider/issues/27)

#### 0.5.0 - April 19, 2016

- BREAKING CHANGE: Instance methods for provided operations with configurable `Host`, `Headers` and `modifiable web requests`
- Configurable operation name (`IgnoreOperationId` parameter)
- Support of unordered type definitions in schema (for Azure APIs)
- Allow for custom headers per-request [#22](https://github.com/fsprojects/SwaggerProvider/issues/22)
- Migration to `FsUnitTyped` + better testing

#### 0.4.0 - April 10, 2016

- Added support of anonymous types generations - <https://github.com/fsprojects/SwaggerProvider/pull/24>
- Added support of recursively dependent type definitions
- Added support of `$refs` in DefinitionProperty - <https://github.com/fsprojects/SwaggerProvider/issues/23>
- Added support of operations without `operationId`
- Better XML docs

#### 0.3.6 - April 2 2016

- Updated JSON.NET version up to v8.0.3
- Added support of model composition in path's response schema
- Added support of composite types like ("type": [ "string", "null" ])

#### 0.3.5 - February 25 2016

- Added ability to override Host property at runtime - <https://github.com/fsprojects/SwaggerProvider/issues/15>

#### 0.3.4 - January 20 2016

- Fixed generation of obsolete provided methods - <https://github.com/fsprojects/FSharp.TypeProviders.StarterPack/issues/70>

#### 0.3.3 - January 18 2016

- Fixed code generation for PetStore schema (Removed deprecated attributes from methods)
- Updated JSON.NET version up to v8.0.2

#### 0.3.2 - December 23 2015

- Migration to .NET 4.5

#### 0.3.1 - December 23 2015

- Fixed docs and bug in `SwaggerProvider.fsx`

#### 0.3.0 - December 22 2015

- Added support of schemes in YAML format

#### 0.2.0 - December 13 2015

- `AssemblyResolve` handler that resolve location of 3rd party dependencies
- Added dependencies on `Newtonsoft.Json` NuGet package

#### 0.1.3-beta - December 7 2015

- Bug fixes

#### 0.1.2-beta - November 22 2015

- Fixed bug in the query builder for POST and PUT requests
- Added tests for PUT & DELETE requests

#### 0.1.1-beta - November 19 2015

- Supported serialization of basic data types for passing in query
- Fixed bugs in query builder logic
- Added support of nice names for provided parameters
- Added support of JSON serialization for properties with nice names
- Auto Content-Type:application/json header to POST queries when it is supported
- Fixed bug in float compilation
- Added communication tests for data transferring to the server

#### 0.1.0-beta - November 17 2015

- Improved speed: Added caching for generated types
- Improved support of Swashbuckle generated schemas
- Fixed bug in compilation to IL
- Fixed bug in POST calls (Content-Length is set to 0)
- Fixed bug in definition type names beatification
- Fixed type coerce bug in provided methods
- Fixed NuGet package
- Added Swashbuckle.OWIN.API Server with REST API and communication/deserialization tests

#### 0.0.5-alpha - November 16 2015

- Added support of object composition

#### 0.0.4-alpha - November 13 2015

- Added support of Dictionaries
- Added tests for all samples from Swagger specification

#### 0.0.3-alpha - November 12 2015

- Implemented new Swagger JSON schema parser
- Added tests for parsing 200+ real-world Swagger schemas

#### 0.0.2-alpha - November 03 2015 (Delegate)

- Added instantiation of Swagger Definitions
- Added invocation of Swagger Operations
- Added global HTTP header option to the Swagger Provider constructor

#### 0.0.1-alpha - April 20 2015 (Sergey Tihon)

- Added Swagger Definition and Operations compilation
- Initial release
