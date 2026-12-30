import "./globals.css";
import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "Code Eval Rubric: compare two code answers",
  description: "Score two code answers against a weighted rubric and see which one wins.",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return <html lang="en"><body>{children}</body></html>;
}
