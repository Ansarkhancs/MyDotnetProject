using BAL.Interfaces;
using DAL;
using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
	public class UserRoleRepo :IUserRole
	{
		private MRContext _context;
		public UserRoleRepo(MRContext context) 
		{
			_context = context;
		}

		public bool AddUserRole(UserRole userrole)
		{
			try
			{
				_context.UserRoles.Add(userrole);
				_context.SaveChanges();
				return true;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public void DeleteUserRole(Guid id)
		{
			var userrole= _context.UserRoles.FirstOrDefault(x => x.Id == id);
			if (userrole != null)
			{
				_context.UserRoles.Remove(userrole);
				_context.SaveChanges();
			}
		}

		public IEnumerable<UserRole> GetAllUserRole()
		{
			return _context.UserRoles.ToList();
		}

		public UserRole GetUserRoleById(Guid id)
		{
			try
			{

				var UserbyId = _context.UserRoles.FirstOrDefault(x => x.Id == id);
                if (UserbyId == null)
                {
                    throw new InvalidOperationException("User not found");
                }
                return UserbyId;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public void UpdateUserRole(UserRole userrole)
		{
			try
			{
				var ExistUserRole = _context.UserRoles.FirstOrDefault(x => x.Id == userrole.Id);
				if (ExistUserRole != null)
				{
					ExistUserRole.Name= userrole.Name;
					ExistUserRole.IsActive=userrole.IsActive;
					_context.SaveChanges();
				}
			}
			catch (Exception)
			{

				throw;
			}
			
		}
		public string GetRoleNameById(Guid roleId)
		{
			var role = _context.UserRoles.FirstOrDefault(r => r.Id == roleId);

			return role != null ? role.Name : "";
		}
	}
}
