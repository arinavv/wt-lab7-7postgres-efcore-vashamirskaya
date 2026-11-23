# WT-6 Minimal API (Банковская система)

## Ссылки
* **Репозиторий:** https://github.com/arinavv/wt-lab6-6minimalapi-vashamirskaya
* **Опубликованное приложение:** https://wt-lab6-6minimalapi-vashamirskaya.onrender.com

## Документация API

| Метод | URL | Назначение |
|---|---|---|
| GET | `/api/accounts` | получить список |
| GET | `/api/accounts/{id}` | получить объект |
| POST | `/api/accounts` | создать объект |
| PUT | `/api/accounts/{id}` | изменить объект |
| DELETE | `/api/accounts/{id}` | удалить объект |

---

## Примеры запросов и ответов

### 1. Создание объекта (POST /api/accounts)
**Тело запроса (JSON):**
```json
{
  "ownerName": "Иван Иванов",
  "balance": 500.50,
  "accountType": "Сберегательный"
}
```
### 2. Ответ сервера (201 Created):
```json
{
  "id": 6,
  "ownerName": "Иван Иванов",
  "balance": 500.50,
  "accountType": "Сберегательный"
}
```
### 3. Получение объекта по ID (GET /api/accounts/{id}) 
```json
{
  "id": 1,
  "ownerName": "Арина Вашемирская",
  "balance": 1500.75,
  "accountType": "Сберегательный"
}
```
### 4. Ошибка при отсутствии объекта (GET /api/accounts/999)
```json
Ответ сервера (404 Not Found):
(Тело ответа отсутствует, возвращается только статус 404)
```