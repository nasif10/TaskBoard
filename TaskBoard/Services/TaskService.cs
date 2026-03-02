using TaskBoard.Data;
using TaskBoard.Models;

namespace TaskBoard.Services
{
    public interface ITaskService
    {
        IEnumerable<Tasks> GetTasks(string date1, string date2, string projectid, string orgid, string userid, string status, string priority);
        Tasks GetTask(int id);
        IEnumerable<Tasks> GetTasksByUser(int id);
        IEnumerable<Tasks> GetUserDTasks(int id);
        IEnumerable<Tasks> GetUserTimeline(int id);
        bool InsertTask(Tasks task);
        bool UpdateTask(Tasks task);
        bool UpdateStatus(int id, int status);
        bool DeleteTask(int id);
        IEnumerable<Comment> GetComments(int id);
        bool InsertComment(Comment comment);
        IEnumerable<dynamic> GetKPIStatus(string date1, string date2);
        IEnumerable<dynamic> GetKPIRanking();
        IEnumerable<dynamic> GetUserSummary(string date1, string date2);
    }

    public class TaskService : ITaskService
    {
        private readonly DbAccess _dbAccess;
        public TaskService(DbAccess dbAccess)
        {
            _dbAccess = dbAccess;
        }

        public IEnumerable<Tasks> GetTasks(string date1, string date2, string projectid, string orgid, string userid, string status, string priority)
        {
            try
            {
                IEnumerable<Tasks> tasks = _dbAccess.GetResultList<Tasks>("sp_task", "gettasks", date1, date2, projectid, orgid, userid, status, priority);
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Tasks GetTask(int id)
        {
            try
            {
                Tasks? task = _dbAccess.GetResultSingle<Tasks>("sp_task", "gettask", id);
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<Tasks> GetTasksByUser(int id)
        {
            try
            {
                IEnumerable<Tasks> tasks = _dbAccess.GetResultList<Tasks>("sp_task", "gettasksbyuser", id);
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<Tasks> GetUserDTasks(int id)
        {
            try
            {
                IEnumerable<Tasks> tasks = _dbAccess.GetResultList<Tasks>("sp_task", "getutasks", id);
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<Tasks> GetUserTimeline(int id)
        {
            try
            {
                IEnumerable<Tasks> tasks = _dbAccess.GetResultList<Tasks>("sp_task", "getutimeline", id);
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool InsertTask(Tasks task)
        {
            try
            {
                bool isInserted = _dbAccess.ExecuteCommand("sp_task", "inserttask", task.Title, task.Description, task.ProjectId, task.OrgId, task.Type, task.Priority, task.UserCreated, task.UserAssigned, task.Createdat, task.DueDate, task.Status);
                return isInserted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateTask(Tasks task)
        {
            try
            {
                bool isUpdated = _dbAccess.ExecuteCommand("sp_task", "updatetask", task.Id, task.Title, task.Description, task.ProjectId, task.OrgId, task.Type, task.Priority, task.UserAssigned, task.DueDate);
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateStatus(int id, int status)
        {
            try
            {
                bool isUpdated = _dbAccess.ExecuteCommand("sp_task", "updatestatus", id, status);
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool DeleteTask(int id)
        {
            try
            {
                bool isDeleted = _dbAccess.ExecuteCommand("sp_task", "deletetask", id);
                return isDeleted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<Comment> GetComments(int id)
        {
            try
            {
                IEnumerable<Comment> comments = _dbAccess.GetResultList<Comment>("sp_task", "getcomments", id);
                return comments;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool InsertComment(Comment comment)
        {
            try
            {
                bool isInserted = _dbAccess.ExecuteCommand("sp_task", "insertcomment", comment.TaskId, comment.Text, comment.UserCreated);
                return isInserted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<dynamic> GetKPIStatus(string date1, string date2)
        {
            try
            {
                var status = _dbAccess.GetResultSet("sp_task", "kpi_status", date1, date2);
                return status;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<dynamic> GetKPIRanking()
        {
            try
            {
                var ranking = _dbAccess.GetResultSetMultiple("sp_task", "kpi_ranking");
                return ranking;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<dynamic> GetUserSummary(string date1, string date2)
        {
            try
            {
                var us = _dbAccess.GetResultSet("sp_task", "usersummary", date1, date2);
                return us;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
