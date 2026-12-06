using System.Net;
using Application.Notification;
using Application.UseCases.Planning.Matches.CreateMatch;
using Domain.Abstractions.Auth.Models;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;

namespace Application.Tests;

public sealed class CreateMatchCommandHandlerTests
{
    [Fact]
    public async Task CreateMatch_ShouldReturnNullAndNotifyNotFound_WhenRoleDoesNotExist()
    {
        // Arrange
        await using var dbContext = TestApplicationDbContext.CreateInMemory();
        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(1);
        var notifications = new NotificationService();
        var handler = new CreateMatchCommandHandler(dbContext, currentAccount, notifications);
        var command = new CreateMatchCommand
        {
            Description = "Sprint 10 Planning",
            RoleId = 99,
            ShouldSpectate = false
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        result.ShouldBeNull();
        notifications.HasNotifications().ShouldBeTrue();
        notifications.GetNotifications().ShouldContain(n =>
            n.Code == "Roles.NotFound" &&
            n.HttpStatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateMatch_ShouldPersistMatchAndSpectatingParticipant_WhenRoleExistsAndShouldSpectateIsTrue()
    {
        // Arrange
        await using var dbContext = TestApplicationDbContext.CreateInMemory();
        dbContext.Roles.Add(new Role(1, "Scrum Master", "SM"));
        await dbContext.SaveChangesAsync();

        var currentAccount = Substitute.For<ICurrentAccount>();
        currentAccount.AccountId.Returns(42);
        var notifications = new NotificationService();
        var handler = new CreateMatchCommandHandler(dbContext, currentAccount, notifications);
        var command = new CreateMatchCommand
        {
            Description = "Sprint 11 Planning",
            RoleId = 1,
            ShouldSpectate = true
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        result.ShouldNotBeNull();
        notifications.HasNotifications().ShouldBeFalse();
        var savedMatch = await dbContext.Matches
            .Include(m => m.Participants)
            .FirstOrDefaultAsync();
        savedMatch.ShouldNotBeNull();
        savedMatch.Description.ShouldBe("Sprint 11 Planning");
        savedMatch.Participants.Count.ShouldBe(1);
        savedMatch.Participants.First().IsSpectating.ShouldBeTrue();
    }
}
