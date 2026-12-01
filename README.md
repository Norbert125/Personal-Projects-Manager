# Personal Projects Manager

A simple, offline personal project tracker built with .NET MAUI for **Windows**.

Break each project into steps, break each step into todos, tick them off, and see how far along you
are. *A little progress, every day.*

![Projects, dark theme](screenshots/projects-dark.png)

More screenshots and the project write-up: [WRITEUP.md](WRITEUP.md).

## Quick start (one click)

**Option 1: no install needed**

1. Open the repository's **Releases** page and download `PersonalProjectsManager-win-x64.zip`.
2. Unzip it and double-click **`Start Personal Projects Manager.cmd`** (next to the `app` folder).

  If you unzip it into the cloned repository (so there is an `app` folder next to `Start.cmd`),
  you can also just double-click `Start.cmd`.

**Option 2: from source**

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), then run
   `dotnet workload install maui` once.
2. Clone the repository into a **short path** (e.g. `C:\src\ppm`; very long folder paths hit
   Windows' 260-character limit during the build) and double-click **`Start.cmd`** in its root folder. It builds the app the
   first time (about a minute) and then starts it.

## Features

- **Projects** with a name, description, status (Idea / Active / Paused / Done), priority, and an
  optional due date
- **Steps** inside each project, each with notes and an optional due date
- **Todos** inside each step, each with a description and an optional due date
- **Progress tracking**: completed todos roll up into a per-step count and a per-project progress
  bar
- **Due dates** shown as "Due in 3 days" / "Due TOMORROW" / "2 days overdue"; dates further away
  use the date format you pick in Settings
- **Reminders**: Windows notifications 1 week and 1 day before a due date, plus one when something
  becomes overdue (checked when the app starts or comes back to the front; each one is sent once)
- **Drag & drop** to reorder steps and todos, or move a todo to another step; the dragged item
  dims and the drop spot is highlighted
- **Overview tab**: overdue items, active projects, and stats at a glance
- **Settings tab**: theme (System / Light / Dark, switches instantly), default sort and filter,
  date format, reminders on/off
- **Your data**: export all projects to a JSON file in your Documents folder, import a backup to
  restore it, or start fresh
- **Safe deletes**: deleting a project needs a confirmation plus typing `Delete <project name>`;
  deleting all data needs typing `Delete all data`
- **Fully offline**: all data lives in a local SQLite database on your PC
- Own app icon and start screen, opens maximized, light and dark theme, English UI
- Inline form validation (errors under each field, Save disabled until the form is valid)

## Tech stack

- **Framework**
  - .NET 10 (LTS), .NET MAUI (Windows target only)
- **UI**
  - XAML with compiled bindings, MVVM
    ([CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm))
- **Storage**
  - SQLite via [sqlite-net-pcl](https://www.nuget.org/packages/sqlite-net-pcl); each project is
    stored as one row with its steps and todos as JSON
- **Notifications**
  - Windows App SDK app notifications
- **Platforms**
  - Windows 10 (1809) or newer, Windows 11

## Developing

### Requirements

- Visual Studio 2026 with the **.NET Multi-platform App UI development** workload
- .NET 10 SDK

### Run from Visual Studio

1. Open `Personal Projects Manager/Personal Projects Manager.slnx`.
2. Pick **Windows Machine** in the toolbar.
3. Press **F5**.

### Build the release zip

From the `Personal Projects Manager` folder:

```
dotnet publish -f net10.0-windows10.0.19041.0 -c Release -r win-x64 -p:WindowsPackageType=None -p:SelfContained=true -p:WindowsAppSDKSelfContained=true -o ../app
```

Then zip the `app` folder. `app/`, `publish/`, and `*.zip` are git-ignored; the zip goes on the
Releases page.

## Project structure

```
Start.cmd                  one-click start (uses app\ if present, otherwise builds from source)
Personal Projects Manager/
├── Models/                Project, Step, Todo, deadlines, progress and date helpers
├── Services/              IProjectRepository + Database (SQLite), settings, reminders,
│                          notifications
├── Platforms/Windows/     Windows-specific code (notifications)
├── ViewModels/            one per page, plus the step group used on the detail page
├── Views/                 XAML pages, including the start screen
└── Resources/             styles, colors, icon, start-screen logo, fonts
```

## Data

The database file `projects.db3` is created by the app on first launch, in its local app-data
folder. Nothing needs to be installed: SQLite is bundled with the app. Settings → Export backup
saves a JSON copy of all projects to your Documents folder (`projects-export-<date>.json`), Import
backup restores one, and Start fresh deletes all data.
