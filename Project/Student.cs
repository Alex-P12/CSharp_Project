using System.Collections;

namespace CSharpProject //Персональное задание 2 / Вариант 1
{
    class Student : Person, IDateAndCopy, IEnumerable //Класс "Студент"
    {
        Education education; //Форма обучения
        int group; //Номер руппы
        ArrayList tests; //Список зачётов
        ArrayList exams; //Список экзаменов

        //Конструкторы
        public Student() //Конструктор по умолчанию + инициализация
        {
            education = Education.SecondEducation;
            group = 101;

            tests = new ArrayList();
            exams = new ArrayList();
        }
        public Student(Person Data, Education Education, int Group) //Конструктор с параметрами
        {
            name = Data.Name;
            surname = Data.Surname;
            born = Data.Born;

            education = Education;
            group = Group;

            tests = new ArrayList();
            exams = new ArrayList();
        }

        //Сеттеры и геттеры
        public Person Data //Данные
        {
            set
            {
                name = value.Name;
                surname = value.Surname;
                born = value.Born;
            }
            get
            {
                return new Person(this.name, this.surname, this.born);
            }
        }
        public Education Education //Форма обучения
        {
            set
            {
                education = value;
            }
            get
            {
                return education;
            }
        }
        public int Group //Номер группы
        {
            set
            {
                if (value <= 100 || value > 599)
                {
                    throw new ArgumentException("Памылка! Нумар групы павінен быць ад 100 (не укл.) да 599 (укл.).");
                }

                group = value;
            }
            get
            {
                return group;
            }
        }
        public ArrayList Exams //Сданные экзамены
        {
            set
            {
                exams = value;
            }
            get
            {
                return exams;
            }
        }
        public double AVGGrade //Средний балл
        {
            get
            {
                if (exams == null || exams.Count == 0)
                {
                    return 0;
                }

                double sum = 0;
                int kolvo = 0;

                foreach (Exam j in exams)
                {
                    if (j == null)
                    {
                        continue;
                    }

                    sum += j.Grade;
                    kolvo++;
                }

                return sum / kolvo;
            }
        }
        public bool this[Education index] //Индексатор формы обучения
        {
            get
            {
                if (this.education == index)
                {
                    return true;
                }

                return false;
            }
        }

        //Реализация интерфейса IEnumerable
        public IEnumerator GetEnumerator()
        {
            return new StudentsEnumerator(tests, exams);
        }

        //Итераторы
        public IEnumerable GetLists //Итератор перебора всех элементов зачётов и экзаменов
        {
            get
            {
                foreach (Test j in tests)
                {
                    yield return j;
                }
                foreach (Exam j in exams)
                {
                    yield return j;
                }
            }
        }
        public IEnumerable GetExamGrade(int grade) //Итератор поиска экзаменационной оценки выше заданной
        {
            foreach (Exam j in exams)
            {
                if (j.Grade > grade)
                {
                    yield return j;
                }
            }
        }
        public IEnumerable GetCompletePassExams //Итератор поиска сданных зачётов и экзаменов
        {
            get
            {
                foreach (Test j in tests)
                {
                    if (j.Pass == true)
                    {
                        yield return j;
                    }
                }
                foreach (Exam j in exams)
                {
                    if (j.Grade > 2)
                    {
                        yield return j;
                    }
                }
            }
        }
        public IEnumerable GetCompletePass //Итератор поиска сданных зачётов у которых сдан и экзамен
        {
            get
            {
                foreach (Test j in tests)
                {
                    if (j.Pass == true)
                    {
                        foreach (Exam e in exams)
                        {
                            if (j.Name == e.Name && e.Grade > 2)
                            {
                                yield return j;
                                break;
                            }
                        }
                    }
                }
            }
        }

        //Методы
        public void AddExams(params Exam[] arr) //Добавление элементов в массив экзамен
        {
            exams.AddRange(arr);
        }
        public void AddTests(params Test[] arr) //Добавление элеметов в массив тесты
        {
            tests.AddRange(arr);
        }

        //Переопределённые методы
        public override object DeepCopy() //Функция глубокого копирования
        {
            Student? copy = (Student)this.MemberwiseClone();

            copy.tests = new ArrayList();
            copy.exams = new ArrayList();

            foreach (Test j in tests)
            {
                copy.tests.Add(j.DeepCopy());
            }
            foreach (Exam j in exams)
            {
                copy.exams.Add(j.DeepCopy());
            }

            return copy;
        }
        public override string ToString() //Переопределённый метод вывода объекта
        {
            string info =  "\n\n*Дадзеныя*" + base.ToString() + "\nФорма вывучэння: " + education + "\nГрупа: N-" + group + "\n\n*Вынікі тэстаў*";

            foreach (Test j in tests)
            {
                info += j.ToString() + "\n";
            }

            info += "\n*Вынікі экзаменаў*";
            foreach (Exam j in exams)
            {
                info += j.ToString() + "\n";
            }

            return info;
        }
        public override string ToShortString() //Переопределённый метод урезанного вывода объекта
        {
            return "\n\n*Дадзеныя*" + base.ToString() + "\nФорма вывучэння: " + education + "\nГрупа: N-" + group + "\nСярэдні бал: " + AVGGrade;
        }
    }
}