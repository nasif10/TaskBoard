using TaskBoard.Data;
using TaskBoard.Models;

namespace TaskBoard.Services
{
    public interface ISetupService
    {
        IEnumerable<Project> GetProjects();
        Project GetProject(int id);
        bool InsertProject(Project project);
        bool UpdateProject(Project project);
        bool DeleteProject(int id);

        IEnumerable<Org> GetOrgs();
        Org GetOrg(int id);
        bool InsertOrg(Org org);
        bool UpdateOrg(Org org);
        bool DeleteOrg(int id);

        IEnumerable<User> GetUsers();
        IEnumerable<User> GetBUsers();
        User GetUser(int id);
        bool InsertUser(User user);
        bool UpdateUser(User user);
        bool DeleteUser(int id);
    }

    public class SetupService : ISetupService
    {
        private readonly DbAccess _dbAccess;
        public SetupService(DbAccess dbAccess)
        {
            _dbAccess = dbAccess;
        }

        public IEnumerable<Project> GetProjects()
        {
            try
            {
                IEnumerable<Project> projects = _dbAccess.GetResultList<Project>("sp_res", "getprojects");
                return projects;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Project GetProject(int id)
        {
            try
            {
                Project? project = _dbAccess.GetResultSingle<Project>("sp_res", "getproject", id);
                return project;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool InsertProject(Project project)
        {
            try
            {
                bool isInserted = _dbAccess.ExecuteCommand("sp_res", "insertproject", project.Name);
                return isInserted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateProject(Project project)
        {
            try
            {
                bool isUpdated = _dbAccess.ExecuteCommand("sp_res", "updateproject", project.Id, project.Name);
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool DeleteProject(int id)
        {
            try
            {
                bool isDeleted = _dbAccess.ExecuteCommand("sp_res", "deleteproject", id);
                return isDeleted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<Org> GetOrgs()
        {
            try
            {
                IEnumerable<Org> orgs = _dbAccess.GetResultList<Org>("sp_res", "getorgs");
                return orgs;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Org GetOrg(int id)
        {
            try
            {
                Org? org = _dbAccess.GetResultSingle<Org>("sp_res", "getorg", id);
                return org;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool InsertOrg(Org org)
        {
            try
            {
                bool isInserted = _dbAccess.ExecuteCommand("sp_res", "insertorg", org.Name, org.ProjectId);
                return isInserted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateOrg(Org org)
        {
            try
            {
                bool isUpdated = _dbAccess.ExecuteCommand("sp_res", "updateorg", org.Id, org.Name, org.ProjectId);
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool DeleteOrg(int id)
        {
            try
            {
                bool isDeleted = _dbAccess.ExecuteCommand("sp_res", "deleteorg", id);
                return isDeleted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<User> GetUsers()
        {
            try
            {
                IEnumerable<User> users = _dbAccess.GetResultList<User>("sp_res", "getusers");
                return users;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<User> GetBUsers()
        {
            try
            {
                IEnumerable<User> users = _dbAccess.GetResultList<User>("sp_res", "getbusers");
                return users;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public User GetUser(int id)
        {
            try
            {
                User? user = _dbAccess.GetResultSingle<User>("sp_res", "getuser", id);
                return user;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool InsertUser(User user)
        {
            try
            {
                bool isInserted = _dbAccess.ExecuteCommand("sp_res", "insertuser", user.Name, user.Username, user.Password, user.Level);
                return isInserted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateUser(User user)
        {
            try
            {
                bool isUpdated = _dbAccess.ExecuteCommand("sp_res", "updateuser", user.Id, user.Name, user.Username, user.Password, user.Level);
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool DeleteUser(int id)
        {
            try
            {
                bool isDeleted = _dbAccess.ExecuteCommand("sp_res", "deleteuser", id);
                return isDeleted;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
