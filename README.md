# Internet Shop

Веб-приложение интернет-магазина на ASP.NET Core MVC с полным функционалом управления товарами, корзиной и заказами.

## 📋 Описание

Современный интернет-магазин, разработанный на ASP.NET Core MVC 7.0, с использованием Entity Framework Core для работы с базой данных и ASP.NET Identity для аутентификации пользователей. Приложение поддерживает управление товарами, категориями, корзиной покупок и обработку заказов.

## ✨ Основные возможности

- 🛍️ **Каталог товаров** - Просмотр товаров с фильтрацией по категориям
- 🛒 **Корзина покупок** - Добавление товаров в корзину и управление количеством
- 📦 **Управление заказами** - Создание и отслеживание заказов
- 👤 **Авторизация** - Регистрация и вход пользователей
- 🔐 **Административная панель** - Управление товарами и категориями
- 💰 **Система скидок** - Поддержка скидок на товары
- 📊 **Учет товаров** - Отслеживание количества товаров на складе
- 🧾 **Счета на оплату** - Генерация счетов для заказов

## 🛠 Технологии

### Основные технологии
- **ASP.NET Core 7.0** - Веб-фреймворк
- **Entity Framework Core 7.0** - ORM для работы с базой данных
- **SQL Server** - База данных
- **ASP.NET Identity** - Система аутентификации и авторизации
- **Razor Pages** - Шаблонизация представлений
- **Bootstrap** - CSS фреймворк для UI

### Зависимости
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` - Диагностика EF Core
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` - Identity с EF Core
- `Microsoft.AspNetCore.Identity.UI` - UI компоненты Identity
- `Microsoft.EntityFrameworkCore.SqlServer` - SQL Server провайдер
- `Microsoft.EntityFrameworkCore.Tools` - Инструменты EF Core

## 📦 Требования

- **.NET SDK:** 7.0 или выше
- **SQL Server:** Express, LocalDB или полноценный SQL Server
- **Visual Studio 2022** или **VS Code** (рекомендуется)
- **Git** (для клонирования репозитория)

## 🚀 Установка и запуск

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd InternetShop
```

### 2. Настройка базы данных

Откройте файл `appsettings.json` и настройте строку подключения:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InternetShopDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

Для SQL Server Express используйте:
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=InternetShopDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

### 3. Применение миграций базы данных

```bash
# Восстановление зависимостей
dotnet restore

# Применение миграций
dotnet ef database update
```

Или через Package Manager Console в Visual Studio:
```powershell
Update-Database
```

### 4. Запуск приложения

```bash
dotnet run
```

Или через Visual Studio:
- Нажмите F5 или выберите "Run" (▶️)

Приложение будет доступно по адресу:
- **HTTP:** http://localhost:5000
- **HTTPS:** https://localhost:5001

## 🎮 Использование

### Первый запуск

При первом запуске приложение автоматически:
- Создаст базу данных
- Применит все миграции
- Заполнит базу тестовыми товарами (если база пуста)

### Регистрация и вход

1. Перейдите на страницу регистрации: `/Identity/Account/Register`
2. Создайте учетную запись
3. Подтвердите email (если требуется)
4. Войдите в систему: `/Identity/Account/Login`

### Работа с товарами

- **Просмотр товаров:** `/Product` - список всех товаров
- **Просмотр по категориям:** `/Category` - фильтрация по категориям
- **Добавление в корзину:** Нажмите "Добавить в корзину" на странице товара

### Административная панель

Для доступа к административным функциям:
- `/Admin/Products` - Управление товарами
- `/Admin/CreateProduct` - Создание нового товара
- `/Admin/EditProduct/{id}` - Редактирование товара
- `/Admin/CreateCategory` - Создание категории
- `/Admin/EditCategory/{id}` - Редактирование категории

### Корзина и заказы

- **Корзина:** `/Cart` - Просмотр и управление корзиной
- **История заказов:** `/Order/History` - Список ваших заказов
- **Детали заказа:** `/Order/Details/{id}` - Информация о заказе

## 📁 Структура проекта

```
InternetShop/
├── Areas/
│   └── Identity/              # Страницы авторизации (Razor Pages)
│       └── Pages/
│           └── Account/       # Регистрация, вход, управление аккаунтом
├── Controllers/               # MVC контроллеры
│   ├── AdminController.cs     # Административные функции
│   ├── CartController.cs      # Управление корзиной
│   ├── CategoryController.cs  # Управление категориями
│   ├── HomeController.cs      # Главная страница
│   ├── OrderController.cs     # Управление заказами
│   └── ProductController.cs   # Управление товарами
├── Data/                      # Работа с базой данных
│   ├── ApplicationDbContext.cs # Контекст базы данных
│   └── Migrations/            # Миграции базы данных
├── Models/                    # Модели данных
│   ├── Cart.cs                # Корзина
│   ├── CartItem.cs            # Элемент корзины
│   ├── Category.cs            # Категория товара
│   ├── Order.cs               # Заказ
│   ├── OrderItem.cs           # Элемент заказа
│   ├── PaymentInvoice.cs      # Счет на оплату
│   └── Product.cs             # Товар
├── Services/                  # Сервисы (если есть)
├── Views/                     # Razor представления
│   ├── Admin/                 # Административные страницы
│   ├── Cart/                  # Страница корзины
│   ├── Home/                  # Главная страница
│   ├── Order/                 # Страницы заказов
│   ├── Product/               # Страницы товаров
│   └── Shared/                # Общие компоненты
├── wwwroot/                   # Статические файлы
│   ├── css/                   # Стили
│   ├── js/                    # JavaScript
│   ├── images/                # Изображения
│   └── lib/                   # Библиотеки (Bootstrap, jQuery)
├── appsettings.json           # Конфигурация приложения
├── Program.cs                  # Точка входа приложения
└── InternetShop.csproj        # Файл проекта
```

## 🏗 Архитектура

Проект использует архитектуру **MVC (Model-View-Controller)**:

- **Model** - Модели данных в папке `Models/`
- **View** - Razor представления в папке `Views/`
- **Controller** - Контроллеры в папке `Controllers/`

### Основные компоненты:

- **Entity Framework Core** - ORM для работы с SQL Server
- **ASP.NET Identity** - Аутентификация и авторизация
- **Dependency Injection** - Встроенная система DI
- **Razor Pages** - Для страниц Identity

## 📊 Модели данных

### Product (Товар)
- `Id` - Уникальный идентификатор
- `Name` - Название товара
- `Description` - Описание
- `Price` - Цена
- `StockQuantity` - Количество на складе
- `ImageUrl` - Ссылка на изображение
- `CategoryId` - ID категории
- `Brand` - Бренд
- `DiscountPercentage` - Процент скидки
- `Article` - Артикул товара
- `ActualPrice` - Цена с учетом скидки
- `IsAvailable` - Доступность товара

### Category (Категория)
- `Id` - Уникальный идентификатор
- `Name` - Название категории
- `Description` - Описание категории

### Order (Заказ)
- `Id` - Уникальный идентификатор
- `UserId` - ID пользователя
- `OrderDate` - Дата заказа
- `Status` - Статус заказа
- `TotalAmount` - Общая сумма

### Cart (Корзина)
- `Id` - Уникальный идентификатор
- `UserId` - ID пользователя
- `CartItems` - Элементы корзины

## 🔧 Настройка

### Строка подключения к базе данных

Измените `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Ваша_строка_подключения"
  }
}
```

### Настройки Identity

В `Program.cs` можно настроить параметры Identity:
- Требование подтверждения email
- Политики паролей
- Блокировка аккаунта

## 🧪 Тестирование

### Создание тестовых данных

При первом запуске приложение автоматически создает тестовые товары:
- Ноутбук Lenovo
- Смартфон Samsung
- Планшет Apple iPad
- Монитор LG
- Клавиатура Logitech
- Мышь Microsoft

### Тестирование функциональности

1. **Регистрация пользователя**
2. **Просмотр каталога товаров**
3. **Добавление товаров в корзину**
4. **Создание заказа**
5. **Просмотр истории заказов**

## 🐛 Устранение неполадок

### Проблемы с базой данных

Если миграции не применяются:
```bash
# Удаление всех миграций (осторожно!)
dotnet ef migrations remove

# Создание новой миграции
dotnet ef migrations add InitialCreate

# Применение миграций
dotnet ef database update
```

### Проблемы с подключением к SQL Server

Убедитесь, что:
- SQL Server запущен
- Строка подключения правильная
- У пользователя есть права на создание базы данных

### Проблемы с зависимостями

```bash
# Очистка и восстановление
dotnet clean
dotnet restore
dotnet build
```

## 📝 Лицензия

Этот проект создан в образовательных целях.

## 👥 Авторы

Проект разработан для демонстрации возможностей ASP.NET Core MVC.

## 🤝 Вклад в проект

Приветствуются любые улучшения и дополнения! Создавайте Issues и Pull Requests.

## 📞 Контакты

По вопросам и предложениям создавайте Issues в репозитории.

---

**Примечание:** Для production использования рекомендуется:
- Настроить HTTPS
- Использовать внешнюю базу данных
- Настроить логирование
- Добавить обработку ошибок
- Настроить CI/CD
- Добавить тесты
