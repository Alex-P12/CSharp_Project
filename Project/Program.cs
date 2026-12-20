using System.Text; //Главный файл проекта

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

            student.Group = 912;

            student.Exams = new Exam[]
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
        }
    }
}