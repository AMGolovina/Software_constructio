Решение состоит из нескольких сервисов:

- **Order Service**
  - Создание заказа по `userId` и сумме `amount`
  - Сохранение заказа в своей БД и запись outbox-сообщения
  - Отправка события о заказе в RabbitMQ 
  - Получение результата оплаты из RabbitMQ 
  - Обновление статуса заказа (`Paid` / `Failed`) и причины ошибки
- **Payments Service**
  - Хранение счетов пользователей `Account`
  - Получение событий о заказах из RabbitMQ
  - Отправка результата оплаты в RabbitMQ
- **Frontend**
  - Работает через API Gateway по HTTP
  - Простая веб-страница для отправки запроса на создание заказа
- **RabbitMQ**
  - Отдельная БД для Order Service 
  - Отдельная БД для Payments Service

## Команда запуска: docker-compose up --build

## После запуска доступны:
- Frontend: `http://localhost:3000`
- Order Service Swagger: `http://localhost:8081/`
- Payments Service Swagger: `http://localhost:8082/`
- RabbitMQ: `http://localhost:15672`

## Сценарий работы
1. Пользователь отправляет запрос на создание заказа из Frontend 
2. OrdersService в одной транзакции создаёт заказ и outbox‑сообщение в своей БД 
3. Фоновый RabbitSender в OrdersService читает outbox и отправляет событие в RabbitMQ 
4. PaymentsService читает событие и сохраняет 
5. PaymentsService обрабатывает оплату и создаёт outbox‑сообщение результата (Success/Fail)
6. PaymentsRabbitSender публикует результат оплаты в RabbitMQ
7. OrdersService получает результат и обновляет статус заказа (Paid/Failed)

