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
flowchart TD
    %% Заголовок: Диаграмма контейнеров Notes System
    user["<b>Пользователь</b><br/>[Person]<br/>Взаимодействует с сервисами через HTTP-запросы"]

    subgraph c1 ["Notes System (Docker Compose)"]
        note_service["<b>NoteService</b><br/>[Container: ASP.NET Core (.NET 8), порт 8081]<br/>Выполняет CRUD-операции с заметками"]
        stats_service["<b>StatsService</b><br/>[Container: ASP.NET Core (.NET 8), порт 8082]<br/>Считает статистику, не имеет своей БД"]
        postgres[("<b>База данных</b><br/>[Container: PostgreSQL 16]<br/>Хранит данные заметок")]
    end

    user -->|"CRUD-запросы к заметкам<br/>[HTTP / REST (8081)]"| note_service
    user -->|"Запрос количества заметок<br/>[HTTP / REST (8082)]"| stats_service
    stats_service -->|"Получает список заметок<br/>[HTTP / REST]"| note_service
    note_service -->|"Читает и записывает заметки<br/>[TCP / SQL]"| postgres
```

