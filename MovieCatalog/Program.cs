using System.Diagnostics; // Вимірювання тривалості запитів.

// Створення конфігурації та контейнера служб застосунку.
var builder = WebApplication.CreateBuilder(args);
// Реєстрація Razor Pages.
builder.Services.AddRazorPages().AddMvcOptions(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має містити число.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Некоректне значення для поля «{field}».");
    messages.SetValueMustNotBeNullAccessor(value => "Заповніть обов'язкове поле.");
    messages.SetMissingBindRequiredValueAccessor(field => $"Заповніть поле «{field}».");
});
// Побудова веб-застосунку.
var app = builder.Build();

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
app.UseStaticFiles(); // Доступ до CSS, JavaScript та інших статичних ресурсів.
app.UseRouting(); // Пошук кінцевої точки за URL.
app.UseAuthorization(); // Перевірка прав доступу.
app.MapRazorPages(); // Реєстрація маршрутів сторінок.
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}"); // Перевірка доступності сервера.
app.Run(); // Запуск веб-сервера.
