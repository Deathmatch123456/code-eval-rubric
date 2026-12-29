# code-eval-rubric

Score and compare two code answers against a weighted rubric.

| Criterion | Weight |
|---|---|
| Correctness | 40% |
| Security | 20% |
| Readability | 15% |
| Efficiency | 15% |
| Instruction following | 10% |

Ratings are 1–5. A hard fail (code won’t run or has a serious security hole) caps the score at 2.

## Run
    dotnet test
    dotnet run --project Api

POST `/compare` with `{"a": {...ratings}, "b": {...ratings}}`.

## Roadmap
- [x] Scoring engine, API and tests
- [ ] Next.js comparison form
- [ ] PostgreSQL storage
- [ ] Live demo
