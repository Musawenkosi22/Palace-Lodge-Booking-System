# Palace Lodge Booking System

A desktop booking management system built for **Palace Lodge**, a guest house located on Varsity Drive, Westville, Durban. Developed as a group project (team of 6) for the ISTN3AS module.

## Overview

This Windows Forms (C#) application streamlines the lodge's day-to-day operations — from room bookings to staff and cleaning management — replacing manual, paper-based processes with a centralized digital system.

## Features

- **Room Booking & Search** — Search room availability and manage new/existing bookings
- **Room Management** — Add, update, and view room details, pricing, and capacity
- **Staff Management** — Add and update staff records
- **User Login & Sessions** — Secure staff login with session handling
- **Password Reset via Email** — Automated password reset codes sent via SendGrid
- **Cleaning Schedule** — Track and manage room cleaning schedules
- **Daily Reports** — Generate daily operational reports

## Tech Stack

- **Language:** C#
- **Framework:** .NET (Windows Forms)
- **Database:** SQL Server
- **Email Service:** SendGrid API

## Getting Started

1. Clone the repository
2. Open the solution file (`.sln`) in Visual Studio
3. Update the database connection string in `App.config` to point to your local SQL Server instance
4. Set the `SENDGRID_API_KEY` environment variable with a valid SendGrid API key (required for password reset emails)
5. Build and run the project

## Team

Developed by a team of 6 as part of the ISTN3AS module.

## Notes

This project was built for academic purposes as part of a group coursework assignment.
