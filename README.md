# Homework.Linq

Консольний C# проєкт по темах LINQ, делегати, події, методи розширення, Expression Trees і проста оптимізація конвеєра.

Проєкт зроблений під завдання:
- аналітика списку студентів
- події та делегати з керованою підпискою
- міні-DSL для тексту
- фільтр каталогу товарів: `Func` vs `Expression`
- оптимізація LINQ-конвеєра

## Структура

- `src/Homework.Linq.Core` — основна логіка і моделі
- `src/Homework.Linq.App` — консольне демо
- `tests/Homework.Linq.Tests` — кілька простих unit-тестів

## Запуск

```bash
dotnet build
dotnet run --project src/Homework.Linq.App
```

Можна запускати окремі частини:

```bash
dotnet run --project src/Homework.Linq.App -- students
dotnet run --project src/Homework.Linq.App -- events
dotnet run --project src/Homework.Linq.App -- text
dotnet run --project src/Homework.Linq.App -- products
dotnet run --project src/Homework.Linq.App -- optimize
```

## Що показано в проєкті

### 1. Аналітика студентів
- `Where`, `OrderByDescending`, `ThenBy`, `Select`
- анонімні типи
- `GroupBy`, `Average`, `Count`
- один із запитів записаний query syntax
- метод розширення `IsTop()`
- `DistinctBy(s => s.Email)` для перевірки якості даних

### 2. Події та делегати
- власний делегат `Notifier`
- іменований метод, анонімний метод, лямбда
- кероване відписування від лямбди через збережене посилання
- `SafeInvoke()` викликає всіх підписників окремо і не зупиняється, якщо один падає

### 3. Міні-DSL для тексту
- `OrEmpty()`, `NormalizeSpaces()`, `Words()`
- `Truncate()`, `Capitalize()`
- частотний словник через `GroupBy` + `ToDictionary`
- `ILookup<char, string>` за першою літерою слова
- для порівнянь використано `StringComparer.OrdinalIgnoreCase`, а не зайві `.ToLower()` у сортуванні

### 4. Func vs Expression
- базовий фільтр як `Func<Product,bool>`
- динамічна композиція умов через `Expression<Func<Product,bool>>`
- утиліта `AndAlso<T>()` з узгодженням параметрів через `ExpressionVisitor`
- вираз логуються як текст перед виконанням

### 5. Оптимізація LINQ-конвеєра
- приклад наївного конвеєра з зайвими `ToList()`
- оптимізований варіант з однією матеріалізацією на межі
- `Any()` замість `Count() > 0`
- для join використовується `Dictionary`, для повторних групувань можна побудувати `Lookup`
- є простий замір часу через `Stopwatch` на 100k елементів

## Нотатки

- Намагався не робити зайвих `ToList()` всередині конвеєрів.
- Побічні ефекти (`Console.WriteLine`) винесені на межу після матеріалізації.
- Сортування рядків у важливих місцях робиться через компаратор, щоб не плодити зайві алокації.

## Тести

```bash
dotnet test
```

