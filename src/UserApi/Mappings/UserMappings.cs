using UserApi.Dto;
using UserApi.Models;

namespace UserApi.Mappings
{    public static class UserMappings
    {
        public static UserResponse ToResponse(this User user) =>
            new UserResponse(user.Id, user.Name, user.Age, user.Email);
    }
}
