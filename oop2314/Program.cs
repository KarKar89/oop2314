using System;
using System.Collections.Generic;

//Обобщение (generic) - Параметр типа позволяющий
//работать с известным типом <Т>

//Ограничекние обобщенного параметра - where инструкция, какие типы допускаются
//в параметр типа

//Ссылочный тип - тип,  классы, интерфейсы, делегаты, массивы
//переменные которые хранят не занчение а ссылку на объект

//Тип значение - это все структуры struct, приметивы - int, double, bool, char. Перечисления - enum а так же record struct

// Nallable reference types - механизм анализа потока.

public abstract class Autor
{
    public int Id { get; set; }
    public override string ToString()
    {
        return ($"{GetType().Name} #{Id}");
    }

}

public class Player : Autor
{
    public string Username { get; set; } = "Безымянный";
}
public class Item : Autor
{
    public string Title { get; set; } = "Предмет";
}

public struct Coordinate
{
    public int X;
    public int Y;
}

public class Repository<T> where T: Autor

    //Объявляем обобщенный (generic) класс
    //храним объекты любого типа обязательно должен быть классом Autor
    //Можем обращятся к свойствам Autor
{
    private readonly Dictionary<int, T> _items = new Dictionary<int, T>();
    //readonly - поле: присвоить можно только в конструкторе или при объявлении 

    public void Add(T item)
        // публичный метод доюаления. возвращает void - ничего не отдает наружу,
    {
        //Проверка на null возможна, потому что Т - ссылочный тип
        if (item == null)
            throw new ArgumentNullException(nameof (item));
        //throw - оператор, который запускает мехфнизм исключений.
        //nameof - указания на имя переменной параметра
        //через nameof - стандартная валидация аргумента в с#
        _items[item.Id] = item;
        // Кладем автора в словарь: ключ - его Id. 
        //Это индексатор словаря: если автора с таким Id еще нет - он дабавится; если уже есть - старое значение молча перезапишется новым.
    }
    public bool TryGet(int id, out T result)
    {
        return _items.TryGetValue(id, out result);
        // TryGetValue(id, out result) - это безопасный способ
    }
    public Tsub FindAs<Tsub>(int id) where Tsub : class
    {
        if (_items.TryGetValue(id, out T found))
        {
            return found as Tsub; //Вернет null, если невозможно
        }
        return null;
    }
    //Явный контракт: метод может вернуть null - поэтому Т?
    public T? FindOrNull(int id)
    {
        return _items.TryGetValue(id, out T found) ? found : null;
    }
    public int Count => _items.Count;
}
