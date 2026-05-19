using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Tests.Shared;

namespace TS.Tests.UserDomain;

public sealed class UserBlockTests
{
    [Fact]
    public void Create_ShouldCreateUserBlock_WhenMessageIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new UserBuilder()
            .WithId(userId)
            .Build();

        var message = "Violation of platform rules";
        var beforeCreate = DateTime.UtcNow;

        // Act
        var block = UserBlock.Create(user, message);

        var afterCreate = DateTime.UtcNow;

        // Assert
        Assert.NotNull(block);
        Assert.Equal(userId, block.UserId);
        Assert.Equal(message, block.Message);
        Assert.Null(block.UnblockedAt);

        Assert.InRange(block.BlockedAt, beforeCreate, afterCreate);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void Create_ShouldThrowRequiredFieldException_WhenMessageIsEmptyOrWhiteSpace(string invalidMessage)
    {
        // Arrange
        var user = new UserBuilder().Build();

        // Act
        var exception = Assert.Throws<RequiredFieldException>(
            () => UserBlock.Create(user, invalidMessage));

        // Assert
        Assert.NotNull(exception);
    }

    [Fact]
    public void EndBlock_ShouldSetUnblockedAt_WhenBlockIsActive()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var block = UserBlock.Create(user, "Spam");

        var beforeEndBlock = DateTime.UtcNow;

        // Act
        block.EndBlock();

        var afterEndBlock = DateTime.UtcNow;

        // Assert
        Assert.NotNull(block.UnblockedAt);
        Assert.InRange(block.UnblockedAt.Value, beforeEndBlock, afterEndBlock);
    }

    [Fact]
    public void EndBlock_ShouldNotChangeBlockedAt()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var block = UserBlock.Create(user, "Spam");

        var blockedAt = block.BlockedAt;

        // Act
        block.EndBlock();

        // Assert
        Assert.Equal(blockedAt, block.BlockedAt);
    }

    [Fact]
    public void EndBlock_ShouldThrowConflictException_WhenBlockAlreadyClosed()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var block = UserBlock.Create(user, "Spam");

        block.EndBlock();

        var firstUnblockedAt = block.UnblockedAt;

        // Act
        var exception = Assert.Throws<ConflictException>(() => block.EndBlock());

        // Assert
        Assert.NotNull(exception);
        Assert.Equal("Block already closed", exception.Message);
        Assert.Equal(firstUnblockedAt, block.UnblockedAt);
    }

    [Fact]
    public void Create_ShouldPreserveMessage_WhenMessageContainsLeadingOrTrailingSpaces()
    {
        // Arrange
        var user = new UserBuilder().Build();
        var message = "  Suspicious activity  ";

        // Act
        var block = UserBlock.Create(user, message);

        // Assert
        Assert.Equal(message, block.Message);
    }

    [Fact]
    public void Create_ShouldCreateActiveBlock_ByDefault()
    {
        // Arrange
        var user = new UserBuilder().Build();

        // Act
        var block = UserBlock.Create(user, "Temporary restriction");

        // Assert
        Assert.Null(block.UnblockedAt);
    }

    [Fact]
    public void Create_ShouldBindBlockToProvidedUser()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var user = new UserBuilder()
            .WithId(userId)
            .Build();

        // Act
        var block = UserBlock.Create(user, "Manual moderation block");

        // Assert
        Assert.Equal(user.Id, block.UserId);
    }
}