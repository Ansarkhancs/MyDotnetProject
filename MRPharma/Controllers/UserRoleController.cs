using BAL.Interfaces;
using DAL.Enities;
using DAL.Migrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	[Authorize]
	public class UserRoleController : Controller
	{
		private readonly IUserRole _userRoleservice;
		private readonly IDeletedRecord _deletedRecord;

		public UserRoleController(IUserRole userRoleservice,IDeletedRecord deletedRecord)
		{
			_userRoleservice = userRoleservice;
			_deletedRecord = deletedRecord;
		}

		[HttpGet]
		public IActionResult UserRoles()
		{
			
			try
			{
				var userrole = _userRoleservice.GetAllUserRole()
					.Select(pt => new UserRoleModel
					{
						Id = pt.Id,
						Name = pt.Name,
						IsActive = pt.IsActive
					});
				return View(userrole);
			}
			catch (Exception)
			{
				throw;
			}

		}

		public ActionResult Create()
		{
			return View();
		}

		
		[HttpPost]
		public ActionResult Create(UserRoleModel userrole)
		{
			if (ModelState.IsValid)
			{
				var adduserrole = new UserRole();
				adduserrole.IsActive = userrole.IsActive;
				adduserrole.Name = userrole.Name;
				_userRoleservice.AddUserRole(adduserrole);
				TempData["SuccessMessage"] = "UserRole has been defined successfully!";
				return RedirectToAction("UserRoles");
			}
			return View(userrole);
			

		}

		public ActionResult Edit(Guid id)
		{
			var userRole = _userRoleservice.GetUserRoleById(id);
			if (userRole == null)
			{
				return NotFound();
			}

			var userRoleModel = new UserRoleModel
			{
				Id = userRole.Id,
				Name = userRole.Name,
				IsActive = userRole.IsActive
			};
			return View(userRoleModel);
		}



		[HttpPost]
		public ActionResult Edit(Guid id, UserRoleModel userrole)
		{
			try
			{
				if(ModelState.IsValid)
				{
				var addrole=new UserRole();
				addrole.Id = userrole.Id;
				addrole.Name = userrole.Name;
				addrole.IsActive = userrole.IsActive;
				_userRoleservice.UpdateUserRole(addrole);
				return RedirectToAction("UserRoles");
                }
				return View(userrole);

            }
			catch (Exception)
			{

				throw;
			}
		}

		[HttpGet]
		public async Task<IActionResult> Delete(Guid id)
		{
			var user=_userRoleservice.GetUserRoleById(id);
			if (user == null)
			{
				return NotFound();
			}
			var deletedRecords = new DeletedRecord
			{
				ModuleType = "UserRole",
				ModuleId=user.Id,
				DeletedAt = DateTime.Now,
				DeletedBy = User.Identity.Name
			};
			_deletedRecord.AddDeletedRecord(deletedRecords);
			
			_userRoleservice.DeleteUserRole(id);
			return RedirectToAction(nameof(UserRoles));
		}
	}
}
