# code-eval-rubric

![Tests](https://github.com/Deathmatch123456/code-eval-rubric/actions/workflows/tests.yml/badge.svg)

Compare two code answers against a weighted rubric, and check Python code for common problems.

**Live demo:** https://web-danny-tech3.vercel.app/

![The comparison page](docs/screenshot.png)

## Features

- Weighted scoring with tie-break rules
- Python checker: syntax errors, `eval`/`exec`, bare `except`, mutable defaults, `== None` and hard-coded secrets (reads the code without running it)
- Sign-up and sign-in with hashed passwords and cookies
- Comparisons saved in Postgres (Neon)

## Scoring

| Criterion | Weight |
|---|---|
| Correctness | 40% |
| Security | 20% |
| Readability | 15% |
| Efficiency | 15% |
| Instruction following | 10% |

Ratings are 1–5. A hard fail (code won’t run or has a serious security hole) caps the score at 2. Ties are broken by correctness, then security, then readability.

## Built with

Next.js, TypeScript, C# (.NET 11), Python, PostgreSQL and GitHub Actions.

## Run locally

You need .NET 11, Node.js, Python and a Postgres database.

1. Save your database connection string:

       dotnet user-secrets init --project Api
       dotnet user-secrets set "ConnectionStrings:Db" "YOUR_CONNECTION_STRING" --project Api

2. Start the API:

       dotnet run --project Api -- --environment Development --urls http://localhost:5055

3. In a second terminal, start the website:

       cd web
       npm install
       npm run dev

4. Open http://localhost:3000.

## Test

    dotnet test Api.Tests
    python -m unittest discover Api/checker

## Next improvements

- Limit repeated sign-up and sign-in attempts
- Show saved comparison history
