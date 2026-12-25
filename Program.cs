List<string> tasks = new();

while (true)
{
    Console.WriteLine("\n--- Simple To-Do List ---");
    Console.WriteLine("1. Add task");
    Console.WriteLine("2. View tasks");
    Console.WriteLine("3. Remove task");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter task: ");
            string? task = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(task))
            {
                tasks.Add(task.Trim());
                Console.WriteLine("Task added.");
            }
            break;

        case "2":
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
                break;
            }
            Console.WriteLine("\nYour Tasks:");
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
            break;

        case "3":
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks to remove.");
                break;
            }
            Console.Write("Enter task number to remove: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= tasks.Count)
            {
                string removed = tasks[index - 1];
                tasks.RemoveAt(index - 1);
                Console.WriteLine($"Removed: {removed}");
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
            break;

        case "4":
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid option. Please choose 1-4.");
            break;
    }
}