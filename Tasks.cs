class TaskManager
{
    private static int nextId = 1;

    public static void CreateSubTask(TaskItem task1, string subName)
    {
        var subTask1 = new SubTask();
        subTask1.subTaskName = subName;
        subTask1.subId = task1.subTasksList.Count + 1;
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

    public static List<TaskItem> GetTasksList(List<TaskItem> list, string outputChoice)
    {
        List<TaskItem> tasksToOutput = new List<TaskItem>();

        foreach (var task in list)
        {
            switch (outputChoice)
            {
                case "1":
                    return list;
                case "2":
                    if (!task.Done)
                    {
                        tasksToOutput.Add(task);
                    }
                    break;
                case "3":
                    if (task.Done)
                    {
                        tasksToOutput.Add(task);
                    }
                    break;
            }
        }

        return tasksToOutput;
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
