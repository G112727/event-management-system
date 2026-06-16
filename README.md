# Event Management System

 This project is a C# Windows Forms application. The system is designed to manage events, users, memberships, bookings, feedback, and admin approval through a desktop application connected to a MySQL database.

The main aim of this project was to build a complete working software system with a user interface, database connection, login system, and different user/admin features.

## Project Overview

The Event Management System allows users to register, log in, view events, book events, manage their profile, and submit feedback. It also includes admin features such as approving users and managing event-related information.

This project helped me understand how desktop applications are built using C# and how they can be connected to a MySQL database using XAMPP.

## Features

* User registration
* User login
* Password hashing
* Forgot password functionality
* Admin approval system
* Dashboard page
* Event listing and event details
* Event booking
* Membership management
* User profile page
* Feedback form
* Search functionality
* MySQL database connection
* Windows Forms user interface

## Technologies Used

* C#
* Windows Forms
* .NET Framework
* MySQL
* XAMPP
* Visual Studio
* Git and GitHub

## Project Structure

```text
event-management-system/
│
├── AdminForm.cs
├── BookingForm.cs
├── DashboardForm.cs
├── EventForm.cs
├── EventDetailsForm.cs
├── LoginForm.cs
├── ForgetpasswordForm.cs
├── ProfilePage.cs
├── SearchForm.cs
├── ShopForm.cs
├── membershipForm.cs
├── feedbackForm.cs
├── Program.cs
├── App.config
├── Software Engineering1.csproj
├── Software Engineering1.sln
├── packages.config
├── Resources/
├── Properties/
└── README.md
```

## How to Run the Project

1. Clone the repository.

```bash
git clone https://github.com/G112727/event-management-system.git
```

2. Open the project folder.

```bash
cd event-management-system
```

3. Open the solution file in Visual Studio.

```text
Software Engineering1.sln
```

4. Start XAMPP and turn on:

```text
Apache
MySQL
```

5. Open phpMyAdmin and create/import the project database if a SQL file is provided.

6. Check the database connection string inside the project and update it if needed.

7. Build and run the project in Visual Studio.

## Database Setup

This project uses MySQL through XAMPP. The database stores user details, login information, events, bookings, membership data, and feedback information.

Before running the project, make sure:

* XAMPP is installed
* MySQL is running
* The database has been created in phpMyAdmin
* The connection string in the C# project matches your local MySQL setup

## What I Learned

This project helped me improve my understanding of software engineering and desktop application development. I learned how to design forms, connect a C# application to a database, manage user login and registration, handle admin approval, and organise a multi-form application.

It also helped me practise writing cleaner code, managing project files, using GitHub, and building a software system that has both front-end and back-end functionality.

## Future Improvements

Some improvements I would like to add in the future include:

* Improving the user interface design
* Adding stronger validation for user input
* Adding role-based access control
* Improving database security
* Adding better error handling
* Creating a clearer database setup guide
* Adding screenshots of the application
* Adding more admin management features

## Author

Jeevan Jijo

Computer Science graduate interested in software development, artificial intelligence, cloud computing, cybersecurity, and building practical real-world projects.


