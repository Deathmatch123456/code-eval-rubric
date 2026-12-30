"use client";
import { useState } from "react";

export default function CodeChecker() {
  const [code, setCode] = useState("");
  const [result, setResult] = useState<string[]>([]);

  async function run() {
    setResult(["Checking..."]);
    try {
      const res = await fetch("/api/check", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ code }),
      });
      if (res.status === 401) return setResult(["Please sign in first."]);
      if (!res.ok) throw new Error();
      const found: string[] = await res.json();
      setResult(found.length ? found : ["No common mistakes found."]);
    } catch {
      setResult(["Couldn't check the code. Try again."]);
    }
  }

  return (
    <section>
      <h2>Check Python code</h2>
      <textarea aria-label="Python code" rows={10} cols={60} value={code} onChange={(e) => setCode(e.target.value)} />
      <br />
      <button onClick={run}>Check code</button>
      <ul aria-live="polite">{result.map((line, i) => <li key={i}>{line}</li>)}</ul>
    </section>
  );
}
