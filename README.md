## Система антиплагиата
КПО Домашнее задание 3

Головина Арина БПИ244

---

### Описание проекта
Разработанна система  для приема и проверки студенческих работ на плагиат. Архитектура решения 
построена на базе трех независимых сервисов:
- Gateway - выступает единой точкой входа для всех пользователей. Он принимает внешние запросы, 
маршрутизирует их к нужным внутренним компонентам. 
- Storing — сохранение файлов на диск и их выдача по запросу.
- Analysis - запрашивает файлы из хранилища, выявляет дубликаты и хранит историю всех проверок в базе данных.
- База данных - это встроенное в Analysis Service хранилище в оперативной памяти (In-Memory).
---
### Логика антиплагиата
Механизм проверки на плагиат реализован в сервисе Analysis. При поступлении файла система вычисляет его уникальный хеш 
с помощью SHA-256, который превращает содержимое любой длины в уникальную строку. Затем полученный хеш сравнивается с 
базой данных ранее сданных работ. Система фиксирует плагиат, если обнаруживает работу с абсолютно идентичным хешем, 
сданную по тому же заданию, но другим студентом.

---
### Структура проекта
```angular2html
AntiPlagiarismSystem/
├── docker-compose.yml           
├── report.md                    
│
├── Gateway/                     // Сервис-посредник
│   ├── Gateway.csproj
│   ├── Program.cs
│   ├── Dockerfile
│   ├── Controllers/
│   │   └── FileController.cs    // API точки входа
│   ├── Services/
│   │   ├── IGatewayService.cs   
│   │   └── GatewayService.cs    
│   ├── Clients/                 // Общение с другими серверами
│   │   ├── IStoringClient.cs
│   │   ├── StoringClient.cs
│   │   ├── IAnalysisClient.cs
│   │   └── AnalysisClient.cs
│   └── Models/
│       └── SubmitWorkDto.cs     // DTO 
│
├── Storing/                     // Сервис хранения
│   ├── Storing.csproj
│   ├── Program.cs
│   ├── Dockerfile
│   ├── Controllers/
│   │   └── StorageController.cs
│   ├── Services/
│   │   ├── IFileStore.cs
│   │   └── FileStoreService.cs
│   ├── Repositories/            // Работа с файлами
│   │   └── FileRepository.cs
│   └── Models/
│       └── FileUploadModel.cs
│
└── Analysis/                    // Сервис анализа
    ├── Analysis.csproj
    ├── Program.cs
    ├── Dockerfile
    ├── Controllers/
    │   └── CheckController.cs
    ├── Services/
    │   ├── IPlagiatDetector.cs
    │   └── PlagiatAnalyzer.cs
    ├── Storage/                 // In-Memory база данных
    │   └── InMemoryWorkStore.cs
    └── Models/
        ├── AnalysisRequest.cs
        └── ReportItem.cs
```
---
### Пользовательские сценарии микросервисов

1. Загрузка и проверка работы:
   - POST /api/works/upload (или соответствующий эндпоинт в твоем Gateway)
   - Загружает файл в хранилище и мгновенно проверяет его уникальность по хешу SHA-256.
2. Получение отчета:
   - GET /api/works/{workId}/reports
   - Возвращает статус проверки.
3. Скачивание файла:
   - GET /api/works/download?id={workId}
   - Возвращает исходный файл из хранилища

---
### Инструкция по сборке
1. Установить/запустить Docker
2. Клонируйте репозиторий: [https://github.com/AMGolovina/my-homeworks/tree/](https://github.com/AMGolovina/my-homeworks/tree/hw3-solution)
3. В терминале, находясь в папке проекта:
```angular2html
docker compose up --build
```
4. Swagger: http://localhost:5050/swagger
