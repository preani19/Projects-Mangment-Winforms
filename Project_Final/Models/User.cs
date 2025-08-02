
using Project_Final.Environment;
using System.Data;

namespace Project_Final.Models
{
    public partial class User
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Password { get; set; }

        public static DataTable GetUsers()
            => Repository.GetAll("select_users");

        public static DataTable SearchUsers(string name)
            => Repository.GetAll(
                "search_users",
                new Dictionary<string, object>
                {
                    ["@Name"] = name
                });

        public void AddUser()
            => Repository.Execute(
                "add_user",
                new Dictionary<string, object>
                {
                    ["@Name"] = Name ?? string.Empty,
                    ["@Password"] = Password ?? string.Empty
                });

        public void EditUser()
            => Repository.Execute(
                "update_users",
                new Dictionary<string, object>
                {
                    ["@Id"] = Id,
                    ["@Name"] = Name ?? string.Empty,
                    ["@Password"] = Password ?? string.Empty
                });

        public void DeleteUser()
            => Repository.Execute(
                "delete_user",
                new Dictionary<string, object>
                {
                    ["@Id"] = Id
                });
    }

}
