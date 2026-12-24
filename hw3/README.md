# Система проверки работ на плагиат

Домашнее задание №3 по курсу «Конструирование программного обеспечения» в НИУ ВШЭ. Синхронно взаимодействующие ASP.NET Core микросервисы для загрузки работ, хранения файлов и подготовки отчётов о совпадениях.

## Запуск

Установи и запусти Docker с Docker Compose. Из корня репозитория:

```bash
cd hw3
docker compose up --build
```

- Gateway Swagger — [localhost:5050/swagger](http://localhost:5050/swagger)
- Storing Swagger — [localhost:5001/swagger](http://localhost:5001/swagger)
- Analysis Swagger — [localhost:5002/swagger](http://localhost:5002/swagger)

Остановка — `docker compose down`. Файлы и SQLite сохраняются в именованных томах.

## Архитектура

- **Gateway** — единый HTTP API. Отправляет файл в Storing, передаёт его ID в Analysis и возвращает идентификатор сдачи.
- **Storing** — хранит содержимое файлов на диске по GUID и выдаёт их по запросу.
- **Analysis** — получает файл из Storing, анализирует совпадения, сохраняет сведения о сдаче и результат проверки в SQLite, формирует облако слов.

Алгоритм сравнивает SHA-256 исходных байтов. Сдача считается плагиатом, если работа по тому же заданию с тем же SHA-256 ранее зарегистрирована другим студентом. Проверка и запись выполняются атомарно в SQLite, повторный анализ того же документа идемпотентен. Это учебная проверка точных дубликатов, а не семантический анализ похожести.

Облако слов формируется из частоты слов в UTF-8 тексте. Для нетекстовых файлов результат проверки по хешу доступен, облако сообщает об отсутствии распознаваемого текста.

## Пользовательские сценарии

1. **POST** `/api/v1/file/upload` с multipart-полями `Content`, `StudentName`, `TaskId`. Gateway → Storing → Analysis. Ответ содержит `trackingId`.
2. **GET** `/api/v1/file/reports/{taskId}` — отчёты по заданию (студент, документ, время регистрации, хеш и флаг плагиата).
3. **GET** `/api/v1/file/download/{id}` — скачивание исходного файла.
4. **GET** `/api/v1/file/wordcloud/{id}` — SVG-облако слов.
5. Если Analysis недоступен после загрузки файла, Gateway возвращает 503 с `trackingId`. Повторить анализ можно через **POST** `/api/v1/file/retry/{id}` с JSON `{"studentName":"Студент","taskId":"hw1"}`.

Недоступность микросервиса возвращает 502 или 504; пустой отчёт отображается только при успешном запросе без зарегистрированных работ.

## Пример

```bash
printf 'Пример текста для проверки. Пример текста.' > /tmp/work.txt
curl -F 'Content=@/tmp/work.txt' -F 'StudentName=student-a' -F 'TaskId=hw1' http://localhost:5050/api/v1/file/upload
curl -F 'Content=@/tmp/work.txt' -F 'StudentName=student-b' -F 'TaskId=hw1' http://localhost:5050/api/v1/file/upload
curl http://localhost:5050/api/v1/file/reports/hw1
```

Вторая запись должна получить `isPlagiarized: true`.
