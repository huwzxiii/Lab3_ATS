# Лабораторна робота №3 — Тестування Web API

Курс: «Автоматизовані системи тестування програмного продукту».
Студентка: Семчишин Надія, група ПМ-33.

Тести Web API на C# (.NET 10) з бібліотекою **RestSharp**. Підхід BDD: сценарії описано мовою **Gherkin**, виконує їх **SpecFlow** (+ NUnit).

## Що тестується

| Feature | API | Сценарії |
|---|---|---|
| `Features/Booking.feature` | https://restful-booker.herokuapp.com | токен авторизації, Create (POST), Read (GET список / за id / фільтр), Update (PUT, PATCH), Delete, негативні: неправильний пароль, оновлення без токена |
| `Features/DogApi.feature` | https://dog.ceo/dog-api/ (категорія *Animals* з public-api-lists) | список порід, випадкове фото, N фото, під-породи, фото конкретної породи, неіснуюча порода (404) |

Разом 23 тести.

## Запуск

```bash
dotnet test --logger "console;verbosity=normal"
```

У VS Code: `Terminal → Run Task… → Run API tests` або вкладка **Testing** (C# Dev Kit).

## Структура

```
WebApiTests/
├── Features/          # .feature-файли (Gherkin)
├── StepDefinitions/   # реалізація кроків через RestSharp
├── Models/            # DTO для JSON
└── Support/           # спільний контекст сценарію
```
