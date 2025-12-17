# Flashcards

Automated flashcard system built with C#/.NET 8. The solution includes a flashcard engine, HTTP APIs, a CSV importer, and shared models/utilities.

## Projects
- `src/Common` – shared models (`Deck`, `Flashcard`), base API helpers, database config.
- `src/FlashcardEngine` – spaced-repetition session engine and deck loader.
- `src/FlashcardAPI` – CRUD HTTP API for flashcards.
- `src/DeckAPI` – CRUD HTTP API for decks.
- `src/StudyAPI` – study/session HTTP API that uses the engine.
- `src/csv` – CLI CSV/TSV importer for flashcards.
- `src/CURL` – helper curl scripts for manual testing.

## Prerequisites
- .NET 8 SDK (`dotnet --version` should show 8.x).
- MySQL-compatible database with the expected schema (see `src/SQL`).

## Configuration
Connection strings are not stored in the codebase. Set an environment variable before running any project:

```bash
export FLASHCARDS_DB_CONNECTION="server=localhost;user=...;password=...;database=flashcards;port=3306"
```

HTTP listeners default to localhost:
- Flashcard API: `http://localhost:8006/flashcard/`
- Deck API: `http://localhost:8005/`
- Study API: `http://localhost:8007/study/`
Update the `Main` methods if you need different ports/hosts.

## Build & Run
```bash
dotnet build Flashcards.sln
dotnet run --project src/FlashcardAPI/FlashcardAPI.csproj
dotnet run --project src/DeckAPI/DeckAPI.csproj
dotnet run --project src/StudyAPI/StudyAPI.csproj
dotnet run --project src/csv/csv.csproj -- path/to/file.tsv
```

## Repo Hygiene
- `.gitignore` excludes build artifacts (`bin/`, `obj/`) and OS clutter.
- All secrets should come from environment variables; avoid committing credentials.
