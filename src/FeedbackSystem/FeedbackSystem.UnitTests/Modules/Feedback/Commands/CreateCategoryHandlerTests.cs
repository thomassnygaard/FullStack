using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.Commands;
using FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FeedbackSystem.UnitTests.Modules.Feedback.Commands;

public class CreateCategoryHandlerTests
{
    private readonly IFeedbackRepository _feedbackRepositoryMock;
    private readonly Mock<IFeedbackFactory> _feedbackFactoryMock;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly ICategoryRepository _categoryRepositoryMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly FeedbackWriteDbContext _feedbackWriteDbContext;
    private readonly FeedbackReadDbContext _feedbackReadDbContext;
    private readonly IFeedbackReadService _readService;


    public CreateCategoryHandlerTests()
    {
        _feedbackFactoryMock = new();
        _userContextMock = new();
        _messagePublisherMock = new();
        var options = new DbContextOptionsBuilder<FeedbackWriteDbContext>()
            .UseInMemoryDatabase(databaseName: "testDb")
            .Options;
        var options2 = new DbContextOptionsBuilder<FeedbackReadDbContext>()
            .UseInMemoryDatabase(databaseName: "testDb")
            .Options;
        _feedbackWriteDbContext = new FeedbackWriteDbContext(options);
        _feedbackReadDbContext = new FeedbackReadDbContext(options2);
        _feedbackRepositoryMock = new FeedbackRepository(_feedbackWriteDbContext);
        _categoryRepositoryMock = new CategoryRepository(_feedbackWriteDbContext);

        _readService = new FeedbackReadService(_feedbackReadDbContext);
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

        await _categoryRepositoryMock.AddAsync(new CategoryType(Guid.NewGuid(), "System 1"));
        
        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "User"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
        
        var command = new CreateCategory(feedbackid, "inddprogress");

        var handler = new CreateCategoryHandler(
            _categoryRepositoryMock,
            _userContextMock.Object,
            _readService
        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);


        // Assert
     
        await Assert.ThrowsAsync<UnauthorizedAccessException>(act);
    
    }
    
    [Fact]
    public async void Return_TaskCompleted_When_CategoryIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var feedbackid = Guid.NewGuid();

        var feedback = new FeedbackEntity(new FeedbackId(feedbackid),new FeedbackUserId(userId), new FeedbackTitle("Testing"), new FeedbackText("Testing"),
            new FeedbackType("General"), CategoryType.CreateEmptyObject());
        
        await _feedbackRepositoryMock.AddAsync(feedback);

        await _categoryRepositoryMock.AddAsync(new CategoryType(Guid.NewGuid(), "System 1"));
        
        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "Admin"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
        
        var command = new CreateCategory(feedbackid, "inddprogress");

        var handler = new CreateCategoryHandler(
            _categoryRepositoryMock,
            _userContextMock.Object,
            _readService
        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);
        Task task = act(); // Await the delegate to start the operation.


        // Assert
     
        Assert.True(task.IsCompletedSuccessfully, "The task did not complete successfully.");
    
    }
    
}