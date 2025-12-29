# 🧩 ASP.NET Core MVC Admin Dashboard

A beginner-level **ASP.NET Core MVC Admin Dashboard** application with **User Authentication**, **Session Management**, and **Product CRUD operations** using **Entity Framework Core** and **SQL Server**.

This project demonstrates real-world fundamentals of backend web development using **ASP.NET Core MVC**.

---

## 🚀 Features

- 🔐 User Registration & Login
- 🧠 Secure Password Hashing (ASP.NET Identity)
- 🗂 Session-based Authentication
- 📦 Product Management (CRUD)
  - Add Product
  - Edit Product
  - Delete Product
  - View Product List
- 👤 User-specific session handling
- 🚪 Logout functionality
- 🗄 SQL Server Database with Entity Framework Core

---

## 🛠 Tech Stack

- **Framework**: ASP.NET Core MVC  
- **Language**: C#  
- **Database**: SQL Server  
- **ORM**: Entity Framework Core  
- **Authentication**: ASP.NET Identity (PasswordHasher)  
- **Session Management**: ASP.NET Core Session  
- **Frontend**: Razor Views, Bootstrap  
- **IDE**: Visual Studio  

---

## 📁 Project Structure

```
AdminDashboard_UI
│
├── Controllers
│   ├── HomeController.cs
│   └── ProductController.cs
│
├── Models
│   ├── Users.cs
│   ├── Products.cs
│   └── ApplicationDbContext.cs
│
├── ViewModels
│   ├── LoginUserVM.cs
│   └── RegisterUserVM.cs
│
├── Views
│   ├── Home
│   │   ├── Index.cshtml
│   │   ├── Dashboard.cshtml
│   │   ├── Registration.cshtml
│   │   └── Logout.cshtml
│   └── Product
│       ├── AddProduct.cshtml
│       └── EditProduct.cshtml
│
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── README.md
```

---

## 🔐 Authentication Flow

1. User registers with username, email, and password  
2. Password is **hashed** using `PasswordHasher`  
3. User logs in with credentials  
4. On successful login:
   - `UserId` stored in **Session**
   - `Username` stored in **Session**
5. Session maintains login state  
6. Logout clears session  

---

## 🧠 Session Usage

```csharp
HttpContext.Session.SetInt32("UserId", user.UserId);
HttpContext.Session.SetString("Username", user.Name);
```

Session configuration in `Program.cs`:

```csharp
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

app.UseSession();
```

---

## ⚙️ Configuration

### appsettings.json (Template)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING_HERE"
  }
}
```

### appsettings.Development.json (Local)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=AdminDashboardDB;Trusted_Connection=True;"
  }
}
```

---

## ▶️ How to Run

1. Clone the repository  
2. Open in **Visual Studio**  
3. Configure `appsettings.Development.json`  
4. Run the project (F5)  

---

## 🎯 Learning Outcomes

- ASP.NET Core MVC fundamentals  
- Session-based authentication  
- Secure password handling  
- EF Core CRUD operations  
- MVC architecture  

---

## 📌 Project Level

**Beginner → Intermediate**

---
## 🚀 Future Enhancements

This project can be extended with additional real-world features such as:

- 🔁 Forgot Password functionality (Email-based reset link)
- 🔢 OTP-based Login & Verification
- 🔐 Role-based Authorization (Admin / User)
- 🌐 Google Login using OAuth 2.0
- 📧 Email Notifications (SMTP integration)
- 🔒 JWT Authentication (for APIs)
- 📊 Pagination & Search for Products
- 🧾 Audit Logs (CreatedBy, UpdatedBy)
- 🛡 Global Exception Handling
- 🚀 Deployment on Azure / AWS

---

