"use client";
import { useEffect, useState } from "react";

export default function AuthPanel() {
  const [user, setUser] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [note, setNote] = useState("");

  async function refresh() {
    const res = await fetch("/api/me");
    setUser(res.ok ? await res.json() : "");
  }
  useEffect(() => { refresh().catch(() => setNote("Cannot reach the API.")); }, []);

  async function send(path: "signup" | "login" | "logout") {
    try {
      const res = await fetch(`/api/${path}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password }),
      });
      if (path === "signup") setNote(res.ok ? "Account created. Now sign in." : await res.json());
      else setNote(res.ok ? "" : "Wrong email or password.");
      await refresh();
    } catch {
      setNote("Something went wrong. Check that the API is running.");
    }
  }

  if (user) return <p>Signed in as {user} <button onClick={() => send("logout")}>Sign out</button></p>;
  return (
    <div>
      <input type="email" aria-label="Email" placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
      <input type="password" aria-label="Password" placeholder="Password (8+ characters)" value={password} onChange={(e) => setPassword(e.target.value)} />
      <button onClick={() => send("login")}>Sign in</button>
      <button onClick={() => send("signup")}>Sign up</button>
      <p aria-live="polite">{note}</p>
    </div>
  );
}
