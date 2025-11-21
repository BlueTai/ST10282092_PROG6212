Contract Monthly Claim System (CMCS)

A web-based automated claim submission and approval system for Independent Contractor (IC) Lecturers.

📺 Project Demo Video

Click Here to Watch the Project Demo
https://youtu.be/mqW9s_9NIis
📖 Overview

The Contract Monthly Claim System (CMCS) is an ASP.NET Core MVC web application designed to streamline the process of submitting, verifying, and approving monthly claims for lecturers.

Part 3 introduces significant enhancements, including an HR "Super User" role, process automation, session-based security, and automated reporting. The system removes manual calculation errors and prevents unauthorized access through a centralized user management workflow.

🚀 New Features in Part 3 (Automation & Security)

Based on the project requirements and lecturer feedback, the following features have been implemented in the final release:

1. HR Administration ("Super User")

Centralized Onboarding: Public registration has been removed. Only the HR Admin can create new users.

User Management: HR can update user details, specifically the Hourly Rate and Password.

Payroll Reporting: HR can generate and download an automated Payroll Report (Text File) summarizing all approved claims using LINQ.

2. Automation & Validation

Auto-Pull Rates: When a lecturer submits a claim, their specific Hourly Rate is pulled automatically from the database. It is Read-Only to prevent fraud.

Real-Time Calculation: As hours are typed, the total claim amount (Hours * Rate) is calculated instantly using JavaScript.

Smart Validation: The system enforces a strict cap. If a lecturer tries to submit more than 180 hours, the system blocks the submission with a validation error.

3. Security & Workflow

Session Management: Implemented HttpContext.Session to track logged-in users securely.

Role-Based Access Control (RBAC): Middleware ensures that Lecturers cannot access the HR Dashboard, and Coordinators cannot access Manager views.

In-Memory Database: Uses Entity Framework Core with an In-Memory database for demonstration purposes.

🔄 Updates from Part 2 to Part 3 (Feedback Implementation)

Feedback / Requirement

Action Taken

"UI is basic."

Implemented a clean, responsive layout using Tailwind CSS/Bootstrap. Added distinct dashboards for every role.

"Lack of automation."

Added client-side auto-calculation for claim totals and backend automation for claim status transitions.

"Security concerns."

Removed the user switcher dropdown. Implemented a real Login/Logout system with Sessions.

"Manual inputs prone to error."

The "Hourly Rate" is now read-only and managed by HR. Lecturers cannot edit it.

🛠️ Technology Stack

Framework: ASP.NET Core MVC (.NET 8/9)

Language: C#

Database: Entity Framework Core (In-Memory)

Front-End: HTML5, CSS3 (Tailwind/Bootstrap), JavaScript

Validation: Data Annotations & Client-side jQuery Validation

⚙️ Getting Started

Prerequisites

.NET SDK (8.0 or later)

IDE: JetBrains Rider, Visual Studio 2022, or VS Code.

Installation & Run

Clone the repository:

git clone [https://github.com/YourUsername/ST10282092_PROG6212_POE.git](https://github.com/YourUsername/ST10282092_PROG6212_POE.git)


Navigate to the project folder:

cd ST10282092_PROG6212_POE


Build the project:

dotnet build


Run the application:

dotnet run


🔑 Default Login Credentials (Seed Data)

When the application starts, the database is seeded with these default accounts for testing:

Role

Email

Password

HR Admin

hr@app.com

admin

Lecturer

alex@app.com

123

(Note: You can create more users (Coordinators/Managers) by logging in as HR).

📖 Usage Guide

1. HR Admin Flow

Log in as hr@app.com.

Use the Dashboard to add a new Lecturer or Manager.

Click Generate Report to download a summary of approved claims.

2. Lecturer Flow

Log in as a Lecturer.

Navigate to Submit Claim.

Type in your hours (observe the auto-calculation).

Attach a supporting document (.pdf, .docx, .xlsx).

Submit and track status in the Claim History table.

3. Admin Flow (Coordinator & Manager)

Coordinator: Logs in, views "Pending Verification" claims, downloads the document, and clicks Verify.

Manager: Logs in, views "Verified" claims, and clicks Approve.

👤 Author

Name: Taahir Basson Student Number: St10282092 Module: PROG6212
