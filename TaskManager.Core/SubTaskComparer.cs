using TaskManager.Core.Models;

namespace TaskManager.Core
{
    internal class SubTaskComparer : IComparer<SubTask>
    {
        public int Compare(SubTask? a, SubTask? b)
        {
            if (ReferenceEquals(a, b)) return 0;
            if (a is null) return -1;
            if (b is null) return 1;

            return a.SubId.CompareTo(b.SubId);
        }
    }
}
