# Weekly Planner

**By Ashley Lowrey**

## Description

Weekly Planner is an app that shows one week, Monday through Sunday, and any of the obligations you may have during the week. You can add, edit, and delete obligations in three categories: **Course**, **Assignment**, and **Other**. Obligations with specific days and times are shown on the calendar, an hourly grid of the week; everything else is listed in the Unscheduled section beside it.

The planner uses a generic week rather than real calendar dates. Weeks are numbered (Week 1, Week 2, and so on), and the week only changes when you press **New Week**.

C# was used for most of the programming, and Blazor was used to incorporate HTML alongside the C# for the front end.

## Requirements

This project requires the **.NET 10 SDK**, found here:
https://dotnet.microsoft.com/download/dotnet/10.0

To check the installation, run this in the terminal:

```
dotnet --version
```

## How to Run

1. Open a terminal and go into the `WeeklyCalendar` folder (the folder containing `WeeklyCalendar.csproj`).
2. Start the app with:

   ```
   dotnet run
   ```

3. When the terminal shows what `localhost` address it is listening on, copy that link and paste it into your browser.
4. To stop the app, press **Ctrl+C** in the terminal.

## Planner Data

All of the data is stored in `planner.json`. When the app starts, it loads `planner.json` if one exists; if there isn't one, the app starts empty and creates the file the first time you add something. `planner.json` holds all of the data an obligation may have, including its title, what days it's on, its type, and more.

A sample week has been provided in `sample-planner.json`. If you wish to use it, copy its contents into `planner.json`, creating the file if necessary. `sample-planner.json` is provided for convenience but is not connected to the app in any way — nothing in the app reads it.

> **Important:** If you wish to start clean or to edit `planner.json` directly, **stop the app before deleting or editing it.**

## Features

- **Add:** Creates a new Course, Assignment, or Other obligation and adds it to your planner. Any item that has days and a time is placed on the calendar; anything that doesn't is placed in the Unscheduled section.
- **Assignments:** Every assignment must be connected to a course, so at least one course needs to exist before you can add an assignment. Assignments can also have an optional due day, which is shown next to the assignment in the Unscheduled section and in its details.
- **Details:** Clicking on an obligation shows its details in the bottom right corner.
- **Edit:** The Edit menu includes three options:
  - **Edit** lets you change the details of the obligation.
  - **Remove for this week** removes it from the calendar and lists it in the **Removed this week** section at the bottom of the right column. To bring it back, click its title in that section.
  - **Delete** permanently deletes the obligation. If it is a Course, it also deletes all Assignments connected to that course.
- **New Week:** Moves forward one week. It deletes anything that does not repeat, and anything that was removed for the previous week returns.

## Structure

- **Models:** Holds the abstract `Obligation` class and all of its subclasses (`Course`, `Assignment`, `Other`), alongside the `Days` flags enum.
- **Services:** Holds `Planner`, which manages the rules and the data; `PlannerStorage`, which saves and loads the `planner.json` file; and `PlannerData`, the class that holds all of the obligations from the JSON file.
- **Components:** Holds the Blazor UI.
