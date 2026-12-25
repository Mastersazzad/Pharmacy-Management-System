# Pharmacy Management System

A C# Windows Forms application for managing shop inventory, ordering medicines, printing invoices and reviewing purchases. The application uses SQL Server with Windows Authentication.

[Solution](WFAPharmacyManagement/WFAPharmacyManagement.sln) | [Database setup](database/PharmacySetup.sql) | [Screenshots](docs/screenshots)

## Run the project

1. Download the ZIP and extract it, or clone this repository. Install Visual Studio on Windows with the **.NET desktop development** workload and **.NET Framework 4.8 targeting pack**.
2. In SQL Server Management Studio, connect with Windows Authentication to a SQL Server instance where you can create a database. Use a **fresh demo instance** with no existing `PharmacyManagement` database. The current script creates missing tables but does not migrate older schemas or reset existing passwords.
3. Open [database/PharmacySetup.sql](database/PharmacySetup.sql) and execute the whole file. Visual Studio links to this same file under **database**.
4. Confirm that the new database contains **Users, Medicines, Orders, OrderDetails and Reviews**. A fresh installation includes six accounts, nine medicines, three orders, four order lines and three reviews.
5. Open [WFAPharmacyManagement.sln](WFAPharmacyManagement/WFAPharmacyManagement.sln). In [App.config](WFAPharmacyManagement/WFAPharmacyManagement/App.config#L5), change `Data Source=localhost` only if your instance has a different name, such as `.\SQLEXPRESS`. Keep `Initial Catalog=PharmacyManagement` and `Integrated Security=True`.
6. Build the solution and press **F5**. Use the demo passwords supplied separately with the submission. Use sample data only.

| Role | Test IDs | Access |
| --- | --- | --- |
| Super Admin | `super` | Accounts, inventory across shops and combined sales |
| Shop owner | `admin1`, `admin2` | Own medicines, prices, stock and order reports |
| Customer | `customer`, `customer2`, `customer3` | Catalogue, checkout, personal history, invoices and reviews |

![Login](docs/screenshots/login.png)
![Customer registration](docs/screenshots/registration.png)

## Inventory and shop access

Select **Medicine** to search the catalogue. Use **New** to add a medicine or **Edit selected** to change its details. **Delete** removes it from sale and retains past invoices. The app highlights quantities below the minimum in red. Select a medicine and click **Reviews** to read customer comments and see the average rating. Shop owners can view reviews for their own medicines. The Super Admin can view reviews across all shops. Both views are read-only.

| Super Admin accounts | Shop inventory |
| --- | --- |
| ![Accounts](docs/screenshots/accounts.png) | ![Medicines](docs/screenshots/medicines.png) |

## Checkout and invoices

Combine a keyword with the **Shop**, **Category** and **Availability** dropdowns. Select a medicine, enter a quantity and choose **Add / update**. Each cart belongs to one shop. **Checkout** saves the order and changes stock together. Use **Print / PDF** to print or save an invoice.

![Customer cart](docs/screenshots/cart.png)

## History, sales and reviews

**History** lets customers reopen an [invoice](docs/screenshots/invoice.png) or select **Review items**. Customers can view reviews from the catalogue. Only buyers can post a rating of 1 to 5 with a comment. Each buyer can edit or delete their own review.

| Customer history | Shop sales and order history |
| --- | --- |
| ![Personal orders](docs/screenshots/customer-history.png) | ![Sales report](docs/screenshots/admin-history.png) |

![Reviews](docs/screenshots/reviews.png)

## Database relationships

Each table has a numeric identity primary key. Foreign keys use the unique text IDs used by the application. OrderDetails enforces one row per order and medicine. Reviews enforces one row per customer and medicine.

```mermaid
erDiagram
    Users ||--o{ Orders : places
    Users |o--o{ Orders : receives
    Users |o--o{ Medicines : owns
    Orders ||--o{ OrderDetails : contains
    Medicines ||--o{ OrderDetails : references
    Users ||--o{ Reviews : writes
    Medicines ||--o{ Reviews : receives
```

The [project report](docs/Project_Report.pdf), [original schema](docs/diagrams/sql-schema.png) and [navigation diagram](docs/diagrams/ui-navigation.png) describe earlier versions. Use the SQL script above for the current schema.

## Project Team


- Mirza Abdur Razzak Sadaf
- Tahmid Ul Islam
- Sajjad Al Zaber
- Julia Akter
