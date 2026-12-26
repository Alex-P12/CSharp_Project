using System.Collections; //Главный файл проекта
using System.Text;

namespace CSharpProject
{
    class Projet
    {
        static void Main ()
        {
            //Подключение кодировки (для поддержки Белорусского языка)
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            //
            //1 ЧАСТЬ
            //
            Console.WriteLine("//////////");
            Console.WriteLine("*1 ЧАСТКА*");
            Console.WriteLine("//////////\n");

            //
            //Задание 1
            //
            Student student = new Student();
            Console.WriteLine("#1. Інфармацыя пра студэнта:" + student.ToShortString());

            //
            //Задание 2
            //
            Console.WriteLine("\n\n#2. Значэнні індэксатараў:");
            Console.WriteLine("Education.Specialist: " + student[Education.Specialist]);
            Console.WriteLine("Education.Bachelor: " + student[Education.Bachelor]);
            Console.WriteLine("Education.SecondEducation: " + student[Education.SecondEducation]);
            
            //
            //Задание 3
            //
            student.Data = new
            (
                "Роберт",
                "Полл",
                new DateTime(2000, 10, 03, 02, 09, 26)
            );

            student.Education = Education.Bachelor;

            student.Group = 310;

            student.Exams = new ArrayList()
            {
                new Exam("Ахова працы", 8, new DateTime(2026, 01, 21, 08, 00, 00)),
            };

            Console.WriteLine("\n\n#3. Інфармацыя пра студэнта:" + student.ToString());

            //
            //Задание 4
            //
            Exam[] NewExam = new Exam[]
            {
                new Exam("Матэматыка", 3, new DateTime(2026, 07, 03, 08, 00, 00)),
                new Exam("ААіП", 8, new DateTime(2026, 07, 07, 08, 00, 00))
            };

            student.AddExams(NewExam);
            Console.WriteLine("\n#4. Інфармацыя пра студэнта:" + student.ToString());

            //
            //Задание 5
            //
            int n = 0, m = 0; //n - рядок | m - столбец
            string[] answer;

            Console.Write("\n#5. Увядзіце колькасць радкоў і слупкоў (прыклад: \"радок; слупок\"): ");
            answer = Console.ReadLine().Split("; ");

            n = int.Parse(answer[0]);
            m = int.Parse(answer[1]);

            Student[] arr1 = new Student[n * m]; //Одномерный массив
            Student[,] arr2 = new Student[n, m]; //Двумерный масиив
            Student[][] arr3 = new Student[n][]; //Ступенчатый массив

            //Заполнение (инициализация) массивов
            for (int j = 0; j < n * m; j++) //Одномерный
            {
                arr1[j] = new Student();
            }

            for (int j = 0; j < n; j++) //Двумерный
            {
                for (int e = 0; e < m; e++)
                {
                    arr2[j, e] = new Student();
                }
            }

            int total = 0;
            for (int j = 0; j < n; j++) //Ступенчатый
            {
                int len = m;

                //Рамерность вложенных массивов
                if (j == n - 1)
                {
                    len = (n * m) - total;
                }
                else if (j % 2 == 0)
                {
                    if (j == 0)
                    {
                        len++;
                    }
                    else
                    {
                        len += 2;
                    }
                }
                else
                {
                    len -= 2;
                }

                //Создание вложенного массива
                arr3[j] = new Student[len];

                //Заполнение (инициализация) вложенного массива
                for (int e = 0; e < len; e++)
                {
                    arr3[j][e] = new Student();
                }

                total += len;
            }

            //Выполнение операции: смена года рождения
            int StartTimer, FirstArr, SecondArr, ThirdArr;
            StartTimer = Environment.TickCount;

            for (int j = 0; j < n * m; j++) //Одномерный
            {
                arr1[j].Data.BornYear = 2007;
            }
            
            FirstArr = Environment.TickCount - StartTimer;
            StartTimer = Environment.TickCount;

            for (int j = 0; j < n; j++) //Двумерный
            {
                for (int e = 0; e < m; e++)
                {
                    arr2[j, e].Data.BornYear = 2007;
                }
            }

            SecondArr = Environment.TickCount - StartTimer;
            StartTimer = Environment.TickCount;

            for (int j = 0; j < n; j++) //Ступенчатый
            {
                for (int e = 0; e < arr3[j].Length; e++)
                {
                    arr3[j][e].Data.BornYear = 2007;
                }
            }

            ThirdArr = Environment.TickCount - StartTimer;

            //Вывод результатов
            Console.WriteLine("\nХуткасць працы масіваў:");
            Console.WriteLine("arr1[" + n * m + "] (аднамерны): " + FirstArr + " мс.");
            Console.WriteLine("arr2[" + n + "][" + m + "] (двухмерны): " + SecondArr + " мс.");
            Console.WriteLine($"arr3[{n}] [{++m}]/[{m - 2}] (ступеністы): " + ThirdArr + " мс.");

            //
            //2 ЧАСТЬ
            //
            Console.WriteLine("\n\n//////////");
            Console.WriteLine("*2 ЧАСТКА*");
            Console.WriteLine("//////////\n");

            //
            //Задание 1
            //
            Person person1 = new Person("Ганна", "Мінскі", new DateTime(2007, 12, 09, 04, 59, 42));
            Person person2 = new Person("Ганна", "Мінскі", new DateTime(2007, 12, 09, 04, 59, 42));

            Console.WriteLine("#1. person1:" + person1.ToString());
            Console.WriteLine("\nperson2:" + person2.ToString());

            Console.WriteLine($"\nperson1 == person2: {person1 == person2}");
            Console.WriteLine($"person1 != person2: {person1 != person2}");
            Console.WriteLine("person1.Equals(person2): " + person1.Equals(person2));
            Console.WriteLine("ReferenceEquals(person1, person2): " + ReferenceEquals(person1, person2));
            Console.WriteLine("\nperson1.GetHashCode(): " + person1.GetHashCode());
            Console.WriteLine("person2.GetHashCode(): " + person2.GetHashCode());

            //
            //Задание 2
            //
            Student student1 = new Student(person1, Education.Specialist, 129);

            student1.AddExams
            (
                new Exam("Ахова працы", 6, new DateTime(2026, 01, 24, 08, 00, 00)),
                new Exam("Матэматыка", 2, new DateTime(2026, 07, 06, 08, 00, 00)),
                new Exam("ААіП", 9, new DateTime(2026, 07, 07, 08, 00, 00))
            );
            student1.AddTests
            (
                new Test("Ахова працы", true),
                new Test("Матэматыка", true),
                new Test("ААіП", true),
                new Test("КПЯП", false),
                new Test("ВПП", false)
            );

            Console.WriteLine("\n\n#2. Інфармацыя пра студэнта:" + student1.ToString());

            //
            //Задание 3
            //
            Console.WriteLine("\n#3. Значэнне \"Person\" у \"Student student1\": " + student1.Data);

            //
            //Задание 4
            //
            Student copy1 = (Student)student1.DeepCopy();
            
            student1.Surname = "Майер";
            student1.Education = Education.Bachelor;
            student1.Group = 103;

            Console.WriteLine("\n\n#4. student1: " + student1.ToShortString());
            Console.WriteLine("\ncopy1: " + copy1.ToShortString());

            //
            //Задание 5
            //
            try
            {
                Console.WriteLine("\n\n#5. student1.Group = 912");
                student1.Group = 912;
            }
            catch(ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            //
            //Задание 6
            //
            Console.WriteLine("\n\n#6. Спіс ўсіх залікаў і экзаменаў:");

            foreach (object j in student1.GetLists)
            {
                Console.WriteLine(j);
            }

            //
            //Задание 7
            //
            Console.WriteLine("\n\n#7. Спіс ўсіх экзаменаў з адзнакай вышэй чым 3:");

            foreach (object j in student1.GetExamGrade(3))
            {
                Console.WriteLine(j);
            }

            //
            //Задание 8
            //
            Console.WriteLine("\n\n#8. Прадметы як са спісу залікаў, так і са спісу іспытаў:");

            foreach (object j in student1)
            {
                Console.WriteLine(j);
            }

            //
            //Задание 9
            //
            Console.WriteLine("\n\n#9. Усе здадзеныя залікі і іспыты:");

            foreach (object j in student1.GetCompletePassExams)
            {
                Console.WriteLine(j);
            }

            //
            //Задание 10
            //
            Console.WriteLine("\n\n#10. Залікі для якіх здадзены і іспыт:");

            foreach (object j in student1.GetCompletePass)
            {
                Console.WriteLine(j);
            }
        }
    }
}