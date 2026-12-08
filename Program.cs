using GymSystem_backend.Contexts;
using GymSystem_backend.Repositories.Classes;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Classes;
using GymSystem_backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymSystem_backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder appBuilder = WebApplication.CreateBuilder(args);
            var builder = appBuilder;

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
                );

            builder.Services.AddScoped<IPlanRepositories, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepositry>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddAutoMapper(o =>
            {
                o.CreateMap<Entities.Member, ViewModels.Member.MemberViewModel>();
                //o.CreateMap<Entities.Member, ViewModels.Member.MemberDetailsViewModel>();
                //o.CreateMap<Entities.Trainer, ViewModels.Trainer.TrainerViewModel>();
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
