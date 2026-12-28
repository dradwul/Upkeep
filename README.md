# Upkeep

A Swedish-first personal maintenance and asset logbook built as a Blazor WebAssembly PWA with the [Stil](https://github.com/dradwul/Stil) component library.

## Project structure

```text
Upkeep/
  Components/   Task rows, the small calendar, and inline icons
  Models/       Category, asset types/details, SubCategory, LogEntry, LogInstruction, and recurrence models
  Pages/        Dashboard and routed pages
  Services/     ILogService and browser local-storage implementation
  Layout/       Shared application layout
  wwwroot/      App shell, theme styles, icons, and PWA assets
```

The dashboard seeds Swedish car, home, and family examples on first launch. A top-level category represents a kind of asset (for example **Bilar**); each asset under it (for example **Volvo V70**) holds that asset's maintenance events and open tasks. A category can also hold tasks of its own, without an asset, such as **Boka tandläkare** under **Familjen** or bookings under **Resor**; these are stored in a part of the category marked `IsGeneral`. When adding an asset, its name and type (car, home, bicycle, equipment, or other) are required. Optional information fields are selected from a type-specific list, such as a car's registration number, model year, and mileage. Category templates create an empty category so you can add only the assets you own. Entries can include a checklist, and the app shows how many steps are complete. Existing user data is not reorganized automatically. To reorganize it, add the desired asset, edit an entry, and select its new asset; all entries in the same recurrence series move together. Only entries explicitly marked as sample data are reorganized by the sample-data migration. Categories retain separate, optional information that applies to the whole category. Main categories can be renamed, have their icon changed, or be deleted after confirmation; deleting a category also deletes its details, assets, and events. Events, assets, and category details can be edited or deleted. Data is stored in browser local storage; use **Exportera CSV** for a semicolon-delimited spreadsheet with Swedish column names, maintenance details, and category details, or use **Exportera backup** to download a JSON copy and **Återställ backup** to validate and restore one. Older JSON backups remain supported. Restoring replaces the current data after confirmation.

Entries can be recorded as completed maintenance or explicitly marked as open tasks. Tasks may have no due date; they stay visible as not done until completed. A scheduled task remains overdue until someone completes it. Completing a recurring task records its completion date and creates the next open occurrence without discarding the previous one. New JSON backups use format version 5, which adds cables and pipes in the ground with their photos; restoring a backup without debts keeps the current ones, and version 1 to 4 backups are still supported and migrated on restore.

The form for a task or an event starts with **Ska göras** or **Är gjort**, what it is, where it belongs, and when. Notes, cost, steps, photos, and similar are folded under **Fler detaljer** (`Components/EntryForm.razor`). Tasks can have a date and a repeat interval in days, months, or years, and both tasks and events can have a step-by-step checklist and up to three photo attachments. Repeat intervals use whole days/months; year intervals can be set in quarter-year steps when they resolve to a whole number of months, so 1.5 years corresponds to 18 months for scheduling. Older month-based entries and local data are migrated automatically. Photos are resized in the browser, stored with the entry, and included in JSON backups; photo data is capped at 2 MB in total to preserve local storage space. The overview groups open tasks into overdue, the next 30 days, without a date, and further ahead, next to a small month that marks the days with something to do. Add a task directly from the overview by writing what to do and picking a category or asset and, if you want, a date. On a phone, those two fields appear once something is written, and the search is opened with a button, so that the tasks come first. Tick a task to mark it as done today; a message shows the next date of a recurring task and lets you undo. Open a task to see its notes and steps, edit it, or use **Registrera utfört** to give another day, change the next date of a recurring task, and record cost, mileage, and photos. A category page starts with **Att göra**, followed by its information, its assets under **Tillgångar**, and **Historik** with what is done. Open a row to see its details, change it, or delete it. The menu (**…**) beside the category and each asset holds everything else, such as adding an asset, an event, or a line in the ground. The history shows the latest ten until **Visa alla** is chosen. It can be filtered, under **Filtrera och sortera**, by asset, date range, photos, and instructions, and sorted by date or attachment type.

**Verktyg** > **Färdigt underhållsschema** adds ready-made recurring tasks for a home or a car, with suggested intervals and first dates that can be changed before they are added. Tasks the asset already has are left out. The schedules are in `Models/StarterSchedule.cs`. The overview offers this until it is dismissed or there is a recurring task.

The page `/plus` describes Upkeep Plus, a paid version that is not built yet, and can take advance orders through a Stripe payment link. All its details are in `Models/PlusOffer.cs`. While any required field is empty the sale is closed and the app does not mention it, and it closes by itself on the delivery date. When a counter address is set, only that page counts visits and clicks on the buy button, with GoatCounter and without cookies. GitHub Pages may not be used to run an online business, so host the app elsewhere before opening the sale.

**Skulder** on the overview keeps track of money both ways: what you owe someone, and what someone owes you. A debt has a person, an amount, a priority, and an optional reminder date. From that date it is listed at the top of the overview under **Dags att reglera** until it is paid. Ticking a debt asks for confirmation before it is marked as paid. Debts are stored in the browser under `upkeep-debts`, are part of the JSON backup, and their reminders are part of the calendar file. Upkeep has no server, so it cannot send notifications while it is closed; import the calendar file for that.

**Ny ledning i marken**, in the menu of an asset of the type **Bostad**, records where a cable or pipe is buried, so that it can be found before digging. The route is drawn on photos: tap to add a point or drag along the pipe, and choose whether each stretch is under or above ground. A line also has facts such as its type, depth, and length. For an exact place it can have points measured from two fixed points, A and B, for example two corners of the house. `Models/LineGeometry.cs` works out the place of each point from its two distances, and the app draws the line to scale and says when the measurements do not fit together or give an uncertain place. Each point can have a depth and a note. Up to eight photos per line can also be marked up with arrows and text using Stil's `StilImageAnnotator`. The route is saved among those marks (`Components/LineRoute.cs`). The marks are kept separate from the photo and can be changed later. These photos are scaled down to 1,600 pixels and stored in the browser's IndexedDB, up to 40 MB in total, since local storage is too small for them; they are part of the JSON backup. Keep the original photos elsewhere too.

Use **Verktyg** > **Ladda ner kalenderfil** to export scheduled follow-ups as a timestamped `.ics` file, including daily, monthly, or yearly recurrence rules and a calendar alarm. Import the file into your phone's calendar app to receive its notifications. This is a one-time export, not a live calendar sync: export and import the file again when you change schedules. Reminder delivery depends on the calendar app's import and notification settings. Backup, CSV, restore, and sample-data actions are also grouped under **Verktyg**.

When a newer published PWA version is ready, the app displays a small **Ladda om** prompt. Selecting it activates the waiting service worker and reloads Upkeep. There is no permanent version number on the dashboard; the prompt appears only when an update is available. See [CHANGELOG.md](CHANGELOG.md) for release history.

See [ROADMAP.md](ROADMAP.md) for planned task workflow, recurrence, interface, and
family-sharing work. Push notifications remain a later phase because reliable
delivery requires a backend; the current static app and local browser storage
cannot notify while the app is closed.

The dashboard search finds categories by name, by their lines in the ground, or by their profile detail labels and values, including categories without log entries. It also searches log entry titles, notes, brands, models, specifications, and category or subcategory names. Selecting a result opens its category. A category has its own address, so the back button returns to the overview.

When costs have been recorded, the dashboard shows the costs of a year by category and the totals of the latest years, drawn with `Stil.Charts`. It starts at the current year. The year selector includes years with recorded costs and the current year.

See [CHANGELOG.md](CHANGELOG.md) for feature history and release notes.

Run locally with `dotnet run --project Upkeep/Upkeep.csproj`.

## GitHub Pages

The repository is `dradwul/Upkeep`; its Pages URL is `https://dradwul.github.io/Upkeep/`. Select **GitHub Actions** as the Pages build and deployment source in Settings > Pages. The `Deploy to GitHub Pages` workflow publishes the app whenever changes are pushed to `main` (or when started manually), and sets the correct base path for both project sites and `dradwul.github.io`.
