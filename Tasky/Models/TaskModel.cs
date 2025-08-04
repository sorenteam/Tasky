namespace Tasky.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public DateTime TaskDate { get; set; }
        public TaskLevel Level { get; set; }  
        public string Tags { get; set; }
    }

    public enum TaskLevel
    {
        Easy,
        Mid,
        Hard
    }


}
