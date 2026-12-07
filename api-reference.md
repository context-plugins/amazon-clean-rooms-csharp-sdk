# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCleanRoomsClient](src/AmazonCleanRooms/AmazonCleanRoomsClient.cs)

## Analysislogexports

> Source: [Analysislogexports](src/AmazonCleanRooms/Api/Analysislogexports.cs)

<details>
<summary><code>Task&lt;GetAnalysisLogExportOutput&gt; GetAnalysisLogExport(GetAnalysisLogExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an analysis log export, including its current status and, if the export failed, the reason for the failure. Poll this operation until the status is SUCCESS or FAILED. An export can't be canceled after it starts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysislogexports.GetAnalysisLogExport(new GetAnalysisLogExportRequest
    {
        MembershipIdentifier = "some example string",
        AnalysisLogExportIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetAnalysisLogExportOutput
}
catch (ApiException<GetAnalysisLogExportError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnalysisLogExportRequest](src/AmazonCleanRooms/Requests/Analysislogexports/GetAnalysisLogExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnalysisLogExportOutput](src/AmazonCleanRooms/Models/GetAnalysisLogExportOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetAnalysisLogExportError](src/AmazonCleanRooms/Errors/GetAnalysisLogExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnalysisLogExportsOutput&gt; ListAnalysisLogExports(ListAnalysisLogExportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists analysis log exports, sorted by the most recent export. Results are paginated. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysislogexports.ListAnalysisLogExports(new ListAnalysisLogExportsRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAnalysisLogExportsOutput
}
catch (ApiException<ListAnalysisLogExportsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnalysisLogExportsRequest](src/AmazonCleanRooms/Requests/Analysislogexports/ListAnalysisLogExportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnalysisLogExportsOutput](src/AmazonCleanRooms/Models/ListAnalysisLogExportsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListAnalysisLogExportsError](src/AmazonCleanRooms/Errors/ListAnalysisLogExportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAnalysisLogExportOutput&gt; StartAnalysisLogExport(StartAnalysisLogExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an export of the Apache Spark logs for a protected query to an Amazon S3 bucket that you own. Use the exported logs to diagnose a query that failed or that ran more slowly than you expected. Clean Rooms exports a redacted copy of the Spark logs instead of the raw logs. Analyze the exported logs with the tooling of your choice, such as Spark History Server. For details about what the exported logs contain, see https://docs.aws.amazon.com/clean-rooms/latest/userguide/export-analysis-logs-contents.html. The export runs asynchronously and returns with a status of IN_PROGRESS. Call GetAnalysisLogExport to poll for the final status. To use this operation, you must have the CAN_EXPORT_QUERY_ANALYSIS_LOG ability for your membership. You must also be the query runner or the query payer. Having the ability alone is not sufficient. The query must have reached a terminal state, and it must have reached the execution stage. A query that failed validation or that was canceled before it started produces no Spark logs. Log export isn't supported for queries that use differential privacy, and isn't supported for PySpark jobs. The destination bucket must be in the same Amazon Web Services Reg

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysislogexports.StartAnalysisLogExport(new StartAnalysisLogExportRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartAnalysisLogExportOutput
}
catch (ApiException<StartAnalysisLogExportError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAnalysisLogExportRequest](src/AmazonCleanRooms/Requests/Analysislogexports/StartAnalysisLogExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAnalysisLogExportOutput](src/AmazonCleanRooms/Models/StartAnalysisLogExportOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[StartAnalysisLogExportError](src/AmazonCleanRooms/Errors/StartAnalysisLogExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AnalysisruleApi

> Source: [AnalysisruleApi](src/AmazonCleanRooms/Api/AnalysisruleApi.cs)

<details>
<summary><code>Task&lt;CreateConfiguredTableAnalysisRuleOutput&gt; CreateConfiguredTableAnalysisRule(CreateConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new analysis rule for a configured table. Currently, only one analysis rule can be created for a given configured table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.CreateConfiguredTableAnalysisRule(
        new CreateConfiguredTableAnalysisRuleRequest { ConfiguredTableIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreateConfiguredTableAnalysisRuleOutput
}
catch (ApiException<CreateConfiguredTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfiguredTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/CreateConfiguredTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfiguredTableAnalysisRuleOutput](src/AmazonCleanRooms/Models/CreateConfiguredTableAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateConfiguredTableAnalysisRuleError](src/AmazonCleanRooms/Errors/CreateConfiguredTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateConfiguredTableAssociationAnalysisRuleOutput&gt; CreateConfiguredTableAssociationAnalysisRule(CreateConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new analysis rule for an associated configured table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.CreateConfiguredTableAssociationAnalysisRule(
        new CreateConfiguredTableAssociationAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            ConfiguredTableAssociationIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type CreateConfiguredTableAssociationAnalysisRuleOutput
}
catch (ApiException<CreateConfiguredTableAssociationAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfiguredTableAssociationAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/CreateConfiguredTableAssociationAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfiguredTableAssociationAnalysisRuleOutput](src/AmazonCleanRooms/Models/CreateConfiguredTableAssociationAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateConfiguredTableAssociationAnalysisRuleError](src/AmazonCleanRooms/Errors/CreateConfiguredTableAssociationAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateIntermediateTableAnalysisRuleOutput&gt; CreateIntermediateTableAnalysisRule(CreateIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an analysis rule for an intermediate table. Only the CUSTOM analysis rule type is supported. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.CreateIntermediateTableAnalysisRule(
        new CreateIntermediateTableAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            IntermediateTableIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type CreateIntermediateTableAnalysisRuleOutput
}
catch (ApiException<CreateIntermediateTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIntermediateTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/CreateIntermediateTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIntermediateTableAnalysisRuleOutput](src/AmazonCleanRooms/Models/CreateIntermediateTableAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateIntermediateTableAnalysisRuleError](src/AmazonCleanRooms/Errors/CreateIntermediateTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConfiguredTableAnalysisRule(DeleteConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a configured table analysis rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.DeleteConfiguredTableAnalysisRule(
        new DeleteConfiguredTableAnalysisRuleRequest
        {
            ConfiguredTableIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeVariantUrhsjb.Aggregation,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConfiguredTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfiguredTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/DeleteConfiguredTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteConfiguredTableAnalysisRuleError](src/AmazonCleanRooms/Errors/DeleteConfiguredTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConfiguredTableAssociationAnalysisRule(DeleteConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an analysis rule for a configured table association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.DeleteConfiguredTableAssociationAnalysisRule(
        new DeleteConfiguredTableAssociationAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            ConfiguredTableAssociationIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeVariantUrhsjb.Aggregation,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConfiguredTableAssociationAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfiguredTableAssociationAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/DeleteConfiguredTableAssociationAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteConfiguredTableAssociationAnalysisRuleError](src/AmazonCleanRooms/Errors/DeleteConfiguredTableAssociationAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIntermediateTableAnalysisRule(DeleteIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an analysis rule from an intermediate table. After the analysis rule is deleted, the intermediate table becomes unqueryable until a new analysis rule is attached. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.DeleteIntermediateTableAnalysisRule(
        new DeleteIntermediateTableAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            IntermediateTableIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeWithoutAggregation.Custom,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIntermediateTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIntermediateTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/DeleteIntermediateTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteIntermediateTableAnalysisRuleError](src/AmazonCleanRooms/Errors/DeleteIntermediateTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfiguredTableAnalysisRuleOutput&gt; GetConfiguredTableAnalysisRule(GetConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a configured table analysis rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.GetConfiguredTableAnalysisRule(new GetConfiguredTableAnalysisRuleRequest
    {
        ConfiguredTableIdentifier = "some example string",
        AnalysisRuleType = AnalysisRuleTypeVariantUrhsjb.Aggregation,
    });
    // TODO: Handle 'response' of type GetConfiguredTableAnalysisRuleOutput
}
catch (ApiException<GetConfiguredTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfiguredTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/GetConfiguredTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfiguredTableAnalysisRuleOutput](src/AmazonCleanRooms/Models/GetConfiguredTableAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetConfiguredTableAnalysisRuleError](src/AmazonCleanRooms/Errors/GetConfiguredTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfiguredTableAssociationAnalysisRuleOutput&gt; GetConfiguredTableAssociationAnalysisRule(GetConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the analysis rule for a configured table association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.GetConfiguredTableAssociationAnalysisRule(
        new GetConfiguredTableAssociationAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            ConfiguredTableAssociationIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeVariantUrhsjb.Aggregation,
        });
    // TODO: Handle 'response' of type GetConfiguredTableAssociationAnalysisRuleOutput
}
catch (ApiException<GetConfiguredTableAssociationAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfiguredTableAssociationAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/GetConfiguredTableAssociationAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfiguredTableAssociationAnalysisRuleOutput](src/AmazonCleanRooms/Models/GetConfiguredTableAssociationAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetConfiguredTableAssociationAnalysisRuleError](src/AmazonCleanRooms/Errors/GetConfiguredTableAssociationAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIntermediateTableAnalysisRuleOutput&gt; GetIntermediateTableAnalysisRule(GetIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the analysis rule for an intermediate table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.GetIntermediateTableAnalysisRule(
        new GetIntermediateTableAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            IntermediateTableIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeWithoutAggregation.Custom,
        });
    // TODO: Handle 'response' of type GetIntermediateTableAnalysisRuleOutput
}
catch (ApiException<GetIntermediateTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntermediateTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/GetIntermediateTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIntermediateTableAnalysisRuleOutput](src/AmazonCleanRooms/Models/GetIntermediateTableAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetIntermediateTableAnalysisRuleError](src/AmazonCleanRooms/Errors/GetIntermediateTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSchemaAnalysisRuleOutput&gt; GetSchemaAnalysisRule(GetSchemaAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a schema analysis rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.GetSchemaAnalysisRule(new GetSchemaAnalysisRuleRequest
    {
        CollaborationIdentifier = "some example string",
        Name = "some example string",
        Type = TypeGetSchemaAnalysisRule.Aggregation,
    });
    // TODO: Handle 'response' of type GetSchemaAnalysisRuleOutput
}
catch (ApiException<GetSchemaAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSchemaAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/GetSchemaAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSchemaAnalysisRuleOutput](src/AmazonCleanRooms/Models/GetSchemaAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetSchemaAnalysisRuleError](src/AmazonCleanRooms/Errors/GetSchemaAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfiguredTableAnalysisRuleOutput&gt; UpdateConfiguredTableAnalysisRule(UpdateConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a configured table analysis rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.UpdateConfiguredTableAnalysisRule(
        new UpdateConfiguredTableAnalysisRuleRequest
        {
            ConfiguredTableIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeVariantUrhsjb.Aggregation,
        });
    // TODO: Handle 'response' of type UpdateConfiguredTableAnalysisRuleOutput
}
catch (ApiException<UpdateConfiguredTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfiguredTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/UpdateConfiguredTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfiguredTableAnalysisRuleOutput](src/AmazonCleanRooms/Models/UpdateConfiguredTableAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateConfiguredTableAnalysisRuleError](src/AmazonCleanRooms/Errors/UpdateConfiguredTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfiguredTableAssociationAnalysisRuleOutput&gt; UpdateConfiguredTableAssociationAnalysisRule(UpdateConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the analysis rule for a configured table association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.UpdateConfiguredTableAssociationAnalysisRule(
        new UpdateConfiguredTableAssociationAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            ConfiguredTableAssociationIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeVariantUrhsjb.Aggregation,
        });
    // TODO: Handle 'response' of type UpdateConfiguredTableAssociationAnalysisRuleOutput
}
catch (ApiException<UpdateConfiguredTableAssociationAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfiguredTableAssociationAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/UpdateConfiguredTableAssociationAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfiguredTableAssociationAnalysisRuleOutput](src/AmazonCleanRooms/Models/UpdateConfiguredTableAssociationAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateConfiguredTableAssociationAnalysisRuleError](src/AmazonCleanRooms/Errors/UpdateConfiguredTableAssociationAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIntermediateTableAnalysisRuleOutput&gt; UpdateIntermediateTableAnalysisRule(UpdateIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the analysis rule policy for an intermediate table. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalysisruleApi.UpdateIntermediateTableAnalysisRule(
        new UpdateIntermediateTableAnalysisRuleRequest
        {
            MembershipIdentifier = "some example string",
            IntermediateTableIdentifier = "some example string",
            AnalysisRuleType = AnalysisRuleTypeWithoutAggregation.Custom,
        });
    // TODO: Handle 'response' of type UpdateIntermediateTableAnalysisRuleOutput
}
catch (ApiException<UpdateIntermediateTableAnalysisRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIntermediateTableAnalysisRuleRequest](src/AmazonCleanRooms/Requests/AnalysisruleApi/UpdateIntermediateTableAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIntermediateTableAnalysisRuleOutput](src/AmazonCleanRooms/Models/UpdateIntermediateTableAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateIntermediateTableAnalysisRuleError](src/AmazonCleanRooms/Errors/UpdateIntermediateTableAnalysisRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Analysistemplates

> Source: [Analysistemplates](src/AmazonCleanRooms/Api/Analysistemplates.cs)

<details>
<summary><code>Task&lt;CreateAnalysisTemplateOutput&gt; CreateAnalysisTemplate(CreateAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new analysis template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.CreateAnalysisTemplate(new CreateAnalysisTemplateRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateAnalysisTemplateOutput
}
catch (ApiException<CreateAnalysisTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnalysisTemplateRequest](src/AmazonCleanRooms/Requests/Analysistemplates/CreateAnalysisTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAnalysisTemplateOutput](src/AmazonCleanRooms/Models/CreateAnalysisTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateAnalysisTemplateError](src/AmazonCleanRooms/Errors/CreateAnalysisTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAnalysisTemplate(DeleteAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an analysis template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.DeleteAnalysisTemplate(new DeleteAnalysisTemplateRequest
    {
        MembershipIdentifier = "some example string",
        AnalysisTemplateIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAnalysisTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnalysisTemplateRequest](src/AmazonCleanRooms/Requests/Analysistemplates/DeleteAnalysisTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteAnalysisTemplateError](src/AmazonCleanRooms/Errors/DeleteAnalysisTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAnalysisTemplateOutput&gt; GetAnalysisTemplate(GetAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an analysis template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.GetAnalysisTemplate(new GetAnalysisTemplateRequest
    {
        MembershipIdentifier = "some example string",
        AnalysisTemplateIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetAnalysisTemplateOutput
}
catch (ApiException<GetAnalysisTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnalysisTemplateRequest](src/AmazonCleanRooms/Requests/Analysistemplates/GetAnalysisTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnalysisTemplateOutput](src/AmazonCleanRooms/Models/GetAnalysisTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetAnalysisTemplateError](src/AmazonCleanRooms/Errors/GetAnalysisTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCollaborationAnalysisTemplateOutput&gt; GetCollaborationAnalysisTemplate(GetCollaborationAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an analysis template within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.GetCollaborationAnalysisTemplate(
        new GetCollaborationAnalysisTemplateRequest
        {
            CollaborationIdentifier = "some example string",
            AnalysisTemplateArn = "some example string",
        });
    // TODO: Handle 'response' of type GetCollaborationAnalysisTemplateOutput
}
catch (ApiException<GetCollaborationAnalysisTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCollaborationAnalysisTemplateRequest](src/AmazonCleanRooms/Requests/Analysistemplates/GetCollaborationAnalysisTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCollaborationAnalysisTemplateOutput](src/AmazonCleanRooms/Models/GetCollaborationAnalysisTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetCollaborationAnalysisTemplateError](src/AmazonCleanRooms/Errors/GetCollaborationAnalysisTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnalysisTemplatesOutput&gt; ListAnalysisTemplates(ListAnalysisTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists analysis templates that the caller owns.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.ListAnalysisTemplates(new ListAnalysisTemplatesRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAnalysisTemplatesOutput
}
catch (ApiException<ListAnalysisTemplatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnalysisTemplatesRequest](src/AmazonCleanRooms/Requests/Analysistemplates/ListAnalysisTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnalysisTemplatesOutput](src/AmazonCleanRooms/Models/ListAnalysisTemplatesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListAnalysisTemplatesError](src/AmazonCleanRooms/Errors/ListAnalysisTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationAnalysisTemplatesOutput&gt; ListCollaborationAnalysisTemplates(ListCollaborationAnalysisTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists analysis templates within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.ListCollaborationAnalysisTemplates(
        new ListCollaborationAnalysisTemplatesRequest { CollaborationIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListCollaborationAnalysisTemplatesOutput
}
catch (ApiException<ListCollaborationAnalysisTemplatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationAnalysisTemplatesRequest](src/AmazonCleanRooms/Requests/Analysistemplates/ListCollaborationAnalysisTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationAnalysisTemplatesOutput](src/AmazonCleanRooms/Models/ListCollaborationAnalysisTemplatesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationAnalysisTemplatesError](src/AmazonCleanRooms/Errors/ListCollaborationAnalysisTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAnalysisTemplateOutput&gt; UpdateAnalysisTemplate(UpdateAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the analysis template metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analysistemplates.UpdateAnalysisTemplate(new UpdateAnalysisTemplateRequest
    {
        MembershipIdentifier = "some example string",
        AnalysisTemplateIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAnalysisTemplateOutput
}
catch (ApiException<UpdateAnalysisTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnalysisTemplateRequest](src/AmazonCleanRooms/Requests/Analysistemplates/UpdateAnalysisTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAnalysisTemplateOutput](src/AmazonCleanRooms/Models/UpdateAnalysisTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateAnalysisTemplateError](src/AmazonCleanRooms/Errors/UpdateAnalysisTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Changerequests

> Source: [Changerequests](src/AmazonCleanRooms/Api/Changerequests.cs)

<details>
<summary><code>Task&lt;CreateCollaborationChangeRequestOutput&gt; CreateCollaborationChangeRequest(CreateCollaborationChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new change request to modify an existing collaboration. This enables post-creation modifications to collaborations through a structured API-driven approach.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Changerequests.CreateCollaborationChangeRequest(new CreateCollaborationChangeRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateCollaborationChangeRequestOutput
}
catch (ApiException<CreateCollaborationChangeRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCollaborationChangeRequest](src/AmazonCleanRooms/Requests/Changerequests/CreateCollaborationChangeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCollaborationChangeRequestOutput](src/AmazonCleanRooms/Models/CreateCollaborationChangeRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateCollaborationChangeRequestError](src/AmazonCleanRooms/Errors/CreateCollaborationChangeRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCollaborationChangeRequestOutput&gt; GetCollaborationChangeRequest(GetCollaborationChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific collaboration change request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Changerequests.GetCollaborationChangeRequest(new GetCollaborationChangeRequest
    {
        CollaborationIdentifier = "some example string",
        ChangeRequestIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetCollaborationChangeRequestOutput
}
catch (ApiException<GetCollaborationChangeRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCollaborationChangeRequest](src/AmazonCleanRooms/Requests/Changerequests/GetCollaborationChangeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCollaborationChangeRequestOutput](src/AmazonCleanRooms/Models/GetCollaborationChangeRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetCollaborationChangeRequestError](src/AmazonCleanRooms/Errors/GetCollaborationChangeRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationChangeRequestsOutput&gt; ListCollaborationChangeRequests(ListCollaborationChangeRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all change requests for a collaboration with pagination support. Returns change requests sorted by creation time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Changerequests.ListCollaborationChangeRequests(
        new ListCollaborationChangeRequestsRequest { CollaborationIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListCollaborationChangeRequestsOutput
}
catch (ApiException<ListCollaborationChangeRequestsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationChangeRequestsRequest](src/AmazonCleanRooms/Requests/Changerequests/ListCollaborationChangeRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationChangeRequestsOutput](src/AmazonCleanRooms/Models/ListCollaborationChangeRequestsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationChangeRequestsError](src/AmazonCleanRooms/Errors/ListCollaborationChangeRequestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCollaborationChangeRequestOutput&gt; UpdateCollaborationChangeRequest(UpdateCollaborationChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing collaboration change request. This operation allows approval actions for pending change requests in collaborations (APPROVE, DENY, CANCEL, COMMIT). For change requests without automatic approval, a member in the collaboration can manually APPROVE or DENY a change request. The collaboration owner can manually CANCEL or COMMIT a change request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Changerequests.UpdateCollaborationChangeRequest(new UpdateCollaborationChangeRequest
    {
        CollaborationIdentifier = "some example string",
        ChangeRequestIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCollaborationChangeRequestOutput
}
catch (ApiException<UpdateCollaborationChangeRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCollaborationChangeRequest](src/AmazonCleanRooms/Requests/Changerequests/UpdateCollaborationChangeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCollaborationChangeRequestOutput](src/AmazonCleanRooms/Models/UpdateCollaborationChangeRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateCollaborationChangeRequestError](src/AmazonCleanRooms/Errors/UpdateCollaborationChangeRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Collaborations

> Source: [Collaborations](src/AmazonCleanRooms/Api/Collaborations.cs)

<details>
<summary><code>Task&lt;CreateCollaborationOutput&gt; CreateCollaboration(CreateCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Collaborations.CreateCollaboration(new CreateCollaborationRequest());
    // TODO: Handle 'response' of type CreateCollaborationOutput
}
catch (ApiException<CreateCollaborationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCollaborationRequest](src/AmazonCleanRooms/Requests/Collaborations/CreateCollaborationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCollaborationOutput](src/AmazonCleanRooms/Models/CreateCollaborationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateCollaborationError](src/AmazonCleanRooms/Errors/CreateCollaborationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCollaboration(DeleteCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a collaboration. It can only be called by the collaboration owner.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Collaborations.DeleteCollaboration(new DeleteCollaborationRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCollaborationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCollaborationRequest](src/AmazonCleanRooms/Requests/Collaborations/DeleteCollaborationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteCollaborationError](src/AmazonCleanRooms/Errors/DeleteCollaborationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCollaborationOutput&gt; GetCollaboration(GetCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns metadata about a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Collaborations.GetCollaboration(new GetCollaborationRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetCollaborationOutput
}
catch (ApiException<GetCollaborationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCollaborationRequest](src/AmazonCleanRooms/Requests/Collaborations/GetCollaborationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCollaborationOutput](src/AmazonCleanRooms/Models/GetCollaborationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetCollaborationError](src/AmazonCleanRooms/Errors/GetCollaborationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationsOutput&gt; ListCollaborations(ListCollaborationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists collaborations the caller owns, is active in, or has been invited to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Collaborations.ListCollaborations(new ListCollaborationsRequest());
    // TODO: Handle 'response' of type ListCollaborationsOutput
}
catch (ApiException<ListCollaborationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationsRequest](src/AmazonCleanRooms/Requests/Collaborations/ListCollaborationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationsOutput](src/AmazonCleanRooms/Models/ListCollaborationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationsError](src/AmazonCleanRooms/Errors/ListCollaborationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCollaborationOutput&gt; UpdateCollaboration(UpdateCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates collaboration metadata and can only be called by the collaboration owner.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Collaborations.UpdateCollaboration(new UpdateCollaborationRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCollaborationOutput
}
catch (ApiException<UpdateCollaborationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCollaborationRequest](src/AmazonCleanRooms/Requests/Collaborations/UpdateCollaborationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCollaborationOutput](src/AmazonCleanRooms/Models/UpdateCollaborationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateCollaborationError](src/AmazonCleanRooms/Errors/UpdateCollaborationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConfiguredTables

> Source: [ConfiguredTables](src/AmazonCleanRooms/Api/ConfiguredTables.cs)

<details>
<summary><code>Task&lt;CreateConfiguredTableOutput&gt; CreateConfiguredTable(CreateConfiguredTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new configured table resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfiguredTables.CreateConfiguredTable(new CreateConfiguredTableRequest());
    // TODO: Handle 'response' of type CreateConfiguredTableOutput
}
catch (ApiException<CreateConfiguredTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfiguredTableRequest](src/AmazonCleanRooms/Requests/ConfiguredTables/CreateConfiguredTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfiguredTableOutput](src/AmazonCleanRooms/Models/CreateConfiguredTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateConfiguredTableError](src/AmazonCleanRooms/Errors/CreateConfiguredTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConfiguredTable(DeleteConfiguredTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a configured table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfiguredTables.DeleteConfiguredTable(new DeleteConfiguredTableRequest
    {
        ConfiguredTableIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConfiguredTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfiguredTableRequest](src/AmazonCleanRooms/Requests/ConfiguredTables/DeleteConfiguredTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteConfiguredTableError](src/AmazonCleanRooms/Errors/DeleteConfiguredTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfiguredTableOutput&gt; GetConfiguredTable(GetConfiguredTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a configured table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfiguredTables.GetConfiguredTable(new GetConfiguredTableRequest
    {
        ConfiguredTableIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetConfiguredTableOutput
}
catch (ApiException<GetConfiguredTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfiguredTableRequest](src/AmazonCleanRooms/Requests/ConfiguredTables/GetConfiguredTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfiguredTableOutput](src/AmazonCleanRooms/Models/GetConfiguredTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetConfiguredTableError](src/AmazonCleanRooms/Errors/GetConfiguredTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfiguredTablesOutput&gt; ListConfiguredTables(ListConfiguredTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists configured tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfiguredTables.ListConfiguredTables(new ListConfiguredTablesRequest());
    // TODO: Handle 'response' of type ListConfiguredTablesOutput
}
catch (ApiException<ListConfiguredTablesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfiguredTablesRequest](src/AmazonCleanRooms/Requests/ConfiguredTables/ListConfiguredTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfiguredTablesOutput](src/AmazonCleanRooms/Models/ListConfiguredTablesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListConfiguredTablesError](src/AmazonCleanRooms/Errors/ListConfiguredTablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfiguredTableOutput&gt; UpdateConfiguredTable(UpdateConfiguredTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a configured table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfiguredTables.UpdateConfiguredTable(new UpdateConfiguredTableRequest
    {
        ConfiguredTableIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConfiguredTableOutput
}
catch (ApiException<UpdateConfiguredTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfiguredTableRequest](src/AmazonCleanRooms/Requests/ConfiguredTables/UpdateConfiguredTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfiguredTableOutput](src/AmazonCleanRooms/Models/UpdateConfiguredTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateConfiguredTableError](src/AmazonCleanRooms/Errors/UpdateConfiguredTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Configuredaudiencemodelassociations

> Source: [Configuredaudiencemodelassociations](src/AmazonCleanRooms/Api/Configuredaudiencemodelassociations.cs)

<details>
<summary><code>Task&lt;CreateConfiguredAudienceModelAssociationOutput&gt; CreateConfiguredAudienceModelAssociation(CreateConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details necessary to create a configured audience model association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.CreateConfiguredAudienceModelAssociation(
        new CreateConfiguredAudienceModelAssociationRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreateConfiguredAudienceModelAssociationOutput
}
catch (ApiException<CreateConfiguredAudienceModelAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfiguredAudienceModelAssociationRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/CreateConfiguredAudienceModelAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfiguredAudienceModelAssociationOutput](src/AmazonCleanRooms/Models/CreateConfiguredAudienceModelAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateConfiguredAudienceModelAssociationError](src/AmazonCleanRooms/Errors/CreateConfiguredAudienceModelAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConfiguredAudienceModelAssociation(DeleteConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the information necessary to delete a configured audience model association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.DeleteConfiguredAudienceModelAssociation(
        new DeleteConfiguredAudienceModelAssociationRequest
        {
            ConfiguredAudienceModelAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConfiguredAudienceModelAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfiguredAudienceModelAssociationRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/DeleteConfiguredAudienceModelAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteConfiguredAudienceModelAssociationError](src/AmazonCleanRooms/Errors/DeleteConfiguredAudienceModelAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCollaborationConfiguredAudienceModelAssociationOutput&gt; GetCollaborationConfiguredAudienceModelAssociation(GetCollaborationConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a configured audience model association within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.GetCollaborationConfiguredAudienceModelAssociation(
        new GetCollaborationConfiguredAudienceModelAssociationRequest
        {
            CollaborationIdentifier = "some example string",
            ConfiguredAudienceModelAssociationIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetCollaborationConfiguredAudienceModelAssociationOutput
}
catch (ApiException<GetCollaborationConfiguredAudienceModelAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCollaborationConfiguredAudienceModelAssociationRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/GetCollaborationConfiguredAudienceModelAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCollaborationConfiguredAudienceModelAssociationOutput](src/AmazonCleanRooms/Models/GetCollaborationConfiguredAudienceModelAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetCollaborationConfiguredAudienceModelAssociationError](src/AmazonCleanRooms/Errors/GetCollaborationConfiguredAudienceModelAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfiguredAudienceModelAssociationOutput&gt; GetConfiguredAudienceModelAssociation(GetConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a configured audience model association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.GetConfiguredAudienceModelAssociation(
        new GetConfiguredAudienceModelAssociationRequest
        {
            ConfiguredAudienceModelAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetConfiguredAudienceModelAssociationOutput
}
catch (ApiException<GetConfiguredAudienceModelAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfiguredAudienceModelAssociationRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/GetConfiguredAudienceModelAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfiguredAudienceModelAssociationOutput](src/AmazonCleanRooms/Models/GetConfiguredAudienceModelAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetConfiguredAudienceModelAssociationError](src/AmazonCleanRooms/Errors/GetConfiguredAudienceModelAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationConfiguredAudienceModelAssociationsOutput&gt; ListCollaborationConfiguredAudienceModelAssociations(ListCollaborationConfiguredAudienceModelAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists configured audience model associations within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.ListCollaborationConfiguredAudienceModelAssociations(
        new ListCollaborationConfiguredAudienceModelAssociationsRequest
        {
            CollaborationIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type ListCollaborationConfiguredAudienceModelAssociationsOutput
}
catch (ApiException<ListCollaborationConfiguredAudienceModelAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationConfiguredAudienceModelAssociationsRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/ListCollaborationConfiguredAudienceModelAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationConfiguredAudienceModelAssociationsOutput](src/AmazonCleanRooms/Models/ListCollaborationConfiguredAudienceModelAssociationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationConfiguredAudienceModelAssociationsError](src/AmazonCleanRooms/Errors/ListCollaborationConfiguredAudienceModelAssociationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfiguredAudienceModelAssociationsOutput&gt; ListConfiguredAudienceModelAssociations(ListConfiguredAudienceModelAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about requested configured audience model associations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.ListConfiguredAudienceModelAssociations(
        new ListConfiguredAudienceModelAssociationsRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListConfiguredAudienceModelAssociationsOutput
}
catch (ApiException<ListConfiguredAudienceModelAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfiguredAudienceModelAssociationsRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/ListConfiguredAudienceModelAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfiguredAudienceModelAssociationsOutput](src/AmazonCleanRooms/Models/ListConfiguredAudienceModelAssociationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListConfiguredAudienceModelAssociationsError](src/AmazonCleanRooms/Errors/ListConfiguredAudienceModelAssociationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfiguredAudienceModelAssociationOutput&gt; UpdateConfiguredAudienceModelAssociation(UpdateConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details necessary to update a configured audience model association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredaudiencemodelassociations.UpdateConfiguredAudienceModelAssociation(
        new UpdateConfiguredAudienceModelAssociationRequest
        {
            ConfiguredAudienceModelAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type UpdateConfiguredAudienceModelAssociationOutput
}
catch (ApiException<UpdateConfiguredAudienceModelAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfiguredAudienceModelAssociationRequest](src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/UpdateConfiguredAudienceModelAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfiguredAudienceModelAssociationOutput](src/AmazonCleanRooms/Models/UpdateConfiguredAudienceModelAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateConfiguredAudienceModelAssociationError](src/AmazonCleanRooms/Errors/UpdateConfiguredAudienceModelAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Configuredtableassociations

> Source: [Configuredtableassociations](src/AmazonCleanRooms/Api/Configuredtableassociations.cs)

<details>
<summary><code>Task&lt;CreateConfiguredTableAssociationOutput&gt; CreateConfiguredTableAssociation(CreateConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a configured table association. A configured table association links a configured table with a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredtableassociations.CreateConfiguredTableAssociation(
        new CreateConfiguredTableAssociationRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreateConfiguredTableAssociationOutput
}
catch (ApiException<CreateConfiguredTableAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfiguredTableAssociationRequest](src/AmazonCleanRooms/Requests/Configuredtableassociations/CreateConfiguredTableAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfiguredTableAssociationOutput](src/AmazonCleanRooms/Models/CreateConfiguredTableAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateConfiguredTableAssociationError](src/AmazonCleanRooms/Errors/CreateConfiguredTableAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConfiguredTableAssociation(DeleteConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a configured table association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredtableassociations.DeleteConfiguredTableAssociation(
        new DeleteConfiguredTableAssociationRequest
        {
            ConfiguredTableAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConfiguredTableAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfiguredTableAssociationRequest](src/AmazonCleanRooms/Requests/Configuredtableassociations/DeleteConfiguredTableAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteConfiguredTableAssociationError](src/AmazonCleanRooms/Errors/DeleteConfiguredTableAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfiguredTableAssociationOutput&gt; GetConfiguredTableAssociation(GetConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a configured table association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredtableassociations.GetConfiguredTableAssociation(
        new GetConfiguredTableAssociationRequest
        {
            ConfiguredTableAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetConfiguredTableAssociationOutput
}
catch (ApiException<GetConfiguredTableAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfiguredTableAssociationRequest](src/AmazonCleanRooms/Requests/Configuredtableassociations/GetConfiguredTableAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfiguredTableAssociationOutput](src/AmazonCleanRooms/Models/GetConfiguredTableAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetConfiguredTableAssociationError](src/AmazonCleanRooms/Errors/GetConfiguredTableAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfiguredTableAssociationsOutput&gt; ListConfiguredTableAssociations(ListConfiguredTableAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists configured table associations for a membership.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredtableassociations.ListConfiguredTableAssociations(
        new ListConfiguredTableAssociationsRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListConfiguredTableAssociationsOutput
}
catch (ApiException<ListConfiguredTableAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfiguredTableAssociationsRequest](src/AmazonCleanRooms/Requests/Configuredtableassociations/ListConfiguredTableAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfiguredTableAssociationsOutput](src/AmazonCleanRooms/Models/ListConfiguredTableAssociationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListConfiguredTableAssociationsError](src/AmazonCleanRooms/Errors/ListConfiguredTableAssociationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfiguredTableAssociationOutput&gt; UpdateConfiguredTableAssociation(UpdateConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a configured table association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configuredtableassociations.UpdateConfiguredTableAssociation(
        new UpdateConfiguredTableAssociationRequest
        {
            ConfiguredTableAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type UpdateConfiguredTableAssociationOutput
}
catch (ApiException<UpdateConfiguredTableAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfiguredTableAssociationRequest](src/AmazonCleanRooms/Requests/Configuredtableassociations/UpdateConfiguredTableAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfiguredTableAssociationOutput](src/AmazonCleanRooms/Models/UpdateConfiguredTableAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateConfiguredTableAssociationError](src/AmazonCleanRooms/Errors/UpdateConfiguredTableAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Idmappingtables

> Source: [Idmappingtables](src/AmazonCleanRooms/Api/Idmappingtables.cs)

<details>
<summary><code>Task&lt;CreateIdMappingTableOutput&gt; CreateIdMappingTable(CreateIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an ID mapping table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingtables.CreateIdMappingTable(new CreateIdMappingTableRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateIdMappingTableOutput
}
catch (ApiException<CreateIdMappingTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIdMappingTableRequest](src/AmazonCleanRooms/Requests/Idmappingtables/CreateIdMappingTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIdMappingTableOutput](src/AmazonCleanRooms/Models/CreateIdMappingTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateIdMappingTableError](src/AmazonCleanRooms/Errors/CreateIdMappingTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIdMappingTable(DeleteIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an ID mapping table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingtables.DeleteIdMappingTable(new DeleteIdMappingTableRequest
    {
        IdMappingTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIdMappingTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdMappingTableRequest](src/AmazonCleanRooms/Requests/Idmappingtables/DeleteIdMappingTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteIdMappingTableError](src/AmazonCleanRooms/Errors/DeleteIdMappingTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIdMappingTableOutput&gt; GetIdMappingTable(GetIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an ID mapping table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingtables.GetIdMappingTable(new GetIdMappingTableRequest
    {
        IdMappingTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetIdMappingTableOutput
}
catch (ApiException<GetIdMappingTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdMappingTableRequest](src/AmazonCleanRooms/Requests/Idmappingtables/GetIdMappingTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIdMappingTableOutput](src/AmazonCleanRooms/Models/GetIdMappingTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetIdMappingTableError](src/AmazonCleanRooms/Errors/GetIdMappingTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdMappingTablesOutput&gt; ListIdMappingTables(ListIdMappingTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of ID mapping tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingtables.ListIdMappingTables(new ListIdMappingTablesRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListIdMappingTablesOutput
}
catch (ApiException<ListIdMappingTablesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdMappingTablesRequest](src/AmazonCleanRooms/Requests/Idmappingtables/ListIdMappingTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdMappingTablesOutput](src/AmazonCleanRooms/Models/ListIdMappingTablesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListIdMappingTablesError](src/AmazonCleanRooms/Errors/ListIdMappingTablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIdMappingTableOutput&gt; UpdateIdMappingTable(UpdateIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details that are necessary to update an ID mapping table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idmappingtables.UpdateIdMappingTable(new UpdateIdMappingTableRequest
    {
        IdMappingTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateIdMappingTableOutput
}
catch (ApiException<UpdateIdMappingTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdMappingTableRequest](src/AmazonCleanRooms/Requests/Idmappingtables/UpdateIdMappingTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIdMappingTableOutput](src/AmazonCleanRooms/Models/UpdateIdMappingTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateIdMappingTableError](src/AmazonCleanRooms/Errors/UpdateIdMappingTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Idnamespaceassociations

> Source: [Idnamespaceassociations](src/AmazonCleanRooms/Api/Idnamespaceassociations.cs)

<details>
<summary><code>Task&lt;CreateIdNamespaceAssociationOutput&gt; CreateIdNamespaceAssociation(CreateIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an ID namespace association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.CreateIdNamespaceAssociation(
        new CreateIdNamespaceAssociationRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreateIdNamespaceAssociationOutput
}
catch (ApiException<CreateIdNamespaceAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIdNamespaceAssociationRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/CreateIdNamespaceAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIdNamespaceAssociationOutput](src/AmazonCleanRooms/Models/CreateIdNamespaceAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateIdNamespaceAssociationError](src/AmazonCleanRooms/Errors/CreateIdNamespaceAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIdNamespaceAssociation(DeleteIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an ID namespace association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.DeleteIdNamespaceAssociation(
        new DeleteIdNamespaceAssociationRequest
        {
            IdNamespaceAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIdNamespaceAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdNamespaceAssociationRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/DeleteIdNamespaceAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteIdNamespaceAssociationError](src/AmazonCleanRooms/Errors/DeleteIdNamespaceAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCollaborationIdNamespaceAssociationOutput&gt; GetCollaborationIdNamespaceAssociation(GetCollaborationIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an ID namespace association from a specific collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.GetCollaborationIdNamespaceAssociation(
        new GetCollaborationIdNamespaceAssociationRequest
        {
            CollaborationIdentifier = "some example string",
            IdNamespaceAssociationIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetCollaborationIdNamespaceAssociationOutput
}
catch (ApiException<GetCollaborationIdNamespaceAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCollaborationIdNamespaceAssociationRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/GetCollaborationIdNamespaceAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCollaborationIdNamespaceAssociationOutput](src/AmazonCleanRooms/Models/GetCollaborationIdNamespaceAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetCollaborationIdNamespaceAssociationError](src/AmazonCleanRooms/Errors/GetCollaborationIdNamespaceAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIdNamespaceAssociationOutput&gt; GetIdNamespaceAssociation(GetIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an ID namespace association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.GetIdNamespaceAssociation(new GetIdNamespaceAssociationRequest
    {
        IdNamespaceAssociationIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetIdNamespaceAssociationOutput
}
catch (ApiException<GetIdNamespaceAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdNamespaceAssociationRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/GetIdNamespaceAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIdNamespaceAssociationOutput](src/AmazonCleanRooms/Models/GetIdNamespaceAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetIdNamespaceAssociationError](src/AmazonCleanRooms/Errors/GetIdNamespaceAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationIdNamespaceAssociationsOutput&gt; ListCollaborationIdNamespaceAssociations(ListCollaborationIdNamespaceAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the ID namespace associations in a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.ListCollaborationIdNamespaceAssociations(
        new ListCollaborationIdNamespaceAssociationsRequest { CollaborationIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListCollaborationIdNamespaceAssociationsOutput
}
catch (ApiException<ListCollaborationIdNamespaceAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationIdNamespaceAssociationsRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/ListCollaborationIdNamespaceAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationIdNamespaceAssociationsOutput](src/AmazonCleanRooms/Models/ListCollaborationIdNamespaceAssociationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationIdNamespaceAssociationsError](src/AmazonCleanRooms/Errors/ListCollaborationIdNamespaceAssociationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdNamespaceAssociationsOutput&gt; ListIdNamespaceAssociations(ListIdNamespaceAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of ID namespace associations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.ListIdNamespaceAssociations(
        new ListIdNamespaceAssociationsRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListIdNamespaceAssociationsOutput
}
catch (ApiException<ListIdNamespaceAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdNamespaceAssociationsRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/ListIdNamespaceAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdNamespaceAssociationsOutput](src/AmazonCleanRooms/Models/ListIdNamespaceAssociationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListIdNamespaceAssociationsError](src/AmazonCleanRooms/Errors/ListIdNamespaceAssociationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIdNamespaceAssociationOutput&gt; UpdateIdNamespaceAssociation(UpdateIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details that are necessary to update an ID namespace association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Idnamespaceassociations.UpdateIdNamespaceAssociation(
        new UpdateIdNamespaceAssociationRequest
        {
            IdNamespaceAssociationIdentifier = "some example string",
            MembershipIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type UpdateIdNamespaceAssociationOutput
}
catch (ApiException<UpdateIdNamespaceAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdNamespaceAssociationRequest](src/AmazonCleanRooms/Requests/Idnamespaceassociations/UpdateIdNamespaceAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIdNamespaceAssociationOutput](src/AmazonCleanRooms/Models/UpdateIdNamespaceAssociationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateIdNamespaceAssociationError](src/AmazonCleanRooms/Errors/UpdateIdNamespaceAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Intermediatetables

> Source: [Intermediatetables](src/AmazonCleanRooms/Api/Intermediatetables.cs)

<details>
<summary><code>Task&lt;CreateIntermediateTableOutput&gt; CreateIntermediateTable(CreateIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an intermediate table in a membership. The intermediate table is owned by the member with the CAN_QUERY ability. To populate the table with results, use PopulateIntermediateTable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Intermediatetables.CreateIntermediateTable(new CreateIntermediateTableRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateIntermediateTableOutput
}
catch (ApiException<CreateIntermediateTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIntermediateTableRequest](src/AmazonCleanRooms/Requests/Intermediatetables/CreateIntermediateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIntermediateTableOutput](src/AmazonCleanRooms/Models/CreateIntermediateTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateIntermediateTableError](src/AmazonCleanRooms/Errors/CreateIntermediateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIntermediateTable(DeleteIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an intermediate table. The delete is idempotent. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Intermediatetables.DeleteIntermediateTable(new DeleteIntermediateTableRequest
    {
        MembershipIdentifier = "some example string",
        IntermediateTableIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIntermediateTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIntermediateTableRequest](src/AmazonCleanRooms/Requests/Intermediatetables/DeleteIntermediateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteIntermediateTableError](src/AmazonCleanRooms/Errors/DeleteIntermediateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIntermediateTableOutput&gt; GetIntermediateTable(GetIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an intermediate table. Returns the full details of the intermediate table, including schema, table dependencies, inherited constraints, child resources, and status. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Intermediatetables.GetIntermediateTable(new GetIntermediateTableRequest
    {
        IntermediateTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetIntermediateTableOutput
}
catch (ApiException<GetIntermediateTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntermediateTableRequest](src/AmazonCleanRooms/Requests/Intermediatetables/GetIntermediateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIntermediateTableOutput](src/AmazonCleanRooms/Models/GetIntermediateTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetIntermediateTableError](src/AmazonCleanRooms/Errors/GetIntermediateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIntermediateTablesOutput&gt; ListIntermediateTables(ListIntermediateTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists intermediate tables owned by the caller in a membership. We recommend using pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Intermediatetables.ListIntermediateTables(new ListIntermediateTablesRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListIntermediateTablesOutput
}
catch (ApiException<ListIntermediateTablesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIntermediateTablesRequest](src/AmazonCleanRooms/Requests/Intermediatetables/ListIntermediateTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIntermediateTablesOutput](src/AmazonCleanRooms/Models/ListIntermediateTablesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListIntermediateTablesError](src/AmazonCleanRooms/Errors/ListIntermediateTablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIntermediateTableOutput&gt; UpdateIntermediateTable(UpdateIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an intermediate table. You can update the description, KMS key ARN, and column types of existing columns. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Intermediatetables.UpdateIntermediateTable(new UpdateIntermediateTableRequest
    {
        IntermediateTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateIntermediateTableOutput
}
catch (ApiException<UpdateIntermediateTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIntermediateTableRequest](src/AmazonCleanRooms/Requests/Intermediatetables/UpdateIntermediateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIntermediateTableOutput](src/AmazonCleanRooms/Models/UpdateIntermediateTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateIntermediateTableError](src/AmazonCleanRooms/Errors/UpdateIntermediateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Memberships

> Source: [Memberships](src/AmazonCleanRooms/Api/Memberships.cs)

<details>
<summary><code>Task&lt;CreateMembershipOutput&gt; CreateMembership(CreateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a membership for a specific collaboration identifier and joins the collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memberships.CreateMembership(new CreateMembershipRequest());
    // TODO: Handle 'response' of type CreateMembershipOutput
}
catch (ApiException<CreateMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMembershipRequest](src/AmazonCleanRooms/Requests/Memberships/CreateMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMembershipOutput](src/AmazonCleanRooms/Models/CreateMembershipOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreateMembershipError](src/AmazonCleanRooms/Errors/CreateMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMembership(DeleteMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified membership. All resources under a membership must be deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memberships.DeleteMembership(new DeleteMembershipRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMembershipRequest](src/AmazonCleanRooms/Requests/Memberships/DeleteMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteMembershipError](src/AmazonCleanRooms/Errors/DeleteMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMembershipOutput&gt; GetMembership(GetMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a specified membership for an identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memberships.GetMembership(new GetMembershipRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetMembershipOutput
}
catch (ApiException<GetMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembershipRequest](src/AmazonCleanRooms/Requests/Memberships/GetMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMembershipOutput](src/AmazonCleanRooms/Models/GetMembershipOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetMembershipError](src/AmazonCleanRooms/Errors/GetMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembershipsOutput&gt; ListMemberships(ListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all memberships resources within the caller's account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memberships.ListMemberships(new ListMembershipsRequest());
    // TODO: Handle 'response' of type ListMembershipsOutput
}
catch (ApiException<ListMembershipsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembershipsRequest](src/AmazonCleanRooms/Requests/Memberships/ListMembershipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembershipsOutput](src/AmazonCleanRooms/Models/ListMembershipsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListMembershipsError](src/AmazonCleanRooms/Errors/ListMembershipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMembershipOutput&gt; UpdateMembership(UpdateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a membership.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memberships.UpdateMembership(new UpdateMembershipRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMembershipOutput
}
catch (ApiException<UpdateMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMembershipRequest](src/AmazonCleanRooms/Requests/Memberships/UpdateMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMembershipOutput](src/AmazonCleanRooms/Models/UpdateMembershipOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateMembershipError](src/AmazonCleanRooms/Errors/UpdateMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCleanRooms/Api/Operations.cs)

<details>
<summary><code>Task&lt;BatchGetCollaborationAnalysisTemplateOutput&gt; BatchGetCollaborationAnalysisTemplate(BatchGetCollaborationAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple analysis templates within a collaboration by their Amazon Resource Names (ARNs).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetCollaborationAnalysisTemplate(
        new BatchGetCollaborationAnalysisTemplateRequest { CollaborationIdentifier = "some example string" });
    // TODO: Handle 'response' of type BatchGetCollaborationAnalysisTemplateOutput
}
catch (ApiException<BatchGetCollaborationAnalysisTemplateApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetCollaborationAnalysisTemplateRequest](src/AmazonCleanRooms/Requests/Operations/BatchGetCollaborationAnalysisTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetCollaborationAnalysisTemplateOutput](src/AmazonCleanRooms/Models/BatchGetCollaborationAnalysisTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[BatchGetCollaborationAnalysisTemplateApiError](src/AmazonCleanRooms/Errors/BatchGetCollaborationAnalysisTemplateApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetSchemaOutput&gt; BatchGetSchema(BatchGetSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple schemas by their identifiers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetSchema(new BatchGetSchemaRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type BatchGetSchemaOutput
}
catch (ApiException<BatchGetSchemaApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetSchemaRequest](src/AmazonCleanRooms/Requests/Operations/BatchGetSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetSchemaOutput](src/AmazonCleanRooms/Models/BatchGetSchemaOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[BatchGetSchemaApiError](src/AmazonCleanRooms/Errors/BatchGetSchemaApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetSchemaAnalysisRuleOutput&gt; BatchGetSchemaAnalysisRule(BatchGetSchemaAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple analysis rule schemas.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetSchemaAnalysisRule(new BatchGetSchemaAnalysisRuleRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type BatchGetSchemaAnalysisRuleOutput
}
catch (ApiException<BatchGetSchemaAnalysisRuleApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetSchemaAnalysisRuleRequest](src/AmazonCleanRooms/Requests/Operations/BatchGetSchemaAnalysisRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetSchemaAnalysisRuleOutput](src/AmazonCleanRooms/Models/BatchGetSchemaAnalysisRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[BatchGetSchemaAnalysisRuleApiError](src/AmazonCleanRooms/Errors/BatchGetSchemaAnalysisRuleApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMember(DeleteMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified member from a collaboration. The removed member is placed in the Removed status and can't interact with the collaboration. The removed member's data is inaccessible to active members of the collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteMember(new DeleteMemberRequest
    {
        CollaborationIdentifier = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMemberError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMemberRequest](src/AmazonCleanRooms/Requests/Operations/DeleteMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeleteMemberError](src/AmazonCleanRooms/Errors/DeleteMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisallowIntermediateTable(DisallowIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Marks an intermediate table as invalid when it references the caller's base table. The data provider (base table owner) calls this operation, not the intermediate table owner. By default, the operation also marks all descendant intermediate tables as invalid.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisallowIntermediateTable(new DisallowIntermediateTableRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisallowIntermediateTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisallowIntermediateTableRequest](src/AmazonCleanRooms/Requests/Operations/DisallowIntermediateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DisallowIntermediateTableError](src/AmazonCleanRooms/Errors/DisallowIntermediateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSchemaOutput&gt; GetSchema(GetSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the schema for a relation within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSchema(new GetSchemaRequest
    {
        CollaborationIdentifier = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetSchemaOutput
}
catch (ApiException<GetSchemaError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSchemaRequest](src/AmazonCleanRooms/Requests/Operations/GetSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSchemaOutput](src/AmazonCleanRooms/Models/GetSchemaOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetSchemaError](src/AmazonCleanRooms/Errors/GetSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationPrivacyBudgetsOutput&gt; ListCollaborationPrivacyBudgets(ListCollaborationPrivacyBudgetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array that summarizes each privacy budget in a specified collaboration. The summary includes the collaboration ARN, creation time, creating account, and privacy budget details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCollaborationPrivacyBudgets(new ListCollaborationPrivacyBudgetsRequest
    {
        CollaborationIdentifier = "some example string",
        PrivacyBudgetType = PrivacyBudgetType.DifferentialPrivacy,
    });
    // TODO: Handle 'response' of type ListCollaborationPrivacyBudgetsOutput
}
catch (ApiException<ListCollaborationPrivacyBudgetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationPrivacyBudgetsRequest](src/AmazonCleanRooms/Requests/Operations/ListCollaborationPrivacyBudgetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationPrivacyBudgetsOutput](src/AmazonCleanRooms/Models/ListCollaborationPrivacyBudgetsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationPrivacyBudgetsError](src/AmazonCleanRooms/Errors/ListCollaborationPrivacyBudgetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIntermediateTableVersionsOutput&gt; ListIntermediateTableVersions(ListIntermediateTableVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the version history of an intermediate table. Each call to PopulateIntermediateTable creates a new version. We recommend using pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListIntermediateTableVersions(new ListIntermediateTableVersionsRequest
    {
        MembershipIdentifier = "some example string",
        IntermediateTableIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListIntermediateTableVersionsOutput
}
catch (ApiException<ListIntermediateTableVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIntermediateTableVersionsRequest](src/AmazonCleanRooms/Requests/Operations/ListIntermediateTableVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIntermediateTableVersionsOutput](src/AmazonCleanRooms/Models/ListIntermediateTableVersionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListIntermediateTableVersionsError](src/AmazonCleanRooms/Errors/ListIntermediateTableVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersOutput&gt; ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all members within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListMembers(new ListMembersRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListMembersOutput
}
catch (ApiException<ListMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembersRequest](src/AmazonCleanRooms/Requests/Operations/ListMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersOutput](src/AmazonCleanRooms/Models/ListMembersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListMembersError](src/AmazonCleanRooms/Errors/ListMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPrivacyBudgetsOutput&gt; ListPrivacyBudgets(ListPrivacyBudgetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about the privacy budgets in a specified membership.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPrivacyBudgets(new ListPrivacyBudgetsRequest
    {
        MembershipIdentifier = "some example string",
        PrivacyBudgetType = PrivacyBudgetType.DifferentialPrivacy,
    });
    // TODO: Handle 'response' of type ListPrivacyBudgetsOutput
}
catch (ApiException<ListPrivacyBudgetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrivacyBudgetsRequest](src/AmazonCleanRooms/Requests/Operations/ListPrivacyBudgetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrivacyBudgetsOutput](src/AmazonCleanRooms/Models/ListPrivacyBudgetsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListPrivacyBudgetsError](src/AmazonCleanRooms/Errors/ListPrivacyBudgetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSchemasOutput&gt; ListSchemas(ListSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the schemas for relations within a collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSchemas(new ListSchemasRequest
    {
        CollaborationIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListSchemasOutput
}
catch (ApiException<ListSchemasError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSchemasRequest](src/AmazonCleanRooms/Requests/Operations/ListSchemasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSchemasOutput](src/AmazonCleanRooms/Models/ListSchemasOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListSchemasError](src/AmazonCleanRooms/Errors/ListSchemasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PopulateIdMappingTableOutput&gt; PopulateIdMappingTable(PopulateIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Defines the information that's necessary to populate an ID mapping table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PopulateIdMappingTable(new PopulateIdMappingTableRequest
    {
        IdMappingTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type PopulateIdMappingTableOutput
}
catch (ApiException<PopulateIdMappingTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PopulateIdMappingTableRequest](src/AmazonCleanRooms/Requests/Operations/PopulateIdMappingTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PopulateIdMappingTableOutput](src/AmazonCleanRooms/Models/PopulateIdMappingTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[PopulateIdMappingTableError](src/AmazonCleanRooms/Errors/PopulateIdMappingTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PopulateIntermediateTableOutput&gt; PopulateIntermediateTable(PopulateIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Runs the stored query of an intermediate table and makes the results available for querying. Each call creates a new version. Use GetProtectedQuery with the returned analysis ID to track progress. Only the intermediate table owner can call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PopulateIntermediateTable(new PopulateIntermediateTableRequest
    {
        IntermediateTableIdentifier = "some example string",
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type PopulateIntermediateTableOutput
}
catch (ApiException<PopulateIntermediateTableError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PopulateIntermediateTableRequest](src/AmazonCleanRooms/Requests/Operations/PopulateIntermediateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PopulateIntermediateTableOutput](src/AmazonCleanRooms/Models/PopulateIntermediateTableOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[PopulateIntermediateTableError](src/AmazonCleanRooms/Errors/PopulateIntermediateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PreviewPrivacyImpactOutput&gt; PreviewPrivacyImpact(PreviewPrivacyImpactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

An estimate of the number of aggregation functions that the member who can query can run given epsilon and noise parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PreviewPrivacyImpact(new PreviewPrivacyImpactRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type PreviewPrivacyImpactOutput
}
catch (ApiException<PreviewPrivacyImpactError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreviewPrivacyImpactRequest](src/AmazonCleanRooms/Requests/Operations/PreviewPrivacyImpactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PreviewPrivacyImpactOutput](src/AmazonCleanRooms/Models/PreviewPrivacyImpactOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[PreviewPrivacyImpactError](src/AmazonCleanRooms/Errors/PreviewPrivacyImpactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Privacybudgettemplates

> Source: [Privacybudgettemplates](src/AmazonCleanRooms/Api/Privacybudgettemplates.cs)

<details>
<summary><code>Task&lt;CreatePrivacyBudgetTemplateOutput&gt; CreatePrivacyBudgetTemplate(CreatePrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a privacy budget template for a specified collaboration. Each collaboration can have only one privacy budget template. If you need to change the privacy budget template, use the UpdatePrivacyBudgetTemplate operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.CreatePrivacyBudgetTemplate(
        new CreatePrivacyBudgetTemplateRequest { MembershipIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreatePrivacyBudgetTemplateOutput
}
catch (ApiException<CreatePrivacyBudgetTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePrivacyBudgetTemplateRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/CreatePrivacyBudgetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePrivacyBudgetTemplateOutput](src/AmazonCleanRooms/Models/CreatePrivacyBudgetTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[CreatePrivacyBudgetTemplateError](src/AmazonCleanRooms/Errors/CreatePrivacyBudgetTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePrivacyBudgetTemplate(DeletePrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a privacy budget template for a specified collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.DeletePrivacyBudgetTemplate(
        new DeletePrivacyBudgetTemplateRequest
        {
            MembershipIdentifier = "some example string",
            PrivacyBudgetTemplateIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePrivacyBudgetTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePrivacyBudgetTemplateRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/DeletePrivacyBudgetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[DeletePrivacyBudgetTemplateError](src/AmazonCleanRooms/Errors/DeletePrivacyBudgetTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCollaborationPrivacyBudgetTemplateOutput&gt; GetCollaborationPrivacyBudgetTemplate(GetCollaborationPrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about a specified privacy budget template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.GetCollaborationPrivacyBudgetTemplate(
        new GetCollaborationPrivacyBudgetTemplateRequest
        {
            CollaborationIdentifier = "some example string",
            PrivacyBudgetTemplateIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetCollaborationPrivacyBudgetTemplateOutput
}
catch (ApiException<GetCollaborationPrivacyBudgetTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCollaborationPrivacyBudgetTemplateRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/GetCollaborationPrivacyBudgetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCollaborationPrivacyBudgetTemplateOutput](src/AmazonCleanRooms/Models/GetCollaborationPrivacyBudgetTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetCollaborationPrivacyBudgetTemplateError](src/AmazonCleanRooms/Errors/GetCollaborationPrivacyBudgetTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPrivacyBudgetTemplateOutput&gt; GetPrivacyBudgetTemplate(GetPrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for a specified privacy budget template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.GetPrivacyBudgetTemplate(new GetPrivacyBudgetTemplateRequest
    {
        MembershipIdentifier = "some example string",
        PrivacyBudgetTemplateIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetPrivacyBudgetTemplateOutput
}
catch (ApiException<GetPrivacyBudgetTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPrivacyBudgetTemplateRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/GetPrivacyBudgetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPrivacyBudgetTemplateOutput](src/AmazonCleanRooms/Models/GetPrivacyBudgetTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetPrivacyBudgetTemplateError](src/AmazonCleanRooms/Errors/GetPrivacyBudgetTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCollaborationPrivacyBudgetTemplatesOutput&gt; ListCollaborationPrivacyBudgetTemplates(ListCollaborationPrivacyBudgetTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array that summarizes each privacy budget template in a specified collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.ListCollaborationPrivacyBudgetTemplates(
        new ListCollaborationPrivacyBudgetTemplatesRequest { CollaborationIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListCollaborationPrivacyBudgetTemplatesOutput
}
catch (ApiException<ListCollaborationPrivacyBudgetTemplatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollaborationPrivacyBudgetTemplatesRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/ListCollaborationPrivacyBudgetTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCollaborationPrivacyBudgetTemplatesOutput](src/AmazonCleanRooms/Models/ListCollaborationPrivacyBudgetTemplatesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListCollaborationPrivacyBudgetTemplatesError](src/AmazonCleanRooms/Errors/ListCollaborationPrivacyBudgetTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPrivacyBudgetTemplatesOutput&gt; ListPrivacyBudgetTemplates(ListPrivacyBudgetTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about the privacy budget templates in a specified membership.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.ListPrivacyBudgetTemplates(new ListPrivacyBudgetTemplatesRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListPrivacyBudgetTemplatesOutput
}
catch (ApiException<ListPrivacyBudgetTemplatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrivacyBudgetTemplatesRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/ListPrivacyBudgetTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrivacyBudgetTemplatesOutput](src/AmazonCleanRooms/Models/ListPrivacyBudgetTemplatesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListPrivacyBudgetTemplatesError](src/AmazonCleanRooms/Errors/ListPrivacyBudgetTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePrivacyBudgetTemplateOutput&gt; UpdatePrivacyBudgetTemplate(UpdatePrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the privacy budget template for the specified collaboration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacybudgettemplates.UpdatePrivacyBudgetTemplate(
        new UpdatePrivacyBudgetTemplateRequest
        {
            MembershipIdentifier = "some example string",
            PrivacyBudgetTemplateIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type UpdatePrivacyBudgetTemplateOutput
}
catch (ApiException<UpdatePrivacyBudgetTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePrivacyBudgetTemplateRequest](src/AmazonCleanRooms/Requests/Privacybudgettemplates/UpdatePrivacyBudgetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePrivacyBudgetTemplateOutput](src/AmazonCleanRooms/Models/UpdatePrivacyBudgetTemplateOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdatePrivacyBudgetTemplateError](src/AmazonCleanRooms/Errors/UpdatePrivacyBudgetTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProtectedQueries

> Source: [ProtectedQueries](src/AmazonCleanRooms/Api/ProtectedQueries.cs)

<details>
<summary><code>Task&lt;GetProtectedQueryOutput&gt; GetProtectedQuery(GetProtectedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns query processing metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProtectedQueries.GetProtectedQuery(new GetProtectedQueryRequest
    {
        MembershipIdentifier = "some example string",
        ProtectedQueryIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetProtectedQueryOutput
}
catch (ApiException<GetProtectedQueryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProtectedQueryRequest](src/AmazonCleanRooms/Requests/ProtectedQueries/GetProtectedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProtectedQueryOutput](src/AmazonCleanRooms/Models/GetProtectedQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetProtectedQueryError](src/AmazonCleanRooms/Errors/GetProtectedQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProtectedQueriesOutput&gt; ListProtectedQueries(ListProtectedQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists protected queries, sorted by the most recent query.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProtectedQueries.ListProtectedQueries(new ListProtectedQueriesRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListProtectedQueriesOutput
}
catch (ApiException<ListProtectedQueriesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProtectedQueriesRequest](src/AmazonCleanRooms/Requests/ProtectedQueries/ListProtectedQueriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProtectedQueriesOutput](src/AmazonCleanRooms/Models/ListProtectedQueriesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListProtectedQueriesError](src/AmazonCleanRooms/Errors/ListProtectedQueriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartProtectedQueryOutput&gt; StartProtectedQuery(StartProtectedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a protected query that is started by Clean Rooms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProtectedQueries.StartProtectedQuery(new StartProtectedQueryRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartProtectedQueryOutput
}
catch (ApiException<StartProtectedQueryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartProtectedQueryRequest](src/AmazonCleanRooms/Requests/ProtectedQueries/StartProtectedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartProtectedQueryOutput](src/AmazonCleanRooms/Models/StartProtectedQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[StartProtectedQueryError](src/AmazonCleanRooms/Errors/StartProtectedQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProtectedQueryOutput&gt; UpdateProtectedQuery(UpdateProtectedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the processing of a currently running query.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProtectedQueries.UpdateProtectedQuery(new UpdateProtectedQueryRequest
    {
        MembershipIdentifier = "some example string",
        ProtectedQueryIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProtectedQueryOutput
}
catch (ApiException<UpdateProtectedQueryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProtectedQueryRequest](src/AmazonCleanRooms/Requests/ProtectedQueries/UpdateProtectedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProtectedQueryOutput](src/AmazonCleanRooms/Models/UpdateProtectedQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateProtectedQueryError](src/AmazonCleanRooms/Errors/UpdateProtectedQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Protectedjobs

> Source: [Protectedjobs](src/AmazonCleanRooms/Api/Protectedjobs.cs)

<details>
<summary><code>Task&lt;GetProtectedJobOutput&gt; GetProtectedJob(GetProtectedJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns job processing metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Protectedjobs.GetProtectedJob(new GetProtectedJobRequest
    {
        MembershipIdentifier = "some example string",
        ProtectedJobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetProtectedJobOutput
}
catch (ApiException<GetProtectedJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProtectedJobRequest](src/AmazonCleanRooms/Requests/Protectedjobs/GetProtectedJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProtectedJobOutput](src/AmazonCleanRooms/Models/GetProtectedJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[GetProtectedJobError](src/AmazonCleanRooms/Errors/GetProtectedJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProtectedJobsOutput&gt; ListProtectedJobs(ListProtectedJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists protected jobs, sorted by most recent job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Protectedjobs.ListProtectedJobs(new ListProtectedJobsRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListProtectedJobsOutput
}
catch (ApiException<ListProtectedJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProtectedJobsRequest](src/AmazonCleanRooms/Requests/Protectedjobs/ListProtectedJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProtectedJobsOutput](src/AmazonCleanRooms/Models/ListProtectedJobsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListProtectedJobsError](src/AmazonCleanRooms/Errors/ListProtectedJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartProtectedJobOutput&gt; StartProtectedJob(StartProtectedJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a protected job that is started by Clean Rooms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Protectedjobs.StartProtectedJob(new StartProtectedJobRequest
    {
        MembershipIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartProtectedJobOutput
}
catch (ApiException<StartProtectedJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartProtectedJobRequest](src/AmazonCleanRooms/Requests/Protectedjobs/StartProtectedJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartProtectedJobOutput](src/AmazonCleanRooms/Models/StartProtectedJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[StartProtectedJobError](src/AmazonCleanRooms/Errors/StartProtectedJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProtectedJobOutput&gt; UpdateProtectedJob(UpdateProtectedJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the processing of a currently running job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Protectedjobs.UpdateProtectedJob(new UpdateProtectedJobRequest
    {
        MembershipIdentifier = "some example string",
        ProtectedJobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProtectedJobOutput
}
catch (ApiException<UpdateProtectedJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProtectedJobRequest](src/AmazonCleanRooms/Requests/Protectedjobs/UpdateProtectedJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProtectedJobOutput](src/AmazonCleanRooms/Models/UpdateProtectedJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UpdateProtectedJobError](src/AmazonCleanRooms/Errors/UpdateProtectedJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonCleanRooms/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceOutput&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the tags that have been added to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCleanRooms/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceOutput](src/AmazonCleanRooms/Models/ListTagsForResourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCleanRooms/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonCleanRooms/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCleanRooms/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag or list of tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonCleanRooms/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCleanRooms/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCleanRooms/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

