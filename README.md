# POS System (WPF)

A POS app for a small store, built with WPF on .NET 8 using the MVVM pattern.

This is a remake of an earlier Windows Forms lab assignment as a part of the course C#.NET at Karlstad University (DVGB07).


## How to run

You need Windows and the .NET 8 SDK (or newer). Open the `.slnx` in Visual Studio and run it, or use `dotnet run`.

No setup needed. The first time you start it, some sample products are added so there's something to play with.

## What it does

The app has three tabs:

- **Sales** – click a product to add it to the cart and press **Finalize Purchase** to pay. Tax is added automatically, and you can type in how much cash the customer pays to see the change.
<img width="1256" height="717" alt="SalesView" src="https://github.com/user-attachments/assets/f5552f2f-8f02-4413-9a43-e9934f820c06" />

- **Product Management** – add new products and categories, add more stock to a product, or delete one.
<img width="1260" height="720" alt="ProductsView" src="https://github.com/user-attachments/assets/839d232b-9d00-4a89-9ab7-8ba3873c39a6" />

- **History** – see all past sales and what was in them. You can filter by date.
<img width="1259" height="718" alt="HistoryView" src="https://github.com/user-attachments/assets/ddfcc9bf-0b20-497c-9bbc-3a4a25c4026b" />

## What I focused on

- Proper MVVM: the view models don't depend on WPF, so the logic is separate from the UI.
- Data and dialogs go through interfaces, so the CSV storage could be swapped for a database.
- If saving fails, the change is rolled back so the app and the files never disagree.
- Past sales keep a copy of each product, so editing or deleting a product doesn't change old sales.

## Data

Everything is saved in CSV files in a `Data` folder next to the .exe:

- `categories.csv` – the categories
- `products.csv` – the products and how many are in stock
- `sales.csv` and `sale_items.csv` – the sales and what was bought

If you delete the `Data` folder, the app starts over with the sample data.

## Code

The code is split up the MVVM way:

- `Models/` – the data
- `ViewModels/` – the logic for each tab
- `Views/` – the XAML for the windows
- `Services/` – loading/saving the CSV files and showing message boxes
- `Common/` – small helper classes
