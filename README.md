# Sprint Poker

Sprint Poker is a self-hosted application designed to help enterprises manage their planning processes for free. It requires only infrastructure and an Identity Provider (e.g., Active Directory, OAuth).

## Inspiration (Why)

In my workplace, we hold a planning ceremony every sprint to define new features that add business value. However, our current application limits participation to a maximum of six people, restricting the number of contributors who can provide points and perspectives for tasks, stories, and epics.

This application aims to solve the problem of user limits during sprint planning or other Scrum ceremonies, enabling larger teams to collaborate effectively by contributing points and viewpoints.

## Project Documentation

### Database

The database for this web application was modeled using [ERD Editor](https://erd-editor.io/).

- **Entity Relationship Diagram (ERD):**
  - [Version 1](./docs/erd/v1.json)

**Current Version:**
![Version 1](./docs/erd/builds/v1.erd.png)

### Use Cases

- **Match Lifecycle:** Create planning matches, join as voter or spectator, approve join requests, and close matches.
- **Story Management:** Add, update, reorder, select, and delete stories within a match.
- **Real-Time Voting:** Submit and update story-point votes with SignalR notifications when participants vote or complete voting.

## Architecture & Stack

- **Backend (`services/`):** .NET 10 (`net10.0`) with ASP.NET Core, SignalR, Entity Framework Core (SQL Server), Firebase Authentication, OpenAPI/Scalar, and Application Insights.
- **Web Frontend (`web-frontend/`):** React + TypeScript + Material-UI.
- **Mobile (`mobile/mobile/`):** Flutter (`^3.7.2`).
- **Tests (`services/Application.Tests/`):** xUnit, Shouldly, NSubstitute, and EF Core InMemory for deterministic offline unit tests.

## Local Setup & Verification

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (for running the API against a database) and a Firebase project (for JWT authentication)

### Build & Run Tests (Offline)

```bash
dotnet build services/services.sln --no-incremental
dotnet test services/services.sln --no-build
```

### Run the API

Configure `ConnectionStrings:DefaultConnection` and Firebase settings via `dotnet user-secrets` or environment variables, then run:

```bash
dotnet run --project services/WebApi/WebApi.csproj
```

## Screenshots

### Web

#### Dashboard
![Dashboard](./docs/assets/web/dashboard.png)

#### Create Match
![Create Match](./docs/assets/web/create-match.png)

#### Edit Story Modal
![Edit Story Modal](./docs/assets/web/edit-story-modal.png)

#### Sign-In Page
![Sign-In Page](./docs/assets/web/sign-in.png)

### Mobile

#### Complexity Selector
![Complexity Selector](./docs/assets/mobile/complexity-selector.jpg)

#### Join Match Page
![Join Match Page](./docs/assets/mobile/join-match-page.jpg)

#### Vote Screen
![Vote Screen](./docs/assets/mobile/vote-screen.jpg)

#### Empty Vote Screen
![Empty Vote Screen](./docs/assets/mobile/empty-vote-screen.jpg)