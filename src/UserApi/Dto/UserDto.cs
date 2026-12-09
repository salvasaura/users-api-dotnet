using System.ComponentModel.DataAnnotations;

namespace UserApi.Dto
{
    public record CreateUserRequest(
        [Required] string Name, 
        [Range(1,120)] int Age,
        [Required, RegularExpression("^[A-Za-z0-9]+@[A-Za-z]+\\.[A-Za-z]{1,3}$")] string Email);

    public record UpdateUserRequest(
        [Range(1, 120)] int Age,
        [Required, RegularExpression("^[A-Za-z0-9]+@[A-Za-z]+\\.[A-Za-z]{1,3}$")] string Email);

    public record UserResponse(int Id, string Name, int Age, string Email);


}
