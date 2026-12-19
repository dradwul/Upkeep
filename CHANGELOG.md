# Changelog

Notable changes to Upkeep are recorded here. Unreleased changes are grouped for the next versioned release.

## [Unreleased]

### Added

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
- Register completed maintenance directly from a reminder. Saving creates a new log entry and clears the old follow-up date; cancelling leaves the reminder unchanged.
- Optional follow-up dates with a dashboard list for overdue items and items due within 30 days.
- JSON backup export and validated restore, plus editing and deletion for log entries and subcategories.
