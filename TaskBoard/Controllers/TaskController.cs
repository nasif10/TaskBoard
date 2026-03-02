using Microsoft.AspNetCore.Mvc;
using TaskBoard.Models;
using TaskBoard.Services;

namespace TaskBoard.Controllers
{
    public class TaskController : Controller
    {
        private ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public JsonResult GetDashboardStatus(string date1, string date2)
        {
            try
            {
                var status = _taskService.GetKPIStatus(date1, date2);
                return Json(new { success = true, data = status });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetDashboardRanking()
        {
            try
            {
                var rank = _taskService.GetKPIRanking();
                return Json(new { success = true, data = rank });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetTasks(string date1, string date2, string projectid, string orgid, string userid, string status, string priority)
        {
            try
            {
                IEnumerable<Tasks> tasks = _taskService.GetTasks(date1, date2, projectid, orgid, userid, status, priority);
                return Json(new { success = true, data = tasks });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetUserDTasks()
        {
            try
            {
                int userid = int.Parse(User.FindFirst("id")?.Value!);
                IEnumerable<Tasks> tasks = _taskService.GetUserDTasks(userid);
                return Json(new { success = true, data = tasks });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetTasksByUser(int id)
        {
            try
            {
                IEnumerable<Tasks> tasks = _taskService.GetTasksByUser(id);
                return Json(new { success = true, data = tasks });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetTask(int id)
        {
            try
            {
                Tasks task = _taskService.GetTask(id);
                return Json(new { success = true, data = task });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult CreateTask([FromBody] Tasks tasks)
        {
            try
            {
                tasks.UserCreated = User.FindFirst("id")?.Value!;

                if (!User.IsInRole("0"))
                {
                    tasks.UserAssigned = User.FindFirst("id")?.Value!;
                }

                bool isInserted = _taskService.InsertTask(tasks);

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

        public JsonResult UpdateTask([FromBody] Tasks tasks)
        {
            try
            {
                bool isInserted = _taskService.UpdateTask(tasks);

                if (isInserted)
                    return Json(new { success = true, message = "Record updated successfully." });
                else
                    return Json(new { success = false, message = "Failed to update the record." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult UpdateStatus(int id, int status)
        {
            try
            {
                bool isUpdated = _taskService.UpdateStatus(id, status);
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

        public JsonResult DeleteTask(int id)
        {
            try
            {
                bool isDeleted = _taskService.DeleteTask(id);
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

        public JsonResult GetComments(int id)
        {
            try
            {
                var comments = _taskService.GetComments(id);
                return Json(new { success = true, data = comments });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult CreateComment([FromBody] Comment comment)
        {
            try
            {
                comment.UserCreated = User.FindFirst("id")?.Value!;
                bool isInserted = _taskService.InsertComment(comment);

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

        public JsonResult GetUserSummary(string date1, string date2)
        {
            try
            {
                var us = _taskService.GetUserSummary(date1, date2);
                return Json(new { success = true, data = us });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetTimeline()
        {
            try
            {
                int userid = int.Parse(User.FindFirst("id")?.Value!);
                IEnumerable<Tasks> tasks = _taskService.GetUserTimeline(userid);
                return Json(new { success = true, data = tasks });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
