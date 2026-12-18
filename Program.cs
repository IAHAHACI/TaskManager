using System.Collections.Generic;

class Program
{
    static void MenuOutput()
    {
        Console.WriteLine("1. Додати завдання");
        Console.WriteLine("2. Видалити завдання");
        Console.WriteLine("3. Помітити завдання/підзавдання, як виконане");
        Console.WriteLine("4. Вивести завдання");
        Console.WriteLine("5. Вихід");
        Console.Write("Введіть пункт меню: ");
    }

    static string OutputChoice(out string subOutputChoice)
    {
        Console.WriteLine("1. Вивести усі завдання");
        Console.WriteLine("2. Вивести поточні завдання");
        Console.WriteLine("3. Вивести виконані завдання");
        string outputChoice = Console.ReadLine();
        while (outputChoice != "1" && outputChoice != "2" && outputChoice != "3")
        {
            Console.Write("Введіть коректне значення: ");
            outputChoice = Console.ReadLine();
        }
        Console.WriteLine("Вивести підзавдання? (1 - так / 2 - ні)");
        subOutputChoice = Console.ReadLine();
        while (subOutputChoice != "1" && subOutputChoice != "2")
        {
            Console.Write("Введіть коректне значення: ");
            subOutputChoice = Console.ReadLine();
        }

        return outputChoice;
    }

    public static void OutputOneTask(TaskItem task, bool statusOutput, string subOutputChoice)
    {
        Console.Write(task.Id + ". " + task.TaskName + " " + task.DateOfCreation);
        if (statusOutput)
        {
            if (task.Done) Console.Write(" Виконане");
            else Console.Write(" Не виконане");
        }
        Console.WriteLine();
        if (subOutputChoice == "1")
        {
            OutputSubTasks(task);
        }
    }

    private static void OutputSubTasks(TaskItem task)
    {
        if (task.subTasksList.Count > 0)
        {
            foreach (var subTask in task.subTasksList)
            {
                Console.Write($" {task.Id}." + subTask.subId + ". " + subTask.subTaskName);
                if (subTask.subDone) Console.WriteLine(" Виконане");
                else Console.WriteLine(" Не виконане");
            }
        }
    }

    public static string InputTaskName()
    {
        string task;
        while (true)
        {
            task = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(task)) break;
            Console.WriteLine("Введіть коректне значення!");
        }
        return task;
    }

    static void Main(string[] args)
    {
        TaskManager tasks = new TaskManager();
        List<TaskItem> taskList = new List<TaskItem>();
        int choice;

        while (true)
        {
            MenuOutput();
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out choice)) break;

                Console.WriteLine("Введіть коректне значення!");
            }

            switch (choice)
            {
                case 1:
                    string temp = InputTaskName();
                    TaskItem tempTask = tasks.CreateTask(temp);

                    Console.WriteLine("Додати підзавдання до завдання? (1 - так / 2 - ні)");
                    string tempChoice = Console.ReadLine();

                    while (true)
                    {
                        if (tempChoice == "1")
                        {
                            Console.WriteLine("Введіть підзавдання: ");
                            string subTaskName = InputTaskName();
                            TaskManager.CreateSubTask(tempTask, subTaskName);
                            Console.WriteLine("Додати ще одне? (1 - так / 2 - ні)");
                        }
                        else if (tempChoice == "2")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Введіть коректне значення!");
                        }
                        tempChoice = Console.ReadLine();
                    }

                    taskList.Add(tempTask);
                    break;
                case 2:
                    string TaskNumberToDelete;
                    Console.Write("Введіть номер завдання, яке треба видалити: ");
                    TaskNumberToDelete = Console.ReadLine();
                    if (TaskManager.DeleteTask(taskList, TaskNumberToDelete))
                        Console.WriteLine("Завдання видалено успішно!");
                    else
                        Console.WriteLine("Не вдалося видалити завдання");

                    break;
                case 3:
                    Console.Write("Введіть номер завдання, якому треба змінити статус: ");

                    string TaskNumberToMark = Console.ReadLine();
                    string SubTaskChoice;
                    string SubTaskNumberToMark = "2";

                    do
                    {
                        Console.Write("Треба редагувати підзавдання? (1 - так / 2 - ні): ");
                        SubTaskChoice = Console.ReadLine();
                    } while (SubTaskChoice != "1" && SubTaskChoice != "2");

                    if (SubTaskChoice == "1")
                    {
                        Console.Write("Введіть номер підзавдання: ");
                        SubTaskNumberToMark = Console.ReadLine();
                    }

                    if (TaskManager.MarkAsDone(taskList, TaskNumberToMark, SubTaskNumberToMark, SubTaskChoice))
                        Console.WriteLine("Завдання помічено, як виконане!");
                    else
                        Console.WriteLine("Не вдалося помітити завдання як виконане");

                    break;
                case 4:
                    string subOutputChoice = "0";
                    string mainTaskChoice = OutputChoice(out subOutputChoice);
                    List<TaskItem> tasksToOutput = TaskManager.GetTasksList(taskList, mainTaskChoice);

                    bool statusOutput = false;
                    if (mainTaskChoice == "1") statusOutput = true;

                    if (tasksToOutput.Count == 0)
                    {
                        Console.WriteLine("Список пустий");
                        break;
                    }

                    foreach (var task in tasksToOutput)
                    {
                        OutputOneTask(task, statusOutput, subOutputChoice);
                    }

                    Console.WriteLine();
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("Введено не вірне значення!");
                    break;
            }
        }
    }
}
