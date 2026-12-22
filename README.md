# Pharmacy Management System

A C# Windows Forms application for managing medicines, user accounts, and orders. Administrators maintain the medicine list and review sales. Customers can place orders and view their order history.

[Project report (PDF)](docs/Project_Report.pdf) · [UI navigation](docs/diagrams/ui-navigation.png) · [SQL schema](docs/diagrams/sql-schema.png) · [Database script](database/PharmacySetup.sql)

## Features and screenshots

| Role | Available actions |
| --- | --- |
| Super Admin | Create and edit accounts, assign roles, manage medicines and review all orders. |
| Admin | Search the catalogue, maintain prices and review all orders. |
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

Select a medicine, enter the quantity and click **Add**. Review the grand total before selecting **Confirm**. The example below shows four pieces across three medicines for a total of 530.00.

![Customer cart with three lines totaling 530.00](docs/screenshots/cart.png)

### Review order history

| Customer · Personal orders | Staff · All orders |
| --- | --- |
| ![Customer order history](docs/screenshots/customer-history.png) | ![Admin order history](docs/screenshots/admin-history.png) |

The screenshots come from the project report. The setup script creates the tables and starter accounts. It does not load the pictured transactions. Checkout saves each order total in `Orders`. The schema includes `OrderDetails` for individual items, but the current application leaves that table empty.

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
3. To check that changes are saved, add a sample medicine, restart the app, and confirm that the medicine still appears.

If the app cannot open local data, close any other running copy and check that your Windows account can access `PharmacyManagement` on the instance specified in `App.config`.

## Project team

- Mirza Abdur Razzak Sadaf
- Tahmid Ul Islam
- Sajjad Al Zaber
- Julia Akter

## Original project

Adapted from coursework at American International University-Bangladesh.
