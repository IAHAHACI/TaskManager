using TaskManager.Core;
using TaskManager.Core.Models;

namespace TaskManager.Tests;

public class TaskManagerTests
{
    [Fact]
    public void CreateTask_ValidName_ReturnsTaskId()
    {
        TaskManager.Core.TaskManager manager = new();

        int taskId = manager.CreateTask("Learn C#");
        int secondId = manager.CreateTask("Learn SQL");
        int thirdId = manager.CreateTask("Learn WPF");

        Assert.Equal(1, taskId);
        Assert.Equal(2, secondId);
        Assert.Equal(3, thirdId);
    }

    [Fact]
    public void GetTasksList_AllFilter_ReturnsAllTasks()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateTask("Learn SQL");

        List<TaskItem> tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal(2, tasks.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public void CreateTask_EmptyName_ThrowsArgumentException(string? name)
    {
        TaskManager.Core.TaskManager manager = new();

        Assert.Throws<ArgumentException>(() =>
        {
            manager.CreateTask(name);
        });
    }

    [Fact]
    public void GetTasksList_ActiveFilter_ReturnsOnlyActiveTasks()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateTask("Learn SQL");
        manager.CreateTask("Learn WPF");

        manager.MarkTaskAsDone(2);
        List<TaskItem> tasks = manager.GetTasksList(TaskFilter.Active);

        Assert.Equal(2, tasks.Count);

        Assert.Contains(tasks, task => task.Id == 1);
        Assert.Contains(tasks, task => task.Id == 3);

        Assert.DoesNotContain(tasks, task => task.Id == 2);
    }

    [Fact]
    public void DeleteTask_ReturnsListWithoutDeletedTask()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateTask("Learn SQL");
        manager.CreateTask("Learn WPF");

        manager.DeleteTask(2);

        List<TaskItem> tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal(2, tasks.Count);

        Assert.Contains(tasks, task => task.Id == 1);
        Assert.Contains(tasks, task => task.Id == 3);

        Assert.DoesNotContain(tasks, task => task.Id == 2);
    }

    [Fact]
    public void DeleteTask_NonExistingId_ReturnsFalse()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateTask("Learn SQL");

        bool result = manager.DeleteTask(99);

        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.False(result);
        Assert.Equal(2, tasks.Count);
    }

    [Fact]
    public void DeleteTask_DeletedTask_ReturnsFalse()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateTask("Learn SQL");
        manager.CreateTask("Learn WPF");

        manager.DeleteTask(2);
        bool result = manager.DeleteTask(2);

        Assert.False(result);
    }

    [Fact]
    public void DeleteTask_EmptyList_ReturnsFalse()
    {
        TaskManager.Core.TaskManager manager = new();

        bool result = manager.DeleteTask(2);

        Assert.False(result);
    }

    [Fact]
    public void CreateSubTask_ReturnsTrue()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");

        bool result = manager.CreateSubTask(1, "Learn Interfaces");

        Assert.True(result);

        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Single(tasks[0].SubTasks);

        Assert.Equal("Learn Interfaces", tasks[0].SubTasks[0].SubTaskName);
    }

    [Fact]
    public void CreateSubTask_NoExistingTaskId_ReturnsFalse()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        var result = manager.CreateSubTask(2, "Learn Interfaces");

        Assert.False(result);

        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Empty(tasks[0].SubTasks);
        Assert.Single(tasks);
    }

    [Fact]
    public void CreateSubTask_EmptyName_ThrowsArgumentException()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");

        Assert.Throws<ArgumentException>(() =>
        {
            manager.CreateSubTask(1, "");
        });
    }

    [Fact]
    public void MarkSubTaskAsDone_ReturnsTrue()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateSubTask(1, "Learn interfaces");

        bool result = manager.MarkSubTaskAsDone(1, 1);

        Assert.True(result);

        var tasks = manager.GetTasksList(TaskFilter.All);
        Assert.True(tasks[0].SubTasks[0].SubDone);
    }

    [Fact]
    public void MarkSubTaskAsDone_NonExistingId_ReturnsFalse()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateSubTask(1, "Learn interfaces");

        bool result = manager.MarkSubTaskAsDone(1, 2);

        Assert.False(result);
        var tasks = manager.GetTasksList(TaskFilter.Completed);

        Assert.Empty(tasks);

        tasks = manager.GetTasksList(TaskFilter.All);
        Assert.False(tasks[0].SubTasks[0].SubDone);
    }

    [Fact]
    public void MarkTaskAsDone_NonExistingId_ReturnsFalse()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");

        bool result = manager.MarkTaskAsDone(26);

        Assert.False(result);

        var tasks = manager.GetTasksList(TaskFilter.All);
        Assert.False(tasks[0].Done);
    }

    [Fact]
    public void MarkTaskAsDone_ExistingId_ReturnsTrue()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");

        bool result = manager.MarkTaskAsDone(1);

        Assert.True(result);

        var tasks = manager.GetTasksList(TaskFilter.All);
        Assert.True(tasks[0].Done);

        tasks = manager.GetTasksList(TaskFilter.Completed);
        Assert.Single(tasks);
    }

    [Fact]
    public void MarkTaskAsDone_TaskWithSubTasks_LeavesSubTasksNotDone()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateSubTask(1, "Learn LINQ");
        manager.CreateSubTask(1, "Learn Unit Tests");

        bool result = manager.MarkTaskAsDone(1);

        Assert.True(result);
        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.True(tasks[0].Done);
        Assert.False(tasks[0].SubTasks[0].SubDone);
        Assert.False(tasks[0].SubTasks[1].SubDone);
    }

    [Fact]
    public void CreateTask_ExistingId_AssignsCorrectId()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal("Learn C#", tasks[0].TaskName);
        Assert.Equal(1, tasks[0].Id);
    }

    [Fact]
    public void CreateTask_ExistingId_AssignsCorrectIdSecond()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Sleep sometimes");
        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal("Sleep sometimes", tasks[0].TaskName);
        Assert.Equal(1, tasks[0].Id);
    }

    [Fact]
    public void CreateTask_TwoManagers_AssignsIndependentIds()
    {
        TaskManager.Core.TaskManager firstManager = new();
        TaskManager.Core.TaskManager secondManager = new();

        firstManager.CreateTask("Learn C#");
        secondManager.CreateTask("Better learn rust");

        var firstTasks = firstManager.GetTasksList(TaskFilter.All);
        var secondTasks = secondManager.GetTasksList(TaskFilter.All);

        Assert.Equal("Learn C#", firstTasks[0].TaskName);
        Assert.Equal("Better learn rust", secondTasks[0].TaskName);
        Assert.Equal(1, firstTasks[0].Id);
        Assert.Equal(1, secondTasks[0].Id);
    }

    [Theory]
    [InlineData("Learn C#")]
    [InlineData("Learn SQL")]
    [InlineData("Learn LINQ")]
    public void CreateTask_DifferentNames_AssignsCorrectId(string task)
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask(task);
        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal(task, tasks[0].TaskName);
        Assert.Equal(1, tasks[0].Id);
    }

    [Fact]
    public void CreateTask_SameNames_AssignsCorrectId()
    {
        string task = "Learn C#";
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask(task);
        manager.CreateTask(task);
        manager.CreateTask(task);

        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal(3, tasks.Count);
        Assert.Equal(1, tasks[0].Id);
        Assert.Equal(2, tasks[1].Id);
        Assert.Equal(3, tasks[2].Id);
        Assert.All(tasks, taskItem => Assert.Equal(task, taskItem.TaskName));
    }

    [Fact]
    public void DeleteTask_CreateNewTask_AssignsCorrectId()
    {
        TaskManager.Core.TaskManager manager = new();

        manager.CreateTask("Learn C#");
        manager.CreateTask("Learn LINQ");
        manager.CreateTask("Learn SQL");
        manager.DeleteTask(2);
        manager.CreateTask("Learn LINQ");

        var tasks = manager.GetTasksList(TaskFilter.All);

        Assert.Equal(3, tasks.Count);
        Assert.Equal("Learn LINQ", tasks[2].TaskName);
        Assert.Equal(4, tasks[2].Id);
    }
}
