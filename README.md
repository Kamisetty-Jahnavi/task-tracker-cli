# Task Tracker CLI

A simple command-line task tracking application built with **C#** and **.NET**. Tasks are stored in a JSON file, allowing users to add, update, delete, and manage tasks directly from the terminal.

## Features

* Add new tasks
* Update existing tasks
* Delete tasks
* Mark tasks as completed
* Mark tasks as in progress
* List all tasks
* Filter tasks by status
* Persistent storage using JSON

## Technologies Used

* C#
* .NET
* JSON Serialization (`System.Text.Json`)
* File Handling
* Git & GitHub

## Project Structure

```text
TaskTracker/
├── Program.cs
├── TaskItem.cs
├── tasks.json
├── TaskTracker.csproj
└── README.md
```

## Usage

### Add a Task

```bash
dotnet run add "Learn C#"
```

### List All Tasks

```bash
dotnet run list
```

### List Tasks by Status

```bash
dotnet run list todo
dotnet run list in-progress
dotnet run list done
```

### Update a Task

```bash
dotnet run update 1 "Learn Advanced C#"
```

### Delete a Task

```bash
dotnet run delete 1
```

### Mark a Task as In Progress

```bash
dotnet run mark-in-progress 1
```

### Mark a Task as Done

```bash
dotnet run mark-done 1
```

## Example Output

```text
Task Count: 2

1 - Learn C# - done - 6/12/2026 12:53:21 PM
2 - Practice DSA - in-progress - 6/12/2026 12:53:21 PM
```

## Learning Outcomes

This project helped me learn:

* Command-line argument handling
* CRUD operations
* JSON serialization and deserialization
* File operations in C#
* Git and GitHub workflow
* Basic project structuring in .NET

## Roadmap Project

This project was built as part of the roadmap.sh backend project series:

https://roadmap.sh/projects/task-tracker

## Author

Kamisetty Jahnavi
