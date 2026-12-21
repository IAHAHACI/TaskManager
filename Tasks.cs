class TaskManager
{
    private int nextId = 1;
    private readonly List<TaskItem> taskList = [];

    public void CreateSubTask(TaskItem task1, string subName)
    {
        var subTask1 = new SubTask
        {
            SubTaskName = subName,
            SubId = task1.SubTasks.Count + 1
        };
        task1.AddSubTask(subTask1);
    }

    public TaskItem CreateTask(string taskName)
    {
        var task = new TaskItem
        {
            TaskName = taskName,
            Id = nextId,
            DateOfCreation = DateTime.Now
        };
        nextId++;
        taskList.Add(task);
        return task;
    }

    public List<TaskItem> GetTasksList(string outputChoice)
    {
        List<TaskItem> tasksToOutput = [];

        if (outputChoice == "1") return new List<TaskItem>(taskList);

        foreach (var task in taskList)
        {
            switch (outputChoice)
            {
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

    public bool DeleteTask(string taskNumber)
    {
        if (taskList.Count <= 0) return false;

        TaskComparer comparer = new();
        TaskItem temp = new();

        if (!int.TryParse(taskNumber, out int taskNum)) return false;

        temp.Id = taskNum;
        taskList.Sort(comparer);
        int index = taskList.BinarySearch(temp, comparer);

        if (index >= 0)
        {
            taskList.RemoveAt(index);
            return true;
        }
        return false;
    }

    public bool MarkAsDone(string taskNumber, string subTaskNumber, string choice)
    {
        if (taskList.Count <= 0) return false;

        TaskComparer comparer = new();
        SubTaskComparer subComparer = new();
        TaskItem temp = new();

        if (!int.TryParse(taskNumber, out int taskNum)) return false;

        temp.Id = taskNum;
        taskList.Sort(comparer);
        int taskTemp = taskList.BinarySearch(temp, comparer);
        TaskItem task;

        if (taskTemp >= 0)
            task = taskList[taskTemp];
        else
            return false;

        if (choice == "1")
        {
            if (!int.TryParse(subTaskNumber, out int subTaskNum)) return false;

            int subTaskNumTemp = task.SubTaskSearch(subTaskNum, subComparer);
            if (!(subTaskNumTemp >= 0)) return false;

            task.SubTasks[subTaskNumTemp].MarkAsDone();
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
