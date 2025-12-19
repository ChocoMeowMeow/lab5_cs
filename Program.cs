using System;
using System.Collections;
using System.Collections.Generic;

public class MyMatrix //задание 1
{
    private double[,] matrix; //двумерный массив (строка, столбец)
    public int Rows;
    public int Columns;

    public MyMatrix(int Rows, int Columns, double minValue, double maxValue)
    { //конструктор
        if (Rows <= 0 || Columns <= 0)
            throw new ArgumentException("Количество строк и столбцов должно быть положительным числом");
        matrix = new double[Rows, Columns];
        this.Rows = Rows;
        this.Columns = Columns;
        Fill(minValue, maxValue);
    }

    public void Fill(double minValue, double maxValue)
    {
        Random random = new Random();
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                matrix[i, j] = minValue + (maxValue - minValue) * random.NextDouble();
            }
        }
    }

    public void ChangeSize(int newRows, int newColumns, double minValue, double maxValue)
    {
        if (newRows <= 0 || newColumns <= 0)
            throw new ArgumentException("Новый размер должен быть положительным числом");
        double[,] newMatrix = new double[newRows, newColumns];
        Random random = new Random();
        for (int i = 0; i < newRows; i++)
        {
            for (int j = 0; j < newColumns; j++)
            {
                if (i < Rows && j < Columns)
                {
                    newMatrix[i, j] = matrix[i, j];
                }
                else
                {
                    newMatrix[i, j] = minValue + (maxValue - minValue) * random.NextDouble();
                }
            }
        }
        matrix = newMatrix;
        Rows = newRows;
        Columns = newColumns;
    }

    public void ShowPartialy(int startRow, int endRow, int startColumn, int endColumn)
    {
        if (startRow < 0 || endRow >= Rows || startColumn < 0 || endColumn >= Columns || startRow > endRow || startColumn > endColumn)
            throw new ArgumentException("Неверные границы для вывода части матрицы");
        for (int i = startRow; i <= endRow; i++)
        {
            for (int j = startColumn; j <= endColumn; j++)
            {
                Console.Write($"{matrix[i, j]:F2}\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    public void Show()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                Console.Write($"{matrix[i, j]:F2}\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    public double this[int row, int column]
    {
        get
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
                throw new IndexOutOfRangeException("Индекс находится вне границ матрицы");
            return matrix[row, column];
        }
        set
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
                throw new IndexOutOfRangeException("Индекс находится вне границ матрицы");
            matrix[row, column] = value;
        }
    }
}

public class MyList<T> : IEnumerable<T>
{
    private T[] items;
    private int count;
    private int capacity;
    public MyList() // Конструкторы
    {
        capacity = 4;
        items = new T[capacity];
        count = 0;
    }
    public MyList(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Емкость не может быть отрицательной");

        capacity = initialCapacity;
        items = new T[capacity];
        count = 0;
    }

    public int Count // Свойства для получения количества элементов и ёмкости
    {
        get { return count; }
    }
    public int Capacity
    {
        get { return capacity; }
    }

    public void Add(T item)  // Метод добавления элемента
    {
        if (count == capacity) // Если массив заполнен, увеличиваем его размер
        {
            IncreaseCapacity();
        }
        items[count] = item;
        count++;
    }

    private void IncreaseCapacity() // Увеличение емкости массива
    {
        capacity = Math.Max(4, capacity * 2);
        T[] newItems = new T[capacity];
        for (int i = 0; i < count; i++)
        {
            newItems[i] = items[i];
        }
        items = newItems;
    }

    public T this[int index] // Индексатор
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс находится вне границ списка");
            return items[index];
        }
        set
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс находится вне границ списка");
            items[index] = value;
        }
    }

    // Реализация IEnumerable<T> для поддержки foreach
    public IEnumerator<T> GetEnumerator() //обобщенный GetEnumerator()
    {
        for (int i = 0; i < count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() //необобщенный GetEnumerator()
    {
        return GetEnumerator();
    }
}

//задание 3
public class MyDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
{
    private KeyValuePair<TKey, TValue>[] items;
    private int count;
    private int capacity;

    public MyDictionary() // Конструкторы
    {
        capacity = 4;
        items = new KeyValuePair<TKey, TValue>[capacity];
        count = 0;
    }
    public MyDictionary(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Емкость не может быть отрицательной");

        capacity = initialCapacity;
        items = new KeyValuePair<TKey, TValue>[capacity];
        count = 0;
    }

    public int Count // Свойства для получения количества элементов и ёмкости
    {
        get { return count; }
    }
    public int Capacity
    {
        get { return capacity; }
    }

    public void Add(TKey key, TValue value) // Метод добавления элемента
    {
        for (int i = 0; i < count; i++)
        {
            if (Equals(items[i].Key, key))
                throw new ArgumentException($"Ключ '{key}' уже существует");
        }
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2); // Увеличение размера массива
        }

        items[count] = new KeyValuePair<TKey, TValue>(key, value);
        count++;
    }

    public TValue this[TKey key] // Индексатор
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(items[i].Key, key))
                    return items[i].Value;
            }
            throw new KeyNotFoundException($"Ключ '{key}' не найден");
        }
        set
        {  // Ищем существующий ключ
            for (int i = 0; i < count; i++)
            {
                if (Equals(items[i].Key, key))
                {
                    items[i] = new KeyValuePair<TKey, TValue>(key, value);
                    return;
                }
            }
            Add(key, value); // Если ключ не найден - добавляем новый
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() // Поддержка foreach
    {
        for (int i = 0; i < count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {  //тест 1
        Console.WriteLine("--- тест задания 1 ---");
        Console.WriteLine("Введите минимальное значение для случайных чисел: (5)");
        double minValue = 5;
        Console.WriteLine("Введите максимальное значение для случайных чисел: (50)");
        double maxValue = 50;

        MyMatrix matrix = new MyMatrix(3, 4, minValue, maxValue);
        Console.WriteLine("\nИсходная матрица 3x4:");
        matrix.Show();

        // Демонстрация частичного вывода
        Console.WriteLine("Демонстрация частичного вывода:");
        matrix.ShowPartialy(0, 1, 1, 3);

        // Демонстрация изменения размера
        Console.WriteLine("Увеличиваем матрицу до 4x5:");
        matrix.ChangeSize(4, 5, minValue, maxValue);
        matrix.Show();

        // Демонстрация перезаполнения
        Console.WriteLine("Перезаполняем матрицу:");
        matrix.Fill(minValue, maxValue);
        matrix.Show();

        Console.WriteLine("Демонстрация индексатора:");
        Console.WriteLine($"matrix[0,0] = {matrix[0, 0]:F2}");
        matrix[0, 0] = 10.00;
        Console.WriteLine($"После изменения matrix[0,0] = {matrix[0, 0]:F2}");
        Console.WriteLine();

        //тест 2
        Console.WriteLine("--- тест задания 2 ---");
        Console.WriteLine("Создание и добавление элементов:");
        MyList<int> numbers = new MyList<int>();
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Add(40);
        numbers.Add(50);

        foreach (var number in numbers)
        {
            Console.Write(number + " ");
        }
        Console.WriteLine("\n");

        Console.WriteLine("Работа с индексатором:");
        Console.WriteLine($"numbers[0] = {numbers[0]}");
        Console.WriteLine($"numbers[3] = {numbers[3]}");

        numbers[1] = 25;
        Console.WriteLine("После изменения numbers[1] = 25:");
        foreach (var number in numbers)
        {
            Console.Write(number + " ");
        }
        Console.WriteLine("\n");

        Console.WriteLine("Инициализатор коллекции:");
        MyList<string> fruits = new MyList<string>
        {
            "груша",
            "апельсин",
            "яблоко"
        };

        foreach (var f in fruits)
        {
            Console.WriteLine(f);
        }
        Console.WriteLine();


        //тест 3
        Console.WriteLine("--- тест задания 3 ---");
        MyDictionary<string, int> dict = new MyDictionary<string, int>();
        dict.Add("яблоко", 10);
        dict.Add("банан", 5);

        Console.WriteLine(dict["яблоко"]);
        dict["банан"] = 7;
        dict["апельсин"] = 3;

        foreach (var pair in dict)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
        Console.WriteLine($"Всего элементов: {dict.Count}");
    }
}



