using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface IUser
    {
        public bool AddUser(User user);
		void UpdateUser(User user);
		void DeleteUser(Guid id);
		IEnumerable<User> GetAllUsers();
		User GetUserById(Guid id);
		Task<User> GetUserByEmailAsync(string email);
		Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);

	}
}
