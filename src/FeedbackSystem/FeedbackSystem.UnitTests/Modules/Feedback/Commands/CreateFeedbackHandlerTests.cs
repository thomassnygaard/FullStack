using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.Commands;
using FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FeedbackSystem.UnitTests.Modules.Feedback.Commands;

public class CreateFeedbackHandlerTests
{
    private readonly IFeedbackRepository _feedbackRepositoryMock;
    private readonly Mock<IFeedbackFactory> _feedbackFactoryMock;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly FeedbackWriteDbContext _feedbackWriteDbContext;


    public CreateFeedbackHandlerTests()
    {
        _feedbackFactoryMock = new();
        _userContextMock = new();
        _categoryRepositoryMock = new();
        _messagePublisherMock = new();
        var options = new DbContextOptionsBuilder<FeedbackWriteDbContext>()
            .UseInMemoryDatabase(databaseName: "testDb")
            .Options;
        _feedbackWriteDbContext  = new FeedbackWriteDbContext(options);

        _feedbackRepositoryMock = new FeedbackRepository(_feedbackWriteDbContext);
    }

    [Fact]
    public async void Return_Exception_When_UserIsNull()
    {
        // Arrange
        var command = new CreateFeedback(Guid.NewGuid(), "Test 1", "Test text", "General", Guid.NewGuid());

        var handler = new CreateFeedbackHandler(
            _feedbackRepositoryMock,
            _feedbackFactoryMock.Object,
            _userContextMock.Object,
            _messagePublisherMock.Object,
            _categoryRepositoryMock.Object
        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<InvalidUserException>(act);
    }
    
    [Fact]
    public async void Return_Exception_When_FeedbackTypeIsInvalid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "Admin"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
        
        var command = new CreateFeedback(Guid.NewGuid(), "Test 1", "Test text", "Genereral", Guid.NewGuid());

        var handler = new CreateFeedbackHandler(
            _feedbackRepositoryMock,
            _feedbackFactoryMock.Object,
            _userContextMock.Object,
            _messagePublisherMock.Object,
            _categoryRepositoryMock.Object
        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<InvalidFeedbackTypeException>(act);
    }
    
    //  [Fact]
    //  public async void Return_TaskCompleted_When_FeedbackIsValid()
    //  {
    //      // Arrange
    //      var userId = Guid.NewGuid();
    //      var user = new ClaimsIdentity(new Claim[]
    //      {
    //          new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
    //          new Claim(ClaimTypes.Name, userId.ToString()),
    //          new Claim(ClaimTypes.Role, "Admin"),
    //      }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);
    //
    //      _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
    //      
    //      var command = new CreateFeedback(Guid.NewGuid(), "Test 1", "Test text", "General", Guid.NewGuid());
    //
    //      var handler = new CreateFeedbackHandler(
    //          _feedbackRepositoryMock,
    //          _feedbackFactoryMock.Object,
    //          _userContextMock.Object,
    //          _messagePublisherMock.Object,
    //          _categoryRepositoryMock.Object
    //      );
    //
    //      // Act
    //      Func<Task> act = async () => await handler.HandleAsync(command);
    //      Task task = act(); 
    //      
    //      // Assert
    //      await task; // Await the task to check if it completed successfully.
    //      Assert.True(task.IsCompletedSuccessfully, "The task did not complete successfully.");
    // }
}