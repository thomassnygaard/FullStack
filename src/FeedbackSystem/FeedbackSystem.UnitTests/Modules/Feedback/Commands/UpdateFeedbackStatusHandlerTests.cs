using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.Commands;
using FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FeedbackSystem.UnitTests.Modules.Feedback.Commands;

public class UpdateFeedbackStatusHandlerTests
{
    private readonly IFeedbackRepository _feedbackRepositoryMock;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly FeedbackWriteDbContext _feedbackWriteDbContext;


    public UpdateFeedbackStatusHandlerTests()
    {
        var options = new DbContextOptionsBuilder<FeedbackWriteDbContext>()
            .UseInMemoryDatabase(databaseName: "testDb")
            .Options;
        _feedbackWriteDbContext  = new FeedbackWriteDbContext(options);
        _feedbackRepositoryMock = new FeedbackRepository(_feedbackWriteDbContext);
        _userContextMock = new();
        _messagePublisherMock = new();
    }
    
    
    [Fact]
    public async void Return_TaskCompleted_When_StatusUpdateIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var feedbackid = Guid.NewGuid();

        var feedback = new FeedbackEntity(new FeedbackId(feedbackid),new FeedbackUserId(userId), new FeedbackTitle("Testing"), new FeedbackText("Testing"),
            new FeedbackType("General"), CategoryType.CreateEmptyObject());
        
        await _feedbackRepositoryMock.AddAsync(feedback);
        
        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "Admin"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
        
        var command = new UpdateFeedbackStatus(feedbackid, "inprogress");

        var handler = new UpdateFeedbackStatusHandler(
            _feedbackRepositoryMock,
            _userContextMock.Object,
            _messagePublisherMock.Object

        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);
        Task task = act(); // Await the delegate to start the operation.

        
        // Assert
        Assert.True(task.IsCompletedSuccessfully, "The task did not complete successfully.");
    }
    
    [Fact]
    public async void Return_Exception_When_UserIsNotAdmin()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var feedbackid = Guid.NewGuid();

        var feedback = new FeedbackEntity(new FeedbackId(feedbackid),new FeedbackUserId(userId), new FeedbackTitle("Testing"), new FeedbackText("Testing"),
            new FeedbackType("General"), CategoryType.CreateEmptyObject());
        
        await _feedbackRepositoryMock.AddAsync(feedback);
        
        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "User"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
        
        var command = new UpdateFeedbackStatus(feedbackid, "inprogress");

        var handler = new UpdateFeedbackStatusHandler(
            _feedbackRepositoryMock,
            _userContextMock.Object,
            _messagePublisherMock.Object

        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);
        Task task = act(); // Await the delegate to start the operation.

        
        // Assert
        await Assert.ThrowsAsync<UnAuthorizedUserException>(act);
    }
    
    [Fact]
    public async void Return_Exception_When_StatusIsInvalid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var feedbackid = Guid.NewGuid();

        var feedback = new FeedbackEntity(new FeedbackId(feedbackid),new FeedbackUserId(userId), new FeedbackTitle("Testing"), new FeedbackText("Testing"),
            new FeedbackType("General"), CategoryType.CreateEmptyObject());
        
        await _feedbackRepositoryMock.AddAsync(feedback);
        
        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "Admin"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
        
        var command = new UpdateFeedbackStatus(feedbackid, "inddprogress");

        var handler = new UpdateFeedbackStatusHandler(
            _feedbackRepositoryMock,
            _userContextMock.Object,
            _messagePublisherMock.Object

        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);
        Task task = act(); // Await the delegate to start the operation.

        
        // Assert
        await Assert.ThrowsAsync<InvalidStatusTypeException>(act);
    }

}