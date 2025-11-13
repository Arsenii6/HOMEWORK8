using Persons;
namespace Reports
{
    public class Report
    {
        public string Text { get; set; }
        public DateTime CompletionDate { get; set; }
        public Person Executor { get; set; }

        public Report(string text, Person executor)
        {
            Text = text;
            CompletionDate = DateTime.Now;
            Executor = executor;
        }
    }
}
