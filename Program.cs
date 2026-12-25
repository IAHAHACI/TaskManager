namespace TaskManagerApp
{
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

        static int OutputChoice(out string? subOutputChoice)
        {
            Console.WriteLine("1. Вивести усі завдання");
            Console.WriteLine("2. Вивести поточні завдання");
            Console.WriteLine("3. Вивести виконані завдання");
            string? outputChoice;
            int temp = 0;
            do
            {
                outputChoice = Console.ReadLine();
                if (!int.TryParse(outputChoice, out temp))
                    Console.Write("Введіть коректне значення: ");
            } while (temp != 1 && temp != 2 && temp != 3);

            Console.WriteLine("Вивести підзавдання? (1 - так / 2 - ні)");
            subOutputChoice = Console.ReadLine();
            while (subOutputChoice != "1" && subOutputChoice != "2")
            {
                Console.Write("Введіть коректне значення: ");
                subOutputChoice = Console.ReadLine() ?? " ";
            }

            return temp;
        }

        public static void OutputOneTask(TaskItem task, bool statusOutput, string? subOutputChoice)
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
            if (task.SubTasks.Count > 0)
            {
                foreach (var subTask in task.SubTasks)
                {
                    Console.Write($" {task.Id}." + subTask.SubId + ". " + subTask.SubTaskName);
                    if (subTask.SubDone) Console.WriteLine(" Виконане");
                    else Console.WriteLine(" Не виконане");
                }
            }
        }

        public static string InputTaskName()
        {
            string? task;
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
            TaskManager tasks = new();

            int choice;

            while (true)
            {
                MenuOutput();
                while (true)
                {
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice)) break;

                    Console.WriteLine("Введіть коректне значення!");
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Введіть завдання: ");
                        string? temp = InputTaskName();
                        int tempId;

                        try
                        {
                            tempId = tasks.CreateTask(temp);
                        }
                        catch(ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                            break;
                        }

                        Console.WriteLine("Додати підзавдання до завдання? (1 - так / 2 - ні)");
                        string? tempChoice = Console.ReadLine();

                        while (true)
                        {
                            if (tempChoice == "1")
                            {
                                while (true)
                                {
                                    Console.WriteLine("Введіть підзавдання: ");
                                    string? subTaskName = InputTaskName();
                                    try
                                    {
                                        if (!tasks.CreateSubTask(tempId, subTaskName))
                                            Console.WriteLine("Не вдалось додати підзавдання!");
                                    }
                                    catch (ArgumentException ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                        continue;
                                    }

                                    break;
                                }

                                Console.WriteLine("Додати ще одне? (1 - так / 2 - ні)");
                            }
                            else if
                                (tempChoice == "2") break;
                            else
                                Console.WriteLine("Введіть коректне значення!");

                            tempChoice = Console.ReadLine();
                        }
                        break;
                    case 2:
                            string? TaskNumberToDelete;
                            Console.Write("Введіть номер завдання, яке треба видалити: ");
                            TaskNumberToDelete = Console.ReadLine();
                            if (!int.TryParse(TaskNumberToDelete, out int taskNum))
                            {
                                Console.WriteLine("Введіть коректне значення!");
                                break;
                            }

                            if (tasks.DeleteTask(taskNum))
                                Console.WriteLine("Завдання видалено успішно!");
                            else
                                Console.WriteLine("Не вдалося видалити завдання");

                            break;
                        case 3:
                            string? taskNumberToMark;
                            int taskNumberToMarkTemp;
                            bool taskDone;
                            do
                            {
                                taskDone = false;
                                Console.Write("Введіть номер завдання, якому треба змінити статус: ");
                                taskNumberToMark = Console.ReadLine();
                                if (!int.TryParse(taskNumberToMark, out taskNumberToMarkTemp))
                                    Console.WriteLine("Введіть коректне значення! ");
                                else
                                    taskDone = true;
                            } while (!taskDone || taskNumberToMarkTemp <= 0);

                            string? subTaskChoice;
                            string? subTaskNumberToMark;
                            int subTaskTempChoice;
                            int subTaskNumberToMarkTemp = 0;

                            do
                            {
                                Console.Write("Треба редагувати підзавдання? (1 - так / 2 - ні): ");
                                subTaskChoice = Console.ReadLine();

                                if (!int.TryParse(subTaskChoice, out subTaskTempChoice))
                                    Console.WriteLine("Введіть коректне значення! ");

                            } while (subTaskTempChoice != 1 && subTaskTempChoice != 2);

                            if (subTaskTempChoice == 1)
                            {
                                bool subTaskDone;
                                do
                                {
                                    subTaskDone = false;
                                    Console.Write("Введіть номер підзавдання: ");
                                    subTaskNumberToMark = Console.ReadLine();
                                    if (!int.TryParse(subTaskNumberToMark, out subTaskNumberToMarkTemp))
                                        Console.WriteLine("Введіть коректне значення! ");
                                    else
                                        subTaskDone = true;

                                } while (!subTaskDone || subTaskNumberToMarkTemp <= 0);
                            }

                            if (subTaskTempChoice == 2)
                            {
                                if (tasks.MarkTaskAsDone(taskNumberToMarkTemp))
                                {
                                    Console.WriteLine("Завдання помічено, як виконане!");
                                    break;
                                }
                            }
                            else if (subTaskTempChoice == 1)
                            {
                                if (tasks.MarkSubTaskAsDone(taskNumberToMarkTemp, subTaskNumberToMarkTemp))
                                {
                                    Console.WriteLine("Підзавдання помічено, як виконане!");
                                    break;
                                }
                            }

                            Console.WriteLine("Не вдалося помітити завдання як виконане");
                            break;
                        case 4:
                            string? subOutputChoice;
                            int mainTaskChoice = OutputChoice(out subOutputChoice);
                            TaskFilter filter = TaskFilter.All;
                            switch (mainTaskChoice)
                            {
                                case 1:
                                    filter = TaskFilter.All;
                                    break;
                                case 2:
                                    filter = TaskFilter.Active;
                                    break;
                                case 3:
                                    filter = TaskFilter.Completed;
                                    break;
                            }

                            List<TaskItem> tasksToOutput = tasks.GetTasksList(filter);

                            bool statusOutput = false;
                            if (mainTaskChoice == 1) statusOutput = true;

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
}
