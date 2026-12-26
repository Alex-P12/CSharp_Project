namespace CSharpProject //Персональное задание 3 / Вариант 1
{
    interface IDateAndCopy //Интерфейс "Дата и копия"
    {
        object DeepCopy(); //Функция глубокого копирования
        DateTime Date //Сеттер и геттер даты
        {
            set;
            get;
        }
    }
}