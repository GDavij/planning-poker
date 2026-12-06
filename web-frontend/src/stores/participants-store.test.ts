import { beforeEach, describe, expect, it } from "vitest";
import { useParticipants } from "./participants-store";

describe("useParticipants store", () => {
  beforeEach(() => {
    useParticipants.setState({ participants: [] });
  });

  it("allocates participants and updates existing story vote", () => {
    useParticipants.getState().allocateParticipants([
      {
        accountId: 1,
        roleName: "Developer",
        isSpectating: false,
        participantName: "Alice",
        votes: [{ storyId: 10, hasVotedAlready: false, points: 0 }],
      },
    ]);

    useParticipants.getState().voteOrReplace(10, 5, 1);

    const participant = useParticipants.getState().participants[0];
    expect(participant.votes[0]).toEqual({
      storyId: 10,
      hasVotedAlready: true,
      points: 5,
    });
  });

  it("appends a new vote when storyId is not yet present", () => {
    useParticipants.getState().allocateParticipants([
      {
        accountId: 2,
        roleName: "QA",
        isSpectating: false,
        participantName: "Bob",
        votes: [],
      },
    ]);

    useParticipants.getState().voteOrReplace(20, 8, 2);

    const participant = useParticipants.getState().participants[0];
    expect(participant.votes).toEqual([
      { storyId: 20, hasVotedAlready: true, points: 8 },
    ]);
  });
});
