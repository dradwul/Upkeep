# Upkeep

A Swedish-first personal maintenance and asset logbook built as a Blazor WebAssembly PWA.

## Project structure

```text
Upkeep/
  Models/       Category, CategoryDetail, SubCategory, and LogEntry domain models
  Pages/        Dashboard and routed pages
  Services/     ILogService and browser local-storage implementation
  Layout/       Shared application layout
  wwwroot/      App shell, theme styles, icons, and PWA assets
```

The dashboard seeds Swedish car and home examples on first launch. Category templates create common subcategories (such as oil changes, service, and grouped home surfaces), and each subcategory can store dated maintenance events. Each category can also have optional, user-defined label/value details such as a model or construction year; only details you add are shown. Main categories can be renamed, have their icon changed, or be deleted after confirmation; deleting a category also deletes its details, subcategories, and events. Events, subcategories, and category details can be edited or deleted. Data is stored in browser local storage; use **Exportera CSV** for a semicolon-delimited spreadsheet with Swedish column names, maintenance details, and category details, or use **Exportera backup** to download a JSON copy and **Återställ backup** to validate and restore one. Older JSON backups remain supported. Restoring replaces the current data after confirmation.

Log entries can optionally include a follow-up date and up to three photo attachments. Photos are resized in the browser, stored with the entry, and included in JSON backups; photo data is capped at 2 MB in total to preserve local storage space. Overdue items and items due within 30 days appear in the dashboard's **Att följa upp** list. From a reminder, you can open its category or register the maintenance as completed; saving the new log entry clears the old reminder while preserving its history. These reminders are shown when the app is open and do not send push notifications.

The dashboard search finds categories by name or by their profile detail labels and values, including categories without log entries. It also searches log entry titles, notes, brands, models, specifications, and category or subcategory names. Selecting a result opens its category.

When costs have been recorded, the dashboard shows annual totals by category. The year selector includes years with recorded costs and the current year.

See [CHANGELOG.md](CHANGELOG.md) for feature history and release notes.

Run locally with `dotnet run --project Upkeep/Upkeep.csproj`.

## GitHub Pages

The repository is `dradwul/Upkeep`; its Pages URL is `https://dradwul.github.io/Upkeep/`. Select **GitHub Actions** as the Pages build and deployment source in Settings > Pages. The `Deploy to GitHub Pages` workflow publishes the app whenever changes are pushed to `main` (or when started manually), and sets the correct base path for both project sites and `dradwul.github.io`.
