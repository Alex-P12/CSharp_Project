namespace CSharpProject //Общее задание
{
    class Person : IDateAndCopy //Класс "Человек"
    {
        protected string? name; //Имя
        protected string? surname; //Фамилия
        protected DateTime born; //Дата рождения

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
        public DateTime Born //Дата рождения (со временем)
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
        public DateTime Date //Дата рождения
        {
            set
            {
                born = value.Date;
            }
            get
            {
                return born.Date;
            }
        }

        //Прегрузки
        public static bool operator ==(Person? obj1, Person? obj2) //Перегрузка оператора сравнения
        {
            if (ReferenceEquals(obj1, obj2) == true)
            {
                return true;
            }
            else if (obj1 is null || obj2 is null)
            {
                return false;
            }

            return obj1.Equals(obj2);
        }
        public static bool operator !=(Person? obj1, Person? obj2) //Перегрузка инвертированного оператора сравнения
        {
            return !(obj1 == obj2);
        }

        //Переопределённые методы
        public override bool Equals(object? obj) //Переопределённый метод Equals()
        {
            if (obj is Person templ)
            {
                return this.name == templ.name && this.surname == templ.surname && this.born == templ.born;
            }

            return false;
        }
        public override int GetHashCode() //Переопределённый метод GetHashCode()
        {
            return HashCode.Combine(this.name, this.surname, this.born);
        }
        public override string ToString() //Переопределённый метод вывода объекта
        {
            return "\nІмя: " + name + "\nФамілія: " + surname + "\nДата нараджэння: " + born;
        }

        //Виртуальные методы
        public virtual object DeepCopy() //Функция глубокого копирования
        {
            return new Person(this.name, this.surname, this.born);
        }
        public virtual string ToShortString() //Виртуальный метод урезанного вывода объекта
        {
            return "\nІмя: " + name + "\nФамілія: " + surname;
        }
    }
}