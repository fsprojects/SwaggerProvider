namespace SwaggerProvider.Tests.RuntimeHelpersTests

open System
open System.IO
open System.Net
open System.Net.Http
open System.Text.Json
open System.Text.Json.Serialization
open System.Threading
open System.Threading.Tasks
open Xunit
open FsUnitTyped
open Swagger.Internal.RuntimeHelpers

/// Unit tests for RuntimeHelpers — the runtime parameter serialization and HTTP utilities.
/// These functions are used by every generated API client but previously had no dedicated tests.
module ToParamTests =

    [<Fact>]
    let ``toParam formats DateTime as ISO 8601 round-trip``() =
        let dt = DateTime(2024, 6, 15, 10, 30, 0, DateTimeKind.Utc)
        let result = toParam(box dt)
        result |> shouldEqual(dt.ToString("O"))

    [<Fact>]
    let ``toParam formats DateTimeOffset as ISO 8601 round-trip``() =
        let dto = DateTimeOffset(2024, 6, 15, 10, 30, 0, TimeSpan.FromHours(2.0))
        let result = toParam(box dto)
        result |> shouldEqual(dto.ToString("O"))

    [<Fact>]
    let ``toParam returns null for null input``() =
        let result = toParam null
        result |> shouldEqual null

    [<Fact>]
    let ``toParam uses ToString for integers``() =
        let result = toParam(box 42)
        result |> shouldEqual "42"

    [<Fact>]
    let ``toParam uses ToString for int64``() =
        let result = toParam(box 9876543210L)
        result |> shouldEqual "9876543210"

    [<Fact>]
    let ``toParam uses ToString for bool true``() =
        let result = toParam(box true)
        result |> shouldEqual "True"

    [<Fact>]
    let ``toParam uses ToString for bool false``() =
        let result = toParam(box false)
        result |> shouldEqual "False"

    [<Fact>]
    let ``toParam uses ToString for float32``() =
        let result = toParam(box 3.14f)
        result |> shouldContainText "3.14"

    [<Fact>]
    let ``toParam uses ToString for double``() =
        let result = toParam(box 2.718281828)
        result |> shouldContainText "2.718"

    let private underCulture (name: string) (action: unit -> unit) =
        let original = Globalization.CultureInfo.CurrentCulture

        try
            Globalization.CultureInfo.CurrentCulture <- Globalization.CultureInfo(name)
            action()
        finally
            Globalization.CultureInfo.CurrentCulture <- original

    [<Fact>]
    let ``toParam formats numbers independently of the current culture``() =
        underCulture "de-DE" (fun () ->
            toParam(box 1.5f) |> shouldEqual "1.5"
            toParam(box 2.5) |> shouldEqual "2.5"
            toParam(box 3.5M) |> shouldEqual "3.5"
            toParam(box(Some 4.5)) |> shouldEqual "4.5")

    [<Fact>]
    let ``toQueryParams formats number arrays independently of the current culture``() =
        underCulture "de-DE" (fun () ->
            let client = Unchecked.defaultof<Swagger.ProvidedApiClientBase>

            toQueryParams "f" (box [| 1.5f |]) client
            |> shouldEqual [ "f", "1.5" ]

            toQueryParams "d" (box [| 2.5 |]) client |> shouldEqual [ "d", "2.5" ]

            toQueryParams "o" (box [| Some 3.5; None |]) client
            |> shouldEqual [ "o", "3.5" ])

    [<Fact>]
    let ``toParam uses ToString for strings``() =
        let result = toParam(box "hello world")
        result |> shouldEqual "hello world"

    [<Fact>]
    let ``toParam uses ToString for Guid``() =
        let g = Guid("d3b07384-d9a2-4e3f-9a4b-1234567890ab")
        let result = toParam(box g)
        result |> shouldEqual(g.ToString())

    [<Fact>]
    let ``toParam unwraps Some(Guid) — fixes issue #140``() =
        let g = Guid("d3b07384-d9a2-4e3f-9a4b-1234567890ab")
        let result = toParam(box(Some g))
        result |> shouldEqual(g.ToString())

    [<Fact>]
    let ``toParam returns null for None(Guid) — fixes issue #140``() =
        let result = toParam(box(None: Guid option))
        result |> shouldEqual null

    [<Fact>]
    let ``toParam unwraps Some(string)``() =
        let result = toParam(box(Some "token-value"))
        result |> shouldEqual "token-value"

    [<Fact>]
    let ``toParam returns null for None(string)``() =
        let result = toParam(box(None: string option))
        result |> shouldEqual null

    [<Fact>]
    let ``toParam unwraps Some(DateTimeOffset) and formats as ISO 8601``() =
        let dto = DateTimeOffset(2024, 1, 15, 12, 0, 0, TimeSpan.Zero)
        let result = toParam(box(Some dto))
        result |> shouldEqual(dto.ToString("O"))

    [<Fact>]
    let ``toParam formats DateOnly as ISO 8601``() =
        let d = DateOnly(2025, 7, 4)
        let result = toParam(box d)
        result |> shouldEqual "2025-07-04"

    [<Fact>]
    let ``toParam unwraps Some(DateOnly) and formats as ISO 8601``() =
        let d = DateOnly(2025, 1, 31)
        let result = toParam(box(Some d))
        result |> shouldEqual "2025-01-31"

    [<Fact>]
    let ``toParam returns null for None(DateOnly)``() =
        let result = toParam(box(None: DateOnly option))
        result |> shouldEqual null

    [<Fact>]
    let ``toParam formats TimeOnly as HH:mm:ss.FFFFFFF``() =
        let t = TimeOnly(14, 30, 0)
        let result = toParam(box t)
        result |> shouldEqual "14:30:00"

    [<Fact>]
    let ``toParam formats TimeOnly with sub-second precision``() =
        let t = TimeOnly(9, 5, 3, 123)
        let result = toParam(box t)
        // "HH:mm:ss.FFFFFFF" — trailing zeros stripped by F specifier
        result |> shouldEqual "09:05:03.123"

    [<Fact>]
    let ``toParam unwraps Some(TimeOnly) and formats correctly``() =
        let t = TimeOnly(8, 0, 0)
        let result = toParam(box(Some t))
        result |> shouldEqual "08:00:00"

    [<Fact>]
    let ``toParam returns null for None(TimeOnly)``() =
        let result = toParam(box(None: TimeOnly option))
        result |> shouldEqual null

    [<Fact>]
    let ``toParam joins string array with commas``() =
        toParam(box [| "a"; "b" |]) |> shouldEqual "a,b"

    [<Fact>]
    let ``toParam formats each array element``() =
        toParam(box [| 1.5; 2.0 |]) |> shouldEqual "1.5,2"

        toParam(box [| DateTimeOffset(2025, 1, 2, 3, 4, 5, TimeSpan.Zero) |])
        |> shouldEqual "2025-01-02T03:04:05.0000000+00:00"

    [<Fact>]
    let ``toParam skips None array elements``() =
        toParam(box [| Some 1; None; Some 3 |]) |> shouldEqual "1,3"

    [<Fact>]
    let ``toPathParam escapes each array element before joining``() =
        let values = [| Some "a?b,c"; None; Some "x/y #é%"; Some "" |]

        toPathParam(box values)
        |> shouldEqual "a%3Fb%2Cc,x%2Fy%20%23%C3%A9%25,"

        toPathParam(box(Some values))
        |> shouldEqual "a%3Fb%2Cc,x%2Fy%20%23%C3%A9%25,"

        toParam(box values) |> shouldEqual "a?b,c,x/y #é%,"

    [<Fact>]
    let ``toPathParam preserves scalar and byte array formatting``() =
        toPathParam(box "a?b") |> shouldEqual "a?b"
        toPathParam(box [| 255uy |]) |> shouldEqual "/w=="
        toPathParam(box(Some [| 255uy |])) |> shouldEqual "/w=="
        toPathParam(box(None: string[] option)) |> shouldEqual null
        toPathParam(box([||]: string[])) |> shouldEqual ""

    [<Fact>]
    let ``toParam encodes byte array as base64 (OpenAPI 'byte' format)``() =
        // Without the byte[] arm, obj.ToString() would yield "System.Byte[]".
        // The correct encoding for the OpenAPI "byte" format is standard base64.
        let bytes = [| 1uy; 2uy; 3uy |]
        let result = toParam(box bytes)
        result |> shouldEqual(Convert.ToBase64String bytes)

    [<Fact>]
    let ``toParam encodes empty byte array as empty base64 string``() =
        let result = toParam(box([||]: byte[]))
        result |> shouldEqual ""

    [<Fact>]
    let ``toParam unwraps Some(byte array) and encodes as base64``() =
        // Option<byte[]> Some is unwrapped by the generic option arm, then toParam
        // is called recursively on the inner byte[] value.
        let bytes = [| 72uy; 101uy; 108uy; 108uy; 111uy |] // "Hello" in ASCII
        let result = toParam(box(Some bytes))
        result |> shouldEqual(Convert.ToBase64String bytes)

    [<Fact>]
    let ``toParam returns null for None(byte array)``() =
        let result = toParam(box(None: byte[] option))
        result |> shouldEqual null


// ── CLI enum serialization via toParam ──────────────────────────────────────────────────────
// toParam must serialize string enums to their original OpenAPI wire values and integer
// enums to their underlying integer representation.
module EnumToParamTests =
    // String enum with the new JsonStringEnumMemberName attribute (STJ 9+).
    // This is what the type provider now emits for sanitised member names.
    [<JsonConverter(typeof<JsonStringEnumConverter>)>]
    type StringStatus =
        | [<JsonStringEnumMemberName("active")>] Active = 0
        | [<JsonStringEnumMemberName("inactive")>] Inactive = 1
        | [<JsonStringEnumMemberName("in-progress")>] InProgress = 2

    // Backward-compat: string enum using the legacy [JsonPropertyName] attribute.
    // buildEnumSerializer must still work for enums generated by older type-provider builds.
    [<JsonConverter(typeof<JsonStringEnumConverter>)>]
    type LegacyStringStatus =
        | [<JsonPropertyName("active")>] Active = 0
        | [<JsonPropertyName("inactive")>] Inactive = 1
        | [<JsonPropertyName("in-progress")>] InProgress = 2

    // Integer enum: no JSON attributes, serializes as the underlying integer.
    type IntStatus =
        | Pending = 1
        | Running = 2
        | Done = 3

    [<Fact>]
    let ``toParam serializes string enum to its wire value (exact case)``() =
        let result = toParam(box StringStatus.Active)
        result |> shouldEqual "active"

    [<Fact>]
    let ``toParam serializes string enum with hyphenated wire value``() =
        let result = toParam(box StringStatus.InProgress)
        result |> shouldEqual "in-progress"

    [<Fact>]
    let ``toParam serializes string enum inactive value``() =
        let result = toParam(box StringStatus.Inactive)
        result |> shouldEqual "inactive"

    [<Fact>]
    let ``toParam serializes integer enum to its underlying integer value``() =
        let result = toParam(box IntStatus.Pending)
        result |> shouldEqual "1"

    [<Fact>]
    let ``toParam serializes integer enum Running to 2``() =
        let result = toParam(box IntStatus.Running)
        result |> shouldEqual "2"

    [<Fact>]
    let ``toParam unwraps Some(string enum) and returns wire value``() =
        let result = toParam(box(Some StringStatus.Active))
        result |> shouldEqual "active"

    [<Fact>]
    let ``toParam returns null for None(string enum)``() =
        let result = toParam(box(None: StringStatus option))
        result |> shouldEqual null

    [<Fact>]
    let ``toParam unwraps Some(integer enum) and returns integer string``() =
        let result = toParam(box(Some IntStatus.Done))
        result |> shouldEqual "3"

    // Backward-compat tests: enums generated by older type-provider builds carry
    // [JsonPropertyName] instead of [JsonStringEnumMemberName]; they must still work.
    [<Fact>]
    let ``toParam serializes legacy JsonPropertyName string enum (backward compat)``() =
        let result = toParam(box LegacyStringStatus.InProgress)
        result |> shouldEqual "in-progress"

    [<Fact>]
    let ``toParam serializes legacy JsonPropertyName inactive (backward compat)``() =
        let result = toParam(box LegacyStringStatus.Inactive)
        result |> shouldEqual "inactive"


module ToJsonParamTests =

    let private stubClient =
        { new Swagger.ProvidedApiClientBase(null, JsonSerializerOptions()) with
            override _.Serialize(v) =
                JsonSerializer.Serialize v

            override _.Deserialize(s, t) =
                JsonSerializer.Deserialize(s, t)
        }

    [<Fact>]
    let ``toJsonParam serializes object values with the client serializer``() =
        let result =
            toJsonParam
                (box
                    {|
                        stageLocation = "stage-a"
                        fileSize = 42L
                    |})
                stubClient
                false

        result |> shouldContainText "\"stageLocation\":\"stage-a\""
        result |> shouldContainText "\"fileSize\":42"

    [<Fact>]
    let ``toJsonParam returns null for Option None``() =
        let result = toJsonParam (box(None: string option)) stubClient false
        result |> shouldEqual null

    [<Theory>]
    [<InlineData(false)>]
    [<InlineData(true)>]
    let ``JSON null is sent for required parameters and omitted for missing optional parameters``(required: bool) =
        let value = toJsonParam null stubClient required
        let escaped = toEscapedJsonParam null stubClient required
        let expected = if required then "null" else null
        value |> shouldEqual expected
        escaped |> shouldEqual expected

        use request =
            createHttpRequest "GET" "/scan" (toJsonQueryParam "value" null stubClient required)

        fillHeadersAndCookies request [ "X-Value", value ] [ "session", escaped ]

        request.RequestUri.OriginalString
        |> shouldEqual(if required then "scan?value=null" else "scan")

        request.Headers.Contains "X-Value" |> shouldEqual required
        request.Headers.Contains "Cookie" |> shouldEqual required

        if required then
            request.Headers.GetValues "X-Value"
            |> Seq.toList
            |> shouldEqual [ "null" ]

            request.Headers.GetValues "Cookie"
            |> Seq.toList
            |> shouldEqual [ "session=null" ]

    [<Fact>]
    let ``toJsonQueryParam preserves explicitly present optional null``() =
        toJsonQueryParam "value" (box(Some(null: string))) stubClient false
        |> shouldEqual [ "value", "null" ]

    [<Fact>]
    let ``toJsonParam unwraps Some before serialization``() =
        toJsonParam (box(Some "hello")) stubClient false
        |> shouldEqual "\"hello\""

    [<Fact>]
    let ``toEscapedJsonParam encodes JSON strings``() =
        toEscapedJsonParam (box "a/b?c;d") stubClient true
        |> shouldEqual "%22a%2Fb%3Fc%3Bd%22"

    [<Fact>]
    let ``toJsonQueryParam keeps content-typed values as a single serialized pair``() =
        let result =
            toJsonQueryParam
                "properties"
                (box
                    {|
                        stageLocation = "stage-a"
                        fileSize = 42L
                    |})
                stubClient
                false

        result |> shouldHaveLength 1
        fst result[0] |> shouldEqual "properties"
        snd result[0] |> shouldContainText "\"stageLocation\":\"stage-a\""
        snd result[0] |> shouldContainText "\"fileSize\":42"

module ToQueryParamsTests =

    let private stubClient =
        { new Swagger.ProvidedApiClientBase(null, JsonSerializerOptions()) with
            override _.Serialize(v) =
                JsonSerializer.Serialize v

            override _.Deserialize(s, t) =
                JsonSerializer.Deserialize(s, t)
        }

    [<Fact>]
    let ``toQueryParams handles string array``() =
        let result = toQueryParams "tag" (box [| "alpha"; "beta"; "gamma" |]) stubClient

        result
        |> shouldEqual [ ("tag", "alpha"); ("tag", "beta"); ("tag", "gamma") ]

    [<Fact>]
    let ``toQueryParams handles int32 array``() =
        let result = toQueryParams "id" (box [| 1; 2; 3 |]) stubClient
        result |> shouldEqual [ ("id", "1"); ("id", "2"); ("id", "3") ]

    [<Fact>]
    let ``toQueryParams handles int64 array``() =
        let result = toQueryParams "id" (box [| 1L; 2L; 3L |]) stubClient
        result |> shouldEqual [ ("id", "1"); ("id", "2"); ("id", "3") ]

    [<Fact>]
    let ``toQueryParams handles bool array``() =
        let result = toQueryParams "flag" (box [| true; false |]) stubClient
        result |> shouldEqual [ ("flag", "True"); ("flag", "False") ]

    [<Fact>]
    let ``toQueryParams formats DateTime array as ISO 8601``() =
        let dt = DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc)
        let result = toQueryParams "d" (box [| dt |]) stubClient
        result |> shouldHaveLength 1
        fst result[0] |> shouldEqual "d"
        snd result[0] |> shouldEqual(dt.ToString("O"))

    [<Fact>]
    let ``toQueryParams formats DateTimeOffset array as ISO 8601``() =
        let dto = DateTimeOffset(2024, 1, 15, 12, 0, 0, TimeSpan.Zero)
        let result = toQueryParams "d" (box [| dto |]) stubClient
        result |> shouldHaveLength 1
        snd result[0] |> shouldEqual(dto.ToString("O"))

    [<Fact>]
    let ``toQueryParams handles Option<string> Some``() =
        let result = toQueryParams "q" (box(Some "hello")) stubClient
        result |> shouldEqual [ ("q", "hello") ]

    [<Fact>]
    let ``toQueryParams handles Option<string> None``() =
        let result = toQueryParams "q" (box(Option<string>.None)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<int32> Some``() =
        let result = toQueryParams "n" (box(Some 99)) stubClient
        result |> shouldEqual [ ("n", "99") ]

    [<Fact>]
    let ``toQueryParams handles Option<int32> None``() =
        let result = toQueryParams "n" (box(Option<int>.None)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<DateTime> Some as ISO 8601``() =
        let dt = DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc)
        let result = toQueryParams "d" (box(Some dt)) stubClient
        result |> shouldHaveLength 1
        snd result[0] |> shouldEqual(dt.ToString("O"))

    [<Fact>]
    let ``toQueryParams handles Option<DateTime> None``() =
        let result = toQueryParams "d" (box(Option<DateTime>.None)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<Guid> Some``() =
        let g = Guid.NewGuid()
        let result = toQueryParams "id" (box(Some g)) stubClient
        result |> shouldEqual [ ("id", g.ToString()) ]

    [<Fact>]
    let ``toQueryParams handles plain DateTime as ISO 8601``() =
        let dt = DateTime(2024, 6, 1, 8, 0, 0, DateTimeKind.Utc)
        let result = toQueryParams "dt" (box dt) stubClient
        result |> shouldHaveLength 1
        snd result[0] |> shouldEqual(dt.ToString("O"))

    [<Fact>]
    let ``toQueryParams handles plain DateTimeOffset as ISO 8601``() =
        let dto = DateTimeOffset(2024, 6, 1, 8, 0, 0, TimeSpan.FromHours(-5.0))
        let result = toQueryParams "dto" (box dto) stubClient
        result |> shouldHaveLength 1
        snd result[0] |> shouldEqual(dto.ToString("O"))

    [<Fact>]
    let ``toQueryParams handles plain string``() =
        let result = toQueryParams "q" (box "search term") stubClient
        result |> shouldEqual [ ("q", "search term") ]

    [<Fact>]
    let ``toQueryParams returns empty list for null input (treated as Option None)``() =
        // In F#, None for any option type is compiled as null at the .NET level,
        // so a null obj is treated as Option None and returns an empty list.
        let result = toQueryParams "q" null stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams skips None items in Option array``() =
        let values: Option<int>[] = [| Some 1; None; Some 3 |]
        let result = toQueryParams "n" (box values) stubClient
        result |> shouldEqual [ ("n", "1"); ("n", "3") ]

    [<Fact>]
    let ``toQueryParams handles Guid array``() =
        let g1 = Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")
        let g2 = Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")
        let result = toQueryParams "id" (box [| g1; g2 |]) stubClient
        result |> shouldEqual [ ("id", g1.ToString()); ("id", g2.ToString()) ]

    [<Fact>]
    let ``toQueryParams skips None items in Option<Guid> array``() =
        let g = Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")
        let values: Option<Guid>[] = [| Some g; None |]
        let result = toQueryParams "id" (box values) stubClient
        result |> shouldEqual [ ("id", g.ToString()) ]

    [<Fact>]
    let ``toQueryParams handles float32 array``() =
        let result = toQueryParams "v" (box [| 1.5f; 2.5f |]) stubClient
        result |> shouldEqual [ ("v", "1.5"); ("v", "2.5") ]

    [<Fact>]
    let ``toQueryParams handles double array``() =
        let result = toQueryParams "v" (box [| 1.5; 2.5 |]) stubClient
        result |> shouldEqual [ ("v", "1.5"); ("v", "2.5") ]

    [<Fact>]
    let ``toQueryParams handles byte array as base64``() =
        // byte[] is serialized via client.Serialize (JSON base64) with surrounding quotes trimmed
        let bytes = [| 72uy; 101uy; 108uy; 108uy; 111uy |] // "Hello" in ASCII
        let expected = (JsonSerializer.Serialize bytes).Trim('"')
        let result = toQueryParams "data" (box bytes) stubClient
        result |> shouldEqual [ ("data", expected) ]

    [<Fact>]
    let ``toQueryParams handles Option<byte array> Some as base64``() =
        // Option<byte[]> Some is handled by the dedicated arm (lines 265-268 of RuntimeHelpers.fs)
        let bytes = [| 72uy; 101uy; 108uy; 108uy; 111uy |] // "Hello" in ASCII
        let expected = (JsonSerializer.Serialize bytes).Trim('"')
        let result = toQueryParams "data" (box(Some bytes)) stubClient
        result |> shouldEqual [ ("data", expected) ]

    [<Fact>]
    let ``toQueryParams handles Option<byte array> None as empty list``() =
        let result = toQueryParams "data" (box(None: byte[] option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles plain Guid``() =
        // Plain Guid (non-option, non-array) falls through to toParam which uses Guid.ToString()
        let g = Guid("d3b07384-d9a2-4e3f-9a4b-1234567890ab")
        let result = toQueryParams "id" (box g) stubClient
        result |> shouldEqual [ ("id", g.ToString()) ]

    [<Fact>]
    let ``toQueryParams skips None items in Option<string> array``() =
        let values: Option<string>[] = [| Some "a"; None; Some "c" |]
        let result = toQueryParams "q" (box values) stubClient
        result |> shouldEqual [ ("q", "a"); ("q", "c") ]

    [<Fact>]
    let ``toQueryParams skips None items in Option<float32> array``() =
        let values: Option<float32>[] = [| Some 1.5f; None; Some 3.5f |]
        let result = toQueryParams "v" (box values) stubClient
        result |> shouldEqual [ ("v", "1.5"); ("v", "3.5") ]

    [<Fact>]
    let ``toQueryParams skips None items in Option<double> array``() =
        let values: Option<double>[] = [| Some 1.5; None; Some 3.5 |]
        let result = toQueryParams "v" (box values) stubClient
        result |> shouldEqual [ ("v", "1.5"); ("v", "3.5") ]

    [<Fact>]
    let ``toQueryParams handles Option<bool> Some``() =
        let result = toQueryParams "flag" (box(Some true)) stubClient
        result |> shouldEqual [ ("flag", "True") ]

    [<Fact>]
    let ``toQueryParams handles Option<bool> None``() =
        let result = toQueryParams "flag" (box(None: bool option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<int64> Some``() =
        let result = toQueryParams "id" (box(Some 9876543210L)) stubClient
        result |> shouldEqual [ ("id", "9876543210") ]

    [<Fact>]
    let ``toQueryParams handles Option<int64> None``() =
        let result = toQueryParams "id" (box(None: int64 option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<float32> Some``() =
        let result = toQueryParams "rate" (box(Some 3.14f)) stubClient
        result |> shouldEqual [ ("rate", "3.14") ]

    [<Fact>]
    let ``toQueryParams handles Option<float32> None``() =
        let result = toQueryParams "rate" (box(None: float32 option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<double> Some``() =
        let result = toQueryParams "rate" (box(Some 2.718)) stubClient
        result |> shouldEqual [ ("rate", "2.718") ]

    [<Fact>]
    let ``toQueryParams handles Option<double> None``() =
        let result = toQueryParams "rate" (box(None: double option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams handles Option<DateTimeOffset> Some``() =
        let dto = DateTimeOffset(2025, 3, 15, 9, 0, 0, TimeSpan.Zero)
        let result = toQueryParams "since" (box(Some dto)) stubClient
        result |> shouldEqual [ ("since", dto.ToString("O")) ]

    [<Fact>]
    let ``toQueryParams handles Option<DateTimeOffset> None``() =
        let result = toQueryParams "since" (box(None: DateTimeOffset option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams skips None items in Option<DateTimeOffset> array``() =
        let dto = DateTimeOffset(2025, 6, 1, 0, 0, 0, TimeSpan.Zero)
        let values: Option<DateTimeOffset>[] = [| Some dto; None |]
        let result = toQueryParams "ts" (box values) stubClient
        result |> shouldEqual [ ("ts", dto.ToString("O")) ]

    [<Fact>]
    let ``toQueryParams handles DateOnly as ISO 8601``() =
        let d = DateOnly(2025, 7, 4)
        let result = toQueryParams "date" (box d) stubClient
        result |> shouldEqual [ ("date", "2025-07-04") ]

    [<Fact>]
    let ``toQueryParams handles DateOnly array``() =
        let values: DateOnly[] = [| DateOnly(2025, 1, 1); DateOnly(2025, 12, 31) |]
        let result = toQueryParams "dates" (box values) stubClient

        result
        |> shouldEqual [ ("dates", "2025-01-01"); ("dates", "2025-12-31") ]

    [<Fact>]
    let ``toQueryParams handles Option<DateOnly> Some``() =
        let d = DateOnly(2025, 6, 15)
        let result = toQueryParams "date" (box(Some d)) stubClient
        result |> shouldEqual [ ("date", "2025-06-15") ]

    [<Fact>]
    let ``toQueryParams handles Option<DateOnly> None``() =
        let result = toQueryParams "date" (box(None: DateOnly option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams skips None items in Option<DateOnly> array``() =
        let d = DateOnly(2025, 3, 1)
        let values: Option<DateOnly>[] = [| Some d; None |]
        let result = toQueryParams "dates" (box values) stubClient
        result |> shouldEqual [ ("dates", "2025-03-01") ]

    [<Fact>]
    let ``toQueryParams handles TimeOnly``() =
        let t = TimeOnly(14, 30, 0)
        let result = toQueryParams "time" (box t) stubClient
        result |> shouldEqual [ ("time", "14:30:00") ]

    [<Fact>]
    let ``toQueryParams handles TimeOnly array``() =
        let values: TimeOnly[] = [| TimeOnly(9, 0, 0); TimeOnly(17, 30, 0) |]
        let result = toQueryParams "times" (box values) stubClient
        result |> shouldEqual [ ("times", "09:00:00"); ("times", "17:30:00") ]

    [<Fact>]
    let ``toQueryParams handles Option<TimeOnly> Some``() =
        let t = TimeOnly(12, 0, 0)
        let result = toQueryParams "time" (box(Some t)) stubClient
        result |> shouldEqual [ ("time", "12:00:00") ]

    [<Fact>]
    let ``toQueryParams handles Option<TimeOnly> None``() =
        let result = toQueryParams "time" (box(None: TimeOnly option)) stubClient
        result |> shouldEqual []

    [<Fact>]
    let ``toQueryParams skips None items in Option<TimeOnly> array``() =
        let t = TimeOnly(8, 0, 0)
        let values: Option<TimeOnly>[] = [| Some t; None |]
        let result = toQueryParams "times" (box values) stubClient
        result |> shouldEqual [ ("times", "08:00:00") ]

    [<Fact>]
    let ``toQueryParams handles single integer enum value``() =
        // Single CLI enum values fall through to toParam, which uses buildEnumSerializer
        // (cached) to produce the underlying integer as a string.
        let result =
            toQueryParams "status" (box EnumToParamTests.IntStatus.Running) stubClient

        result |> shouldEqual [ ("status", "2") ]

    [<Fact>]
    let ``toQueryParams handles single string enum value``() =
        // String enums (annotated with JsonStringEnumConverter) are serialised to their
        // OpenAPI wire value via the cached buildEnumSerializer.
        let result =
            toQueryParams "status" (box EnumToParamTests.StringStatus.Active) stubClient

        result |> shouldEqual [ ("status", "active") ]

    [<Fact>]
    let ``toQueryParams handles string enum value with special-character wire name``() =
        let result =
            toQueryParams "status" (box EnumToParamTests.StringStatus.InProgress) stubClient

        result |> shouldEqual [ ("status", "in-progress") ]

    [<Fact>]
    let ``toQueryParams handles integer enum array``() =
        // Arrays of CLI enum types are handled by the dedicated enum-array branch in toQueryParams,
        // which serialises each element via the cached buildEnumSerializer.
        let values: EnumToParamTests.IntStatus[] =
            [| EnumToParamTests.IntStatus.Pending; EnumToParamTests.IntStatus.Done |]

        let result = toQueryParams "status" (box values) stubClient
        result |> shouldEqual [ ("status", "1"); ("status", "3") ]

    [<Fact>]
    let ``toQueryParams handles string enum array``() =
        // Each element is serialised to its OpenAPI wire value.
        let values: EnumToParamTests.StringStatus[] =
            [|
                EnumToParamTests.StringStatus.Active
                EnumToParamTests.StringStatus.InProgress
            |]

        let result = toQueryParams "status" (box values) stubClient

        result
        |> shouldEqual [ ("status", "active"); ("status", "in-progress") ]


module CombineUrlTests =

    [<Fact>]
    let ``combineUrl joins paths without extra slashes``() =
        combineUrl "http://example.com/api" "v1/users"
        |> shouldEqual "http://example.com/api/v1/users"

    [<Fact>]
    let ``combineUrl trims trailing slash from left``() =
        combineUrl "http://example.com/api/" "v1/users"
        |> shouldEqual "http://example.com/api/v1/users"

    [<Fact>]
    let ``combineUrl trims leading slash from right``() =
        combineUrl "http://example.com/api" "/v1/users"
        |> shouldEqual "http://example.com/api/v1/users"

    [<Fact>]
    let ``combineUrl trims both slashes``() =
        combineUrl "http://example.com/api/" "/v1/users"
        |> shouldEqual "http://example.com/api/v1/users"

    [<Fact>]
    let ``combineUrl works with empty path segment``() =
        combineUrl "http://example.com" ""
        |> shouldEqual "http://example.com/"


module CreateHttpRequestTests =

    [<Fact>]
    let ``createHttpRequest creates GET request``() =
        use req = createHttpRequest "GET" "v1/users" []
        req.Method |> shouldEqual HttpMethod.Get

    [<Fact>]
    let ``createHttpRequest creates POST request``() =
        use req = createHttpRequest "POST" "v1/users" []
        req.Method |> shouldEqual HttpMethod.Post

    [<Fact>]
    let ``createHttpRequest creates DELETE request``() =
        use req = createHttpRequest "DELETE" "v1/users/42" []
        req.Method |> shouldEqual HttpMethod.Delete

    [<Fact>]
    let ``createHttpRequest is case-insensitive for method``() =
        use req = createHttpRequest "get" "v1/users" []
        req.Method |> shouldEqual HttpMethod.Get

    [<Fact>]
    let ``createHttpRequest appends query parameters``() =
        use req = createHttpRequest "GET" "v1/users" [ ("page", "2"); ("size", "10") ]
        let uri = req.RequestUri.ToString()
        uri |> shouldContainText "page=2"
        uri |> shouldContainText "size=10"

    [<Fact>]
    let ``createHttpRequest skips null query parameter values``() =
        use req = createHttpRequest "GET" "v1/users" [ ("q", null) ]
        let uri = req.RequestUri.ToString()
        uri |> shouldNotContainText "q="

    [<Fact>]
    let ``createHttpRequest includes path in request URI``() =
        use req = createHttpRequest "GET" "v1/pets/42" []
        req.RequestUri.ToString() |> shouldContainText "v1/pets/42"

    [<Fact>]
    let ``createHttpRequest strips leading slash from path (no query params)``() =
        // OpenAPI schema path keys start with '/'; the leading slash must be removed so that
        // the relative URI is resolved relative to the HttpClient.BaseAddress path rather
        // than from the host root.
        use req = createHttpRequest "GET" "/pets" []
        req.RequestUri.ToString() |> shouldEqual "pets"

    [<Fact>]
    let ``createHttpRequest strips leading slash from path (with query params)``() =
        use req = createHttpRequest "GET" "/pets" [ ("status", "available") ]
        let uri = req.RequestUri.ToString()
        uri |> shouldNotContainText "/pets"
        uri |> shouldContainText "pets"
        uri |> shouldContainText "status=available"

    [<Fact>]
    let ``createHttpRequest strips leading slash from nested path (no query params)``() =
        use req = createHttpRequest "GET" "/pets/42" []
        req.RequestUri.ToString() |> shouldEqual "pets/42"

    [<Fact>]
    let ``createHttpRequest creates PATCH request``() =
        use req = createHttpRequest "PATCH" "v1/pets/1" []
        req.Method.Method |> shouldEqual "PATCH"

    [<Fact>]
    let ``createHttpRequest creates HEAD request``() =
        use req = createHttpRequest "HEAD" "v1/ping" []
        req.Method |> shouldEqual HttpMethod.Head

    [<Fact>]
    let ``createHttpRequest creates OPTIONS request``() =
        use req = createHttpRequest "OPTIONS" "v1/resource" []
        req.Method |> shouldEqual HttpMethod.Options

    [<Fact>]
    let ``createHttpRequest creates TRACE request``() =
        use req = createHttpRequest "TRACE" "v1/resource" []
        req.Method |> shouldEqual HttpMethod.Trace

    [<Fact>]
    let ``createHttpRequest creates custom method uppercased``() =
        // Non-standard methods are normalised to upper-case.
        use req = createHttpRequest "purge" "v1/cache" []
        req.Method.Method |> shouldEqual "PURGE"

    [<Fact>]
    let ``createHttpRequest resolves 'PATCH' and 'patch' to the same cached HttpMethod instance``() =
        // The standardHttpMethods dictionary uses OrdinalIgnoreCase, so both "PATCH" and "patch"
        // should return the same cached HttpMethod object reference - not just equal string values.
        use req1 = createHttpRequest "PATCH" "v1/pets/1" []
        use req2 = createHttpRequest "patch" "v1/pets/1" []
        obj.ReferenceEquals(req1.Method, req2.Method) |> shouldEqual true

    [<Fact>]
    let ``createHttpRequest with multiple query params encodes all``() =
        use req =
            createHttpRequest "GET" "v1/search" [ ("q", "cat"); ("page", "1"); ("size", "20") ]

        let uri = req.RequestUri.ToString()
        uri |> shouldContainText "q=cat"
        uri |> shouldContainText "page=1"
        uri |> shouldContainText "size=20"

    [<Fact>]
    let ``createHttpRequest percent-encodes spaces in query parameter values``() =
        // The StringBuilder+Uri.EscapeDataString implementation encodes spaces as %20
        // (RFC 3986 percent-encoding) rather than + (application/x-www-form-urlencoded).
        use req = createHttpRequest "GET" "v1/search" [ ("q", "hello world") ]
        let uri = req.RequestUri.ToString()
        uri |> shouldContainText "q=hello%20world"
        uri |> shouldNotContainText "q=hello+world"
        uri |> shouldNotContainText "q=hello world"

    [<Fact>]
    let ``createHttpRequest percent-encodes special characters in query parameter values``() =
        use req = createHttpRequest "GET" "v1/items" [ ("filter", "a=1&b=2") ]
        let uri = req.RequestUri.ToString()
        // & and = in values must be encoded so they are not confused with separators
        uri |> shouldContainText "filter=a%3D1%26b%3D2"

    [<Fact>]
    let ``createHttpRequest percent-encodes special characters in parameter names``() =
        use req = createHttpRequest "GET" "v1/items" [ ("my param", "value") ]
        let uri = req.RequestUri.ToString()
        uri |> shouldContainText "my%20param=value"

    [<Fact>]
    let ``createHttpRequest appends query params to address with existing query``() =
        use req =
            createHttpRequest "GET" "v1/items?existing=1" [ ("page", "2"); ("size", "10") ]

        req.RequestUri.OriginalString
        |> shouldEqual "v1/items?existing=1&page=2&size=10"

    [<Fact>]
    let ``createHttpRequest inserts query params before fragment``() =
        use req = createHttpRequest "GET" "v1/items?existing=1#section" [ ("page", "2") ]

        req.RequestUri.OriginalString
        |> shouldEqual "v1/items?existing=1&page=2#section"

    [<Fact>]
    let ``createHttpRequest strips leading slash from path with fragment and no query params``() =
        // The fragment must be preserved when TrimStart('/') strips the leading slash and no
        // params are added (sb remains null, so the original trimmed address is returned).
        use req = createHttpRequest "GET" "/path#section" []
        req.RequestUri.OriginalString |> shouldEqual "path#section"

    [<Fact>]
    let ``createHttpRequest strips leading slash and appends params before fragment``() =
        use req = createHttpRequest "GET" "/path#section" [ ("q", "v") ]
        req.RequestUri.OriginalString |> shouldEqual "path?q=v#section"


module FillHeadersTests =

    [<Fact>]
    let ``fillHeaders adds standard headers``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeaders req [ ("Accept", "application/json"); ("X-Api-Key", "secret") ]
        req.Headers.Contains("Accept") |> shouldEqual true
        req.Headers.Contains("X-Api-Key") |> shouldEqual true

    [<Fact>]
    let ``fillHeaders skips null-value headers``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeaders req [ ("X-Missing", null) ]
        req.Headers.Contains("X-Missing") |> shouldEqual false

    [<Fact>]
    let ``fillHeaders silently ignores Content-Type header``() =
        // Content-Type must be set on HttpContent, not on the request; this should not throw
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        // Should not raise an exception even though Content-Type cannot be added to request headers
        fillHeaders req [ ("Content-Type", "application/json") ]


module CreateHttpRequestFromQueryListsTests =

    [<Fact>]
    let ``createHttpRequestFromQueryLists flattens multiple query lists``() =
        use req =
            createHttpRequestFromQueryLists "GET" "v1/items" [ [ ("a", "1"); ("b", "2") ]; [ ("c", "3") ] ]

        req.RequestUri.OriginalString |> shouldEqual "v1/items?a=1&b=2&c=3"

    [<Fact>]
    let ``createHttpRequestFromQueryLists with all empty lists strips leading slash``() =
        use req =
            createHttpRequestFromQueryLists "GET" "/pets" ([]: (string * string) list list)

        req.RequestUri.OriginalString |> shouldEqual "pets"

    [<Fact>]
    let ``createHttpRequestFromQueryLists with empty inner lists strips leading slash``() =
        use req =
            createHttpRequestFromQueryLists "GET" "/pets" [ ([]: (string * string) list); [] ]

        req.RequestUri.OriginalString |> shouldEqual "pets"

    [<Fact>]
    let ``createHttpRequestFromQueryLists skips null-valued pairs``() =
        use req =
            createHttpRequestFromQueryLists "GET" "v1/items" [ [ ("a", "1"); ("b", null) ]; [ ("c", null); ("d", "4") ] ]

        req.RequestUri.OriginalString |> shouldEqual "v1/items?a=1&d=4"

    [<Fact>]
    let ``createHttpRequestFromQueryLists with only null values produces no query string``() =
        use req =
            createHttpRequestFromQueryLists "GET" "/pets" [ [ ("a", null); ("b", null) ] ]

        req.RequestUri.OriginalString |> shouldEqual "pets"

    [<Fact>]
    let ``createHttpRequestFromQueryLists preserves method``() =
        use req =
            createHttpRequestFromQueryLists "POST" "v1/items" ([]: (string * string) list list)

        req.Method |> shouldEqual HttpMethod.Post


module FillHeadersAndCookiesTests =

    [<Fact>]
    let ``fillHeadersAndCookies preserves escaped cookie array elements``() =
        use req = new HttpRequestMessage()
        let values = [| "a; injected=1"; "b" |]
        fillHeadersAndCookies req [ ("X-Value", toParam(box values)) ] [ ("ids", toPathParam(box values)) ]

        req.Headers.GetValues("Cookie")
        |> Seq.exactlyOne
        |> shouldEqual "ids=a%3B%20injected%3D1,b"

        req.Headers.GetValues("X-Value")
        |> Seq.exactlyOne
        |> shouldEqual "a; injected=1,b"

    [<Fact>]
    let ``fillHeadersAndCookies emits Cookie header with canonical '; ' separator``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeadersAndCookies req [] [ ("a", "1"); ("b", "2"); ("c", "3") ]
        let cookie = req.Headers.GetValues("Cookie") |> Seq.exactlyOne
        cookie |> shouldEqual "a=1; b=2; c=3"

    [<Fact>]
    let ``fillHeadersAndCookies single cookie has no separator``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeadersAndCookies req [] [ ("session", "abc") ]
        let cookie = req.Headers.GetValues("Cookie") |> Seq.exactlyOne
        cookie |> shouldEqual "session=abc"

    [<Fact>]
    let ``fillHeadersAndCookies skips null cookie values``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeadersAndCookies req [] [ ("a", "1"); ("b", null); ("c", "3") ]
        let cookie = req.Headers.GetValues("Cookie") |> Seq.exactlyOne
        cookie |> shouldEqual "a=1; c=3"

    [<Fact>]
    let ``fillHeadersAndCookies omits Cookie header when all values are null``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeadersAndCookies req [] [ ("a", null); ("b", null) ]
        req.Headers.Contains("Cookie") |> shouldEqual false

    [<Fact>]
    let ``fillHeadersAndCookies omits Cookie header when cookie list is empty``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeadersAndCookies req [ ("Accept", "application/json") ] []
        req.Headers.Contains("Cookie") |> shouldEqual false

    [<Fact>]
    let ``fillHeadersAndCookies adds normal headers via fillHeaders``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")

        fillHeadersAndCookies req [ ("Accept", "application/json"); ("X-Api-Key", "secret") ] [ ("session", "abc") ]

        req.Headers.Contains("Accept") |> shouldEqual true
        req.Headers.Contains("X-Api-Key") |> shouldEqual true
        req.Headers.Contains("Cookie") |> shouldEqual true

    [<Fact>]
    let ``fillHeadersAndCookies skips null-value headers like fillHeaders``() =
        use req = new HttpRequestMessage(HttpMethod.Get, "http://example.com/")
        fillHeadersAndCookies req [ ("X-Missing", null) ] []
        req.Headers.Contains("X-Missing") |> shouldEqual false


module ToContentTests =

    [<Fact>]
    let ``toStringContent returns JSON content type``() =
        use c = toStringContent "{\"key\":\"value\"}"
        c.Headers.ContentType.MediaType |> shouldEqual "application/json"

    [<Fact>]
    let ``toStringContent preserves the body``() =
        let body = "{\"name\":\"Alice\"}"
        use c = toStringContent body
        let text = c.ReadAsStringAsync() |> Async.AwaitTask |> Async.RunSynchronously
        text |> shouldEqual body

    [<Fact>]
    let ``toTextContent returns text/plain content type``() =
        use c = toTextContent "hello"
        c.Headers.ContentType.MediaType |> shouldEqual "text/plain"

    [<Fact>]
    let ``toStreamContent sets provided content type``() =
        use stream = new MemoryStream([| 1uy; 2uy; 3uy |])
        use c = toStreamContent(box stream, "application/octet-stream")

        c.Headers.ContentType.MediaType
        |> shouldEqual "application/octet-stream"

    [<Fact>]
    let ``toStreamContent omits content type when empty``() =
        use stream = new MemoryStream([| 1uy; 2uy |])
        use c = toStreamContent(box stream, "")
        c.Headers.ContentType |> shouldEqual null

    [<Fact>]
    let ``toStreamContent throws for non-stream input``() =
        Assert.Throws<Exception>(fun () -> toStreamContent(box "not a stream", "application/json") |> ignore)
        |> ignore


/// A stub HttpMessageHandler that always returns a fixed status code and body.
type private StubHttpMessageHandler(statusCode: HttpStatusCode, responseBody: string) =
    inherit HttpMessageHandler()

    override _.SendAsync(_request: HttpRequestMessage, cancellationToken: CancellationToken) =
        cancellationToken.ThrowIfCancellationRequested()
        let response = new HttpResponseMessage(statusCode)
        response.Content <- new StringContent(responseBody)
        Task.FromResult(response)

/// A stub handler that returns a fixed status code with an explicitly empty ReasonPhrase,
/// exercising the "HTTP {code}" fallback branch in CallAsync.
type private EmptyReasonPhraseHandler(statusCode: HttpStatusCode) =
    inherit HttpMessageHandler()

    override _.SendAsync(_request: HttpRequestMessage, cancellationToken: CancellationToken) =
        cancellationToken.ThrowIfCancellationRequested()
        let response = new HttpResponseMessage(statusCode)
        response.ReasonPhrase <- ""
        response.Content <- new StringContent("")
        Task.FromResult(response)

/// A stub handler that returns a fixed status code with content declaring an invalid
/// charset. HttpClient's automatic response buffering only copies raw bytes (no charset
/// decoding), but the explicit ReadAsStringAsync() call inside CallAsync's readBody
/// helper fails to resolve the bogus charset, exercising the try/with fallback to "".
type private InvalidCharsetHandler(statusCode: HttpStatusCode) =
    inherit HttpMessageHandler()

    override _.SendAsync(_request: HttpRequestMessage, cancellationToken: CancellationToken) =
        cancellationToken.ThrowIfCancellationRequested()
        let response = new HttpResponseMessage(statusCode)
        let content = new StringContent("some body")
        content.Headers.ContentType <- Headers.MediaTypeHeaderValue("text/plain")
        content.Headers.ContentType.CharSet <- "not-a-real-charset"
        response.Content <- content
        Task.FromResult(response)


module OpenApiExceptionTests =

    let private makeClient(handler: HttpMessageHandler) =
        let httpClient = new HttpClient(handler)
        httpClient.BaseAddress <- Uri("http://stub/")

        { new Swagger.ProvidedApiClientBase(httpClient, JsonSerializerOptions()) with
            override _.Serialize(v) =
                JsonSerializer.Serialize v

            override _.Deserialize(s, t) =
                JsonSerializer.Deserialize(s, t)
        }

    [<Fact>]
    let ``OpenApiException message includes description when no body``() =
        use content = new StringContent("")
        use response = new HttpResponseMessage(HttpStatusCode.NotFound)
        let ex = Swagger.OpenApiException(404, "Not Found", response.Headers, content)
        ex.Message |> shouldEqual "Not Found"

    [<Fact>]
    let ``OpenApiException message includes body when body is provided``() =
        use content = new StringContent("{\"error\":\"missing\"}")
        use response = new HttpResponseMessage(HttpStatusCode.NotFound)

        let ex =
            Swagger.OpenApiException(404, "Not Found", response.Headers, content, "{\"error\":\"missing\"}")

        ex.Message |> shouldContainText "Not Found"
        ex.Message |> shouldContainText "{\"error\":\"missing\"}"

    [<Fact>]
    let ``OpenApiException ResponseBody is empty string when not provided``() =
        use content = new StringContent("")
        use response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        let ex = Swagger.OpenApiException(400, "Bad Request", response.Headers, content)
        ex.ResponseBody |> shouldEqual ""

    [<Fact>]
    let ``OpenApiException ResponseBody returns the provided body``() =
        use content = new StringContent("error detail")
        use response = new HttpResponseMessage(HttpStatusCode.UnprocessableEntity)

        let ex =
            Swagger.OpenApiException(422, "Unprocessable Entity", response.Headers, content, "error detail")

        ex.ResponseBody |> shouldEqual "error detail"

    [<Fact>]
    let ``OpenApiException message is only description when body is empty string``() =
        use content = new StringContent("")
        use response = new HttpResponseMessage(HttpStatusCode.Forbidden)
        let ex = Swagger.OpenApiException(403, "Forbidden", response.Headers, content, "")
        ex.Message |> shouldEqual "Forbidden"

    [<Fact>]
    let ``CallAsync raises OpenApiException with response body for documented error code``() =
        task {
            let expectedBody = "{\"message\":\"pet not found\"}"

            use handler = new StubHttpMessageHandler(HttpStatusCode.NotFound, expectedBody)
            let client = makeClient handler

            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/pets/1")

            let! ex =
                Assert.ThrowsAsync<Swagger.OpenApiException>(fun () ->
                    task {
                        let! _ =
                            client.CallAsync(request, [| "404" |], [| "Pet not found" |], CancellationToken.None)

                        ()
                    })

            ex.StatusCode |> shouldEqual 404
            ex.ResponseBody |> shouldEqual expectedBody
            ex.Message |> shouldContainText "Pet not found"
            ex.Message |> shouldContainText expectedBody
        }

    [<Fact>]
    let ``CallAsync raises OpenApiException without body text when body is empty``() =
        task {
            use handler = new StubHttpMessageHandler(HttpStatusCode.NotFound, "")
            let client = makeClient handler

            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/pets/1")

            let! ex =
                Assert.ThrowsAsync<Swagger.OpenApiException>(fun () ->
                    task {
                        let! _ =
                            client.CallAsync(request, [| "404" |], [| "Pet not found" |], CancellationToken.None)

                        ()
                    })

            ex.StatusCode |> shouldEqual 404
            ex.Message |> shouldEqual "Pet not found"
        }

    [<Fact>]
    let ``CallAsync raises OpenApiException for undocumented error code``() =
        task {
            use handler =
                new StubHttpMessageHandler(HttpStatusCode.InternalServerError, "server error")

            let client = makeClient handler

            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/pets/1")

            // 500 is not in the documented error codes; OpenApiException should be raised with response body
            let! ex =
                Assert.ThrowsAsync<Swagger.OpenApiException>(fun () ->
                    task {
                        let! _ =
                            client.CallAsync(request, [| "404" |], [| "Pet not found" |], CancellationToken.None)

                        ()
                    })

            ex.StatusCode |> shouldEqual 500
            ex.ResponseBody |> shouldEqual "server error"
        }

    [<Fact>]
    let ``CallAsync with CancellationToken returns content on success``() =
        task {
            use handler = new StubHttpMessageHandler(HttpStatusCode.OK, "result")
            let client = makeClient handler
            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/pets/1")
            use! response = client.CallAsync(request, [||], [||], CancellationToken.None)
            let! body = response.Content.ReadAsStringAsync()
            body |> shouldEqual "result"
        }

    [<Fact>]
    let ``CallAsync with already-cancelled token raises OperationCanceledException``() =
        task {
            use cts = new CancellationTokenSource()
            cts.Cancel()

            use handler = new StubHttpMessageHandler(HttpStatusCode.OK, "ok")
            let client = makeClient handler
            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/pets/1")

            let! _ =
                Assert.ThrowsAnyAsync<OperationCanceledException>(fun () ->
                    task {
                        let! _ = client.CallAsync(request, [||], [||], cts.Token)
                        ()
                    })

            ()
        }

    [<Fact>]
    let ``CallAsync uses HTTP status code in description when reason phrase is empty``() =
        task {
            // EmptyReasonPhraseHandler sets ReasonPhrase = "" so CallAsync falls back to "HTTP {code}".
            use handler = new EmptyReasonPhraseHandler(HttpStatusCode.ServiceUnavailable)
            let client = makeClient handler
            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/test")

            let! ex =
                Assert.ThrowsAsync<Swagger.OpenApiException>(fun () ->
                    task {
                        let! _ = client.CallAsync(request, [||], [||], CancellationToken.None)
                        ()
                    })

            ex.StatusCode |> shouldEqual 503
            ex.Message |> shouldEqual "HTTP 503"
        }

    [<Fact>]
    let ``CallAsync falls back to empty body when reading response content throws``() =
        task {
            // InvalidCharsetHandler declares a bogus charset, exercising CallAsync's
            // readBody try/with fallback that swallows the decode failure and uses "".
            use handler = new InvalidCharsetHandler(HttpStatusCode.NotFound)
            let client = makeClient handler
            use request = new HttpRequestMessage(HttpMethod.Get, "http://stub/pets/1")

            let! ex =
                Assert.ThrowsAsync<Swagger.OpenApiException>(fun () ->
                    task {
                        let! _ =
                            client.CallAsync(request, [| "404" |], [| "Pet not found" |], CancellationToken.None)

                        ()
                    })

            ex.StatusCode |> shouldEqual 404
            ex.ResponseBody |> shouldEqual ""
            ex.Message |> shouldEqual "Pet not found"
        }

type FmtSingle(name: string) =
    member _.Name = name

type FmtInt(count: int) =
    member _.Count = count

type FmtNullable(label: string) =
    member _.Label: string = label

type FmtMulti(age: int, name: string) =
    member _.Age = age
    member _.Name = name

type FmtArray(tags: string[]) =
    member _.Tags = tags

type FmtDateOnly(date: DateOnly) =
    member _.Date = date

type FmtTimeOnly(time: TimeOnly) =
    member _.Time = time

type FmtDateOnlyArray(dates: DateOnly[]) =
    member _.Dates = dates

type FmtTimeOnlyArray(times: TimeOnly[]) =
    member _.Times = times

type FmtOptionDateOnly(date: DateOnly option) =
    member _.Date = date

type FmtOptionTimeOnly(time: TimeOnly option) =
    member _.Time = time

type FmtOptionString(name: string option) =
    member _.Name = name

type FmtOptionInt(count: int option) =
    member _.Count = count

type FmtOptionStringArray(tags: string[] option) =
    member _.Tags = tags

type FmtOptionDateOnlyArray(dates: DateOnly[] option) =
    member _.Dates = dates

type FmtOptionDateOnlyElements(dates: DateOnly option[]) =
    member _.Dates = dates

type FmtOptionTimeOnlyElements(times: TimeOnly option[]) =
    member _.Times = times

type FmtOptionStringElements(names: string option[]) =
    member _.Names = names


module FormatObjectTests =

    [<Fact>]
    let ``formatObject formats string property with quotes``() =
        let obj = FmtSingle("Alice")
        formatObject obj |> shouldEqual "{Name=\"Alice\"}"

    [<Fact>]
    let ``formatObject formats integer property without quotes``() =
        let obj = FmtInt(42)
        formatObject obj |> shouldEqual "{Count=42}"

    [<Fact>]
    let ``formatObject formats null string property as null``() =
        let obj = FmtNullable(null)
        formatObject obj |> shouldEqual "{Label=null}"

    [<Fact>]
    let ``formatObject formats array property as bracketed list with quoted strings``() =
        let obj = FmtArray([| "alpha"; "beta" |])
        formatObject obj |> shouldEqual "{Tags=[\"alpha\"; \"beta\"]}"

    [<Fact>]
    let ``formatObject formats empty array property as empty brackets``() =
        let obj = FmtArray([||])
        formatObject obj |> shouldEqual "{Tags=[]}"

    [<Fact>]
    let ``formatObject formats array with null element as null``() =
        let obj = FmtArray([| null |])
        formatObject obj |> shouldEqual "{Tags=[null]}"

    [<Fact>]
    let ``formatObject formats array with mixed null and non-null elements``() =
        let obj = FmtArray([| "a"; null; "b" |])
        formatObject obj |> shouldEqual "{Tags=[\"a\"; null; \"b\"]}"

    [<Fact>]
    let ``formatObject formats object with no properties as empty braces``() =
        let obj = System.Object()
        formatObject obj |> shouldEqual "{}"

    [<Fact>]
    let ``formatObject sorts properties alphabetically``() =
        // Age < Name alphabetically
        let obj = FmtMulti(30, "Bob")
        formatObject obj |> shouldEqual "{Age=30; Name=\"Bob\"}"

    [<Fact>]
    let ``formatObject formats DateOnly property as ISO 8601``() =
        let obj = FmtDateOnly(DateOnly(2025, 7, 4))
        formatObject obj |> shouldEqual "{Date=2025-07-04}"

    [<Fact>]
    let ``formatObject formats TimeOnly property using HH:mm:ss.FFFFFFF``() =
        let obj = FmtTimeOnly(TimeOnly(14, 30, 0))
        formatObject obj |> shouldEqual "{Time=14:30:00}"

    [<Fact>]
    let ``formatObject formats TimeOnly property with sub-second precision``() =
        let obj = FmtTimeOnly(TimeOnly(9, 5, 3, 123))
        formatObject obj |> shouldEqual "{Time=09:05:03.123}"

    [<Fact>]
    let ``formatObject formats DateOnly array elements as ISO 8601``() =
        let obj = FmtDateOnlyArray([| DateOnly(2025, 1, 1); DateOnly(2025, 12, 31) |])
        formatObject obj |> shouldEqual "{Dates=[2025-01-01; 2025-12-31]}"

    [<Fact>]
    let ``formatObject formats TimeOnly array elements using HH:mm:ss.FFFFFFF``() =
        let obj = FmtTimeOnlyArray([| TimeOnly(8, 0, 0); TimeOnly(14, 30, 45, 500) |])
        formatObject obj |> shouldEqual "{Times=[08:00:00; 14:30:45.5]}"

    [<Fact>]
    let ``formatObject formats Option DateOnly Some as ISO 8601``() =
        let obj = FmtOptionDateOnly(Some(DateOnly(2025, 7, 4)))
        formatObject obj |> shouldEqual "{Date=2025-07-04}"

    [<Fact>]
    let ``formatObject formats Option DateOnly None as null``() =
        let obj = FmtOptionDateOnly(None)
        formatObject obj |> shouldEqual "{Date=null}"

    [<Fact>]
    let ``formatObject formats Option TimeOnly Some using HH:mm:ss.FFFFFFF``() =
        let obj = FmtOptionTimeOnly(Some(TimeOnly(14, 30, 0)))
        formatObject obj |> shouldEqual "{Time=14:30:00}"

    [<Fact>]
    let ``formatObject formats Option TimeOnly None as null``() =
        let obj = FmtOptionTimeOnly(None)
        formatObject obj |> shouldEqual "{Time=null}"

    [<Fact>]
    let ``formatObject formats Option string Some with quotes``() =
        let obj = FmtOptionString(Some "hello")
        formatObject obj |> shouldEqual "{Name=\"hello\"}"

    [<Fact>]
    let ``formatObject formats Option string None as null``() =
        let obj = FmtOptionString(None)
        formatObject obj |> shouldEqual "{Name=null}"

    [<Fact>]
    let ``formatObject formats Option int Some as integer``() =
        let obj = FmtOptionInt(Some 42)
        formatObject obj |> shouldEqual "{Count=42}"

    [<Fact>]
    let ``formatObject formats Option int None as null``() =
        let obj = FmtOptionInt(None)
        formatObject obj |> shouldEqual "{Count=null}"

    [<Fact>]
    let ``formatObject formats Option string array Some as bracketed list``() =
        let obj = FmtOptionStringArray(Some([| "first"; "second" |]))
        formatObject obj |> shouldEqual "{Tags=[\"first\"; \"second\"]}"

    [<Fact>]
    let ``formatObject formats Option DateOnly array Some as ISO 8601 list``() =
        let obj =
            FmtOptionDateOnlyArray(Some([| DateOnly(2025, 1, 1); DateOnly(2025, 12, 31) |]))

        formatObject obj |> shouldEqual "{Dates=[2025-01-01; 2025-12-31]}"

    [<Fact>]
    let ``formatObject formats array of Option DateOnly Some elements as ISO 8601``() =
        let obj =
            FmtOptionDateOnlyElements([| Some(DateOnly(2025, 1, 1)); Some(DateOnly(2025, 12, 31)) |])

        formatObject obj |> shouldEqual "{Dates=[2025-01-01; 2025-12-31]}"

    [<Fact>]
    let ``formatObject formats array of Option DateOnly with None elements as null``() =
        let obj = FmtOptionDateOnlyElements([| Some(DateOnly(2025, 7, 4)); None |])
        formatObject obj |> shouldEqual "{Dates=[2025-07-04; null]}"

    [<Fact>]
    let ``formatObject formats array of Option TimeOnly Some elements using HH:mm:ss.FFFFFFF``() =
        let obj =
            FmtOptionTimeOnlyElements([| Some(TimeOnly(14, 30, 0)); Some(TimeOnly(9, 5, 3, 123)) |])

        formatObject obj |> shouldEqual "{Times=[14:30:00; 09:05:03.123]}"

    [<Fact>]
    let ``formatObject formats array of Option TimeOnly with None elements as null``() =
        let obj = FmtOptionTimeOnlyElements([| None; Some(TimeOnly(8, 0, 0)) |])
        formatObject obj |> shouldEqual "{Times=[null; 08:00:00]}"

    [<Fact>]
    let ``formatObject formats array of Option string elements``() =
        let obj = FmtOptionStringElements([| Some "hello"; None; Some "world" |])
        formatObject obj |> shouldEqual "{Names=[\"hello\"; null; \"world\"]}"


    [<Fact>]
    let ``toFormUrlEncodedContent encodes key-value pairs``() =
        task {
            use content =
                toFormUrlEncodedContent(
                    seq {
                        ("name", box "Alice")
                        ("age", box "30")
                    }
                )

            let! body = content.ReadAsStringAsync()
            body |> shouldContainText "name=Alice"
            body |> shouldContainText "age=30"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent repeats the key for each array element``() =
        task {
            use content =
                toFormUrlEncodedContent(
                    seq {
                        ("tag", box [| "a"; "b" |])
                        ("id", box [| Some 1; None; Some 2 |])
                        ("empty", box Array.empty<string>)
                    }
                )

            let! body = content.ReadAsStringAsync()
            body |> shouldEqual "tag=a&tag=b&id=1&id=2"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent keeps byte array as a single base64 value``() =
        task {
            use content = toFormUrlEncodedContent(seq { ("data", box [| 1uy; 2uy; 3uy |]) })
            let! body = content.ReadAsStringAsync()
            body |> shouldEqual "data=AQID"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent excludes null values``() =
        task {
            use content =
                toFormUrlEncodedContent(
                    seq {
                        ("present", box "yes")
                        ("missing", null)
                    }
                )

            let! body = content.ReadAsStringAsync()
            body |> shouldContainText "present=yes"
            body |> shouldNotContainText "missing"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent handles empty sequence``() =
        task {
            use content = toFormUrlEncodedContent Seq.empty
            let! body = content.ReadAsStringAsync()
            body |> shouldEqual ""
        }

    [<Fact>]
    let ``toFormUrlEncodedContent formats DateTime as ISO 8601``() =
        task {
            let dt = DateTime(2024, 6, 15, 10, 30, 0, DateTimeKind.Utc)

            use content = toFormUrlEncodedContent(seq { ("ts", box dt) })

            let! body = content.ReadAsStringAsync()
            let encodedValue = body.Substring("ts=".Length)
            let decodedValue = WebUtility.UrlDecode(encodedValue)

            decodedValue |> shouldEqual(dt.ToString("O"))
        }

    [<Fact>]
    let ``toFormUrlEncodedContent formats DateTimeOffset as ISO 8601``() =
        task {
            let dto = DateTimeOffset(2024, 6, 15, 10, 30, 0, TimeSpan.Zero)

            use content = toFormUrlEncodedContent(seq { ("ts", box dto) })

            let! body = content.ReadAsStringAsync()
            let encodedValue = body.Substring("ts=".Length)
            let decodedValue = WebUtility.UrlDecode(encodedValue)

            decodedValue |> shouldEqual(dto.ToString("O"))
        }

    [<Fact>]
    let ``toFormUrlEncodedContent formats DateOnly as ISO 8601``() =
        task {
            let d = DateOnly(2025, 7, 4)
            use content = toFormUrlEncodedContent(seq { ("date", box d) })

            let! body = content.ReadAsStringAsync()
            let encodedValue = body.Substring("date=".Length)
            let decodedValue = WebUtility.UrlDecode(encodedValue)

            decodedValue |> shouldEqual "2025-07-04"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent formats TimeOnly as HH:mm:ss.FFFFFFF``() =
        task {
            let t = TimeOnly(9, 5, 3, 123)
            use content = toFormUrlEncodedContent(seq { ("time", box t) })

            let! body = content.ReadAsStringAsync()
            let encodedValue = body.Substring("time=".Length)
            let decodedValue = WebUtility.UrlDecode(encodedValue)

            decodedValue |> shouldEqual "09:05:03.123"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent skips values when toParam returns null``() =
        task {
            let nestedNone = box(Some(None: string option))

            use content =
                toFormUrlEncodedContent(
                    seq {
                        ("present", box "yes")
                        ("nestedNone", nestedNone)
                    }
                )

            let! body = content.ReadAsStringAsync()
            body |> shouldContainText "present=yes"
            body |> shouldNotContainText "nestedNone"
        }

    [<Fact>]
    let ``toFormUrlEncodedContent encodes byte array as base64``() =
        // Without the byte[] arm in toParam, this produced "data=System.Byte%5B%5D".
        // With the fix, byte arrays are encoded as standard base64 (OpenAPI 'byte' format).
        task {
            let bytes = [| 1uy; 2uy; 3uy |]
            let expected = Convert.ToBase64String bytes

            use content = toFormUrlEncodedContent(seq { ("data", box bytes) })

            let! body = content.ReadAsStringAsync()
            let encodedValue = body.Substring("data=".Length)
            let decodedValue = WebUtility.UrlDecode(encodedValue)

            decodedValue |> shouldEqual expected
        }


module ToMultipartFormDataContentTests =

    [<Fact>]
    let ``toMultipartFormDataContent skips null values``() =
        use content =
            toMultipartFormDataContent(
                seq {
                    ("field", box "value")
                    ("empty", null)
                }
            )

        // Non-null value is present; null value is skipped (content has exactly 1 child part)
        content |> Seq.length |> shouldEqual 1

    [<Fact>]
    let ``toMultipartFormDataContent adds string values as StringContent``() =
        use content = toMultipartFormDataContent(seq { ("greeting", box "hello") })
        let part = content |> Seq.exactlyOne
        Assert.IsType<StringContent>(part) |> ignore

    [<Fact>]
    let ``toMultipartFormDataContent adds stream values with filename``() =
        use stream = new MemoryStream([| 1uy; 2uy; 3uy |])
        use content = toMultipartFormDataContent(seq { ("file", box stream) })
        content |> Seq.length |> shouldEqual 1

        let part = content |> Seq.exactlyOne
        let disposition = part.Headers.ContentDisposition

        isNull disposition |> shouldEqual false
        disposition.Name.Trim('"') |> shouldEqual "file"

        let hasFileName =
            not(String.IsNullOrWhiteSpace disposition.FileName)
            || not(String.IsNullOrWhiteSpace disposition.FileNameStar)

        hasFileName |> shouldEqual true

    [<Fact>]
    let ``toMultipartFormDataContent formats DateTime as ISO 8601``() =
        task {
            let dt = DateTime(2024, 6, 15, 10, 30, 0, DateTimeKind.Utc)
            use content = toMultipartFormDataContent(seq { ("ts", box dt) })
            let part = content |> Seq.exactlyOne
            let! body = part.ReadAsStringAsync()
            body |> shouldEqual(dt.ToString("O"))
        }

    [<Fact>]
    let ``toMultipartFormDataContent formats DateTimeOffset as ISO 8601``() =
        task {
            let dto = DateTimeOffset(2024, 6, 15, 10, 30, 0, TimeSpan.Zero)
            use content = toMultipartFormDataContent(seq { ("ts", box dto) })
            let part = content |> Seq.exactlyOne
            let! body = part.ReadAsStringAsync()
            body |> shouldEqual(dto.ToString("O"))
        }

    [<Fact>]
    let ``toMultipartFormDataContent formats DateOnly as ISO 8601``() =
        task {
            let d = DateOnly(2025, 7, 4)
            use content = toMultipartFormDataContent(seq { ("date", box d) })
            let part = content |> Seq.exactlyOne
            let! body = part.ReadAsStringAsync()
            body |> shouldEqual "2025-07-04"
        }

    [<Fact>]
    let ``toMultipartFormDataContent formats TimeOnly as HH:mm:ss.FFFFFFF``() =
        task {
            let t = TimeOnly(9, 5, 3, 123)
            use content = toMultipartFormDataContent(seq { ("time", box t) })
            let part = content |> Seq.exactlyOne
            let! body = part.ReadAsStringAsync()
            body |> shouldEqual "09:05:03.123"
        }

    [<Fact>]
    let ``toMultipartFormDataContent adds each stream in a Stream array as a separate part``() =
        use stream1 = new MemoryStream([| 1uy; 2uy |])
        use stream2 = new MemoryStream([| 3uy; 4uy |])
        let streams: IO.Stream[] = [| stream1; stream2 |]
        use content = toMultipartFormDataContent(seq { ("files", box streams) })
        let parts = content |> Seq.toArray
        // Each stream in the array becomes a separate multipart part
        parts.Length |> shouldEqual 2

        parts
        |> Array.forall(fun p -> p.Headers.ContentDisposition.Name.Trim('"') = "files")
        |> shouldEqual true


        task {
            let nestedNone = box(Some(None: string option))

            use content =
                toMultipartFormDataContent(
                    seq {
                        ("present", box "yes")
                        ("nestedNone", nestedNone)
                    }
                )

            content |> Seq.length |> shouldEqual 1
            let part = content |> Seq.exactlyOne
            let! body = part.ReadAsStringAsync()

            part.Headers.ContentDisposition.Name.Trim('"')
            |> shouldEqual "present"

            body |> shouldEqual "yes"
        }


    [<Fact>]
    let ``toMultipartFormDataContent adds each array element as a separate part``() =
        task {
            use content = toMultipartFormDataContent(seq { ("tag", box [| "a"; "b" |]) })
            let parts = content |> Seq.toArray
            let! bodies = parts |> Array.map(fun p -> p.ReadAsStringAsync()) |> Task.WhenAll
            bodies |> shouldEqual [| "a"; "b" |]

            parts
            |> Array.forall(fun p -> p.Headers.ContentDisposition.Name.Trim('"') = "tag")
            |> shouldEqual true
        }


/// Test types for getPropertyValues tests.
type PropValWithAttr(value: string) =
    [<JsonPropertyName("custom_name")>]
    member _.Value = value

type PropValWithOption(optVal: string option, required: string) =
    member _.OptVal = optVal
    member _.Required = required


module GetPropertyValuesTests =

    [<Fact>]
    let ``getPropertyValues uses JsonPropertyName attribute as serialized key``() =
        let obj = PropValWithAttr("hello")
        let result = getPropertyValues(box obj) |> Seq.toArray
        result |> Array.length |> shouldEqual 1
        let name, value = result.[0]
        name |> shouldEqual "custom_name"
        value |> shouldEqual(box "hello")

    [<Fact>]
    let ``getPropertyValues uses property name when no attribute``() =
        let obj = FmtSingle("Alice")
        let result = getPropertyValues(box obj) |> Seq.toArray
        result |> Array.length |> shouldEqual 1
        let name, _ = result.[0]
        name |> shouldEqual "Name"

    [<Fact>]
    let ``getPropertyValues unwraps Some option to inner value``() =
        let obj = PropValWithOption(Some "present", "required")
        let result = getPropertyValues(box obj) |> Seq.toArray
        let names = result |> Array.map fst
        names |> shouldContain "OptVal"
        let _, optValue = result |> Array.find(fun (n, _) -> n = "OptVal")
        optValue |> shouldEqual(box "present")

    [<Fact>]
    let ``getPropertyValues excludes None option values``() =
        let obj = PropValWithOption(None, "required")
        let result = getPropertyValues(box obj) |> Seq.toArray
        let names = result |> Array.map fst
        names |> shouldNotContain "OptVal"
        names |> shouldContain "Required"

    [<Fact>]
    let ``getPropertyValues returns empty sequence for null object``() =
        let result = getPropertyValues null |> Seq.toArray
        result |> shouldBeEmpty

    [<Fact>]
    let ``getPropertyValues cache path: second call on different instance uses cached metadata``() =
        // First call populates propNameCache for PropValWithAttr; second call reads from it.
        // Using two instances with distinct values ensures the keys still come from cached reflection.
        let first = getPropertyValues(box(PropValWithAttr("value1"))) |> Seq.toArray
        let second = getPropertyValues(box(PropValWithAttr("value2"))) |> Seq.toArray
        first |> Array.length |> shouldEqual(second |> Array.length)
        let firstName, firstValue = first.[0]
        let secondName, secondValue = second.[0]
        firstName |> shouldEqual "custom_name"
        secondName |> shouldEqual "custom_name"
        firstValue |> shouldEqual(box "value1")
        secondValue |> shouldEqual(box "value2")

/// Test type for JSON deserialization tests — a plain .NET class mirroring the generated provider types.
/// The DefinitionCompiler now wraps all non-required reference types in Option<T>.
/// This class validates that System.Text.Json correctly round-trips Option<string>.
type StringOptionClass() =
    let mutable _value: string option = None

    member _.Value
        with get () = _value
        and set (v) = _value <- v

/// Test type mirroring a generated provider type with an optional byte-array property.
type ByteArrayOptionClass() =
    let mutable _data: byte array option = None

    member _.Data
        with get () = _data
        and set (v) = _data <- v

/// Verify that the JSON serializers used by SwaggerProvider correctly map a JSON null to None
/// (and not Some(null)) for optional reference-type properties — confirming that no extra
/// sanitization is needed in the generated property setter.
module OptionDeserializationTests =
    let private optionsWithFSharpConverter =
        let opts = JsonSerializerOptions()
        opts.Converters.Add(JsonFSharpConverter())
        opts

    [<Fact>]
    let ``FSharpConverter: JSON null on string option property becomes None``() =
        let r =
            JsonSerializer.Deserialize<StringOptionClass>("""{"Value":null}""", optionsWithFSharpConverter)

        r.Value |> shouldEqual None

    [<Fact>]
    let ``FSharpConverter: JSON string on string option property becomes Some value``() =
        let r =
            JsonSerializer.Deserialize<StringOptionClass>("""{"Value":"hello"}""", optionsWithFSharpConverter)

        r.Value |> shouldEqual(Some "hello")

    [<Fact>]
    let ``FSharpConverter: missing field on string option property becomes None``() =
        let r =
            JsonSerializer.Deserialize<StringOptionClass>("""{}""", optionsWithFSharpConverter)

        r.Value |> shouldEqual None

    [<Fact>]
    let ``plain STJ: JSON null on string option property becomes None``() =
        let r = JsonSerializer.Deserialize<StringOptionClass>("""{"Value":null}""")
        r.Value |> shouldEqual None

    [<Fact>]
    let ``plain STJ: JSON string on string option property becomes Some value``() =
        let r = JsonSerializer.Deserialize<StringOptionClass>("""{"Value":"hello"}""")
        r.Value |> shouldEqual(Some "hello")

    [<Fact>]
    let ``FSharpConverter: JSON null on byte array option property becomes None``() =
        let r =
            JsonSerializer.Deserialize<ByteArrayOptionClass>("""{"Data":null}""", optionsWithFSharpConverter)

        r.Data |> shouldEqual None

    [<Fact>]
    let ``FSharpConverter: JSON base64 on byte array option property becomes Some value``() =
        let r =
            JsonSerializer.Deserialize<ByteArrayOptionClass>("""{"Data":"AQID"}""", optionsWithFSharpConverter)

        r.Data |> shouldEqual(Some [| 1uy; 2uy; 3uy |])

    [<Fact>]
    let ``FSharpConverter: missing field on byte array option property becomes None``() =
        let r =
            JsonSerializer.Deserialize<ByteArrayOptionClass>("""{}""", optionsWithFSharpConverter)

        r.Data |> shouldEqual None
