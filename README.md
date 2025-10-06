# 🏨 Hotel Booking API

A RESTful Web API built with **ASP.NET Core 8** that allows users to manage hotels, rooms, and bookings efficiently.  
This project demonstrates key backend concepts such as CRUD operations, entity relationships, data validation, and API documentation with **Swagger**.

---

## 🚀 Features

- ✅ Manage Hotels (Create, Read, Update, Delete)
- 🏠 Manage Rooms with hotel associations
- 📅 Book and manage customer reservations
- 🔍 Check room availability
- 📨 Send booking confirmations
- 🔒 Secure endpoints with data validation
- 📘 Fully documented API with Swagger UI

---

## 🧠 Technologies Used

| Category | Technologies |
|-----------|--------------|
| Framework | ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| API Testing | Swagger / Postman |
| Language | C# |
| IDE | Visual Studio 2022 | SQL Server Management Studio
| Authentication (optional) | JWT / Identity |

---

## ⚙️ Project Structure

HotelBookingAPI/
│
├── Controllers/
│ ├── HotelsController.cs
│ ├── RoomsController.cs
│ └── BookingsController.cs
│
├── Models/
│ ├── Hotel.cs
│ ├── Room.cs
│ └── Booking.cs
│
├── Data/
│ └── HotelBookingDbContext.cs
│
├── Migrations/
│
├── Program.cs
│
└── appsettings.json



Open your browser and go to:

👉 https://localhost:7015/swagger

You’ll see the full list of endpoints in Swagger UI.

📡 Example API Endpoints
Method	Endpoint	Description
GET	/api/hotels	Get all hotels
GET	/api/hotels/{id}	Get hotel by ID
POST	/api/hotels	Create new hotel
GET	/api/rooms	Get all rooms
POST	/api/bookings	Create a new booking
GET	/api/bookings	Get all bookings

🧾 Example Booking Request
json
POST /api/bookings
{
  "hotelId": 1,
  "roomId": 3,
  "customerName": "John Doe",
  "checkInDate": "2025-10-06",
  "checkOutDate": "2025-10-09",
  "status": "Pending"
}
🧰 Troubleshooting
Issue	Possible Fix
Invalid column name 'Status'	Run migration or manually add the Status column in the Bookings table.
Database connection failed	Check SQL Server instance and connection string.
Swagger not loading	Make sure you’re running the API via HTTPS.

👨‍💻 Author
Shudufhadzo Tshimuka
🎓 Final-year Software Development Student
💡 Passionate about backend development and API design

