using Microsoft.AspNetCore.Mvc;
using Moq;
using UserApi.Controllers;
using UserApi.Dto;
using UserApi.Repository;

namespace UserApi.Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _controller = new UsersController(_repository.Object);
    }

    [Fact]
    public async Task GetById_UserNotFound_ReturnsNotFound()
    {
        _repository
            .Setup(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserResponse?)null);

        var result = await _controller.GetById(42, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedAtAction()
    {
        var response = new UserResponse(5, "User", 18, "user@mail.com");
        _repository
            .Setup(r => r.CreateAsync(It.IsAny<CreateUserRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.Create(new CreateUserRequest("User", 18, "user@mail.com"), CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(UsersController.GetById), created.ActionName);
        Assert.Equal(response, created.Value);
    }

    [Fact]
    public async Task Delete_ExistingUser_ReturnsNoContent()
    {
        _repository
            .Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Delete(1, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        _repository.Verify(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }
}