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

        // The return type of Task<User> indicates that the method is asynchronous and will eventually return a User object.
		// The Task represents an ongoing operation that will complete at some point in the future, and the User is the
		// result that will be provided when the task completes.
        Task<User> GetUserByEmailAsync(string email);
		Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);

	}
}
