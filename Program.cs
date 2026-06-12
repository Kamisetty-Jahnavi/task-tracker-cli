﻿// See https://aka.ms/new-console-template for more information
using System.Text.Json;

if (args.Length <= 0)
{
    Console.WriteLine("Please provide the arguments");
    Console.WriteLine("For adding - use dotnet run add \"description\"");
    Console.WriteLine("For updating - use dotnet run update \"Id\" \"description\"");
    Console.WriteLine("For deleting - use dotnet run delete \"id\"");
    Console.WriteLine("For changing status - use dotnet run \"mark-in-progress\" or \"mark-done\" \"id\"");
    Console.WriteLine("For fetching list - use dotnet run list");
    Console.WriteLine("For fetching list of status(done) - use dotnet run list \"mark-done\"");
    Console.WriteLine("For fetching list of status(in-progress) - use dotnet run list \"mark-in-progress\"");
    Console.WriteLine("Also make sure to give the correct file path within the code");
    return;
}

string filePath = "tasks.json";
if (!File.Exists(filePath))
{
    File.WriteAllText(filePath, "[]");
}

string json = File.ReadAllText(filePath);
var list = JsonSerializer.Deserialize<List<TaskItem>>(json);
list ??= new List<TaskItem>();

string cmd = args[0];

if (cmd == "add")
{
    if (args.Length < 2)
    {
        Console.WriteLine("Usage: add <description>");
        return;
    }

    string description = args[1];
    int nextId = list.Count == 0 ? 1 : list.Max(t => t.Id) + 1;

    list.Add(new TaskItem
    {
        Id = nextId,
        Description = description,
        Status = "todo",
        CreatedAt = DateTime.Now,
        UpdatedAt = DateTime.Now
    });

    string updatedJson = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, updatedJson);
    Console.WriteLine($"{nextId} is added successfully.");
    return;
}

if (cmd == "list")
{
    if (args.Length > 1)
    {
        string stat = args[1];
        foreach (var t in list)
        {
            if (t.Status == stat)
            {
                Console.WriteLine($"{t.Id} - {t.Description} - {t.Status} - {t.CreatedAt}");
            }
        }
    }
    else
    {
        Console.WriteLine($"Task Count:{list.Count}");
        foreach (var t in list)
        {
            Console.WriteLine($"{t.Id} - {t.Description} - {t.Status} - {t.CreatedAt}");
        }
    }
    return;
}

if (cmd == "update")
{
    if (args.Length < 3)
    {
        Console.WriteLine("Usage: update <id> <description>");
        return;
    }

    if (!int.TryParse(args[1], out int id))
    {
        Console.WriteLine("Invalid Id");
        return;
    }

    string description = args[2];
    var task = list.FirstOrDefault(t => t.Id == id);
    if (task == null)
    {
        Console.WriteLine("Id is not found");
        return;
    }

    task.Description = description;
    task.UpdatedAt = DateTime.Now;

    string updatedData = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, updatedData);
    Console.WriteLine($"task {id} updated successfully.");
    return;
}

if (cmd == "delete")
{
    if (args.Length < 2)
    {
        Console.WriteLine("Usage: delete <id>");
        return;
    }

    if (!int.TryParse(args[1], out int id))
    {
        Console.WriteLine("Invalid Id");
        return;
    }

    bool removed = list.RemoveAll(t => t.Id == id) > 0;
    if (!removed)
    {
        Console.WriteLine($"the ID:{id} is not present.");
        return;
    }

    string updatedData = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, updatedData);
    Console.WriteLine($"task {id} deleted successfully.");
    return;
}

if (cmd == "mark-in-progress" || cmd == "mark-done")
{
    if (args.Length < 2)
    {
        Console.WriteLine($"Usage: {cmd} <id>");
        return;
    }

    if (!int.TryParse(args[1], out int id))
    {
        Console.WriteLine("Invalid Id");
        return;
    }

    var task = list.FirstOrDefault(t => t.Id == id);
    if (task == null)
    {
        Console.WriteLine($"the ID:{id} is not present.");
        return;
    }

    task.Status = cmd == "mark-in-progress" ? "in-progress" : "done";
    task.UpdatedAt = DateTime.Now;

    string updatedData = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, updatedData);
    Console.WriteLine($"task {id}'s status updated successfully.");
    return;
}

Console.WriteLine("Unknown command.");

