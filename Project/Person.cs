namespace CSharpProject //Общее задание
{
    class Person //Класс "Человек"
    {
        string? name; //Имя
        string? surname; //Фамилия
        DateTime born; //Дата рождения

        //Конструкторы
        public Person () //Конструктор по умолчанию + инициализация
        {
            name = "Статычны запіс";
            surname = "Статычны запіс";
            born = DateTime.Now;
        }
        public Person (string? n, string? s, DateTime b) //Конструктор с параметрами
        {
            name = n;
            surname = s;
            born = b;
        }

        //Сеттеры и геттеры
        public string? Name //Имя
        {
            set
            {
                name = value;
            }
            get
            {
                return name;
            }
        }
        public string? Surname //Фамилия
        {
            set
            {
                surname = value;
            }
            get
            {
                return surname;
            }
        }
        public DateTime Born //Дата рождения
        {
            set
            {
                born = value;
            }
            get
            {
                return born;
            }
        }
        public int BornYear //Год рождения
        {
            set
            {
                born = new DateTime(value, born.Month, born.Day);
            }
            get
            {
                return born.Year;
            }
        }

        //Методы
        public override string ToString() //Перегруженый метод вывода объекта
        {
            return "\nІмя: " + name + "\nФамілія: " + surname + "\nДата нараджэння: " + born;
        }
        public virtual string ToShortString() //Виртуальный метод урезанного вывода объекта
        {
            return "\nІмя: " + name + "\nФамілія: " + surname;
        }
    }
}