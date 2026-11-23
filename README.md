# POS System (WPF)

A point-of-sale and inventory app for a small store, built with WPF on .NET 8 using the MVVM pattern.

This is a remake of an earlier Windows Forms lab assignment (Lab 4), as a part of the course C#.NET at Karlstad University (DVGB07).

## How to run

You need Windows and the .NET SDK.

The first time you start it, some sample products are added so there's something to play with.

## What it does

The app has three tabs:

- **Sales** – click a products to add it to the receipt and press **Finalize Purchase** to pay. Tax (13%) is added automatically, and you can type in how much cash you got to see the change.
- **Product Management** – add new products and categories, add more stock to a product, or delete one.
- **History** – see all past sales and what was in them. You can filter by date.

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
