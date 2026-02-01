
using TaskManagementProject.BLL.Services;
using TaskManagementProject.DAL.Repositories;

namespace TaskManagementProject {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<UserService, UserService>();
            builder.Services.AddScoped<TaskService, TaskService>();
            builder.Services.AddScoped<TaskRepo, TaskRepo>();
            builder.Services.AddScoped<UserRepo, UserRepo>();

            //builder.Services.AddSingleton<UserRepo, UserRepo>();
            //builder.Services.AddTransient<UserRepo, UserRepo>();


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
