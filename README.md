# code-eval-rubric

Score and compare two code answers against a weighted rubric.

![The comparison page](screenshot.png)

| Criterion | Weight |
|---|---|
| Correctness | 40% |
| Security | 20% |
| Readability | 15% |
| Efficiency | 15% |
| Instruction following | 10% |

Ratings are 1–5. A hard fail (code won’t run or has a serious security hole) caps the score at 2.

## Run
Start the API:

    dotnet run --project Api --urls http://localhost:5055

In a second terminal, start the web page:

    cd web
    npm install
    npm run dev

Then open http://localhost:3000.

## Test
    dotnet test

## Roadmap
- [x] Scoring engine, API and tests
- [x] Next.js comparison form-
- [ ]  [ ] PostgreSQL storage
- [ ] Live demo

# The app

cd C:\Users\HomePC\Downloads\code-eval-rubric-net11\code-eval-rubric
dotnet run --project Api --urls http://localhost:5055

The website

cd C:\Users\HomePC\Downloads\code-eval-rubric-net11\code-eval-rubric\web
npm.cmd run dev

Then open localhost:3000.




**Live demo:** https://web-danny-tech3.vercel.app/

## Code Review Platform

Compare two code answers using a weighted rubric.

![Comparison screen](docs/screenshot.png)

- Sign-up and sign-in with hashed passwords and cookies
- Weighted scoring with tie-break rules
- Results saved in Postgres (Neon)
- Built with Next.js, TypeScript and C#
- Automated tests with GitHub Actions

### Run locally

1. Save your database connection string as the user secret `ConnectionStrings:Db` for the `Api` project.
2. Start the API: `dotnet run --project Api -- --environment Development --urls http://localhost:5055`
3. In a second terminal: `cd web`, then `npm install` and `npm run dev`
