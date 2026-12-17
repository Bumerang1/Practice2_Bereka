# MovieCatalog — Каталог фільмів
**Навчальна практика 1 (ОК32), практикум 2. Варіант 4.**  
**Автор:** Берека Андрій Вікторович, група 731.

## День 1
Статичний адаптивний HTML5/CSS-прототип у `static/`. Форма демонструє GET і POST через httpbin.org. Дані вигадані.

## День 2
ASP.NET Core Razor Pages (.NET 9), спільний макет, маршрути, middleware журналювання, перевірка середовищ.

## Запуск
З кореня репозиторію:
```powershell
dotnet dev-certs https --trust
dotnet run --project .\MovieCatalog\MovieCatalog.csproj --launch-profile https
```
Відкрити https://localhost:7050. HTTP-профіль: http://localhost:5050.

## Карта сайту
| URL | Призначення |
|---|---|
| / | Головна |
| /About | Про проєкт, час сервера |
| /Contacts | Умовні контакти |
| /Movies | Каталог фільмів |
| /Genres/Info | Підказка про жанри |
| /Genres/Info/Драма | Інформація про жанр |
| /Movies/Year/2024 | Маршрут з обмеженням |
| /ping | Перевірка доступності |
| /DemoError | Навчальна демонстрація помилки (буде видалена після тесту) |

Заплановано: деталі, додавання, редагування, видалення фільмів, пошук, жанри та рейтинг.

Матеріали до звіту: `docs/day01.md`, `docs/day02.md`.

## День 3
Модель Movie (7 навчальних записів), таблиця та адаптивна сітка карток, часткові представлення, підсвічування меню, значок «Топ» для оцінок від 8, підсумок LINQ. URL: /Movies?view=table, /Movies?view=cards, /Movies?empty=true.

## День 4
Сховище MovieStore в оперативній пам'яті. Деталі (/Movies/Details/1), додавання (/Movies/Create), видалення, пошук за назвою, оцінювання та експорт CSV. POST-запити захищено токеном antiforgery; після збереження виконується перенаправлення. Зміни скидаються після перезапуску.

## День 5
Валідація DataAnnotations українською, NotInFuture для року та необов'язкової дати прем'єри, унікальність пари назва + рік, клієнтська й серверна перевірка, редагування /Movies/Edit/{id}. Поля форм спільні у _Form.cshtml.

## День 6
SQL Server Express LocalDB (MSSQLLocalDB), EF Core 9, AppDbContext, дві сутності Genre і Movie, 5 жанрів і 10 фільмів, збереження даних між запусками, унікальний індекс та обмеження видалення. Усі операції каталогу використовують БД. Налаштування нового навчального проєкту: `powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\docs\Setup-Day06.ps1`. Скрипт призначено лише для початкового етапу дня 6. Після завершення можна запускати застосунок штатною командою. Міграції зберігаються у репозиторії. На інших ПК після клонування готових міграцій виконати `dotnet tool restore` та `dotnet ef database update --project .\MovieCatalog\MovieCatalog.csproj`.

## День 7
CRUD фільмів і жанрів, сторінки підтвердження видалення, обмеження видалення жанру з фільмами, оптимістична паралельність з RowVersion, TryUpdateModelAsync. Після оновлення виконати `powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\docs\Setup-Day07.ps1`.

## День 8
Пошук за назвою, фільтри за жанром та роком від–до, сортування за назвою й тривалістю, пагінація (5/10/20), SelectList, статистика за жанрами (/Reports). CSV враховує всі фільтри й сортування, а не лише поточну сторінку. Для доповнення БД п'ятьма демонстраційними записами виконайте `powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\docs\Setup-Day08.ps1` після міграцій дня 7. Скрипт не змінює наявні записи.

## Поточна версія — завершення індивідуального проєкту
ASP.NET Core Razor Pages, .NET 9, Bootstrap 5, EF Core 9, SQL Server Express LocalDB, ASP.NET Core Identity.

**Структура:** `Models` — сутності; `Data` — DbContext та ініціалізація; `Migrations` — міграції; `Services` — інтерфейс і реалізація сервісу каталогу (DI); `Pages` — Razor Pages, включно з Account; `wwwroot` — статичні ресурси.

### Ролі
| Можливість | Гість | User | Admin |
|---|---|---|---|
| Перегляд, пошук, статистика, CSV | Так | Так | Так |
| Оцінювання фільмів (1–10) | Ні | Так | Так |
| CRUD фільмів і жанрів | Ні | Ні | Так |

Реєстрація завжди надає роль User. Оцінка зберігається окремо для кожної пари «фільм — користувач»; повторна оцінка оновлює наявний запис, значення поза 1–10 відхиляються. На сторінці деталей показано власну оцінку, середню оцінку користувачів і кількість голосів. Початковий рейтинг каталогу збережено окремо.

### Запуск на Windows
Потрібні .NET 9 SDK, SQL Server Express LocalDB, Git. З кореня репозиторію:
```powershell
dotnet tool restore
dotnet restore .\MovieCatalog\MovieCatalog.csproj
dotnet ef database update --project .\MovieCatalog\MovieCatalog.csproj
dotnet user-secrets set "Admin:Email" "admin@moviecatalog.local" --project .\MovieCatalog\MovieCatalog.csproj
# Для Admin:Password задайте власний пароль; не записуйте його в репозиторій.
# Пароль можна налаштувати через Visual Studio > Manage User Secrets.
dotnet run --project .\MovieCatalog\MovieCatalog.csproj
```
HTTP: http://localhost:5050. Під час першого запуску з налаштованими Admin:Email та Admin:Password створюється адміністратор; пароль має відповідати політиці Identity. Облікові записи зберігаються в БД, пароль не потрапляє у Git. Для розгортання поза localhost потрібні HTTPS, належне керування секретами та захист облікових записів.

### Перевірка і публікація
План тестування та фактичні результати: `docs/day09-tests.md`. Номер заняття у Moodle — 9, а в тексті інструкції — 11.
