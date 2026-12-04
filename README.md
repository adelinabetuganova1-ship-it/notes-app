# Notes System (2 микросервиса)

Итоговый проект по дисциплине DevOps.
Выполнила: Бетуганова Аделина, группа 3ИТП2.9.24.

## Описание системы
Система состоит из двух независимых микросервисов на ASP.NET Core (.NET 8) и базы данных PostgreSQL 16.

1. **NoteService** (порт 8081) — CRUD-операции с заметками, хранение в PostgreSQL.
2. **StatsService** (порт 8082) — сервис статистики. Не имеет своей БД, при запросе обращается по HTTP к NoteService, получает список заметок и возвращает их количество. Демонстрирует взаимодействие сервисов.

## Запуск проекта
Для запуска требуется установленный Docker Desktop. В папке проекта выполните:
```bash
docker compose up -d --build

## Архитектура системы (модель C4)

### 1. Контекстная диаграмма (System Context)
```mermaid
C4Context
    title Контекстная диаграмма Notes System

    Person(user, "Пользователь", "Создает, просматривает заметки и запрашивает статистику через API")
    System(notes_system, "Notes System", "Микросервисная система управления заметками и сбора статистики (Docker Compose)")

    Rel(user, notes_system, "Управляет заметками и смотрит статистику", "HTTP / REST")
```

### 2. Диаграмма контейнеров (Containers)
```mermaid
C4Container
    title Диаграмма контейнеров Notes System

    Person(user, "Пользователь", "Взаимодействует с сервисами через HTTP-запросы")

    System_Boundary(c1, "Notes System (Docker Compose)") {
        Container(note_service, "NoteService", "ASP.NET Core (.NET 8), порт 8081", "Выполняет CRUD-операции с заметками")
        Container(stats_service, "StatsService", "ASP.NET Core (.NET 8), порт 8082", "Считает статистику, не имеет своей БД")
        ContainerDb(postgres, "База данных", "PostgreSQL 16", "Хранит данные заметок")
    }

    Rel(user, note_service, "CRUD-запросы к заметкам", "HTTP / REST (8081)")
    Rel(user, stats_service, "Запрос количества заметок", "HTTP / REST (8082)")
    Rel(stats_service, note_service, "Получает список заметок", "HTTP / REST")
    Rel(note_service, postgres, "Читает и записывает заметки", "TCP / SQL")
```
