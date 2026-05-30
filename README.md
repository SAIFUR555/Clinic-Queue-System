# Clinic Queue System

A web-based Clinic Appointment and Smart Queue Management System built with ASP.NET Core MVC, C#, SQL Server, Entity Framework Core, and N-Tier Architecture.

## Project Overview

Clinic Queue System is a clinic management web application that helps manage doctors, patients, appointments, payments, queues, notifications, and reports. The system supports different user roles such as Admin, Doctor, and Patient, with role-based access control.

## Technologies Used

* ASP.NET Core MVC
* C#
* SQL Server
* Entity Framework Core
* N-Tier Architecture
* AutoMapper
* Bootstrap
* HTML, CSS, JavaScript

## Architecture

This project follows MVC with N-Tier Architecture.

* **MVC Layer:** Controllers, Views, UI, Routing
* **BLL Layer:** DTOs, Services, MapperConfig
* **DAL Layer:** Repositories, Entity Framework DbContext, Entity Classes
* **Database:** SQL Server

Basic flow:

```text
Browser Request
↓
Controller
↓
Service
↓
Repository
↓
DbContext
↓
SQL Server
↓
View
```

## Main Features

* Admin, Doctor, and Patient login
* Custom authentication and authorization using Session
* Role-based navbar
* Role-based page access control
* CRUD operations for departments, doctors, patients, schedules, appointments, payments, queues, and notifications
* Appointment search/filter by status
* Report dashboard
* Payment status update
* Queue status update
* User-wise payment filtering
* User-wise notification filtering
* Printable payment receipt
* TempData success alert messages

## User Roles

### Admin

Admin can manage all modules:

* Department
* Doctor
* Patient
* Doctor Schedule
* Appointment
* Payment
* Queue
* Notification
* Report

### Doctor

Doctor has limited access:

* Appointment
* Queue
* Patient Information
* Notification

### Patient

Patient has limited access:

* Create appointment request
* View own appointment
* View own payment
* View own queue
* View own notification
* Print payment receipt

## Database Tables

Main database tables:

* Roles
* Users
* Departments
* Doctors
* Patients
* DoctorSchedules
* Appointments
* Payments
* Queues
* Notifications

## Extra Features

### Appointment Search

Appointments can be searched by status such as Pending, Approved, or Completed.

### Report Dashboard

The report page shows summary information such as:

* Total Doctors
* Total Patients
* Total Appointments
* Pending Appointments
* Total Payments
* Paid Payments

### Payment Status Update

Admin can update payment status as Paid or Unpaid.

### Queue Status Update

Admin and Doctor can update queue status as:

* Waiting
* Active
* Completed

### User-wise Payment Filtering

Patients can only view their own payment records.

### User-wise Notification Filtering

Users can only view notifications assigned to their own UserId.

### Printable Receipt

Payment details page includes a print receipt option using browser print.

## Demo Login Information

### Admin

```text
Email: admin@gmail.com
Password: 1234
```

### Doctor

```text
Email: doctor1@gmail.com
Password: 1234
```

### Patient

```text
Email: patient1@gmail.com
Password: 1234
```

## How to Run the Project

1. Clone or download the repository.
2. Open the solution file in Visual Studio.
3. Update the connection string in `appsettings.json` if needed.
4. Restore NuGet packages.
5. Make sure SQL Server database is created and connected.
6. Run the project from Visual Studio.

## Connection String

Update the database connection string in:

```text
ClinicQueueSystem.MVC/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DbConn": "Server=YOUR_SERVER_NAME;Database=ClinicQueueDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

## Project Structure

```text
Clinic-Queue-System/
│
├── ClinicQueueSystem.BLL/
│   ├── DTOs/
│   ├── Services/
│   └── MapperConfig.cs
│
├── ClinicQueueSystem.DAL/
│   ├── EF/
│   └── Repository/
│
├── ClinicQueueSystem.MVC/
│   ├── Controllers/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   └── appsettings.json
│
└── ClinicQueueSystem.MVC.sln
```

## Project Status

Completed as an academic project for learning ASP.NET Core MVC, N-Tier Architecture, Entity Framework Core, SQL Server, CRUD operations, and role-based authentication/authorization.

## Author

Developed by Saifur Rahman.
