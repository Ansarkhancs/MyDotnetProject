using BAL.Interfaces;
using DAL;
using DAL.Enities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
    public class UserRepo : IUser
    {
        private readonly MRContext _context;
        private readonly IPasswordHashService _passwordHashService;

        public UserRepo(MRContext context, IPasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }

        public bool AddUser(User user)
        {
            try
            {
               

                _context.Users.Add(user);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteUser(Guid id)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(x => x.Id == id);
                if (user != null)
                {
                    _context.Users.Remove(user);
                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public User GetUserById(Guid id)
        {
            var userById = _context.Users.FirstOrDefault(u => u.Id == id);
            if (userById == null)
            {
                throw new InvalidOperationException("User not found");
            }
            return userById;
        }

        public void UpdateUser(User user)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.Password = user.Password;
                existingUser.IsActive = user.IsActive;
                existingUser.LastLogin = user.LastLogin;
                existingUser.RoleId = user.RoleId;

                _context.SaveChanges();
            }
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            var findemail = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (findemail == null)
            {
                throw new InvalidOperationException("User not found");
            }
            return findemail;
        }

        public async Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
        {
            var user = GetUserById(userId);

            if (user == null)
            {
                throw new ApplicationException("User not found");
            }
            if (user.Password != currentPassword)
            {
                throw new ApplicationException("Invalid current password");
            }

            user.Password = _passwordHashService.HashPassword(newPassword);
            UpdateUser(user);
        }
    }
}
