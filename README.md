Palace Lodge Booking System

A desktop booking management system built for Palace Lodge, a guest house located on Varsity Drive, Westville, Durban. Developed as a group project (team of 6) for the ISTN3AS module.

Overview

This Windows Forms (C#) application streamlines the lodge's day-to-day operations — from room bookings to staff and cleaning management — replacing manual, paper-based processes with a centralized digital system.

Screenshots

Show Image Show Image

Features
Room Booking & Search — Search room availability and manage new/existing bookings
Room Management — Add, update, and view room details, pricing, and capacity
Staff Management — Add and update staff records
User Login & Sessions — Secure staff login with session handling
Password Reset via Email — Automated password reset codes sent via SendGrid
Cleaning Schedule — Track and manage room cleaning schedules
Daily Reports — Generate daily operational reports
Tech Stack
Language: C#
Framework: .NET (Windows Forms)
Database: SQL Server
Email Service: SendGrid API
Getting Started
Prerequisites
Visual Studio 2022 (or later)
SQL Server (LocalDB or full instance)
A valid SendGrid API key (for password reset emails)
Setup
Clone the repository
bash
   git clone https://github.com/<your-username>/Palace-Lodge-Booking-System.git
Open the solution file (.sln) in Visual Studio
Update the database connection string in App.config to point to your local SQL Server instance
Set the SENDGRID_API_KEY environment variable with a valid SendGrid API key
bash
   setx SENDGRID_API_KEY "your-api-key-here"
Build and run the project (F5 in Visual Studio)
Project Structure
/Forms          - Windows Forms UI screens
/Models         - Data models
/Database       - SQL scripts / database access layer
/Reports        - Report generation logic
/Images         - Screenshots used in this README
Team

Developed by a team of 6 as part of the ISTN3AS module.

Notes

This project was built for academic purposes as part of a group coursework assignment.

License

<add a license here, e.g. MIT, or remove this section if not applicable>
