using System.Collections; //Персональное задание 5 / Вариант 1

namespace CSharpProject
{
    class StudentsEnumerator : IEnumerator //Класс "Интерфейс нумератора студента"
    {
        ArrayList obj;
        int current = -1;

        public StudentsEnumerator() //Конструктор по умолчанию
        {

        }
        public StudentsEnumerator(ArrayList tests, ArrayList exams) //Конструктор с параметрами
        {
            obj = new ArrayList();

            foreach (Test j in tests)
            {
                foreach (Exam e in exams)
                {
                    if (j.Name == e.Name)
                    {
                        obj.Add(j);
                        break;
                    }
                }
            }
        }

        public object Current //Текущий элемент
        {
            get
            {
                if (current < 0 || current >= obj.Count)
                {
                    throw new InvalidOperationException();
                }

                return obj[current];
            }
        }
        public bool MoveNext() //Следующий элемент
        {
            current++;
            return current < obj.Count;
        }
        public void Reset() //Обнуление
        {
            current = -1;
        }
    }
}