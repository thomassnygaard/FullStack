using System.Security.Claims;
using FeedbackSystem.Modules.Comment.Core.Commands;
using FeedbackSystem.Modules.Comment.Core.Commands.Handlers;
using FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Comment.Core.DAL.Repositories;
using FeedbackSystem.Modules.Comment.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FeedbackSystem.UnitTests.Modules.Comment.Commands;

public class CreateCommentHandlerTests
{
    private readonly ICommentRepository _commentRepositoryMock;
    private readonly ICommentFactory _commentFactory;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly CommentWriteDbContext _commentWriteDbContext;


    public CreateCommentHandlerTests()
    {
        _commentFactory = new CommentFactory();
        _userContextMock = new();
        _messagePublisherMock = new();
        var options = new DbContextOptionsBuilder<CommentWriteDbContext>()
            .UseInMemoryDatabase(databaseName: "testDb")
            .Options;
        _commentWriteDbContext  = new CommentWriteDbContext(options);
        _commentRepositoryMock = new CommentRepository(_commentWriteDbContext);
    }
    [Fact]
    public async void Return_TaskCompleted_When_CommentIsValid()
    {
        var userId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

  

        var user = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier,  "John Doe"),
            new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(ClaimTypes.Role, "User"),
        }, "Bearer", ClaimTypes.Name, ClaimTypes.Role);

                _userContextMock.Setup(x => x.GetCurrentUser()).Returns(user);
                
                // Arrange
        var command = new CreateComment(commentId, userId, "Test");
        
        
        var handler = new CreateCommentHandler(
            _commentRepositoryMock,
            _commentFactory,
            _userContextMock.Object,
            _messagePublisherMock.Object
        );

        // Act
        Func<Task> act = async () => await handler.HandleAsync(command);
        Task task = act(); // Await the delegate to start the operation.


        // Assert
     
        Assert.True(task.IsCompletedSuccessfully, "The task did not complete successfully.");
    }
    
}