# Pharmacy Management System

A C# Windows Forms application for managing medicines, user accounts, and orders. Administrators maintain the medicine list and review sales. Customers can place orders and view their order history.

[Project report (PDF)](docs/Project_Report.pdf) · [UI navigation](docs/diagrams/ui-navigation.png) · [SQL schema](docs/diagrams/sql-schema.png) · [Database script](database/PharmacySetup.sql)

## Shop inventory and checkout

**Upgrading an existing installation:** Back up the database, close the app and run [UpgradeShops.sql](database/UpgradeShops.sql) once in SSMS. It adds columns without seeding accounts. Old orders have no shop or item price snapshots. They remain visible to Super Admin and their customers, but cannot be reprinted as itemized invoices. Legacy medicines start unassigned with zero stock. In **Super Admin > Medicine**, edit each one, choose the right shop and enter actual quantities before selling it.

### Demonstration

1. Under **Super Admin > Accounts**, create two Admin accounts with distinct IDs. Each ID identifies a shop. Use a separate Customer account for purchases.
2. As the first Admin, save a medicine with category Tablets, price 10.25, stock 6 and minimum 5. Check that entering a negative price blocks Save. Switch to the other Admin and verify the first shop's inventory is absent. Add a different medicine.
3. As Customer, combine the **Shop**, **Category** and **Availability** dropdowns with keyword search. Select the first medicine, set quantity to 2 and click **Add / update**. A cart holds items from one shop at a time.
4. Select **Checkout** and confirm. Stock falls to 4 and a low-stock warning appears. Preview the invoice and choose **Print / PDF**. Reprint from History. Price and name snapshots preserve the invoice after later catalogue changes.
5. Open **History** as the first Admin. The report groups order count, total revenue and average order value by shop. A new shop with only this sale shows 1, 20.50 and 20.50 respectively. Verify the second Admin cannot see this sale. Super Admin can compare both shops.
6. In **Medicine**, choose **Low stock**, select a row and restock it. **Delete** removes a medicine from sale while preserving past invoices.

The application enforces shop boundaries in SQL queries using the signed-in account. The desktop application uses Windows Authentication. Direct SQL access is outside these application permissions.

## Features and screenshots

The report, diagrams and screenshots below document the earlier single-catalogue version. Use the setup scripts and instructions above for the current shop features.

| Role | Available actions |
| --- | --- |
| Super Admin | Create and edit accounts, assign roles, manage medicines and review all orders. |
| Admin | Manage stock, prices and sales for their own shop. |
| Customer | Register, search for medicines, choose quantities, confirm a cart and review personal orders. |

### Sign in or register

New customers select **Register** on the login screen and return there to sign in.

![Login with user ID and password](docs/screenshots/login.png)
![Customer registration form](docs/screenshots/registration.png)

### Manage accounts and medicines

| Super Admin · Accounts | Staff · Medicine |
| --- | --- |
| ![Account search and role selection](docs/screenshots/accounts.png) | ![Catalogue search and price editor](docs/screenshots/medicines.png) |

### Place an order

Select a medicine, enter the quantity and click **Add / update**. Review the grand total before selecting **Checkout**. The example below shows four pieces across three medicines for a total of 530.00.

![Customer cart with three lines totaling 530.00](docs/screenshots/cart.png)

### Review order history

| Customer · Personal orders | Super Admin · All orders |
| --- | --- |
| ![Customer order history](docs/screenshots/customer-history.png) | ![Admin order history](docs/screenshots/admin-history.png) |

The setup script does not load the pictured transactions. Checkout writes totals to `Orders` and item snapshots to `OrderDetails`.

## Requirements

- Windows and Visual Studio with the **.NET desktop development** workload and the **.NET Framework 4.8 targeting pack**
- SQL Server with permission to create a database
- SQL Server Management Studio (SSMS)

Download and extract the repository ZIP or clone the repository before you begin.

## 1. Set up the database

1. Open SSMS and connect to `localhost` using **Windows Authentication**. If you use a named instance, enter its name instead, for example `.\SQLEXPRESS`.
2. Open [PharmacySetup.sql](database/PharmacySetup.sql) from the `database` folder.
3. Choose the setup option below, then click **Execute** in SSMS.

**For a new database with your own Super Admin account**, open a new query, copy everything above the `-- Original starter accounts` comment into it, and add this line at the end before executing the query.

```sql
COMMIT TRANSACTION;
```

**For the original demo accounts**, execute the entire script instead. It adds the IDs `super`, `admin`, and `customer`. The script contains password hashes only. Use this option if you already know the demo passwords.

After execution, refresh **Databases** in Object Explorer. Expand **PharmacyManagement > Tables** and confirm that `Users`, `Medicines`, `Orders`, and `OrderDetails` exist.

## 2. Connect the application

Open [WFAPharmacyManagement.sln](WFAPharmacyManagement/WFAPharmacyManagement.sln) in Visual Studio. The `PharmacyDB` connection in [App.config](WFAPharmacyManagement/WFAPharmacyManagement/App.config) uses Windows Authentication and defaults to the following settings.

```text
Data Source=localhost;Initial Catalog=PharmacyManagement;Integrated Security=True;Connect Timeout=30
```

If you connected to a different instance in SSMS, replace only `localhost` with that instance name and save the file.

## 3. Run the application

1. Select **Build > Build Solution**, then press **F5**.
2. If the users table is empty, complete **Set up Super Admin** and sign in with the ID and password you created. Otherwise, sign in with an existing account.
3. Create an Admin in Accounts if needed. To check that changes are saved, add a sample medicine, restart the app, and confirm that the medicine still appears.

If the app cannot open local data, close any other running copy and check that your Windows account can access `PharmacyManagement` on the instance specified in `App.config`.

## Project team

- Mirza Abdur Razzak Sadaf
- Tahmid Ul Islam
- Sajjad Al Zaber
- Julia Akter
