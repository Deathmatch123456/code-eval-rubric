"use client";
import { useState } from "react";
import AuthPanel from "./AuthPanel";
import CodeChecker from "./CodeChecker";
import CppCompare from "./CppCompare";

const criteria = [
  ["correctness", "Correctness (40%)"],
  ["security", "Security (20%)"],
  ["readability", "Readability (15%)"],
  ["efficiency", "Efficiency (15%)"],
  ["instructions", "Instruction following (10%)"],
] as const;

type Ratings = Record<(typeof criteria)[number][0], number> & { hardFail: boolean };
type Side = "a" | "b";
const start: Ratings = { correctness: 3, security: 3, readability: 3, efficiency: 3, instructions: 3, hardFail: false };

export default function Home() {
  const [answers, setAnswers] = useState<Record<Side, Ratings>>({ a: start, b: start });
  const [message, setMessage] = useState("");

  function set(side: Side, key: keyof Ratings, value: number | boolean) {
    setAnswers((old) => ({ ...old, [side]: { ...old[side], [key]: value } }));
    setMessage("");
  }

  async function compare() {
    try {
      const res = await fetch("/api/compare", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(answers),
      });
      if (res.status === 401) return setMessage("Please sign in first.");
      if (!res.ok) throw new Error();
      const r: { scoreA: number; scoreB: number; winner: string } = await res.json();
      const verdict = r.winner === "Tie" ? "It’s a tie" : `Answer ${r.winner} wins`;
      setMessage(`${verdict}. A: ${r.scoreA.toFixed(2)}, B: ${r.scoreB.toFixed(2)}`);
    } catch {
      setMessage("Couldn’t reach the API. Start it, then compare again.");
    }
  }

  const sides: Side[] = ["a", "b"];
  return (
    <main>
      <h1>Which code answer is better?</h1>
      <p>Rate each answer from 1 (poor) to 5 (excellent).</p>
      <AuthPanel />
      <table>
        <thead><tr><th>Criterion</th><th>Answer A</th><th>Answer B</th></tr></thead>
        <tbody>
          {criteria.map(([key, label]) => (
            <tr key={key}>
              <td>{label}</td>
              {sides.map((s) => (
                <td key={s}>
                  <select aria-label={`${label}, answer ${s.toUpperCase()}`} value={answers[s][key]}
                    onChange={(e) => set(s, key, Number(e.target.value))}>
                    {[1, 2, 3, 4, 5].map((n) => <option key={n}>{n}</option>)}
                  </select>
                </td>
              ))}
            </tr>
          ))}
          <tr>
            <td>Hard fail (won’t run or unsafe)</td>
            {sides.map((s) => (
              <td key={s}>
                <input type="checkbox" aria-label={`Hard fail, answer ${s.toUpperCase()}`}
                  checked={answers[s].hardFail} onChange={(e) => set(s, "hardFail", e.target.checked)} />
              </td>
            ))}
          </tr>
        </tbody>
      </table>
      <button onClick={compare}>Compare answers</button>
      <output aria-live="polite">{message}</output>
      <CodeChecker />
      <CppCompare />
    </main>
  );
}


