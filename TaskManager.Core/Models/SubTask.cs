namespace TaskManager.Core.Models
{
    public class SubTask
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
}
