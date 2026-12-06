using System.Net;
using Application.Notification;
using Domain.Abstractions.Auth.Models;
using Domain.Entities;
using NSubstitute;
using Shouldly;

namespace Application.Tests;

public sealed class DomainMatchAndStoryTests
{
    [Fact]
    public void RegisterNewStoryAs_ShouldIncrementOrder_WhenStoriesAreAdded()
    {
        // Arrange
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(1);
        var match = new Match(currentAccount, "Sprint 42 Planning");
        var notifications = new NotificationService();

        // Act
        var first = match.RegisterNewStoryAs("Auth setup", "US-101", notifications);
        var second = match.RegisterNewStoryAs("Payment webhook", "US-102", notifications);

        // Assert
        first.ShouldNotBeNull();
        second.ShouldNotBeNull();
        first.Order.ShouldBe((short)1);
        second.Order.ShouldBe((short)2);
        notifications.HasNotifications().ShouldBeFalse();
    }

    [Fact]
    public void RegisterNewStoryAs_ShouldAddConflictNotification_WhenStoryNumberIsDuplicated()
    {
        // Arrange
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(1);
        var match = new Match(currentAccount, "Sprint 42 Planning");
        var notifications = new NotificationService();
        match.RegisterNewStoryAs("Auth setup", "US-101", notifications);

        // Act
        var duplicate = match.RegisterNewStoryAs("Another story", "US-101", notifications);

        // Assert
        duplicate.ShouldBeNull();
        notifications.HasNotifications().ShouldBeTrue();
        notifications.GetNotifications().ShouldContain(n =>
            n.Code == "Story.DuplicatedNumber" &&
            n.HttpStatusCode == HttpStatusCode.Conflict);
    }

    [Fact]
    public void HaveAllParticipantsThatAreNotSpectatorsVotedFor_ShouldIgnoreSpectators_WhenCheckingVotes()
    {
        // Arrange
        var adminAccount = Substitute.For<ICurrentAccount>();
        adminAccount.AccountId.Returns(1);
        var spectatorAccount = Substitute.For<ICurrentAccount>();
        spectatorAccount.AccountId.Returns(2);

        var role = new Role(1, "Developer", "DEV");
        var match = new Match(adminAccount, "Sprint 42");
        var voter = new Participant(adminAccount, role);
        var spectator = new Participant(spectatorAccount, role);
        spectator.SpectateMatch();

        match.Receive(voter);
        match.Receive(spectator);

        var story = new Story(match, "Implement cache", "US-200", 1) { StoryId = 10 };
        story.Vote(5, voter);

        // Act
        var allVoted = match.HaveAllParticipantsThatAreNotSpectatorsVotedFor(story);

        // Assert
        allVoted.ShouldBeTrue();
    }

    [Fact]
    public void Close_ShouldMarkMatchAsClosed_WhenCalled()
    {
        // Arrange
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(1);
        var match = new Match(currentAccount, "Sprint 42");

        // Act
        match.Close();

        // Assert
        match.HasClosed.ShouldBeTrue();
    }
}
