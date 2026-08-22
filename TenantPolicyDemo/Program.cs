using Microsoft.EntityFrameworkCore;
using System;
using TenantPolicyDemo.Data;
using TenantPolicyDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ITenantService, TenantService>();

builder.Services.AddDbContext<TenantPolicyDemoDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Default"));
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TenantPolicyDemo v1"));
}

app.UseHttpsRedirection();

app.MapControllers();

//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider
//        .GetRequiredService<TenantPolicyDemoDbContext>();

//    db.Database.Migrate();

//    DbSeeder.Seed(db);
//}

app.Run();
