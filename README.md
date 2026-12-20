# POS System (WPF + Web API)

A POS app for a small store. The desktop app is built with WPF using MVVM, and it gets all its data from an ASP.NET Core Web API that stores everything in a SQLite database with Entity Framework Core.

It started as a remake of a Windows Forms lab assignment from a C#.NET university course that used CVS files as a database. Later I replaced the CSV files with my own Web API and database.


## How to run

The solution has three projects:

- `PosSystem.Wpf` – the desktop app
- `PosSystem.Api` – the Web API and the database
- `PosSystem.Core` – shared classes

You need Windows, Visual Studio and the .NET 10 SDK.

1. Open `PosSystem.slnx` in Visual Studio.
2. Create the database: open **Tools -> NuGet Package Manager -> Package Manager Console**, set the default project to `PosSystem.Api` and run `Update-Database`.
3. Right-click the solution, choose **Configure Startup Projects -> Multiple startup projects**, and set both `PosSystem.Api` and `PosSystem.Wpf` to **Start**.
4. Press **F5**.

The app expects the API at `http://localhost:5017`. If the API isn't running, the app tells you instead of crashing.

## What it does

The app has three tabs:

- **Sales** – click a product to add it to the cart and press **Finalize Purchase** to pay. The cart shows the tax and total, and you can type in how much cash the customer pays to see the change.
<img width="1256" height="717" alt="SalesView" src="https://github.com/user-attachments/assets/f5552f2f-8f02-4413-9a43-e9934f820c06" />

- **Product Management** – add products and categories, add stock to a product, or delete one. Double click a product to edit its name, category or price.
<img width="1260" height="720" alt="ProductsView" src="https://github.com/user-attachments/assets/839d232b-9d00-4a89-9ab7-8ba3873c39a6" />

- **History** – see all past sales and what was in them. You can filter by date.
<img width="1259" height="718" alt="HistoryView" src="https://github.com/user-attachments/assets/ddfcc9bf-0b20-497c-9bbc-3a4a25c4026b" />

## The API

| Resource | Endpoints |
|---|---|
| Categories | `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?name=`, `POST`, `DELETE /{id}` |
| Products | `GET /api/products`, `GET /api/products/{id}`, `POST`, `PUT /{id}`, `POST /{id}/stock`, `DELETE /{id}` |
| Sales | `GET /api/sales?from=&to=`, `GET /api/sales/{id}`, `POST` (checkout) |

You can try every endpoint with `src/PosSystem.Api/PosSystem.Api.http` in Visual Studio.

## What I focused on

- **Server side calculations.** At checkout the app only sends product ids and quantities. The API looks up the prices, calculates the tax, checks the stock and saves the sale, its items and the new stock levels in one transaction. If one item is out of stock, nothing is saved.
- **DTOs instead of database classes.** The API never sends its EF entities. It uses request and response DTOs from the shared library`PosSystem.Core`.
- **Proper MVVM.** The view models don't depend on WPF. Dialogs go through an interface, and things like double click are handled with commands.
- **Async all the way.** API calls never freeze the window, and buttons are disabled while a request is running, so a double-click can't create two sales.
- **Old receipts stay correct.** Each sale keeps a copy of the product's name, category and price, so editing or deleting a product later doesn't change past sales.

## Code Structure

```
src/
├── PosSystem.Api/
│   ├── Controllers/   – Categories, Products and Sales endpoints
│   ├── Data/          – the DbContext
│   ├── Entities/      – the database tables
│   └── Migrations/    – EF Core migrations
├── PosSystem.Core/
│   └── DTOs/          – what the API sends and receives
└── PosSystem.Wpf/
    ├── ViewModels/    – the logic for each tab and the edit window
    ├── Views/         – the XAML
    ├── Services/      – the API client, the shared data store and dialogs
    └── Common/        – commands, converters and other small helpers
```
