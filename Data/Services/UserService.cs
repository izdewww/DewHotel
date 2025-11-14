using DewHotel4.Data.DTOs;
using DewHotel4.Data.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DewHotel4.Data.Services
{
    public class UserService : IUserService
    {
        private readonly DatabaseService _db;
        public UserService(DatabaseService db) => _db = db;

        public IEnumerable<UserDto> GetAllUsers()
        {
            var dt = _db.ExecuteQuery("SELECT Id, FullName, Username, Password, Role FROM Users");
            foreach (DataRow row in dt.Rows)
            {
                yield return new UserDto
                {
                    Id = (int)row["Id"],
                    FullName = row["FullName"].ToString(),
                    Username = row["Username"].ToString()!,
                    Password = row["Password"].ToString()!,
                    Role = row["Role"].ToString()!
                };
            }
        }

        public UserDto? GetByUsername(string username)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, FullName, Username, Password, Role FROM Users WHERE Username=@Username",
                new SqlParameter("@Username", username));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new UserDto
            {
                Id = (int)row["Id"],
                FullName = row["FullName"].ToString(),
                Username = row["Username"].ToString()!,
                Password = row["Password"].ToString()!,
                Role = row["Role"].ToString()!
            };
        }

        public UserDto? GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, FullName, Username, Password, Role FROM Users WHERE Id=@Id",
                new SqlParameter("@Id", id));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new UserDto
            {
                Id = (int)row["Id"],
                FullName = row["FullName"].ToString(),
                Username = row["Username"].ToString()!,
                Password = row["Password"].ToString()!,
                Role = row["Role"].ToString()!
            };
        }

        public void CreateUser(UserDto user)
        {
            _db.ExecuteNonQuery(
                @"INSERT INTO Users (FullName, Username, Password, Role) 
                  VALUES (@FullName, @Username, @Password, @Role)",
                new SqlParameter("@FullName", user.FullName ?? (object)DBNull.Value),
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@Password", user.Password),
                new SqlParameter("@Role", user.Role));
        }

        public void UpdateUser(UserDto user)
        {
            _db.ExecuteNonQuery(
                @"UPDATE Users 
                  SET FullName=@FullName, Username=@Username, Password=@Password, Role=@Role
                  WHERE Id=@Id",
                new SqlParameter("@FullName", user.FullName ?? (object)DBNull.Value),
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@Password", user.Password),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@Id", user.Id));
        }

        public void DeleteUser(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Users WHERE Id=@Id", new SqlParameter("@Id", id));
        }
    }
}
