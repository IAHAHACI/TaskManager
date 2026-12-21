class SubTask
{
    public int SubId { get; set; }
    public bool SubDone { get; private set; } = false;
    public string SubTaskName { get; set; }

    public void MarkAsDone()
    {
        SubDone = true;
    }
}

class TaskItem
{
    public int Id { get; set; }
    public bool Done { get; private set; } = false;
    public string TaskName { get; set; }
    public DateTime DateOfCreation { get; private set; }
    private List<SubTask> subTasksList = new List<SubTask>();

    public IReadOnlyList<SubTask> SubTasks
    {
        get { return subTasksList; }
    }

    public void SetCurrentDate()
    {
        DateOfCreation = DateTime.Now;
    }

    public void MarkAsDone()
    {
        Done = true;
    }

    public void AddSubTask(SubTask subTask)
    {
        subTasksList.Add(subTask);
    }

    public int SubTaskSearch(int subTaskId, SubTaskComparer comparer)
    {
        SubTask temp = new();
        temp.SubId = subTaskId;
        subTasksList.Sort(comparer);
        int subTaskNumTemp = subTasksList.BinarySearch(temp, comparer);
        return subTaskNumTemp;
    }
}

class TaskComparer : IComparer<TaskItem>
{
    public int Compare(TaskItem a, TaskItem b)
    {
        return a.Id.CompareTo(b.Id);
    }
}

class SubTaskComparer : IComparer<SubTask>
{
    public int Compare(SubTask a, SubTask b)
    {
        return a.SubId.CompareTo(b.SubId);
    }
}
