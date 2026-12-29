# Upkeep roadmap

This roadmap is based on the current local-first Blazor PWA and the family's
maintenance workflow. The phases are ordered by dependency; implementation
should be split into small, independently verifiable commits.

## Next updates

Suggested order, updated 2026-12-29. Each one is a branch of its own that can be
published by itself. The phases below hold the background.

### First: try the app on a phone

The form, the overview, the category page, and the search were rebuilt in
December 2026 and have only been tested in a desktop browser. Fix what turns up
here before building anything new.

- [ ] The prompt **Ladda om** appears after a release, and gives the new version.
- [ ] Add a task on the overview, tick it, and undo.
- [ ] Complete a recurring task with **Registrera utfört**, and add a photo.
- [ ] Draw a line in the ground on a photo with a finger, with a photo taken by
  the camera.

### 1. Remind about backups

Everything is stored in one browser on one device, so this is the largest risk.

- [x] Remember when the last backup was exported, and show it under **Verktyg**.
- [x] Show a reminder on the overview when there are changes and the last backup
  is more than 30 days old, with a button that exports one. Allow it to be
  postponed.
- [x] Ask the browser to keep the data from the first saved task.
- [x] Refuse a file that is not a backup, instead of restoring it as an empty one.

### 2. Repeat on a weekday

- [x] Build Phase 3, for example every Tuesday, or every four months on a Sunday.
- [x] Add every week and every other week to the choices under **Upprepas**.

### 3. Show only the fields that matter

- [ ] Show mileage for cars only, and keep values that are already saved. Today
  the form asks for it on every asset, also a house.
- [ ] Decide which types need brand, model, and specifications.

### 4. Better photos on tasks and events

- [ ] Move them to the same storage as the photos of lines (see Phase 2c). This
  changes the backup format, so test older backups.
- [ ] Open a photo larger inside the app. It is now a `data:` link in a new tab,
  which browsers may block; check this first.

### 5. The same dialogs everywhere

- [ ] Use Stil's dialog for the category, information, and asset forms, as for
  tasks and debts.
- [ ] Replace the browser's own question before something is deleted, and
  consider undo for a deleted task or event.
- [ ] In Stil: ignore a close event that arrives after the dialog has been opened
  again. It can leave an empty dialog that blocks the page. This has only been
  seen in a browser that did not redraw the page.

### 6. Automated tests

There is no test project yet; everything is tested by hand.

- [ ] Test the dates of recurring tasks, and the restore of every backup version.
  This needs new packages, so decide on them first.

Larger steps that need a decision, not only time: an own domain and hosting,
sharing within the family (Phase 7), and push notifications.

## Phase 1: Make tasks and completion history clear

Address requests 1 and 3.

- [x] Distinguish an open task from a completed maintenance log entry.
- [x] Allow an open task to have no due date. It remains visible as not done until
  someone completes it.
- [x] Make due dates optional through an explicit control in the task form.
- [x] Track completion for each scheduled occurrence of a recurring task. If an
  occurrence becomes overdue and has not been completed, keep it visibly
  overdue; do not silently advance or mark it complete.
- [x] Keep a history of completed occurrences, including their completion dates.
- [x] Preserve existing data and JSON backups through a versioned migration.

**Acceptance checklist:**

- [x] Dated, undated, overdue, completed, and recurring tasks have distinct,
  understandable states.
- [x] Completing one recurrence does not erase an unfinished occurrence or
  lose its history.

## Phase 2: Match categories to assets and maintenance work

Address request 2.

- [x] Support the intended structure: an asset category such as **Bilar**, an
  individual asset such as **Volvo V70**, then maintenance tasks such as
  **Byta bromsskivor**, with checklist steps such as **Köp bromsskivor** and
  **Byt bromsskivor**.
- [x] Review the current seeded examples and replace misleading category/subcategory
  examples with a realistic asset-based example.
- [x] Make it clear which checklist items are complete and which steps remain.
- [x] Preserve existing category data and offer a safe migration or a documented
  manual reorganization rather than silently moving user data.

**Acceptance:** [x] A family member can find a task by asset, see its steps,
and mark individual steps complete without confusing the task with its history.

## Phase 2b: Plan more than maintenance

- [x] Let a category hold tasks of its own, without an asset, such as a dentist
  appointment or a trip.
- [x] Leave out brand, model, specifications, and mileage for those tasks.
- [x] Keep existing data and older backups working.
- [x] Keep track of debts both ways, with priority, reminder, and a confirmation
  when they are paid back.

## Phase 2c: Know what is in the ground

- [x] Record a cable or pipe with points measured from two fixed points, depth,
  and notes, and draw it to scale.
- [x] Draw the route on photos, under and above ground, and store photos where there is room for them.
- [x] Include lines and their photos in the backup.
- [ ] Move the photos of log entries to the same storage, so that they can be
  larger than 2 MB in total.
- [ ] Consider showing several lines of a home on one map.

## Phase 3: Make recurrence dates practical

Address request 4.

- [x] Allow a recurrence to target a weekday, for example every four months on a
  Sunday.
- [x] Use the first selected weekday on or after the calculated date. The next date
  is counted from the calculated date and not from the weekday, since the dates
  would otherwise slip and in the end skip a month.
- [x] Show the calculated next occurrence in the form before saving.
- [x] Apply the same rule to the dashboard and calendar export.
- [ ] A monthly task without a weekday on the 29th to the 31st: the app uses the last
  day of a short month, while the rule in the calendar file skips that month.

**Acceptance:** [ ] Date calculations behave consistently across month
lengths, leap years, overdue tasks, and calendar exports.

## Phase 4: Make the event list compact and easier to scan

Address requests 5, 6, and 7.

- [x] Put event filters in a compact disclosure/popover that can be opened and
  closed, including on mobile; show when filters are active and provide a clear
  reset action.
- [x] List open tasks by the date they are due, before and apart from the history.
  The filters and the order apply to the history only, so a filter by due date
  is no longer needed.
- [ ] Allow categories and subcategories to collapse and expand, remembering the
  user's choices where practical.
- [ ] Add an adjustable “upcoming soon” indicator threshold, such as one week.
  Keep the threshold separate from overdue status and make its scope clear
  (recommended: a single user preference initially).

**Acceptance:** [x] Filters do not consume permanent screen space, work on
touch screens, and do not hide overdue or undated open tasks unexpectedly.

## Phase 5: Keep entry forms relevant and improve validation

Address requests 8 and 10.

- [x] Group optional fields and keep the common task form focused.
- [x] Give each asset an explicit type and allow optional type-specific details;
  require only the asset name and type.
- [ ] Treat mileage as vehicle-specific. Do not infer this from an icon alone:
  icons are presentation, not reliable data types. Add an explicit asset type
  or configurable fields if automatic field selection is needed.
- [ ] Keep brand/model available where useful for equipment, such as a heat pump.
- [x] Change examples to concise Swedish placeholders such as “Ex. byta olja”.
- [ ] Improve inline validation, labels, keyboard behavior, and error messages.

**Acceptance:** [ ] Irrelevant fields are hidden or optional without losing
saved values, and validation tells the user how to fix an input.

## Phase 6: Fix small interaction issues

Address request 11.

- [x] Close the tools disclosure when tapping outside it and after choosing an
  action, including on mobile.
- [ ] Verify keyboard dismissal, focus handling, and screen-reader state for the
  disclosure.

**Acceptance:** [ ] The menu never stays open after an outside tap or completed
action, and remains keyboard accessible.

## Phase 7: Plan shared family data before adding people or assignments

Address requests 9 and 12.

- [ ] Do not add assignable family members as plain text names. Shared assignments
  need authenticated identities, household membership, access control, and a
  clear way to handle removed members.
- [ ] Keep browser local storage as the offline/local mode until a shared backend
  is selected. Local storage on one phone is not a shared database.
- [ ] Define sign-in, household invitations, authorization, backups, photo storage,
  offline edits, and conflict resolution before building synchronization.
- [ ] Keep a backend abstraction so storage can change without rewriting the UI.

### Hosting options to evaluate

| Option | Fit | Trade-offs |
| --- | --- | --- |
| ASP.NET Core API + SQLite on an existing host | Best if the host offers persistent application storage and the family wants a conventional .NET backend. SQLite is a file-backed SQL database and can be inspected with SQLite tools. | Confirm the hosting plan permits a continuously available API, persistent writable files, backups, and authentication. SQLite is not opened directly by SSMS. |
| ASP.NET Core API + SQL Server | Best if SSMS is a requirement and the current hosting plan includes SQL Server. | Check database/app quotas, connection limits, backups, and whether the free plan actually includes the required features before choosing it. |
| Supabase (hosted PostgreSQL) | Managed database and authentication can reduce backend work; SQL can be managed in its dashboard. | It is PostgreSQL, not SQLite or SQL Server/SSMS. Free-plan limits and terms can change. |
| Cloudflare Workers + D1 | Serverless API with a SQLite-compatible SQL model and a free tier to evaluate. | D1 is a hosted service, not a local SQLite database file; a secure API and authentication are still required. |

Do not use a public JSON file, GitHub repository, or browser storage as the
family's shared database. They do not provide safe concurrent writes,
per-household access control, or conflict handling. Never put database
credentials in the Blazor WebAssembly client. Verify current plan limits,
persistence, backups, and data-region requirements at implementation time.

The MonsterASP plans have been checked, see "Later: Move to an own domain and
hosting". Keep authentication and authorization on the server.

## Later: Move to an own domain and hosting

Upkeep stays on GitHub Pages for now. Move before anything is sold, since GitHub
Pages may not be used to run an online business, or when a backend is needed.

Prices per year without VAT, checked 2026-12-23:

| Option | Web and API | SQL Server database | `.se` domain at Hostup | Total |
| --- | --- | --- | --- | --- |
| MonsterASP Premium Single | EUR 23.40 the first year, then EUR 30 | Included, 2 of 2 GB each | SEK 99 the first year, then SEK 169 | About SEK 510 |
| Azure (B1 Linux and SQL Basic) | About SEK 1,610 | About SEK 600, 2 GB | The same | About SEK 2,400 |

**Current choice:** MonsterASP Premium Single with the domain at Hostup. Both
options run SQL Server and work with SSMS, so moving to Azure later is possible.
The free MonsterASP plan does not allow commercial use, production personal data,
or an own domain.

- [ ] Decide the name before buying the domain; UpKeep is already the name of a
  maintenance system for companies.
- [ ] Buy the domain and check the prices again.
- [ ] Publish the static app first, with `index.html` for every address,
  including `/plus`, and the right base path. Add the database only when a
  feature needs it.
- [ ] Help existing users move. Browser storage belongs to the address, so data
  does not follow: show a notice in the old app with a backup to restore at the
  new address, and keep the old address up for a while.
- [ ] Store photos as files instead of in the 2 GB database.
- [ ] Take an own weekly database backup; the host's daily backups come without a
  guarantee.

## Later: Push notifications

Push notifications remain a later phase. They require a server-side push
service, notification permissions, subscription management, and delivery
handling; the current static PWA and local storage cannot notify reliably while
the app is closed. Calendar export remains a manual alternative in the
meantime.

## Cross-cutting: PWA version updates

- [x] Detect a waiting service worker and show a small Swedish reload prompt.
- [x] Activate the waiting worker only after the user chooses **Ladda om**, then
  reload the app after the new worker takes control.
- [x] Keep the dashboard free of a permanent version label; use
  [CHANGELOG.md](CHANGELOG.md) for release history.

**Acceptance:** [x] A previously installed app can see when a new release is
ready, choose when to reload, and continue using the current version until then.

## Cross-cutting checks

- [ ] Keep JSON backup export/restore tested whenever the data model changes.
- [ ] Preserve offline use and make storage/save failures visible.
- [ ] Include responsive, keyboard, and screen-reader checks for new interactions.
- [ ] Consider photo storage limits and recovery before enabling shared sync. Backup
  reminders are under "Next updates".
- [ ] Keep dates and recurrence rules consistent between the app and imported
  calendar files; document that calendar export is not live synchronization.
