namespace CSharpProject //Персональное задание 2 / Вариант 1
{
    class Student //Класс "Студент"
    {
        Person? data; //Данные
        Education education; //Форма обучения
        int group; //Номер руппы
        Exam[]? exams; //Сданные экзамены

        //Конструкторы
        public Student() //Конструктор по умолчанию
        {
            data = new Person();
            education = Education.SecondEducation;
            group = 0;
            exams = new Exam[0];
        }
        public Student(Person? Data, Education Education, int Group, Exam[]? Exams) //Конструктор с параметрами
        {
            data = Data;
            education = Education;
            group = Group;
            exams = Exams;
        }

        //Сеттеры и геттеры
        public Person? Data //Данные
        {
            set
            {
                data = value;
            }
            get
            {
                return data;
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
                group = value;
            }
            get
            {
                return group;
            }
        }
        public Exam[]? Exams //Сданные экзамены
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
                if (exams == null || exams.Length == 0)
                {
                    return 0;
                }

                double sum = 0;

                foreach (Exam j in exams)
                {
                    if (j == null)
                    {
                        continue;
                    }

                    sum += j.Grade;
                }

                return sum / exams.Length;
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

        //Методы
        public void AddExams(params Exam[] arr) //Добавление элементов в массив экзамен
        {
            Exam[] templ = new Exam[exams.Length + arr.Length];

            Array.Copy(exams, templ, exams.Length);
            Array.Copy(arr, 0, templ, exams.Length, arr.Length);

            exams = templ;
        }
        public override string ToString() //Перегруженый метод вывода объекта
        {
            string info =  "\n\n*Дадзеныя*" + data + "\nФорма вывучэння: " + education + "\nГрупа: N-" + group + "\n\n*Вынікі экзаменаў*";

            foreach (Exam j in exams)
            {
                info += j.ToString() + "\n";
            }

            return info;
        }
        public string ToShortString() //Виртуальный метод урезанного вывода объекта
        {
            return "\n\n*Дадзеныя*" + data + "\nФорма вывучэння: " + education + "\nГрупа: N-" + group + "\nСярэдні бал: " + AVGGrade;
        }
    }
}