using System;

//обобщение (путукуешс) - параметр типа , позволяющие 
//работать с известными типами <T>

//Ограничение обобщенного параметра - where интрукция, какие типы 
//допускается в параметр типа

//Ссылочный тип - классы, интерфейсы, делегаты,массивы
//переменные которые хранят не знаение ,а ссылку на объект

//типа значения - это все структры struct, примитивы - int, double,
//bool, char.Персечение - enum, а так же record struct


//Nullable reference types - механизм анализа потока

using System.Numerics;
using System.Security.Cryptography.X509Certificates;

public abstract class Author
{
    public int Id { get; set; }
    public override string ToString()
    {
        return ($"{GetType}");
    }
}
public class Player : Author
{
    public string Username { get; set; } = "Безымянный";

}
public class Item : Author
{
    public string Tittle { get; set; } = "Предмет";
}

class coordinate
{
    public int X;
    public int Y;
}

public class Repository <T> where T: Author
{
    private readonly Dictionary<int, T> _items = new Dictionary<int, T>();
    //readonly-поле:присвоитьможно только в конструкторе или при объявлении
    //Приватное поле - словарь, где ключ int (будет хранить Id автора )

    public void Add(T item)
    //Публичный метод добавления.
    //Возращение void - ничего не отдает наружу
    //Просто кладет элементы в словарь
    {
        //проверка на null возможно, потому что T - ссылочный тип
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        //throw - оператор, который запускает механизм исключений
        //nameof - указание на имя переменной параметр
        //Это генерация исключения ArgumentException  с именем параметр
        //Через nameof - стандартная валедация аргумента в C#
        _items[item.Id] = item;
    }
    public bool TryGet(int id, out T result)
    {
        return _items.TryGetValue(id, out result);
    }
        //return _items.TryGetValue(id, out T result); - это безопасный способ
        //достать значение из Dictonary
         public Tsub FindAs<Tsub>(int id) where Tsub : class
             {
                if(_items.TryGetValue(id, out T found))
                {
                    return found as Tsub;
                }
                return null;
             }
            public T? FindOrNull(int id)
    {
        return _items.TryGetValue(id, T found) ? found : null;
    }
    public int Count => _items.Count; 
  }

public static class Program 
{
    public static void Main()
    {
        var players = new Repository<Player>();
        players.Add(new Player { Id = 1, Username = "ShadowFox" });
        players.Add(new Player { Id = 1, Username = "Spanch-Bob" });

        var items = new Repository<Item>();
        items.Add(new Item { Id = 10, Title = "Плазменый рюкзак" });
        if(players.TryGet(1, out Player player))
            Console.WriteLine($"Найден: {player}({player.Username})");
        //findorNull пишет что может вернуть Null
        //пожтому компилятор пишет проверки преред использование
        Player? maybe = players.FindOrNull(99);
        Console.WriteLine(maybe is null ? "Игрок не найден" : maybe Username);
        //А это не скомпелируется
        Item? item = item.FindAs,
    }
}