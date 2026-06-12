# BalanceIt

BalanceIt is a .NET MAUI budgeting app designed to help students track daily expenses against a selected budget. The app lets users enter a total budget, log expenses by date, category, and amount, calculate the remaining balance, and save records for later review.

## Features

- Enter a total budget and expense amount
- Select an expense date
- Categorize each expense
- Calculate remaining balance
- Show budget status, such as within budget or over budget
- Save expense records to Firebase Realtime Database
- View saved expense records on a separate page
- Runs as a .NET MAUI app for Android, iOS, and Mac Catalyst

## Tech Stack

- .NET 8
- .NET MAUI
- XAML UI
- C#
- Firebase Realtime Database

## Project Structure

```text
.
├── BalanceIt.csproj
├── App.xaml
├── AppShell.xaml
├── MainPage.xaml
├── ExpenseRecord.xaml
├── About.xaml
├── FirebaseHelper.cs
├── BudgetRecord.cs
├── Platforms/
└── Resources/
```

## Requirements

- .NET 8 SDK
- .NET MAUI workloads
- Xcode for iOS or Mac Catalyst builds on macOS
- Android Studio and Android SDK for Android emulator builds

Install or restore the required MAUI workloads:

```bash
sudo dotnet workload restore BalanceIt.csproj
```

## Run on Mac Catalyst

```bash
dotnet build BalanceIt.csproj -f net8.0-maccatalyst -t:Run
```

If the build uses the wrong SDK version, make sure this project is opened from the folder containing `global.json`.

## Run on Android

Start an Android emulator from Android Studio, then run:

```bash
dotnet build BalanceIt.csproj -f net8.0-android -t:Run
```

## Firebase Note

This app currently uses Firebase Realtime Database through `FirebaseHelper.cs`. For a public GitHub repository, make sure the Firebase database rules are configured safely. A Firebase database URL is not the same as a private password, but an open database can still allow unwanted reads or writes if the Firebase rules are not restricted.

Recommended Firebase rule practice:

- Do not leave the database open for public write access
- Add authentication if this app will be used beyond a class/demo project
- Avoid committing service account keys, private certificates, or local config files

## Security and Git Ignore

The `.gitignore` file excludes build output, IDE files, logs, signing certificates, local environment files, and Firebase/Google configuration files that should not usually be published in a public repository.

## Purpose

BalanceIt was created as a student budget calculator to make expense tracking simple. It is intended to help users understand how much money remains after each expense and whether their spending is still within the planned budget.
