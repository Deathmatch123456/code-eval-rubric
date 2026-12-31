"use client";
import { useState } from "react";

export default function CppCompare() {
  const [a, setA] = useState("");
  const [b, setB] = useState("");
  const [result, setResult] = useState("");

  async function run() {
    setResult("Comparing...");
    try {
      const res = await fetch("/api/compare-files", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ a, b }),
      });
      if (res.status === 401) return setResult("Please sign in first.");
      if (!res.ok) throw new Error();
      const data: { output: string } = await res.json();
      setResult(data.output);
    } catch {
      setResult("Couldn't compare. Try again.");
    }
  }

  return (
    <section>
      <h2>Compare code line by line (C++)</h2>
      <textarea aria-label="First code" rows={10} cols={60} value={a} onChange={(e) => setA(e.target.value)} />
      <br />
      <textarea aria-label="Second code" rows={10} cols={60} value={b} onChange={(e) => setB(e.target.value)} />
      <br />
      <button onClick={run}>Compare</button>
      <pre aria-live="polite">{result}</pre>
    </section>
  );
}
