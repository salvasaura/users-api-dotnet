using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;
using UserApi.Dto;
using UserApi.Repository;

namespace UserApi.Tests.Repository
{   
    public class UserRepositoryTests
    {
        private readonly UserRepository _repository = new();

        [Fact]
        public async Task CreateAsync_Ok_ReturnsUser()
        {
            var request = new CreateUserRequest("User", 18, "user@mail.com");

            var result = await _repository.CreateAsync(request, CancellationToken.None);

            Assert.True(result.Id > 0);
            Assert.Equal("User", result.Name);
            Assert.Equal(18, result.Age);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            var result = await _repository.GetByIdAsync(999, CancellationToken.None);
            
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_RetursnUser()
        {
            var request = new CreateUserRequest("User", 18, "user@mail.com");
            var userCreated = await _repository.CreateAsync(request, CancellationToken.None);

            var result = await _repository.GetByIdAsync(userCreated.Id, CancellationToken.None);

            Assert.Equal(userCreated.Id, result!.Id);
            Assert.Equal("User", result.Name);
        }

        [Fact]
        public async Task UpdateAsync_ExistingUser_UpdateEmailAndAge()
        {
            var created = await _repository.CreateAsync(new CreateUserRequest("User", 18, "user@mail.com"), CancellationToken.None);

            var updated = await _repository.UpdateAsync(created.Id, new UpdateUserRequest(19, "user@newmail.com"), CancellationToken.None);
            var result = await _repository.GetByIdAsync(created.Id);

            Assert.True(updated);
            Assert.Equal(19, result!.Age);
            Assert.Equal("user@newmail.com", result.Email);
        }

        [Fact]
        public async Task UpdateAsync_NonExistingUser_ReturnsFalse()
        {
            var result = await _repository.UpdateAsync(999, new UpdateUserRequest(20, "mail@mail.com"), CancellationToken.None);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ExistingUser_RemovesIt()
        {
            var created = await _repository.CreateAsync(new CreateUserRequest("User", 18, "user@mail.com"), CancellationToken.None);

            var deleted = await _repository.DeleteAsync(created.Id, CancellationToken.None);

            Assert.True(deleted);
            Assert.Null(await _repository.GetByIdAsync(created.Id, CancellationToken.None));
        }

        [Fact]
        public async Task DeleteAsync_NonExistingUser_ReturnsFalse()
        {
            var result = await _repository.DeleteAsync(999, CancellationToken.None);

            Assert.False(result);
        }

    }
}
