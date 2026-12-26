namespace CSharpProject //Персональное задание 1 / Вариант 1
{
    enum Education //Перечисление "Образование"
    {
        Specialist,
        Bachelor,
        SecondEducation
    }
    class Exam : IDateAndCopy//Класс "Экзамен"
    {
        //Конструкторы
        public Exam() //Конструктор по умолчанию + инициализация
        {
            Name = "ААіП";
            Grade = 8;
            Date = new DateTime(2026, 07, 07);
        }
        public Exam(string? name, int grade, DateTime date) //Конструктор с параметрами
        {
            Name = name;
            Grade = grade;
            Date = date;
        }

        //Сеттеры и геттеры
        public string? Name //Название
        {
            set;
            get;
        }
        public int Grade //Оценка
        {
            set;
            get;
        }
        public DateTime Date //Дата проведения
        {
            set;
            get;
        }

        //Методы
        public object DeepCopy() //Функция глубокого копирования
        {
            return new Exam(this.Name, this.Grade, this.Date);
        }
        public override string ToString() //Переопределённый метод вывода объекта
        {
            return "\nНазва: " + Name + "\nАдзнака: " + Grade + "\nДата: " + Date;
        }
    }
}