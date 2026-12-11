using System.Collections.Concurrent;
using UserApi.Dto;
using UserApi.Mappings;
using UserApi.Models;

namespace UserApi.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<int, User> _users = new();
        private int _id;

        public UserRepository()
        {
            _id++;
            _users[_id] = new User { Id = _id, Name = "Dummy1", Age = 18, Email = "test@dummy.com"};
        }

        public Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
        {
            _id++;
            var user = new User { Id = _id, Name = request.Name, Age = request.Age, Email = request.Email };
            _users[_id] = user;
            return Task.FromResult(user.ToResponse());
        }

        public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            return Task.FromResult(_users.TryRemove(id, out _));
        }

        public Task<UserResponse?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return Task.FromResult(_users.TryGetValue(id, out var user) ? user.ToResponse() : null);
        }

        public Task<List<UserResponse>> GetUsersAsync(CancellationToken ct = default)
        {
            return Task.FromResult(_users.Values.OrderBy(u => u.Id).Select(u => u.ToResponse()).ToList());
        }

        public Task<bool> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default)
        {
            _users.TryGetValue(id, out var user);
            if (user is null)
            {
                return Task.FromResult(false);
            }

            user.Age = request.Age;
            user.Email = request.Email;
            return Task.FromResult(true);
        }
    }
}
