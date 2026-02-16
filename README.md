# Backend Service — Posts & Comments API

A backend service built with C# and Azure Functions that manages posts, comments, and image processing. It demonstrates clean architecture, clear API design, and deliberate handling of real-world tradeoffs like partial failures and eventual consistency.


---

## What This Demonstrates

* **Clean Architecture** — Domain, Application, Infrastructure, and Presentation layers with strict dependency direction. Business logic has zero coupling to Azure SDKs or frameworks.
* **API Design** — Four focused Azure Functions (Create Post, Add Comment, Delete Comment, Retrieve Posts), each as an independent deployable unit with OpenAPI specifications.
* **Validation** — Custom lightweight validation abstraction (sync and async) that keeps validation logic testable and framework-independent.
* **Resilience** — Polly retry policies with exponential backoff on all repository operations. Partial-success handling returns HTTP 207 when a secondary operation (e.g., updating comment count) fails after the primary succeeds, rather than failing the entire request.
* **Image Processing** — Server-side resize and format normalisation using SkiaSharp. Raw uploads are validated (size, MIME type), resized to a 600×600 canvas preserving aspect ratio, converted to JPEG, and stored separately from originals.
* **Testing** — Unit tests (xUnit + NSubstitute) covering services and validators. Benchmark tests (BenchmarkDotNet) measuring function-level performance with memory diagnostics.


---

## Key Design Decisions and Tradeoffs

| Decision | Reasoning |
|----|----|
| **Denormalised comment count on Post** | Avoids a COUNT query on every feed load. Accepts eventual consistency risk, handled gracefully via 207 partial-success responses. |
| **Separate Azure Function per operation** | Each function scales and deploys independently. Trades deployment simplicity for operational flexibility. |
| **Authentication delegated to API gateway** | Functions use function-level keys. OAuth, rate limiting, and identity validation are assumed upstream via Azure API Management — keeping the service focused on business logic. |
| **Parallel comment enrichment** | Feed retrieval fires comment queries for all posts concurrently via `Task.WhenAll`. Individual failures are isolated — one failing post does not break the feed. |
| **Validator carries processed image URL** | The image validator both validates and processes, returning the new URL in the result. Pragmatic reuse that avoids a separate processing step. |
| **Repository pattern with Polly retries** | All data access sits behind interfaces with retry policies. Infrastructure can be swapped without touching application logic. |


---

## How to Run Locally

### Prerequisites

* .NET 8.0
* Azure Cosmos DB (or emulator) with two containers:
  * **Posts** — partition key: `UserId`
  * **Comments** — partition key: `PostId`
* Azure Blob Storage (or Azurite) with two containers:
  * **RawImageContainer** — for unprocessed image uploads
  * **ProcessedImageContainer** — for resized output

### Setup


1. Build the solution:

   ```bash
   dotnet clean && dotnet build
   ```
2. Copy `local.settings.template.json` to `local.settings.json` in each function project and populate your connection strings:

   ```json
   {
       "CosmosDb:ConnectionString": "<YOUR_COSMOS_DB_CONNECTION_STRING>",
       "CosmosDb:DatabaseName": "<YOUR_DATABASE_NAME>",
       "CosmosDb:PostContainerName": "<YOUR_POST_CONTAINER_NAME>",
       "CosmosDb:CommentContainerName": "<YOUR_COMMENT_CONTAINER_NAME>",
       "BlobStorage:ConnectionString": "<YOUR_BLOB_STORAGE_CONNECTION_STRING>",
       "BlobStorage:RawImageContainerName": "<YOUR_RAW_IMAGE_CONTAINER_NAME>",
       "BlobStorage:ProcessedImageContainerName": "<YOUR_PROCESSED_IMAGE_CONTAINER_NAME>"
   }
   ```
3. Launch any function project using the Azure Functions configuration in your IDE.
4. A Postman collection is available in `/test/Postman.Collection`. Swagger UI loads on function startup.

### Running Tests

```bash
dotnet test
```


---

## Project Structure

```
src/
  Example.Project.Core              → Domain entities and repository interfaces
  Example.Project.Application       → Services, validators, and mappers
  Example.Project.Infrastructure    → Cosmos DB and Blob Storage implementations
  Example.Project.CreatePost        → Azure Function: create a post
  Example.Project.AddComment        → Azure Function: add a comment
  Example.Project.DeleteComment     → Azure Function: delete a comment
  Example.Project.RetrievePosts     → Azure Function: retrieve posts feed
  Example.Project.Shared            → Shared configuration and DTOs

test/
  Example.Project.Application.Tests → Unit tests (xUnit, NSubstitute)
  Example.Project.BenchMark.Tests   → Performance benchmarks (BenchmarkDotNet)
  Postman.Collection                → API request collection
```


