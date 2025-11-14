using DewHotel4.Data.DTOs;
using System.Collections.Generic;

namespace DewHotel4.Data.Interfaces
{
    public interface IUserService
    {
        IEnumerable<UserDto> GetAllUsers();
        UserDto? GetById(int id);
        UserDto? GetByUsername(string username); // add this
        void CreateUser(UserDto user);
        void UpdateUser(UserDto user);
        void DeleteUser(int id);
    }
}