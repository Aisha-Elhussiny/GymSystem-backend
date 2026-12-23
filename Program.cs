using GymSystem_backend.Contexts;
using GymSystem_backend.Profiles;
using GymSystem_backend.Repositories.Classes;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Classes;
using GymSystem_backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymSystem_backend
{
    using GymSystem_backend.DataSeeding;
    using GymSystem_backend.Entities.Identity;
    using GymSystem_backend.Profiles;
    using Microsoft.AspNetCore.Identity;

    public class Program
    {
        public static async Task Main(string[] args)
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
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


            
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();
            builder.Services.AddScoped<IMailService, MailService>();
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile<MappingProfile>();
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
            {
                config.User.RequireUniqueEmail = true;
               
                config.Lockout.MaxFailedAccessAttempts = 5;
                config.Password.RequiredLength = 8;

            })
                .AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();

            var app = builder.Build();

            await app.MigrateAndSeed();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();


            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
