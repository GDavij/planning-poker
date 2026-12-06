using System.Net;
using Application.Abstractions.SignalR;
using Application.Notification;
using Application.UseCases.Planning.Stories.VoteStory;
using Domain.Abstractions.Auth.Models;
using Domain.Entities;
using NSubstitute;
using Shouldly;

namespace Application.Tests;

public sealed class VoteStoryCommandHandlerTests
{
    [Fact]
    public async Task VoteStory_ShouldNotifyNotFound_WhenStoryDoesNotExistInMatch()
    {
        // Arrange
        await using var dbContext = TestApplicationDbContext.CreateInMemory();
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(10);
        var match = new Match(currentAccount, "Sprint 12") { MatchId = 1 };
        dbContext.Matches.Add(match);
        await dbContext.SaveChangesAsync();

        var notifications = new NotificationService();
        var signalR = Substitute.For<IMatchSignalRIntegrationIntegrationClient>();
        var handler = new VoteStoryCommandHandler(dbContext, notifications, currentAccount, signalR);

        // Act
        var result = await handler.Handle(matchId: 1, storyId: 999, points: 5);

        // Assert
        result.ShouldBeNull();
        notifications.GetNotifications().ShouldContain(n =>
            n.Code == "Story.NotFound" &&
            n.HttpStatusCode == HttpStatusCode.NotFound);
        await signalR.DidNotReceive().NotifyStoryVoteAsync(Arg.Any<StoryPoint>());
    }

    [Fact]
    public async Task VoteStory_ShouldSaveVoteAndNotifyClients_WhenAllParticipantsHaveVoted()
    {
        // Arrange
        await using var dbContext = TestApplicationDbContext.CreateInMemory();
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(10);

        var role = new Role(1, "Developer", "DEV");
        var match = new Match(currentAccount, "Sprint 12") { MatchId = 1 };
        var participant = new Participant(currentAccount, role) { MatchId = 1 };
        participant.ConnectedAt("conn-123");
        match.Receive(participant);

        var story = new Story(match, "Add SignalR tests", "US-12", 1) { StoryId = 55 };
        match.Stories.Add(story);

        dbContext.Roles.Add(role);
        dbContext.Matches.Add(match);
        await dbContext.SaveChangesAsync();

        var notifications = new NotificationService();
        var signalR = Substitute.For<IMatchSignalRIntegrationIntegrationClient>();
        var handler = new VoteStoryCommandHandler(dbContext, notifications, currentAccount, signalR);

        // Act
        var result = await handler.Handle(matchId: 1, storyId: 55, points: 8);

        // Assert
        result.ShouldNotBeNull();
        result.StoryId.ShouldBe(55);
        result.Points.ShouldBe((short)8);
        await signalR.Received(1).NotifyAllParticipantsVotedForStoryAsync(Arg.Is<Story>(s => s.StoryId == 55));
        await signalR.Received(1).NotifyStoryVoteAsync(Arg.Is<StoryPoint>(sp => sp.Points == 8));
    }

    [Fact]
    public async Task VoteStory_ShouldUpdateExistingVote_WhenParticipantRevotes()
    {
        // Arrange
        await using var dbContext = TestApplicationDbContext.CreateInMemory();
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(10);

        var role = new Role(1, "Developer", "DEV");
        var match = new Match(currentAccount, "Sprint 12") { MatchId = 1 };
        var participant = new Participant(currentAccount, role) { MatchId = 1 };
        participant.ConnectedAt("conn-123");
        match.Receive(participant);

        var story = new Story(match, "Add SignalR tests", "US-12", 1) { StoryId = 55 };
        story.Vote(3, participant);
        match.Stories.Add(story);

        dbContext.Roles.Add(role);
        dbContext.Matches.Add(match);
        await dbContext.SaveChangesAsync();

        var notifications = new NotificationService();
        var signalR = Substitute.For<IMatchSignalRIntegrationIntegrationClient>();
        var handler = new VoteStoryCommandHandler(dbContext, notifications, currentAccount, signalR);

        // Act
        var result = await handler.Handle(matchId: 1, storyId: 55, points: 13);

        // Assert
        result.ShouldNotBeNull();
        result.Points.ShouldBe((short)13);
        story.StoryPoints.Count.ShouldBe(1);
        story.StoryPoints.First().Points.ShouldBe((short)13);
    }
}
