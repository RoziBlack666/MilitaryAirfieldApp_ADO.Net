# Data — подключение к базе данных

В этой папке находится `DbConnectionFactory.cs` — статический класс, который централизованно создаёт подключения к Microsoft SQL Server для всех репозиториев приложения.

## Зачем нужен DbConnectionFactory

Вместо того чтобы записывать строку подключения в каждом репозитории, приложение вызывает единый метод:

```csharp
using var connection = DbConnectionFactory.CreateConnection();
connection.Open();
```

Метод `CreateConnection()` возвращает новый объект `SqlConnection`, настроенный с помощью общей строки подключения. Например, `PilotRepository`, `AircraftRepository` и `FlightRepository` используют этот метод для выполнения запросов.

Фабрика только **создаёт объект подключения**. Фактическое соединение с сервером открывается вызовом `connection.Open()` в коде, который выполняет запрос.

## Как подключить свою базу данных

Откройте файл `DbConnectionFactory.cs`. В текущей версии строка подключения объявлена с комментариями так:

```csharp
//если имя сервера .\SQLEXPRESS, строка подключения будет выглядеть так:
//private static readonly string ConnectionString = 
//  @"Server=.\SQLEXPRESS;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
//если используется LocalDB, то:
private static readonly string ConnectionString = 
    @"Server=(localdb)\MSSQLLocalDB;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
```

Необходимо заменить значения на параметры своего SQL Server.

### 1. Узнайте имя сервера

Его можно посмотреть в окне подключения SQL Server Management Studio (SSMS), в поле **Server name / Имя сервера**.

Примеры:

- `localhost` — локальный экземпляр SQL Server по умолчанию;
- `.` или `(local)` — локальный сервер;
- `localhost\SQLEXPRESS` — локальный экземпляр SQL Server Express;
- `MY-PC\SQLEXPRESS` — именованный экземпляр на компьютере `MY-PC`.

Указывайте именно то имя, с которым вы успешно подключаетесь в SSMS. Имя компьютера и экземпляра у разных пользователей может отличаться.

### 2. Укажите имя своей базы

Параметр `Database` должен совпадать с именем созданной базы данных в SQL Server. В демонстрационной конфигурации это `MilitaryAirfield`.

### 3. Выберите способ авторизации

**Вариант A — Windows Authentication (рекомендуемый для локальной разработки):**

```csharp
private const string ConnectionString =
    @"Server=localhost\SQLEXPRESS;Database=MilitaryAirfield;Integrated Security=True;TrustServerCertificate=True;";
```

Замените `localhost\SQLEXPRESS` и `MilitaryAirfield` на свои значения. `Integrated Security=True` означает, что SQL Server использует учётную запись Windows текущего пользователя.

**Вариант B — SQL Server Authentication:**

```csharp
private const string ConnectionString =
    "Server=localhost\\SQLEXPRESS;Database=MilitaryAirfield;User ID=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True;";
```

Вместо `YOUR_LOGIN` и `YOUR_PASSWORD` укажите логин и пароль SQL Server. В C# обычной строке обратную косую черту нужно удваивать (`\\`). Не размещайте реальные пароли в публичном репозитории. Для постоянного или командного использования храните секреты вне исходного кода — например, в конфигурации, переменных окружения или Secret Manager.

### 4. Что означает каждый параметр

| Параметр | Назначение |
|---|---|
| `Server` | Адрес SQL Server и, при необходимости, имя экземпляра. |
| `Database` | База данных, к которой подключается приложение. |
| `Integrated Security=True` | Использовать Windows Authentication. Не требуется при SQL Server Authentication. |
| `User ID` | Имя пользователя SQL Server. Используется вместе с паролем. |
| `Password` | Пароль пользователя SQL Server. Храните его в секрете. |
| `TrustServerCertificate=True` | Доверять сертификату сервера без проверки цепочки сертификатов. Удобно для локальной разработки, но для защищённой рабочей среды следует настроить корректный сертификат и проверку TLS. |

Не используйте одновременно `Integrated Security=True` и логин/пароль без необходимости: выберите подходящий способ авторизации.

## Как проверить подключение

1. Убедитесь, что SQL Server запущен.
2. Подключитесь к нему из SSMS с теми же параметрами авторизации.
3. Убедитесь, что база существует и пользователь имеет к ней доступ.
4. Проверьте строку подключения в `DbConnectionFactory.cs`.
5. Запустите приложение. Если соединение не открывается, изучите текст исключения и раздел «Типичные проблемы» главного README.

## Важное требование к структуре базы

Одной корректной строки подключения недостаточно. Приложение ожидает таблицы и столбцы, описанные в `Database/SQLQueryForCreateDataBase.sql`, а также хранимые процедуры из `Database/03_StoredProcedures.sql`. Если у вашей базы другая структура, потребуется изменить запросы и сопоставление полей в папке `Repositories/`.

## Почему не следует создавать SqlConnection вручную в каждом классе

Централизованная фабрика упрощает смену сервера и базы: достаточно изменить одно место. Она также помогает поддерживать единый формат подключения. Каждый вызов `CreateConnection()` возвращает отдельный объект подключения; используйте `using`, чтобы корректно освобождать ресурсы:

```csharp
using var connection = DbConnectionFactory.CreateConnection();
connection.Open();

// Выполнение команды...
```
