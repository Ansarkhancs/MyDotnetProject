using BAL.Interfaces;
using BAL.Reps;
using DAL.Enities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MRPharma.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MRPharma.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUser _userService;
        private readonly IUserRole _userRoleService;
        private readonly IPasswordHashService _passwordHashService;
		private readonly IDeletedRecord _deletedRecord;

		public UsersController(IUser userService, IUserRole userRoleService, IPasswordHashService passwordHashService,IDeletedRecord deletedRecord)
        {
            _userService = userService;
            _userRoleService = userRoleService;
            _passwordHashService = passwordHashService;
			_deletedRecord = deletedRecord;
		}

        [HttpGet]
        public IActionResult Users()
        {
            try
            {
                var userListModel = new List<UserModel>();
                var users = _userService.GetAllUsers();
                if (users != null)
                {
                    foreach (var item in users)
                    {
                        var RoleName = _userRoleService.GetUserRoleById(item.RoleId);
                        if (RoleName != null)
                        {
                            var model = new UserModel()
                            {
                                Email = item.Email,
                                Name = item.Name,
                                RoleName = RoleName.Name,
                                Id = item.Id,
                                IsActive = item.IsActive
                            };
                            userListModel.Add(model);
                        }
                    }
                }
                return View(userListModel);
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public ActionResult Create()
        {
            var userRoles = _userRoleService.GetAllUserRole();
            ViewBag.Roles = userRoles.Select(role => new SelectListItem
            {
                Value = role.Id.ToString(),
                Text = role.Name
            }).ToList();
            return View();
        }
      
        [HttpPost]
        public ActionResult Create(UserModel user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var adduser = new User();
                    adduser.IsActive = user.IsActive;
                    adduser.Name = user.Name;
                    adduser.Password = _passwordHashService.HashPassword(user.Password);
                    adduser.Email = user.Email;
                    adduser.RoleId = user.RoleId ?? Guid.Empty;
                    _userService.AddUser(adduser);
                    TempData["SuccessMessage"] = "User has been added successfully!";
                    return RedirectToAction("Users");
                }
                else
                {
                    DropdownRole();
                    return View(user);
                }
               
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ActionResult Edit(Guid id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }

            var userModel = new UserModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                IsActive = user.IsActive,
                RoleId = user.RoleId,
            };

            var userRoles = _userRoleService.GetAllUserRole();
            ViewBag.Roles = userRoles.Select(role => new SelectListItem
            {
                Value = role.Id.ToString(),
                Text = role.Name
            }).ToList();

            return View(userModel);
        }

        [HttpPost]
        public ActionResult Edit(UserModel user)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    var adduser = new User();
                    adduser.Id = user.Id;
                    adduser.IsActive = user.IsActive;
                    adduser.Name = user.Name;
                    adduser.Password = _passwordHashService.HashPassword(user.Password);
                    adduser.Email = user.Email;
                    adduser.RoleId = user.RoleId ?? Guid.Empty;
                    _userService.UpdateUser(adduser);
                    return RedirectToAction("Users");
                }
                else
                {
                    DropdownRole();
                    return View(user);
                }
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user=_userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            var deletedRecords = new DeletedRecord
            {
                ModuleType = "User",
                ModuleId = user.Id,
                DeletedAt = DateTime.Now,
                DeletedBy = User.Identity.Name
            };
            _deletedRecord.AddDeletedRecord(deletedRecords);
            _userService.DeleteUser(id);
            return RedirectToAction(nameof(Users));
        }
        private void DropdownRole()
        {
            var userRoles = _userRoleService.GetAllUserRole();
            ViewBag.Roles = userRoles.Select(role => new SelectListItem
            {
                Value = role.Id.ToString(),
                Text = role.Name
            }).ToList();
        }
    }
}
