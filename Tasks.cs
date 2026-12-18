class TaskManager
{
    private static int nextId = 1;

    public static void CreateSubTask(TaskItem task1, string subName, int subNumber)
    {
        var subTask1 = new SubTask();
        subTask1.subTaskName = subName;
        subTask1.subId = subNumber;
        task1.subTasksList.Add(subTask1);
    }

    public TaskItem CreateTask(string taskName)
    {
        var task1 = new TaskItem();
        task1.TaskName = taskName;
        task1.Id = nextId;
        task1.DateOfCreation = DateTime.Now;
        nextId++;
        return task1;
    }

    private static void OutputSubTasks(TaskItem task, string subOutputChoice)
    {
        if (subOutputChoice == "1" && task.subTasksList.Count > 0)
        {
            foreach (var subTask in task.subTasksList)
            {
                Console.Write($" {task.Id}." + subTask.subId + ". " + subTask.subTaskName);
                if (subTask.subDone) Console.WriteLine(" Виконане");
                else Console.WriteLine(" Не виконане");
            }
        }
    }

    public static bool OutputTasks(List<TaskItem> list, string outputChoice, string subOutputChoice)
    {
        if (list.Count <= 0)
        {
            return false;
        }
        else
        {
            bool allTasksDone = true;
            foreach (var task in list)
            {
                if (task.Done == false)
                {
                    allTasksDone = false;
                }
            }
            if (allTasksDone) return false;
        }

        foreach (var task in list)
        {
            switch (outputChoice)
            {
                case "1":
                    Console.Write(task.Id + ". " + task.TaskName + " " + task.DateOfCreation);
                    if (task.Done) Console.WriteLine(" Виконане");
                    else Console.WriteLine(" Не виконане");
                    OutputSubTasks(task, subOutputChoice);
                    break;
                case "2":
                    if (!task.Done)
                    {
                        Console.WriteLine(task.Id + ". " + task.TaskName + " " + task.DateOfCreation);

                        OutputSubTasks(task, subOutputChoice);
                    }
                    break;
                case "3":
                    if (task.Done)
                    {
                        Console.WriteLine(task.Id + ". " + task.TaskName + " " + task.DateOfCreation);
                        OutputSubTasks(task, subOutputChoice);
                    }
                    break;
                default:
                    Console.WriteLine("Err: Не вдалося вивести завдання");
                    break;
            }
        }
        return true;
    }

    public static bool DeleteTask(List<TaskItem> list, string taskNumber)
    {
        if (list.Count <= 0) return false;

        TaskComparer comparer = new TaskComparer();
        TaskItem temp = new TaskItem();

        if (!int.TryParse(taskNumber, out int taskNum)) return false;

        temp.Id = taskNum;
        list.Sort(comparer);
        int index = list.BinarySearch(temp, comparer);

        if (index >= 0)
        {
            list.RemoveAt(index);
            return true;
        }
        return false;
    }

    public static bool MarkAsDone(List<TaskItem> list, string taskNumber, string subTaskNumber, string choice)
    {
        if (list.Count <= 0) return false;

        TaskComparer comparer = new TaskComparer();
        SubTaskComparer subComparer = new SubTaskComparer();
        TaskItem temp = new TaskItem();
        SubTask subTaskTemp = new SubTask();

        if (!int.TryParse(taskNumber, out int taskNum)) return false;

        temp.Id = taskNum;
        list.Sort(comparer);
        int taskTemp = list.BinarySearch(temp, comparer);
        TaskItem task;

        if (taskTemp >= 0)
            task = list[taskTemp];
        else
            return false;

        if (choice == "1")
        {
            if (!int.TryParse(subTaskNumber, out int subTaskNum)) return false;

            subTaskTemp.subId = subTaskNum;

            task.subTasksList.Sort(subComparer);
            int subTaskNumTemp = task.subTasksList.BinarySearch(subTaskTemp, subComparer);
            if (!(subTaskNumTemp >= 0)) return false;

            task.subTasksList[subTaskNumTemp].MarkAsDone();
            return true;
        }
        else if (choice == "2")
        {
            task.MarkAsDone();
            return true;
        }

        return false;
    }
}
