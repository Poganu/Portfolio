using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasktreker
{
    public class TaskItem
    {
        public int Id;
        public string Title;
        public string Description;
        public string Category;
        public string Priority;
        public DateTime Deadline;
        public TaskItem(int id, string title, string description, string category, string priority, DateTime deadline)
        {
            Id = id;
            Title = title;
            Description = description;
            Category = category;
            Priority = priority;
            Deadline = deadline;
        }
    }
    public class TaskManager
    {

        public List<TaskItem> Tasks = new List<TaskItem>();
        public int NextId = 1;

        public void AddTask()
        {
            Console.Write("Введите название задачи: ");
            string title = Console.ReadLine();

            Console.Write("Введите описание задачи: ");
            string description = Console.ReadLine();

            Console.Write("Введите категорию: ");
            string category = Console.ReadLine();

            Console.Write("Введите приоритет: ");
            string priority = Console.ReadLine();

            Console.Write("Введите дедлайн ГГГГ-ММ-ДД: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime deadline))
            {
                Console.WriteLine("Неверный формат даты. Установлена текущая дата.");
                deadline = DateTime.Now;
            }

            TaskItem task = new TaskItem(NextId, title, description, category, priority, deadline);
            Tasks.Add(task);

            NextId++;
            Console.WriteLine("Задача успешно добавлена!");
        }
        public void removeTask(TaskItem task)
        {
            Tasks.Remove(task);
        }
        public TaskItem GetTask(int id) { return Tasks[id]; }
        public void Task_delete(int id)
        {
            removeTask(GetTask(id));
        }
        public void TaskList()
        {
            int count = Tasks.Count;
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(Tasks[i].Title);
            }
        }
        public void Tasksearch(string zadacha)
        {
            int count = Tasks.Count;
            for (int i = 0; i < count; i++)
            {
                if (Tasks[i].Title == zadacha)
                {
                    Console.WriteLine(i);
                    break;
                }
            }

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            TaskManager d = new TaskManager();
            while (true)
            {
                Console.WriteLine("1-добавить задачу, 2-список задач, 3-удалить задачу 4-поиск по названию");
                switch (Console.ReadLine())
                {
                    case "1":
                        d.AddTask();
                        break;
                    case "2":
                        d.TaskList();
                        break;
                    case "3":
                        Console.WriteLine("выбирете задачу");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine();
                        d.Task_delete(id);
                        break;
                    case "4":
                        Console.WriteLine("название задачи");
                        string zadacha = Console.ReadLine();
                        Console.WriteLine();
                        d.Tasksearch(zadacha);
                        break;

                }
                Console.WriteLine();
            }
        }
    }
}
