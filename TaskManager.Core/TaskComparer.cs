using TaskManager.Core.Models;

namespace TaskManager.Core
{
    internal class TaskComparer : IComparer<TaskItem>
    {
        public int Compare(TaskItem? a, TaskItem? b)
        {
            if (ReferenceEquals(a, b)) return 0;
            if (a is null) return -1;
            if (b is null) return 1;

            return a.Id.CompareTo(b.Id);
        }
    }
}
