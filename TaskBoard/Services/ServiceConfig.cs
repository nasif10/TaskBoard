namespace TaskBoard.Services
{
    public class ServiceConfig
    {
        public static void AddServices(IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ISetupService, SetupService>();
            services.AddScoped<ITaskService, TaskService>();
        }
    }
}
