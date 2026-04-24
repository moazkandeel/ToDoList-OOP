using System;
using System.Collections.Generic;

class TaskItem
{
    public string Description { get; set; }
    public bool Completed { get; set; }

    public TaskItem(string description)
    {
        Description = description;
        Completed = false;
    }
}

class ToDoList
{
    private List<TaskItem> tasks = new List<TaskItem>();

    public void AddTask(string description)
    {
        tasks.Add(new TaskItem(description));
        Console.WriteLine("✔ Task added successfully");
    }

    public void ViewTasks()
    {
        Console.WriteLine("\n Your Task :");

        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            string status = tasks[i].Completed ? "✔ Completed" : "Pending";
            Console.WriteLine($"{i + 1}. {tasks[i].Description} - {status}");
        }
    }

    public void MarkAsCompleted(int index)
    {
        if (index >= 0 && index < tasks.Count)
        {
            tasks[index].Completed = true;
            Console.WriteLine("✔ Task marked as completed ");
        }
        else
        {
            Console.WriteLine("❌ Invalid task number ");
        }
    }

    public void RemoveTask(int index)
    {
        if (index >= 0 && index < tasks.Count)
        {
            tasks.RemoveAt(index);
            Console.WriteLine("Task removed successfully ");
        }
        else
        {
            Console.WriteLine("Invalid task number.");
        }
    }
}

class Program
{
    static void Main()
    {
        ToDoList todo = new ToDoList();

        while (true)
        {
            Console.WriteLine("\n TO-DO LIST app");
            Console.WriteLine("1️⃣ Add Task");
            Console.WriteLine("2️⃣ View Tasks");
            Console.WriteLine("3️⃣ Mark Task as Completed");
            Console.WriteLine("4️⃣ Remove Task");
            Console.WriteLine("5️⃣ Exit");

            Console.Write("Choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("❌ Please enter a valid num");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter task description: ");
                    string desc = Console.ReadLine();
                    todo.AddTask(desc);
                    break;

                case 2:
                    todo.ViewTasks();
                    break;

                case 3:
                    Console.Write("Enter task number to mark as completed: ");
                    int completeIndex = int.Parse(Console.ReadLine()) - 1;
                    todo.MarkAsCompleted(completeIndex);
                    break;

                case 4:
                    Console.Write("Enter task number to remove: ");
                    int removeIndex = int.Parse(Console.ReadLine()) - 1;
                    todo.RemoveTask(removeIndex);
                    break;

                case 5:
                    Console.WriteLine(" bye");
                    return;

                default:
                    Console.WriteLine(" Invalid option");
                    break;
            }
        }
    }
}