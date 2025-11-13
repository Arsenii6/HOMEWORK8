using Persons;
using Reports;
namespace Tasks
{
    public class Task
    {
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public Person Initiator { get; set; }
        public Person Executor { get; set; }
        public TaskStatuses.TaskStatus Status { get; set; }
        public Report Report { get; set; }

        public Task(string description, DateTime deadline, Person initiator, Person executor)
        {
            Description = description;
            Deadline = deadline;
            Initiator = initiator;
            Executor = executor;
            Status = TaskStatuses.TaskStatus.Assigned;
        }
        public void StartWork()
        {
            if (Status == TaskStatuses.TaskStatus.Assigned)
            {
                Status = TaskStatuses.TaskStatus.InWork;
                Console.WriteLine($"Задача '{Description}' взята в работу исполнителем {Executor.Name}");
            }
        }
        public void DelegateTask(Person newExecutor)
        {
            Executor = newExecutor;
            Status = TaskStatuses.TaskStatus.Assigned;
            Console.WriteLine($"Задача '{Description}' делегирована {newExecutor.Name}");
        }
        public void RejectTask()
        {
            Executor = null;
            Status = TaskStatuses.TaskStatus.Assigned;
            Console.WriteLine($"Задача '{Description}' отклонена");
        }
        public void CreateReport(string reportText)
        {
            if (Status == TaskStatuses.TaskStatus.InWork && Executor != null)
            {
                Report = new Report(reportText, Executor);
                Status = TaskStatuses.TaskStatus.OnReview;
                Console.WriteLine($"Отчет по задаче '{Description}' создан и отправлен на проверку");
            }
        }
        public void ApproveReport()
        {
            if (Status == TaskStatuses.TaskStatus.OnReview && Report != null)
            {
                Status = TaskStatuses.TaskStatus.Completed;
                Console.WriteLine($"Задача '{Description}' выполнена и закрыта");
            }
        }
        public void ReturnReport()
        {
            if (Status == TaskStatuses.TaskStatus.OnReview)
            {
                Status = TaskStatuses.TaskStatus.InWork;
                Console.WriteLine($"Отчет по задаче '{Description}' возвращен на доработку");
            }
        }
    }
}
