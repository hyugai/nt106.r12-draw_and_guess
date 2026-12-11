# Phase 1 — Infrastructure verification

## Step 1. Prepare your branch

```bash
git switch dev
git pull origin dev
git switch feature/history
git merge dev
```
If `feature/history` is missing, create it with `git switch -c feature/history dev`.

## Step 2. Verify PostgreSQL

```bash
docker compose up -d postgres
docker compose ps
docker compose exec postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'
```
```sql
SELECT current_database();
SELECT current_user;
SELECT version();
```
Exit with `\q`.
```bash
docker compose up -d --build
curl http://localhost:8080/health
curl http://localhost:8080/health/db
```
Expected: `{"database":"Connected","result":1}`. Resolve connectivity before continuing.

## Step 3. Prepare EF Core dependencies

```bash
dotnet list src/modules/history/history.csproj package
dotnet tool restore
dotnet ef --version
```
The History project references the Npgsql EF Core 10 provider and the ASP.NET Core shared framework. The startup project and local `dotnet-ef` tool use matching EF Core 10 versions.

Acceptance: database healthy, both endpoints work and solution builds. Keep actual secrets outside Git.
