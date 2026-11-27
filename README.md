# Trade License System (TLS) – eThekwini Municipality

ASP.NET MVC (.NET Framework) system used by the municipality to manage trade licence applications. It covers client and business registration, inspections, licence conditions, manager and department review, renewals, and notifications.

> This is a sanitised portfolio copy. Connection strings, internal hostnames, real email addresses and internal documents have been removed or replaced with placeholders. It will not run without your own configuration.

## My role

I worked on this system as a developer in a team. All of my work went through the full pipeline (Dev, QA, Production) via reviewed pull requests. I demonstrated it to the client in sprint presentations, and the client responded very positively to each delivery.

## What I delivered

| Work item | Description |
|---|---|
| 7906 / 7907 | **Reassign outstanding applications** – Department Manager can track outstanding applications and reassign them (Fire and Health departments) |
| 7966 | **Review and approve conditions as Manager** |
| 7967 | **Review and approve conditions as Chief Inspector** – view, amend and add conditions (CRUD for both roles) |
| 8109 | **Responsive UI adjustment** – layouts work across phones, tablets, desktops and smart displays; collapsible sidebar with panel-style toggle, header logout, uniform dashboard tiles, applied consistently across all user roles |
| 8163 | **Login page bug** – Username and Password labels stayed visible when the browser autofilled |
| 8182 | **Search By Blocker** – search trims input, ignores case and fixes criteria validation, so searches no longer fail on leading or trailing spaces or letter case |

Most of these tasks came from outside the original change request. They were bugs and enhancements raised during testing and live use, and several were complex and recurring.

## Technical highlights

- Removed magic strings by moving them to named constants
- Role-based screens (Administrator, Clerk, Inspector, Chief Inspector, Department Manager, Licensing Manager)
- Reusable responsive CSS and JavaScript instead of one-off fixes
- Multi-stage review workflows with conditions
- Feature branches per task, pull requests into `develop`, peer review before merge

## Stack

ASP.NET MVC 5, C#, Entity Framework, SQL Server, Razor, jQuery, UIkit, Azure DevOps pipelines.

## Repository layout

- `C8.TradeLicense` – web application
- `C8.Windows.Service` / `C8.Console.Application` – notification services
- `C8.Exchange.Services` – integration services
- `Database Scripts` – schema scripts
