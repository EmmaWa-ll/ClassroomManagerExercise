namespace Classroom_manager
{
    //Case 1
    public static class ClassRoomHelper
    {
        public static void AddStudent(List<Student> students)
        {
            Console.Write("\nEnter Student name: ");
            string name = Console.ReadLine();

            Console.Write("Enter start level: ");
            int level = int.Parse(Console.ReadLine());

            //This adds a new student 
            Student s = new Student
            {

                Name = name,
                ProgramingLevel = level,
                IsPresent = false,
                Tools = new List<Tool>()
            };
            students.Add(s);
            Console.WriteLine($"Student {name} was added ti the list");

            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
        }

        //Case 2
        public static void MarkAttendance(List<Student> students)
        {

            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list, press any list to continue.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Is this student present? Yes/No ");
            for (int i = 0; i < students.Count; i++)
            {
                Console.Write($"{i + 1}. {students[i].Name}: ");
                string response = Console.ReadLine();
                students[i].IsPresent = (response == "yes" || response == "YES" || response == "Yes");

            }
            Console.WriteLine("Attendance updated, press any key to continue.");
            Console.ReadKey();
        }

        //Case 3
        public static void RunLesson(List<Student> students, Tool[] toolList)
        {

            if (students.Count == 0)
            {
                Console.WriteLine("No students was found, press any key to continue.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Choose todays topic");
            for (int i = 0; i < toolList.Length; i++)
            {
                Tool t = toolList[i];
                Console.WriteLine($"[{i + 1}]. {t.Name} {t.Difficulty} - {t.Description}");
            }

            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine());

            Tool choosenTool = toolList[choice - 1];  //Om användaren skriver 1 så väljer den de första i arrayen () det som står på plats 0
            int level = 5;
            int presentCount = 0;


            foreach (Student s in students)
            {
                if (s.IsPresent)
                {
                    presentCount++;
                    s.ProgramingLevel += level;
                    s.LearnTool(choosenTool);
                }
            }

            if (presentCount > 0)
            {
                Console.WriteLine($"Lecture is finished in {choosenTool.Name}, {presentCount} taught. All attended students have been updated!");
            }
            else
            {
                Console.WriteLine("No students attended!");
            }

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        //Case 4
        public static void PrintRoster(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list");
                return;  //istället för else om det bara ska gå tillbaka til mwnyn
            }

            Console.WriteLine("=== CLASSLIST ===");

            for (int i = 0; i < students.Count; i++)
            {
                var s = students;
                Console.WriteLine($"{i + 1}. {s[i].Name} | Level: {s[i].ProgramingLevel}/100 | Present: {s[i].IsPresent} ");

            }
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
        }

        //Case 5
        public static void ShowStudentDetails(List<Student> students)
        {

            if(students.Count == 0)
            {
                Console.WriteLine("No studens in the list. Press any key to continue.");
                Console.ReadKey();
                return;
            }

            for(int i = 0; i< students.Count; i++)
            {
                Console.WriteLine($"[{i + 1}]. {students[i].Name} ");
            }

            Console.Write("Choose student: ");
            int pick = int.Parse(Console.ReadLine());

            Student s = students[pick - 1];

            Console.WriteLine("=== Student Details===");
            Console.WriteLine($"Name: {s.Name}");
            Console.WriteLine($"Programming level: {s.ProgramingLevel}/100");
            Console.WriteLine("Tools: ");
                
            if(s.Tools.Count == 0)
            {
                Console.WriteLine("No ools yet");
            }
            else
            {
                foreach(Tool t in s.Tools)
                {
                    Console.WriteLine($" - {t.Name} (Difficulty: {t.Difficulty}) - {t.Description}");
                }
            }
            Console.WriteLine("==============================");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();

        }

        //case 6 
        public static void ResetAttendance(List<Student> students)
        {
            foreach (Student student in students)
            {
                student.IsPresent = false;
            }
            Console.WriteLine("Attendance was reset, press any key to continue");
            Console.ReadKey();
        }
    }
}
