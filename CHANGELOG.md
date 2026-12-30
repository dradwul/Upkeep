# Changelog

Notable changes to Upkeep are recorded here. Unreleased changes are grouped for the next versioned release.

## [Unreleased]

### Changed

- Ask for mileage only for cars, and no longer for a house or a heat pump. A mileage that is already saved is kept.
- Open the task or event itself when it is chosen in the search, instead of only its category. Tasks come first in the results, with the date they are to be done instead of the date they were added.
- Make the category page calmer: what remains to be done comes first and can be ticked off there, what is done has a history of its own, and most buttons are gathered in one menu for the category and one for each asset.
- Show the tasks higher up on phones: adding a task takes one row until something is written, the search opens with a button, and the offer of ready-made schedules comes after the tasks.
- Simplify the form for tasks and events: what, where, and when come first, common dates and intervals are one tap, and the rest is folded.
- Use a short form of its own when a task is done, with the day it was done and a suggested next date that can be changed.
- Build the overview with the Stil component library: open tasks grouped by when they are due, with categories, a small calendar, and costs beside them.
- Show a category on its own page with its own address, so the back button works.
- Show costs as charts, by category and per year, and start at the current year instead of the latest year with a cost.
- Keep the event filters folded until they are needed.
- Write repeat intervals as "Varje månad" or "Var 6:e månad".
- Always use Swedish for month and day names, whatever the language of the browser.

### Fixed

- Refuse to restore a JSON file that is not a backup. It was read as an empty backup and replaced everything.
- Wrap long links and words in a task or an event, so that they no longer make the page wider than a phone.
- Close the tools menu when tapping outside it and after choosing an action.
- Set the GitHub Pages base path before publishing, so `index.html` matches its hash in the service worker manifest and the offline cache and update prompt can install. The workflow now stops if they differ.
- Draw icons inline instead of loading Lucide from a CDN, so they work offline and the theme button switches between moon and sun.
- Serve the font from the app as a 23 kB Latin file instead of loading 5.5 MB from a CDN, so it works offline.

### Removed

- Remove unused project-template files: the Counter and Weather pages, the navigation menu, sample weather data, and Bootstrap.

### Added

- Repeat a task every week or every other week, and on a weekday, for example every Tuesday or every four months on a Sunday. Backups use format version 6; older backups can still be restored.
- Remind about a backup on the overview when something has changed and the latest one is more than 30 days old, show the date of the latest backup under **Verktyg**, and ask the browser to keep the data.
- Record cables and pipes in the ground around a home: draw the route on photos, under or above ground, and add depth, length, and, for an exact place, points measured from two fixed points with a map drawn to scale. Backups use format version 5; older backups can still be restored.
- Add ready-made maintenance schedules for a home or a car, with dates and intervals to adjust.
- Add a page for Upkeep Plus with advance orders. It stays closed until the details of the sale are filled in.
- Keep track of debts, both what you owe and what others owe you, with priority, a reminder on the overview and in the calendar file, and a question before a debt is marked as paid.
- Plan tasks without an asset, directly in a category, for example family, health, or travel. Backups use format version 4; older backups can still be restored.
- Suggest the categories Familjen, Hälsa, and Resor, with their own icons.
- Add a task directly from the overview, with an asset and an optional date.
- Tick a task on the overview to mark it as done today, with undo.
- Add required asset names and types with optional, type-specific information fields for cars, homes, bicycles, equipment, and other assets.
- Add a discreet PWA update prompt that lets users activate a waiting service worker and reload when convenient.
- Model categories as asset types and their subcategories as individual assets; move entries (including complete recurrence series) between assets and show checklist progress.
- Replace legacy sample-only car and home organization with a vehicle/home asset and example maintenance tasks, while leaving user-created data in place.
- Add open tasks with optional due dates, explicit overdue/completed states, preserved recurring occurrences, and versioned backup migration.
- Update .NET 10 WebAssembly dependencies to 10.0.16 to address CVE-2026-136568.
- Support editable day, month, and year recurrence intervals with legacy-data migration; export matching calendar recurrence rules and alarms in timestamped `.ics` files.
- Group backup, CSV, restore, calendar, and sample-data actions under an icon-labeled tools menu.
- Add date, subcategory, photo, and instruction filters plus event sorting.
- Add editable, completable maintenance checklists and carry recurring follow-ups forward when marking a task complete.
- Add resized photo attachments to log entries, saved locally and included in JSON backups.
- Search category names and profile details, including categories without log entries.
- Edit main category names and icons; delete categories and their nested data after confirmation.
- Add optional, user-defined details to categories and include them in JSON backups and CSV exports.
- Summarize recorded maintenance costs by category and selectable year.
- Export the maintenance logbook as a UTF-8, semicolon-delimited CSV spreadsheet with Swedish column names and formula-like text escaped.
- Search log entries by title, notes, brand, model, specifications, category, or subcategory, and open a result's category.
- Register completed maintenance directly from a reminder. Completing an occurrence records its completion date and keeps its original due date; recurring tasks create a new open occurrence.
- Optional follow-up dates with a dashboard list for overdue items and items due within 30 days.
- JSON backup export and validated restore, plus editing and deletion for log entries and subcategories.
