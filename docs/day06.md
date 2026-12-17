# День 6 — EF Core та SQL Server LocalDB

Варіант 4: Genre (Id, Name, Description), Movie (Id, Title, Year, Duration, Director, GenreId, Rating, PremiereDate, CreatedAt після другої міграції).
Зв’язок Genre 1:N Movie, зовнішній ключ GenreId, DeleteBehavior.Restrict, унікальний індекс (Title, Year).
InitialCreate створює таблиці, первинні й зовнішній ключі, індекси та додає 5 жанрів і 10 вигаданих фільмів через HasData (InsertData).
AppDbContext реєструється в DI; список завантажується асинхронно з Include та OrderBy. Підрахунок фільмів кожного жанру виконує SQL-запит.
Setup-Day06.ps1 створює InitialCreate, додає CreatedAt, генерує AddCreatedAt, застосовує, відкочує лише AddCreatedAt і застосовує її знову. SQL-скрипт зберігається у docs/migrations.sql.
DbInitializer.Seed відновлює демонстраційні записи у повністю порожній БД.
SQL журнал доступний в Development. Перевірити SELECT * FROM __EFMigrationsHistory, SELECT * FROM Genres, SELECT * FROM Movies.
Для звіту: фактичний вивід скрипта, список фільмів, жанри, SQL-запит та результати міграцій. Результати необхідно підтвердити після запуску.
