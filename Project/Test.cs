namespace CSharpProject //Персональное задание 4 / Вариант 1
{
    class Test //Класс "Тест"
    {
        //Сеттеры и геттеры
        public string Name //Название предмета
        {
            set;
            get;
        }
        public bool Pass //Зачёт
        {
            set;
            get;
        }

        //Конструкторы
        public Test() //Конструктор по умолчанию + инициализация
        {
            Name = "Лабараторная работа 3";
            Pass = false;
        }
        public Test(string name, bool pass) //Конструктор с параметрами
        {
            Name = name;
            Pass = pass;
        }

        //Методы
        public object DeepCopy() //Функция глубокого копирования
        {
            return new Test(this.Name, this.Pass);
        }
        public override string ToString() //Переопределённый метод вывода объекта
        {
            return "\nПрадмет: " + Name + "\nЗалік: " + Pass;
        }
    }
}