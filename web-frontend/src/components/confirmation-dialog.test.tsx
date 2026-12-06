import { beforeEach, describe, expect, it, vi } from "vitest";
import { fireEvent, render, screen } from "@testing-library/react";
import {
  ConfirmationDialog,
  useConfirmationDialogStore,
} from "./confirmation-dialog";

describe("ConfirmationDialog", () => {
  beforeEach(() => {
    useConfirmationDialogStore.setState({
      isOpen: false,
      onConfirm: null,
      onCancel: null,
    });
  });

  it("opens with custom message and invokes onConfirm when confirmed", () => {
    const onConfirm = vi.fn();
    useConfirmationDialogStore.getState().showConfirmation(
      {
        title: "Delete Story",
        message: "Are you sure you want to delete this story?",
        confirmText: "Delete",
        cancelText: "Keep",
        severity: "error",
      },
      onConfirm,
    );

    render(<ConfirmationDialog />);

    expect(screen.getByText("Delete Story")).toBeInTheDocument();
    expect(
      screen.getByText("Are you sure you want to delete this story?"),
    ).toBeInTheDocument();

    fireEvent.click(screen.getByRole("button", { name: "Delete" }));

    expect(onConfirm).toHaveBeenCalledTimes(1);
    expect(useConfirmationDialogStore.getState().isOpen).toBe(false);
  });

  it("invokes onCancel when canceled", () => {
    const onCancel = vi.fn();
    useConfirmationDialogStore.getState().showConfirmation(
      {
        title: "Confirm Action",
        message: "Proceed?",
        cancelText: "Abort",
      },
      vi.fn(),
      onCancel,
    );

    render(<ConfirmationDialog />);
    fireEvent.click(screen.getByRole("button", { name: "Abort" }));

    expect(onCancel).toHaveBeenCalledTimes(1);
    expect(useConfirmationDialogStore.getState().isOpen).toBe(false);
  });
});
