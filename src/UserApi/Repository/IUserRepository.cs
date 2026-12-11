using UserApi.Dto;

namespace UserApi.Repository
{
    public interface IUserRepository
    {
        Task<List<UserResponse>> GetUsersAsync(CancellationToken ct = default);
        Task<UserResponse?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
