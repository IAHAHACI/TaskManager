using TaskManager.Core.Models;

namespace TaskManager.Core
{
    public class TaskManager
    {
        private int nextId = 1;
        private readonly List<TaskItem> taskList = [];

        public bool CreateSubTask(int taskId, string subName)
        {
            TaskComparer comparer = new();
            taskList.Sort(comparer);
            TaskItem temp = new(taskId);
            int index = taskList.BinarySearch(temp, comparer);

            if (index < 0) return false;

            taskList[index].AddSubTask(subName);
            return true;
        }

        public int CreateTask(string? taskName)
        {
            var task = new TaskItem(taskName, nextId);
            nextId++;
            taskList.Add(task);
            return task.Id;
        }

        public List<TaskItem> GetTasksList(TaskFilter filter)
        {
            List<TaskItem> tasksToOutput = [];

            if (filter == TaskFilter.All) return new List<TaskItem>(taskList);

            foreach (var task in taskList)
            {
                switch (filter)
                {
                    case TaskFilter.Active:
                        if (!task.Done)
                        {
                            tasksToOutput.Add(task);
                        }
                        break;
                    case TaskFilter.Completed:
                        if (task.Done)
                        {
                            tasksToOutput.Add(task);
                        }
                        break;
                }
            }

            return tasksToOutput;
        }

        public bool DeleteTask(int taskNumber)
        {
            if (taskList.Count <= 0) return false;

            TaskComparer comparer = new();
            TaskItem temp = new(taskNumber);

            taskList.Sort(comparer);
            int index = taskList.BinarySearch(temp, comparer);

            if (index >= 0)
            {
                taskList.RemoveAt(index);
                return true;
            }
            return false;
        }

        private TaskItem? FindTask(int taskNumber)
        {
            TaskComparer comparer = new();
            TaskItem temp = new(taskNumber);

            taskList.Sort(comparer);
            int taskTemp = taskList.BinarySearch(temp, comparer);

            if (taskTemp < 0) return null;

            return taskList[taskTemp];
        }

        public bool MarkTaskAsDone(int taskId)
        {
            TaskItem? task = FindTask(taskId);

            if (task == null) return false;

            task.MarkAsDone();
            return true;
        }

        public bool MarkSubTaskAsDone(int taskId, int subTaskId)
        {
            SubTaskComparer subComparer = new();
            TaskItem? task = FindTask(taskId);
            if (task == null) return false;

            int subTaskIdTemp = task.SubTaskSearch(subTaskId, subComparer);
            if (subTaskIdTemp < 0) return false;

            task.SubTasks[subTaskIdTemp].MarkAsDone();
            return true;
        }
    }
}
