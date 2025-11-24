namespace Classroom_manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List of tools that should be taught during the education
            Tool[] toolCatalog = new Tool[]
            {
                new Tool{Name ="C#", Description = "Basic programing", Difficulty=5 },
                new Tool{Name = "Git", Description="Source controll", Difficulty=5 },
                new Tool{Name ="SQL", Description ="Relation database", Difficulty=5 },
                new Tool{Name="Debugging", Description="Solve problem", Difficulty=5 },
                new Tool{Name="Javascript", Description="Poop", Difficulty=5}
            };

            //List of students, was empty, now contains mockdata
            List<Student> students = new List<Student>
            {
                new Student {Name ="Emma", IsPresent=false, ProgramingLevel = 0, Tools= new List<Tool>() },
                new Student {Name="Linda", IsPresent=false, ProgramingLevel =0, Tools=new List<Tool>() },
                new Student {Name="Felicia", IsPresent=false, ProgramingLevel =0, Tools=new List<Tool>()},
                new Student {Name="Sebastian", IsPresent=false, ProgramingLevel=0, Tools=new List<Tool>()}
            };

            List<Student> dotnetCloud24 = new List<Student>
            {
                new Student {Name="Josef", IsPresent=false, ProgramingLevel=0, Tools= new List<Tool>() },
                new Student{Name="Million", IsPresent=false, ProgramingLevel=0, Tools=new List<Tool>() }

            };

            List<Student> java25 = new List<Student>
            {
                new Student{Name="Kalle", IsPresent=false, ProgramingLevel=0, Tools=new List<Tool>()},
                new Student {Name="Ahmed", IsPresent=false, ProgramingLevel=0, Tools=new List<Tool>()}
            };

            bool running = true;
            while (running)
            {

                Console.Clear();

                Console.WriteLine("\n--- KLASSRUMSSIMULATORN ---\n");
                Console.WriteLine("[1] Add student");
                Console.WriteLine("[2] Take attendence");
                Console.WriteLine("[3] Run lecture (Coose tool)");
                Console.WriteLine("[4] Show Student list");
                Console.WriteLine("[5] Show induvidual Student details");
                Console.WriteLine("[6] Reset attencence list");
                Console.WriteLine("[7] Exit program");
                Console.Write("\nOption: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        ClassRoomHelper.AddStudent(students);
                        break;
                    case 2:
                        ClassRoomHelper.MarkAttendance(students);
                        break;
                    case 3:
                        ClassRoomHelper.RunLesson(students, toolCatalog);
                        break;
                    case 4:
                        ClassRoomHelper.PrintRoster(students);
                        break;
                    case 5:
                        ClassRoomHelper.ShowStudentDetails(students);
                        break;
                    case 6:
                        ClassRoomHelper.ResetAttendance(students);
                        break;
                    case 7:
                        Console.WriteLine("Exit");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;

                }
            }

        }
    }
}
