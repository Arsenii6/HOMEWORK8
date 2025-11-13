using Persons;
using Projects;

class Program
{
    static void Main(string[] args)
    {
        var team = new List<Person>
        {
            new Person("Анна", "Тимлид"),
            new Person("Борис", "Разработчик"),
            new Person("Виктор", "Разработчик"),
            new Person("Галина", "Тестировщик"),
            new Person("Дмитрий", "Дизайнер"),
            new Person("Елена", "Аналитик"),
            new Person("Жанна", "Разработчик"),
            new Person("Зоя", "Тестировщик"),
            new Person("Игорь", "Разработчик"),
            new Person("Ксения", "Дизайнер")
        };
        var customer = new Person("ООО 'ТехноСистемы'", "Заказчик");
        var project = new Project(
            "Разработка мобильного приложения",
            DateTime.Now,
            DateTime.Now.AddMonths(3),
            customer,
            team[0] 
        );
        Console.WriteLine("===СОЗДАНИЕ ПРОЕКТА И ЗАДАЧ===");
        project.CreateTask("Проектирование архитектуры", DateTime.Now.AddDays(10), team[1]);
        project.CreateTask("Разработка UI", DateTime.Now.AddDays(20), team[4]);
        project.CreateTask("Бэкенд разработка", DateTime.Now.AddDays(25), team[2]);
        project.CreateTask("Тестирование функционала", DateTime.Now.AddDays(30), team[3]);
        project.CreateTask("Интеграция API", DateTime.Now.AddDays(15), team[6]);
        project.CreateTask("Оптимизация производительности", DateTime.Now.AddDays(35), team[8]);
        project.CreateTask("Документация", DateTime.Now.AddDays(40), team[5]);
        project.StartExecution();
        Console.WriteLine("\n===РАБОТА С ЗАДАЧАМИ===");
        var tasks = project.Tasks;
        tasks[0].StartWork();
        tasks[2].DelegateTask(team[8]);
        tasks[3].RejectTask();
        project.CreateTask("Тестирование функционала", DateTime.Now.AddDays(30), team[7]);
        tasks[0].CreateReport("Архитектура спроектирована, использованы микросервисы");
        tasks[0].ApproveReport();
        Console.WriteLine("\n===СТАТУС ПРОЕКТА===");
        project.CheckProjectStatus();
        Console.WriteLine("\n===РАСПРЕДЕЛЕНИЕ ЗАДАЧ===");
        foreach (var person in team)
        {
            int personTasks = tasks.Count(t => t.Executor?.Name == person.Name);
            Console.WriteLine($"{person.Name} ({person.Role}): {personTasks} задач");
        }
    }
}
