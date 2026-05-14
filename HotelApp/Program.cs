using Microsoft.EntityFrameworkCore;
using HotelApp.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Подключаем базу данных SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Добавляем поддержку контроллеров и представлений (MVC)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. Настройка обработки ошибок и статических файлов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 4. Настройка маршрутов (чтобы открывалась главная страница)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();