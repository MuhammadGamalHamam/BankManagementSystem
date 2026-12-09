# BankManagementSystem

[![CI](https://github.com/MuhammadGamalHamam/BankManagementSystem/actions/workflows/ci.yml/badge.svg)](https://github.com/MuhammadGamalHamam/BankManagementSystem/actions)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4)](https://dotnet.microsoft.com/download/dotnet/11.0)
[![C#](https://img.shields.io/badge/language-C%23-239120)](https://learn.microsoft.com/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/database-SQL%20Server-CC2927)](https://www.microsoft.com/sql-server)

A complete bank management system built as a .NET 11 console application in C#. It covers the full banking cycle: branches and staff, customers and accounts, deposits, withdrawals and transfers, cards and ATMs, loans and installments, term deposits, beneficiaries and standing orders, cheques and fees, customer documents and KYC reviews, interest and exchange rates, complaints and service requests, branch vaults, employee leaves and payrolls, audit logs, notifications and internal messages - plus mortgages, credit cards, investment funds, insurance, instant payments, e-wallets, cardless withdrawals, OTP codes, fraud rules, anti-money-laundering, support tickets, customer self-service, fine-grained permissions, maker-checker approvals, backups, and operation logs.

> **Contact:** for any details, inquiries, consultation, the standalone database script, or any other files related to this project, contact me at Muhammad.gamal.hamam@outlook.com.

## Highlights

- **19 menu sections** - from Dashboard to Security & Compliance, with logout
- **5 roles** - Admin, Manager, Teller, Auditor, and Customer (self-service menu)
- **115 database tables** - 1,208 columns, 140 foreign keys
- **61 indicators** on the dashboard, including today's transactions
- **Customers see only their own data** - staff sections are role-gated
- **Bilingual interface** - English and Arabic with a language toggle

## Features

- Monthly account statements, direct debits, wire transfers, mobile sessions, account freezes, fraud alerts, interest rate changes, branch targets, customer notes, document verifications, SMS logs, cheque books, and tax deductions
- Export of all tables to CSV, Excel, and PDF, plus account statement PDFs
- Daily interest accrual, hash-chained audit trail, sensitive data encryption, and a fraud rules engine
- Salary-backed loans, tiered term deposits, joint accounts, minor accounts, conditional scheduled payments, and loan insurance

## Architecture

| Area | Choice |
| --- | --- |
| Language and runtime | C# on .NET 11, console application |
| Data access | ADO.NET with Microsoft.Data.SqlClient (no ORM), repository and unit-of-work patterns |
| Domain | Rich Domain Model - business logic lives inside the entities |
| Services | 100 services behind 100 interfaces, composed with a dependency injection container |
| Value objects | Money and AccountNumber, with validation in constructors |
| Security | PBKDF2 password hashing (600,000 iterations, per-user salt) |
| Tests | xUnit test project with 123 tests |
| Code style | Clean Code, structured so SOLID principles and Clean Architecture can be added later |

## Project structure

- `Domain/` - entities, enums, value objects, exceptions, interfaces
- `Application/` - services, interfaces, demo runner
- `Infrastructure/` - SQL Server repositories, database initializer, dependency injection
- `Presentation/` - menus and report exporter
- `BankManagementSystem.Tests/` - xUnit tests
- `appsettings.example.json` - sample settings file

## Getting started

1. Open `BankManagementSystem.sln` in Visual Studio 2026, or run `dotnet build`.
2. Copy `appsettings.example.json` to `appsettings.json` and set your own SQL Server connection string.
3. The database creation script is not included in this repository. Run the application with `--demo` to explore it in in-memory demo mode without a database.
4. Run the application.

## Requirements

- .NET 11 SDK
- Microsoft SQL Server (for SQL Server mode; demo mode needs no database)
