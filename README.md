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
