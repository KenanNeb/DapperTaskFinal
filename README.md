# DapperTask

A Windows Forms product catalog that uses **Dapper** to read and write a SQL Server `Products` table.

## Features
| Button | What it does |
|---|---|
| **Add Product** | Opens the product form and inserts the new product into the database. |
| **Edit Product** | Opens the selected product in the form and saves the changes. |
| **Remove Product** | Asks for confirmation, then deletes the selected product from the database. |
| **Clear List** | Clears the list on screen (the database is not changed). |

The product form checks that the name and country are filled in and that the cost is a number of 0 or more (`12.5` and `12,5` are both accepted).

## Setup
1. Install SQL Server (Express or Developer) and SQL Server Management Studio.
2. Run `Database/CreateCatalog.sql`. It creates the `Catalog` database and the `Products` table, and adds three sample products.
3. In `DapperTask/Form1.cs`, change `Data Source=DESKTOP-7HUNHTF` in `ConnectionString` to your SQL Server name (for example `.\SQLEXPRESS`).
4. Open `DapperTask.sln` in Visual Studio 2022 and run it (.NET 8).

## Structure
- `Product.cs` — the product model.
- `ProductRepository.cs` — all SQL, done with Dapper (`Query`, `QuerySingle`, `Execute`). The column `OrignCountry` is mapped to `Product.Country`.
- `Form1` — main window with the product list.
- `Form2` — add/edit dialog.
- `Database/CreateCatalog.sql` — database schema and sample data.
