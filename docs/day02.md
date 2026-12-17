# День 2. Створення проєкту Razor Pages
Берека Андрій Вікторович, група 731, варіант 4.
## Структура проєкту
| Елемент | Призначення |
|---|---|
| MovieCatalog.csproj | SDK, цільова платформа і залежності |
| Program.cs | Реєстрація служб, middleware, маршрути й запуск |
| Pages | Razor Pages (.cshtml) та моделі сторінок (.cshtml.cs) |
| Pages/Shared/_Layout.cshtml | Спільний макет |
| wwwroot | Публічні CSS, JS, бібліотеки |
| Properties/launchSettings.json | Профілі запуску й середовище |
| appsettings.json | Конфігурація |
| bin, obj | Результати та проміжні файли збірки, не додаються до Git |

## Перевірка
Після запуску перевірити главну, /About, /Contacts, /Movies, /Genres/Info, /Genres/Info/Драма, /Movies/Year/2024, /Movies/Year/1999 (404), /ping. Зберегти фактичні результати і знімки екрана.
Для порівняння помилок відкрити /DemoError у Development. Зупинити сервер, змінити ASPNETCORE_ENVIRONMENT в https-профілі на Production, запустити знову, відкрити /DemoError. Після перевірки повернути Development. Лістинги містяться у вихідних файлах проєкту.

## Самоконтроль
- Razor Pages організує сторінки та їх PageModel; MVC розділяє контролери, моделі й представлення; Web API повертає дані через HTTP.
- .csproj визначає SDK, цільову платформу та залежності; Microsoft.NET.Sdk.Web додає засоби збирання веб-застосунку.
- Без UseStaticFiles (або іншої реєстрації статичних ресурсів) файли wwwroot не будуть доступні цим способом.
- UseHttpsRedirection перенаправляє HTTP на HTTPS, типовий статус 307.
- @page визначає файл як кінцеву точку Razor Pages і має бути першою директивою.
- Pages/Movies/Index.cshtml відповідає /Movies та /Movies/Index.
- Параметри можна передати сегментом URL або рядком запиту, наприклад /Genres/Info/Драма або /Genres/Info?genre=Драма.
