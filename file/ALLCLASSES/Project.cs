using Persons;
using ProjectStatuses;
namespace Projects
{
    public class Project
    {
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Person Customer { get; set; }
        public Person TeamLead { get; set; }
        public List<Tasks.Task> Tasks { get; set; }
        public ProjectStatus Status { get; set; }

        public Project(string description, DateTime startDate, DateTime endDate, Person customer, Person teamLead)
        {
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            Customer = customer;
            TeamLead = teamLead;
            Tasks = new List<Tasks.Task>();
            Status = ProjectStatus.Project;
        }
        public void CreateTask(string description, DateTime deadline, Person executor)
        {
            if (Status == ProjectStatus.Project)
            {
                var task = new Tasks.Task(description, deadline, TeamLead, executor);
                Tasks.Add(task);
                Console.WriteLine($"Создана задача: '{description}' для исполнителя {executor.Name}");
            }
            else
            {
                Console.WriteLine("Нельзя создавать задачи - проект не в статусе 'Проект'");
            }
        }
        public void StartExecution()
        {
            if (Status == ProjectStatus.Project && Tasks.Count > 0)
            {
                Status = ProjectStatus.Execution;
                Console.WriteLine($"Проект '{Description}' переведен в статус 'Исполнение'");
            }
        }
        public void CloseProject()
        {
            if (Tasks.All(t => t.Status == TaskStatuses.TaskStatus.Completed))
            {
                Status = ProjectStatus.Closed;
                Console.WriteLine($"Проект '{Description}' закрыт");
            }
            else
            {
                Console.WriteLine("Не все задачи выполнены - проект нельзя закрыть");
            }
        }
        public void CheckProjectStatus()
        {
            int completed = Tasks.Count(t => t.Status == TaskStatuses.TaskStatus.Completed);
            Console.WriteLine($"Проект: {Description}, Статус: {Status}, Выполнено задач: {completed}/{Tasks.Count}");
        }
    }
}
