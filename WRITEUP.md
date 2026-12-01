# Personal Projects Manager: project write-up

*.NET project assignment · Windows desktop app built with .NET MAUI · 2026*

## 1. What it is and who it is for

Personal Projects Manager is an offline tracker for **personal side projects**: building a website,
reading a list of books, making a short film. It is for one person who has several such projects
going at once and keeps losing track of what the next small step is.

Each **project** is broken into **steps**, and each step into **todos**. Ticking todos off rolls up
into a step count ("3/4") and a project progress bar, so it is always visible how far along
something is. Due dates can be set on all three levels; the app shows them as "Due in 3 days" or
"2 days overdue" and sends a Windows notification a week before, a day before, and when something
becomes overdue.

## 2. Why this topic

Most task apps are either flat to-do lists or heavy team tools. A personal project sits in between:
it has structure (phases and tasks) but no team, no accounts, and no server. This made it a good fit
for the course: a real three-level data model, real domain logic (progress roll-up, due-date maths,
reminder stages), and a UI with several connected screens, while staying fully offline.

## 3. Features by course block

- **A: Architecture.** Folders and namespaces `Models`, `Services`, `ViewModels`, `Views`. MVVM with
  CommunityToolkit.Mvvm: every button is a command, code-behind only sets the binding context and
  loads data. Data access goes through the interface `IProjectRepository`, registered in the DI
  container together with every page and ViewModel. Everything that touches the database or the
  file system is `async`; save errors show a Retry / Cancel dialog (`RunSafeAsync`).
- **B: Data.** SQLite (sqlite-net-pcl) stores the data on the PC. Full CRUD for projects, steps, and
  todos, with validated forms. Deleting a project asks twice (confirm, then type
  `Delete <name>`). Seven LINQ queries feed the UI, among them a `GroupBy` of projects per status and
  the aggregates `Count`, `Sum`, and `Average` on the Overview page.
- **C: Domain and screens.** Related entities Project → Step → Todo. Seven screens: Projects,
  Project detail, three edit forms, Overview, Settings (plus a start screen), connected through
  Shell routes with query parameters. Inline validation under each field; Save stays disabled
  until the form is valid. Own logic: progress roll-up, due-date texts, reminder stages that never
  repeat, and keys that are never reused (P3, P3-S2, P3-S2-T5).
- **D: UI.** One design system (colours and styles in `Colors.xaml` / `Styles.xaml`) based on
  mockups made first. Light and dark theme switch instantly at runtime. Empty states, a loading
  spinner, and error dialogs. A single centred column that works in narrow and wide windows; the
  app opens maximized.
- **E: Settings.** Theme, default sort, default status filter, date format, and reminders on/off,
  saved with `Preferences` and applied on the next start.
- **F: Docs.** `README.md` (features, one-click start, build steps) and this write-up.
- **Optional block.** JSON export to the Documents folder (and import back), plus an own app icon
  and a start screen with the logo.

Beyond the requirements: drag & drop to reorder steps and todos or move a todo to another step
(the dragged item dims, the drop spot is highlighted), "Start fresh" to delete all data behind a
typed confirmation, and a one-click start (`Start.cmd`, or a ready-made zip on the Releases page).

## 4. Technology and why

- **.NET 10 + .NET MAUI (Windows target).** The course stack. MAUI gives XAML, data binding, Shell
  navigation, and DI out of the box. The app targets Windows only, so no effort goes into
  platforms that are never tested.
- **CommunityToolkit.Mvvm.** Source generators for observable properties and commands remove the
  `INotifyPropertyChanged` boilerplate and keep ViewModels short.
- **SQLite via sqlite-net-pcl.** A real database in a single file, no server, no install. Each
  project is one row; its steps and todos are stored as JSON columns. The app always loads and
  saves a whole project, so this keeps saving to one transaction and avoids join tables.
- **Windows App SDK notifications** for reminders, because MAUI has no built-in notification API on
  Windows.

## 5. Data model

| Table / type | Main fields |
| ------------ | ----------- |
| `Projects` (table) | `Key` (e.g. P3, primary key), `Name`, `Description`, `Status`, `Priority`, `DueDate`, `DueStage`, `CreatedAt`, `NextStepNumber`, `StepsJson`, `TodosJson` |
| `Counter` (table) | `Next`: the next project number; it never goes down, so keys are never reused |
| `Step` (JSON) | `Key` (P3-S2), `Name`, `Notes`, `Position`, `IsDone`, `Deadline`, `NextTodoNumber` |
| `Todo` (JSON) | `Key` (P3-S2-T5), `Title`, `Description`, `IsDone`, `CompletedAt`, `Position`, `Deadline` |
| `Deadline` (record) | `Date` (saved in UTC), `Stage` (None / WeekBefore / DayBefore / Overdue) |

Enums: `ProjectStatus` (Idea, Active, Paused, Done) and `Priority` (Low, Medium, High). A step with
no todos counts as one unit of progress, ticked by "Mark step done".

## 6. Screenshots

| Dark | Light |
| ---- | ----- |
| ![Projects, dark](screenshots/projects-dark.png) | ![Projects, light](screenshots/projects-light.png) |
| ![Project detail, dark](screenshots/detail-dark.png) | ![Project detail, light](screenshots/detail-light.png) |
| ![Overview, dark](screenshots/overview-dark.png) | ![Settings, light](screenshots/settings-light.png) |

## 7. Known limits

- **Windows only.** Android was planned at first and dropped to keep the scope testable; the code
  has no Android-specific parts left.
- **Reminders only while the app runs.** They are checked when the app starts or comes back to the
  front, not by a background service.
- **No sync or accounts.** Data lives on one PC; export / import is the backup path.
- **Drag & drop shows the system's drag picture.** The dragged item dims and the target is
  highlighted, but no custom moving copy follows the pointer (Windows only allows that from
  code-behind).
- **The Shell tabs** sit at the left edge of the window instead of inside the centred column,
  because Windows draws them itself.
