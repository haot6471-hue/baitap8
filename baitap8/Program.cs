using BookAPI.Data;
using BookAPI.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURE SERVICES
builder.Services.AddDbContext<BookDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookDB")));

builder.Services.AddControllers().AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.WebHost.UseUrls("http://localhost:9999");

// 2. BUILD APP
var app = builder.Build();  // ← PHẢI Ở ĐÂY, TRƯỚC MỌI THỨ

// 3. SEED DATA (TRƯỚC middleware)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BookDbContext>();

    if (!context.Categories.Any())
    {
        Console.WriteLine("📦 Đang seed Categories...");

        context.Categories.AddRange(
            new Category { CategoryName = "Tiểu thuyết" },
            new Category { CategoryName = "Khoa học viễn tưởng" },
            new Category { CategoryName = "Lịch sử" },
            new Category { CategoryName = "Kinh tế" },
            new Category { CategoryName = "Văn học" },
            new Category { CategoryName = "Công nghệ thông tin" }
        );

        await context.SaveChangesAsync();
        Console.WriteLine($"✅ Đã seed {context.Categories.Count()} categories!");
    }
}

// 4. CONFIGURE MIDDLEWARE
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

// 5. RUN APP
app.Run();