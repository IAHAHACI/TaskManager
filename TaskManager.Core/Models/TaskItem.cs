using System.Text.Json.Serialization;
using TaskManager.Core;

namespace TaskManager.Core.Models
{
    public class TaskItem
    {
        [JsonInclude]
        public int Id { get; private set; }
        [JsonInclude]
        public bool Done { get; private set; } = false;
        [JsonInclude]
        public string TaskName { get; private set; }
        [JsonInclude]
        public DateTime DateOfCreation { get; private set; }
        [JsonInclude]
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

        internal int SubTaskSearch(int subTaskId, SubTaskComparer comparer)
        {
            SubTask temp = new(subTaskId);
            subTasksList.Sort(comparer);
            int subTaskNumTemp = subTasksList.BinarySearch(temp, comparer);
            return subTaskNumTemp;
        }
    }
}
