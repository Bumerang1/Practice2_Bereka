using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using MovieCatalog.Services;
using Microsoft.AspNetCore.Identity;
using System.Diagnostics; // Вимірювання тривалості запитів.

// Створення конфігурації та контейнера служб застосунку.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Catalog")));
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
builder.Services.AddAuthorization(options => options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")));
// Реєстрація Razor Pages.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizePage("/DemoError", "AdminOnly");
    foreach (var folder in new[] { "Movies", "Genres" })
    foreach (var page in new[] { "Create", "Edit", "Delete" })
        options.Conventions.AuthorizePage($"/{folder}/{page}", "AdminOnly");
}).AddMvcOptions(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має містити число.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Некоректне значення для поля «{field}».");
    messages.SetValueMustNotBeNullAccessor(value => "Заповніть обов'язкове поле.");
    messages.SetMissingBindRequiredValueAccessor(field => $"Заповніть поле «{field}».");
});
// Побудова веб-застосунку.
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.Seed(db);
    await IdentityInitializer.SeedAsync(scope.ServiceProvider, app.Configuration, app.Logger);
}

// Middleware журналювання охоплює наступні етапи обробки.
app.Use(async (context, next) =>
{
    var sw = Stopwatch.StartNew(); // Початок вимірювання часу.
    try
    {
        await next(context); // Передача керування наступному middleware.
    }
    finally
    {
        sw.Stop(); // Завершення вимірювання.
        // Запис методу, шляху, статусу та часу в консоль.
        app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode, sw.ElapsedMilliseconds);
    }
});

// У режимі розробки показуємо діагностичну інформацію.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Деталі помилок лише для розробника.
}
else
{
    app.UseExceptionHandler("/Error"); // Загальна сторінка помилки для користувача.
    app.UseHsts(); // Політика використання HTTPS.
}
app.UseHttpsRedirection(); // Перенаправлення HTTP на HTTPS.
app.UseStatusCodePagesWithReExecute("/Status");
app.UseStaticFiles(); // Доступ до CSS, JavaScript та інших статичних ресурсів.
app.UseRouting(); // Пошук кінцевої точки за URL.
app.UseAuthentication();
app.UseAuthorization(); // Перевірка прав доступу.
app.MapRazorPages(); // Реєстрація маршрутів сторінок.
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}"); // Перевірка доступності сервера.
app.Run(); // Запуск веб-сервера.
