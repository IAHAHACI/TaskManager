using System.Text.Json.Serialization;

namespace TaskManager.Core.Models
{
    public class SubTask
    {
        [JsonInclude]
        public int SubId { get; private set; }
        [JsonInclude]
        public bool SubDone { get; private set; } = false;
        [JsonInclude]
        public string SubTaskName { get; private set; }

        public SubTask(int subId)
        {
            SubTaskName = string.Empty;
            SubId = subId;
        }

        [JsonConstructor]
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
