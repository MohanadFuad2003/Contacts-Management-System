<h1 align="center">📇 Contacts Manager</h1>

<p align="center">
  A Windows desktop application for saving contacts: add, edit, delete and search, built in three layers with ADO.NET.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=for-the-badge" alt="Windows Forms">
  <img src="https://img.shields.io/badge/Data-ADO.NET-5C2D91?style=for-the-badge" alt="ADO.NET">
  <img src="https://img.shields.io/badge/SQL%20Server-Stored%20Procedures-CC2927?style=for-the-badge" alt="SQL Server">
</p>

---

## 💡 The idea

A simple address book. The main screen shows all the contacts in one table, and the user can add a new contact, change its details, delete it or search for it.

I built it to practice the full CRUD cycle (create, read, update, delete) with ADO.NET, and to keep the screens, the checks and the database code apart from each other.

## ✨ What it does

| Operation | How it works |
|---|---|
| Add | **Add New Contact** opens an empty form. After saving, the same form moves to edit mode |
| Edit | Double-click a contact, or right-click it and choose **Edit** |
| Delete | Right-click a contact and choose **Delete**, then confirm |
| Search | The list is filtered while typing, by ID, name, email, phone, address or country |

## 📏 Main rules

- The first name, the last name and the country are required.
- The email, the phone and the address are optional, but a written email must be valid.
- SQL Server creates the contact ID, and the user cannot change it.
- Nothing is deleted before the user confirms.

## 🧱 Architecture

```mermaid
flowchart LR
    A[WindowsFormsApp1-3tier<br/>Screens] --> B[ContactsApp.Business<br/>Checks]
    B --> C[ContactsApp.DataAccess<br/>ADO.NET]
    C --> D[(SQL Server<br/>Stored procedures)]
    A -.-> E[ContactsApp.Domain<br/>DTOs]
    B -.-> E
    C -.-> E
```

Each layer has one job:

- The **screens** show the data and send what the user entered.
- The **business layer** checks the input before it reaches the database.
- The **data layer** opens the connection and calls one stored procedure for each operation.
- The **domain** has the `ContactDTO` and `CountryDTO` classes that move the data between the layers.

## 🗄️ Database

```mermaid
erDiagram
    Countries ||--o{ Contacts : has
    Countries {
        int CountryID PK
        nvarchar CountryName
    }
    Contacts {
        int ContactID PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Email
        nvarchar Phone
        nvarchar Address
        int CountryID FK
    }
```

## 🛠️ Tech stack

- **Language:** C#
- **UI:** Windows Forms (.NET Framework 4.8)
- **Database:** SQL Server (LocalDB) with stored procedures
- **Data access:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`), and every query uses parameters
- **Tools:** Visual Studio, SQL Server Management Studio

## ▶️ Getting started

1. Clone the repository.
2. Open `Database/ContactsDB.sql` in SQL Server Management Studio and run it. It creates the `ContactsDB` database with its tables, procedures and the list of countries.
3. The connection string in `ContactsApp.DataAccess/DataSettings.cs` uses `(localdb)\MSSQLLocalDB`. Change it if you use another SQL Server.
4. Open `ContactsApp.sln` in Visual Studio, right-click **WindowsFormsApp1-3tier** and choose **Set as Startup Project**, then press **F5**.

---

<p align="center">Built by <a href="https://github.com/MohanadFuad2003">Muhannad Al-Oshaibe</a></p>
