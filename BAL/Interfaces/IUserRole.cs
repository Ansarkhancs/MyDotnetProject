using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface IUserRole
	{
		public bool AddUserRole(UserRole userrole);
		void UpdateUserRole(UserRole userrole);
		void DeleteUserRole(Guid id);
		IEnumerable<UserRole> GetAllUserRole();
		UserRole GetUserRoleById(Guid id);
		string GetRoleNameById(Guid roleId);
	}
}
