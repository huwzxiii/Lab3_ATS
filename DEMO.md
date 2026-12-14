# Як показати лабу викладачу (≈5 хв)

## Перед парою (один раз)
1. Перевір, що є інтернет: тести ходять на справжні сервіси `restful-booker.herokuapp.com` і `dog.ceo`.
2. Відкрий проєкт: `code ~/Desktop/Lab3_ATS`.
3. Один раз прожени тести (`dotnet test`). Перший запуск качає NuGet-пакети, тож на парі він піде швидше.
4. Встанови шрифт терміналу VS Code побільше (Cmd + `+`), щоб було видно з відстані.

## Сценарій показу

### 1. Структура та BDD (1 хв)
- Explorer зліва: `Features/` — специфікація, `StepDefinitions/` — автоматизація. Це і є «відділення специфікації від автоматизації» через SpecFlow.
- Відкрий `Features/Booking.feature`. Що сказати: «Поведінку описано мовою Gherkin: Feature, Background, Scenario, Given/When/Then, таблиці даних і Scenario Outline з Examples».

### 2. Як крок пов'язаний з кодом (1 хв)
- У `Booking.feature` стань на рядок `When I delete the booking`.
- Відкрий `StepDefinitions/BookingSteps.cs`, знайди `[When(@"I delete the booking")]` (Cmd+F).
- Що сказати: «SpecFlow знаходить метод за регулярним виразом в атрибуті. Сам запит робить RestSharp: `new RestRequest("/booking/{id}", Method.Delete)` з токеном у заголовку Cookie».

### 3. Запуск тестів (2 хв)
**Варіант А — Testing (найнаочніший):** значок колби в лівій панелі → **Run Tests** (▷▷). З'явиться дерево Booking / DogApi з зеленими галочками.

**Варіант Б — термінал:** Terminal → Run Task… → **Run API tests**, або в терміналі (Ctrl+`):
```bash
dotnet test --logger "console;verbosity=normal"
```
Щоб показати один сценарій, у Run Task є готові задачі **Test: Create**, **Test: PATCH**, **Test: Delete**, **Test: Dog API** і **Build**.

Прокрути вивід до сценарію Delete: видно `DELETE /booking/388 → 201`, а потім `GET /booking/388 → 404`, тобто запис справді видалено. Внизу: `Total tests: 23, Passed: 23`.

### 4. Доказ, що тести справжні (за бажанням, 30 с)
Зламай очікування: у `Booking.feature` в сценарії Delete заміни `404` на `200`, збережи і запусти знову. Тест упаде з `Expected: 200 But was: 404`. Поверни `404`.

### 5. Друге API (30 с)
`Features/DogApi.feature` — категорія **Animals** з public-api-lists. Є позитивні сценарії і негативний (`unicorn` → 404).

## Якщо щось пішло не так
| Проблема | Що робити |
|---|---|
| restful-booker відповідає довго або 503 | Це безкоштовний Heroku, що «спить». Запусти ще раз за хвилину; Dog API працюватиме окремо: `dotnet test --filter "FullyQualifiedName~DogCEO"` |
| Нема інтернету | Роздай інтернет з телефону; як запасний варіант покажи скріни у звіті |
| Вкладка Testing порожня | Cmd+Shift+P → «.NET: Build», потім онови Testing |

## Можливі запитання
- **Чому VS Code, а не Visual Studio?** Visual Studio для Mac знято з підтримки. SpecFlow генерує код через MSBuild (`SpecFlow.Tools.MsBuild.Generation`), тож у VS Code результат такий самий — згенерований `Booking.feature.cs` лежить поруч із feature-файлом.
- **Що таке context injection?** `ApiContext` створюється один раз на сценарій і передається в конструктори класів кроків, так кроки обмінюються токеном і id бронювання.
- **Навіщо Background?** Він перевіряє `/ping` перед кожним сценарієм restful-booker.
- **Різниця PUT і PATCH?** PUT замінює весь об'єкт, PATCH змінює лише передані поля (у тесті змінюється ім'я, а прізвище лишається).
