# TestProject

Clean architecture ASP.NET Core Web API targeting .NET 10 with Entity Framework Core and MySQL.

## Projects

- `TestProject.Domain`: Entities and domain constants.
- `TestProject.Application`: Use-case services, DTOs, and repository abstractions.
- `TestProject.Infrastructure`: EF Core MySQL `DbContext`, repositories, password hashing, and database seeding.
- `TestProject.Api`: HTTP controllers and dependency composition.

## Seeded Users

The API connects to MySQL using the `DefaultConnection` value in `src/TestProject.Api/appsettings.json`, creates the database schema on startup, and seeds:

- `operator` / `ChangeMe123!` with the `Operator` role.
- `controller` / `ChangeMe123!` with the `Controller` role.

## Endpoints

- `POST /api/auth/login` returns a JWT token.
- `POST /api/auth/change-password` requires `Authorization: Bearer <token>`.
- `POST /api/transactions` requires an `Operator` token.
- `PUT /api/transactions/{id}` requires an `Operator` token.
- `POST /api/transactions/{transactionId}/authorization` requires a `Controller` token.

Operators can add and update pending transactions. Controllers can authorize transactions.


## Tasks

Users ცხრილს დაამატეთ შემდეგი სვეტები: მომხმარებლის სახელი, გვარი, ელფოსტა, ტელეფონი, პოზიცია
Transactions ცხრილს დაამატეთ შემდეგი სვეტები: ტრანზაქციის ტიპი, ტრანზაქციის სტატუსი, ანგარიშის ნომერი
ახალი რეგულაციიების მიხედვით ტრანზაქციის დანიშნულება უნდა იყოს მაქს 200 სიმბოლო, შეიტანეთ ცვლილება, დაამატეთ ვალიდაცია

LoginAsync მეთოდში შეიძლება იყოს შინაარსობრივი შეცდომა, შეამოწმეთ და გაასწორეთ საჭიროების შემთხვევაში

ტრანზაქციის შექმნის და ცვლილების უფლება აქვს ოპერატორს, დაავტორების უფლება აქვს კონტროლიორს, დაამატეთ უფლებების შემოწმება

ტრანზაქციებთან დაკავშირებული ყველა მოთხოვნა უნდა ილოგებოდეს ცხრილში, შეიტანეთ ცვლილება.