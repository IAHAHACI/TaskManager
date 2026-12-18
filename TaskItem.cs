class SubTask
{
    public int subId;
    public bool subDone { get; private set; } = false;
    public string subTaskName;

    public void MarkAsDone()
    {
        subDone = true;
    }
}

class TaskItem
{
    public int Id;
    public bool Done { get; private set; } = false;
    public string TaskName;
    public DateTime DateOfCreation;
    public List<SubTask> subTasksList = new List<SubTask>();

    public void MarkAsDone()
    {
        Done = true;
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
        return a.subId.CompareTo(b.subId);
    }
}
