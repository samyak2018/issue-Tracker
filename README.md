
---

# 🚀 2. Issue Tracking System (Full Stack)

👉 This is your **main project (very important)**

```md
# 🚀 Issue Tracking System (Full Stack)

A full-stack web application to manage and track issues across users. It allows users to create, assign, and monitor issues with status and priority.

---

## 📌 Features

- User Management
- Create Issues
- Assign Issues to Users
- Update Issue Status (Open / In Progress / Closed)
- Set Priority (Low / Medium / High)
- View all issues
- Filter issues by user
- RESTful APIs

---

## 🛠️ Tech Stack

### Backend
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- MS SQL Server
- C#

### Frontend
- Angular
- TypeScript
- HTML / CSS

---

## 📂 Project Structure


IssueTracker/
│
├── IssueTrackerAPI/ # Backend
│ ├── Controllers/
│ ├── Models/
│ ├── Data/
│ └── Program.cs
│
└── issue-tracker-ui/ # Frontend
├── src/app/
├── components/
└── services/


---

## 🗄️ Database Schema

### User Table

| Column | Type     | Description |
|--------|---------|-------------|
| Id     | int     | User ID     |
| Name   | nvarchar| User name   |

---

### Issue Table

| Column      | Type     | Description             |
|------------|---------|-------------------------|
| Id         | int     | Issue ID                |
| Title      | nvarchar| Issue title             |
| Description| nvarchar| Issue details           |
| Status     | nvarchar| Open / Closed           |
| Priority   | nvarchar| High / Medium / Low     |
| UserId     | int     | Foreign key (User)      |

---

## 🔗 API Endpoints

### User

| Method | Endpoint        | Description     |
|--------|----------------|-----------------|
| GET    | /api/user      | Get all users   |
| POST   | /api/user      | Create user     |

---

### Issue

| Method | Endpoint        | Description         |
|--------|----------------|---------------------|
| GET    | /api/issue     | Get all issues      |
| GET    | /api/issue/{id}| Get issue by ID     |
| POST   | /api/issue     | Create issue        |
| PUT    | /api/issue/{id}| Update issue        |
| DELETE | /api/issue/{id}| Delete issue        |

---

## 🔗 Relationship

- One User → Many Issues
- Each Issue belongs to one User
