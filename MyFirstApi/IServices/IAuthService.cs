using Microsoft.Identity.Client;
using MyFirstApi.Dto;

namespace MyFirstApi.IServices
{
    public interface IAuthService
    {
        Task<Tuple<int, TokenDto>> LoginUser(UserDto userDto);

        Task<Tuple<int, string>> RegisterUser(UserDto dto); 
    }
}