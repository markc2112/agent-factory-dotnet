# Architecture

An empty .NET 10 minimal API, ready for the first requirement. It has one endpoint, `GET /health`, which proves the pipeline works from request to CI.

```mermaid
flowchart LR
  Client -->|GET /health| Api["App.Api<br/>src/App.Api/Program.cs"]
  Specs["Reqnroll scenarios<br/>tests/App.Specs/Features/"] -->|WebApplicationFactory<br/>hosts the API in memory| Api
```

## Principles

<!-- FILL IN: the rules every change must follow, each specific enough to check, with a link to its decision record in docs/adr/. Changes are checked against this section (AGENTS.md rule 10). For example:
- Event sourcing: domain state whose history matters (audit-relevant changes, anything we need to replay) is stored as events in the event store; reference data and caches stay in ordinary tables. See docs/adr/0001-....
- Domain-driven design: one bounded context per module; aggregates change state only through their own methods; the domain layer imports no infrastructure (database, HTTP, event store client); names follow the glossary in docs/glossary.md.
Delete this comment when the section is filled in. -->

## Parts

- **API** (`src/App.Api/Program.cs`): a minimal API. `public partial class Program` lets the tests host it with `WebApplicationFactory<Program>`.
- **Scenarios** (`tests/App.Specs/Features/`, steps in `tests/App.Specs/Steps/`): Reqnroll turns each scenario into an xUnit test when the project builds, and the steps call the API hosted in memory.

## Rules that are easy to break

- Keep `public partial class Program;` at the end of `Program.cs`, or the tests can no longer host the API.
- Generated `*.feature.cs` files are build output: do not edit or commit them.

The factory's close-out updates this page as requirements are added. Design decisions are recorded in `docs/adr/`.
