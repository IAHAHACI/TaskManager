class SubTask
{
    public int SubId { get; private set; }
    public bool SubDone { get; private set; } = false;
    public string SubTaskName { get; private set; }

    public SubTask(int subId)
    {
        SubTaskName = string.Empty;
        SubId = subId;
    }

    public SubTask(string subTaskName, int subId)
    {
        if (string.IsNullOrWhiteSpace(subTaskName))
            throw new ArgumentException("Назва підзавдання не може бути порожньою");

        SubTaskName = subTaskName;
        SubId = subId;
    }

    public void MarkAsDone()
    {
        SubDone = true;
    }
}

class TaskItem
{
    public int Id { get; private set; }
    public bool Done { get; private set; } = false;
    public string TaskName { get; private set; }
    public DateTime DateOfCreation { get; private set; }
    private List<SubTask> subTasksList = new List<SubTask>();

    public TaskItem(int taskId)
    {
        TaskName = string.Empty;
        Id = taskId;
    }

    public TaskItem()
    {
        TaskName = string.Empty;
    }

    public TaskItem(string taskName, int taskId)
    {
        if (string.IsNullOrWhiteSpace(taskName))
            throw new ArgumentException("Назва завдання не може бути порожньою");

        TaskName = taskName;
        DateOfCreation = DateTime.Now;
        Id = taskId;
    }

    public IReadOnlyList<SubTask> SubTasks
    {
        get { return subTasksList; }
    }

    public void MarkAsDone()
    {
        Done = true;
    }

    public void AddSubTask(string subTaskName)
    {
        int subId = subTasksList.Count + 1;
        SubTask subTask = new(subTaskName, subId);
        subTasksList.Add(subTask);
    }

    public int SubTaskSearch(int subTaskId, SubTaskComparer comparer)
    {
        SubTask temp = new(subTaskId);
        subTasksList.Sort(comparer);
        int subTaskNumTemp = subTasksList.BinarySearch(temp, comparer);
        return subTaskNumTemp;
    }
}

class TaskComparer : IComparer<TaskItem>
{
    public int Compare(TaskItem? a, TaskItem? b)
    {
        if (ReferenceEquals(a,b)) return 0;
        if (a is null) return -1;
        if (b is null) return 1;

        return a.Id.CompareTo(b.Id);
    }
}

class SubTaskComparer : IComparer<SubTask>
{
    public int Compare(SubTask? a, SubTask? b)
    {
        if (ReferenceEquals(a,b)) return 0;
        if (a is null) return -1;
        if (b is null) return 1;

        return a.SubId.CompareTo(b.SubId);
    }
}
