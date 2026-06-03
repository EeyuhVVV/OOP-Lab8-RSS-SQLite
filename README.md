# Лабораторная работа №8 — RSS-лента и SQLite

## Описание
Windows Forms приложение для скачивания, разбора RSS-ленты новостей и сохранения в базу данных SQLite.

**Студент:** Яров Иван Михайлович  
**Группа:** БИВТ-25-2  
**Дисциплина:** Объектно-ориентированное программирование

## Функционал
1. **Загрузка RSS-ленты** — асинхронное скачивание XML-данных с указанного URL (по умолчанию — lenta.ru/rss/news) через `HttpClient`
2. **Разбор XML** — парсинг RSS-ленты через DOM-модель (`XmlDocument`), извлечение заголовка, аннотации, даты и ссылки
3. **Запись в SQLite** — сохранение распарсенных новостей в локальную БД `news_data.db` с использованием транзакций и параметризованных запросов
4. **Чтение из SQLite** — вывод сохранённых новостей из базы данных на форму

## Структура БД

```sql
CREATE TABLE News (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    title       TEXT,
    description TEXT,
    link        TEXT,
    pubDate     TEXT
);
```

## Технологии
- .NET 8.0, Windows Forms
- `System.Xml` (XmlDocument)
- `System.Net.Http` (HttpClient)
- `System.Data.SQLite` (NuGet-пакет)

## Запуск
```bash
dotnet restore
dotnet run
```

## Структура проекта
```
Laba8/
├── Laba8.csproj          # Файл проекта (.NET 8.0)
├── Program.cs            # Точка входа
├── Form1.cs              # Основная логика приложения
├── Form1.Designer.cs     # Дизайн формы
└── README.md
```
