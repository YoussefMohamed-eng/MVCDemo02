using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MVCDemo03.Contexts;
using MVCDemo03.Controllers;
using MVCDemo03.DataSeeding;
using MVCDemo03.Extensions;
using MVCDemo03.Profiles;
using MVCDemo03.Repositories.Classes;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Classes;
using MVCDemo03.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// register service in DI Container
builder.Services.AddDbContext<GymDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
    //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);

});

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IPlanService , PlanService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); //open Generic
builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));
var app = builder.Build();
#region DataSeeding

//using var scope = app.Services.CreateScope();
//var gymdbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
//var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
//var pending = (await gymdbContext.Database.GetPendingMigrationsAsync()).ToList();
//if (pending.Count > 0)
//{
//    logger.LogInformation($"Apply {pending.Count} migrations");
//    await gymdbContext.Database.MigrateAsync();
//}
////var seedPath = @"C:\Users\youssef\source\repos\MVCDemo02\MVCDemo02\MVCDemo03\wwwroot\files";
//var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
//await GymDataSeeding.SeedAsync(gymdbContext, seedPath, logger);


#endregion

await app.MigrateAndSeedAsync();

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
