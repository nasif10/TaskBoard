using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskBoard.Models;
using TaskBoard.Services;

namespace TaskBoard.Controllers
{
    public class SetupController : Controller
    {
        private ISetupService _setupService;
        public SetupController(ISetupService setupService)
        {
            _setupService = setupService;
        }

        public IActionResult Project()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult GetProjects()
        {
            try
            {
                IEnumerable<Project> projects = _setupService.GetProjects();
                return Json(new { success = true, data = projects });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetProject(int id)
        {
            try
            {
                Project project = _setupService.GetProject(id);
                if (project == null)
                {
                    return Json(null);
                }
                return Json(new { success = true, data = project });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult CreateProject([FromBody] Project project)
        {
            try
            {
                bool isInserted = _setupService.InsertProject(project);

                if (isInserted)
                    return Json(new { success = true, message = "Record created successfully." });
                else
                    return Json(new { success = false, message = "Failed to create the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult UpdateProject([FromBody] Project project)
        {
            try
            {
                bool isUpdated = _setupService.UpdateProject(project);
                if (isUpdated)
                    return Json(new { success = true, message = "Record updated successfully." });
                else
                    return Json(new { success = false, message = "Failed to update the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult DeleteProject(int id)
        {
            try
            {
                bool isDeleted = _setupService.DeleteProject(id);
                if (isDeleted)
                    return Json(new { success = true, message = "Record deleted successfully." });
                else
                    return Json(new { success = false, message = "Failed to delete the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult Org()
        {
            return View();
        }

        public JsonResult GetOrgs()
        {
            try
            {
                IEnumerable<Org> orgs = _setupService.GetOrgs();
                return Json(new { success = true, data = orgs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetOrg(int id)
        {
            try
            {
                Org org = _setupService.GetOrg(id);
                if (org == null)
                {
                    return Json(null);
                }
                return Json(new { success = true, data = org });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        public JsonResult GetOrgsByProject(string pid)
        {
            try
            {
                IEnumerable<Org> orgs = _setupService.GetOrgs().Where(p => p.ProjectId == pid);
                return Json(new { success = true, data = orgs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult CreateOrg([FromBody] Org org)
        {
            try
            {
                bool isInserted = _setupService.InsertOrg(org);

                if (isInserted)
                    return Json(new { success = true, message = "Record created successfully." });
                else
                    return Json(new { success = false, message = "Failed to create the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult UpdateOrg([FromBody] Org org)
        {
            try
            {
                bool isUpdated = _setupService.UpdateOrg(org);
                if (isUpdated)
                    return Json(new { success = true, message = "Record updated successfully." });
                else
                    return Json(new { success = false, message = "Failed to update the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult DeleteOrg(int id)
        {
            try
            {
                bool isDeleted = _setupService.DeleteOrg(id);
                if (isDeleted)
                    return Json(new { success = true, message = "Record deleted successfully." });
                else
                    return Json(new { success = false, message = "Failed to delete the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult Users()
        {
            return View();
        }

        public JsonResult GetUsers()
        {
            try
            {
                IEnumerable<User> users = _setupService.GetUsers();
                var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
                IEnumerable<User> filteredusers = roleClaim == "0" ? users : users.Where(u => u.Level == 2);
                return Json(new { success = true, data = filteredusers });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetUser(int id)
        {
            try
            {
                User user = _setupService.GetUser(id);
                if (user == null)
                {
                    return Json(null);
                }
                return Json(new { success = true, data = user });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult CreateUser([FromBody] User user)
        {
            try
            {
                bool isInserted = _setupService.InsertUser(user);

                if (isInserted)
                    return Json(new { success = true, message = "Record created successfully." });
                else
                    return Json(new { success = false, message = "Failed to create the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult UpdateUser([FromBody] User user)
        {
            try
            {
                bool isUpdated = _setupService.UpdateUser(user);
                if (isUpdated)
                    return Json(new { success = true, message = "Record updated successfully." });
                else
                    return Json(new { success = false, message = "Failed to update the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult DeleteUser(int id)
        {
            try
            {
                bool isDeleted = _setupService.DeleteUser(id);
                if (isDeleted)
                    return Json(new { success = true, message = "Record deleted successfully." });
                else
                    return Json(new { success = false, message = "Failed to delete the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetBUsers()
        {
            try
            {
                var users = _setupService.GetBUsers().Select(u => new { u.Id, u.Name });
                return Json(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetRUsers(string uid)
        {
            try
            {
                var users = _setupService.GetBUsers().Where(u => u.Id != uid).Select(u => new { u.Id, u.Name });
                return Json(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
