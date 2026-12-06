import { describe, expect, it } from "vitest";
import { render, screen } from "@testing-library/react";
import { AppCard } from "./app-card";
import { HighlightPaper } from "./app-paper";

describe("AppCard and HighlightPaper", () => {
  it("renders children inside AppCard", () => {
    render(<AppCard>Story Card Content</AppCard>);
    expect(screen.getByText("Story Card Content")).toBeInTheDocument();
  });

  it("renders children inside HighlightPaper", () => {
    render(<HighlightPaper>Highlighted Story</HighlightPaper>);
    expect(screen.getByText("Highlighted Story")).toBeInTheDocument();
  });
});
