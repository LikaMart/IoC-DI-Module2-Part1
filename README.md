# Inversion of Control. Dependency Injection — Module 2. Part 1

Course: Web Application Development with ASP.NET Core

## პროექტის სტრუქტურა

| პროექტი | რა არის შიგნით |
|---------|----------------|
| `Common` | საერთო აბსტრაქციები: `IOutput` (ეკრანი / ფაილი), `IDataSerializer<T>` (JSON / XML / CSV), `FileStorage<T>` |
| `Animals` | **Task 1** და **Task 2** — ცხოველების იერარქია |
| `Figures` | **Task 3** და **Task 4** — გეომეტრიული ფიგურების იერარქია |

## Task 1 — ცხოველები
- იერარქია: `Animal` (abstract) → `Dog`, `Cat`, `Cow`, `Duck`. ყველა ინახავს საკუთარ მონაცემებს (Name, Age + Breed / IsIndoor / MilkPerDay / CanFly).
- `AnimalPrinter.PrintName()` — ცხოველის სახელი, `AnimalPrinter.PrintSound()` — მისი ხმა.
- `AnimalPrinter` კონსტრუქტორით იღებს ორ `IOutput`-ს (keyed services: `"name"` და `"details"`), ამიტომ თავად არ იცის, ეკრანზე წერს თუ ფაილში.
- სად გამოვიდეს სახელი და სად ხმა, წყდება `Animals/appsettings.json`-ში:
  ```json
  "Output": { "Name": "Console", "Sound": "output/animal-sounds.txt" }
  ```
  `"Console"` — ეკრანი, ნებისმიერი სხვა მნიშვნელობა — ფაილის გზა. კოდის შეცვლა საჭირო არ არის.

## Task 2 — ცხოველების მასივის შენახვა / ჩატვირთვა
- `FileStorage<Animal>` ინახავს და ტვირთავს მასივს. ფორმატს ფაილის გაფართოებით ირჩევს.
- ფორმატები: `JsonDataSerializer<T>` (.json), `XmlDataSerializer<T>` (.xml), `CsvDataSerializer<T>` (.csv).
- ყველა ფორმატი დარეგისტრირებულია ერთი ინტერფეისით `IDataSerializer<T>`, `FileStorage` კი იღებს `IEnumerable<IDataSerializer<T>>`-ს. ახალი ფორმატის დასამატებლად საკმარისია ახალი კლასის დარეგისტრირება.
- ფაილები ინახება `Animals/data/` საქაღალდეში.

## Task 3 — ფიგურები
- იერარქია: `Figure` (abstract) → `Rectangle`, `Square`, `Triangle`, `Circle`. ყველა ინახავს საკუთარ ზომებს და სიმბოლოს.
- `FigurePrinter.PrintName()` — ფიგურის სახელი, `FigurePrinter.PrintDrawing()` — ვიზუალური გამოსახულება (`Draw()`).
- სახელი / ნახატი ეკრანზე ან ფაილში — `Figures/appsettings.json`:
  ```json
  "Output": { "Name": "Console", "Drawing": "output/figure-drawings.txt" }
  ```

## Task 4 — ფიგურების მასივის შენახვა / ჩატვირთვა
- იგივე `FileStorage<T>` და იგივე სამი ფორმატი (JSON, XML, CSV), მხოლოდ `FigureCsvMapper`-ით.
- ფაილები ინახება `Figures/data/` საქაღალდეში.

## IoC / DI კოდში
- **Composition Root** — `Program.cs`: მხოლოდ აქ წყდება, რომელი რეალიზაცია გამოიყენება.
- **Constructor Injection** — `AnimalPrinter`, `FigurePrinter`, `FileStorage<T>`, `CsvDataSerializer<T>`, `AnimalApp`, `FigureApp`.
- **Keyed services** — ერთი ინტერფეისი `IOutput` ორი დანიშნულებით (სახელი / დეტალები).
- **IEnumerable injection** — ყველა `IDataSerializer<T>` ერთად.

## გაშვება
```bash
cd Animals
dotnet run

cd ../Figures
dotnet run
```
