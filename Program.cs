using System;
using System.Collections.Generic;
using System.Linq;

// 1. Приоритетная очередь
public class PriorityQueue<T>
{
    private List<(T item, int priority)> elements = new List<(T, int)>();

    public int Count => elements.Count;

    public void Enqueue(T item, int priority)
    {
        int index = 0;
        while (index < elements.Count && elements[index].priority <= priority)
        {
            index++;
        }
        elements.Insert(index, (item, priority));
    }

    public T Dequeue()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("Очередь пуста");

        var item = elements[0].item;
        elements.RemoveAt(0);
        return item;
    }

    public T Peek()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("Очередь пуста");

        return elements[0].item;
    }

    public List<T> FindByPriority(int priority)
    {
        return elements
            .Where(x => x.priority == priority)
            .Select(x => x.item)
            .ToList();
    }

    public bool Remove(T item)
    {
        var elementToRemove = elements.FirstOrDefault(x => x.item.Equals(item));
        if (!elementToRemove.Equals(default((T, int))))
        {
            return elements.Remove(elementToRemove);
        }
        return false;
    }

    
    public int RemoveAll(T item)
    {
        int removedCount = elements.RemoveAll(x => x.item.Equals(item));
        return removedCount;
    }

    
    public bool ChangePriority(T item, int newPriority)
    {
       
        var itemsToChange = elements.Where(x => x.item.Equals(item)).ToList();

        if (itemsToChange.Count == 0)
            return false;

        
        elements.RemoveAll(x => x.item.Equals(item));

        
        foreach (var element in itemsToChange)
        {
            Enqueue(item, newPriority);
        }

        return true;
    }

    public void Display()
    {
        if (elements.Count == 0)
        {
            Console.WriteLine("Очередь пуста");
            return;
        }

        Console.WriteLine("Элементы приоритетной очереди:");
        foreach (var element in elements)
        {
            Console.WriteLine($"  Элемент: {element.item}, Приоритет: {element.priority}");
        }
    }
}

// 2. Обычная очередь 
public class CustomQueue<T>
{
    private LinkedList<T> elements = new LinkedList<T>();

    public int Count => elements.Count;

    public void Enqueue(T item)
    {
        elements.AddLast(item);
    }

    public T Dequeue()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("Очередь пуста");

        T item = elements.First.Value;
        elements.RemoveFirst();
        return item;
    }

    public T Peek()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("Очередь пуста");

        return elements.First.Value;
    }

    public bool Contains(T item)
    {
        return elements.Contains(item);
    }

    public bool Remove(T item)
    {
        return elements.Remove(item);
    }

    public void Display()
    {
        if (elements.Count == 0)
        {
            Console.WriteLine("Очередь пуста");
            return;
        }

        Console.WriteLine("Элементы очереди: " + string.Join(" -> ", elements));
    }
}

// 3. Стек
public class CustomStack<T>
{
    private List<T> elements = new List<T>();

    public int Count => elements.Count;

    public void Push(T item)
    {
        elements.Add(item);
    }

    public T Pop()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("Стек пуст");

        T item = elements[elements.Count - 1];
        elements.RemoveAt(elements.Count - 1);
        return item;
    }

    public T Peek()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("Стек пуст");

        return elements[elements.Count - 1];
    }

    public bool Contains(T item)
    {
        return elements.Contains(item);
    }

    public bool Remove(T item)
    {
        return elements.Remove(item);
    }

    public void Display()
    {
        if (elements.Count == 0)
        {
            Console.WriteLine("Стек пуст");
            return;
        }

        Console.WriteLine("Элементы стека (вершина сверху):");
        for (int i = elements.Count - 1; i >= 0; i--)
        {
            Console.WriteLine($"  {elements[i]}");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Управление структурами данных ===");

        while (true)
        {
            Console.WriteLine("\nВыберите структуру данных:");
            Console.WriteLine("1. Приоритетная очередь");
            Console.WriteLine("2. Обычная очередь");
            Console.WriteLine("3. Стек");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ManagePriorityQueue();
                    break;
                case "2":
                    ManageQueue();
                    break;
                case "3":
                    ManageStack();
                    break;
                case "0":
                    Console.WriteLine("Выход из программы...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void ManagePriorityQueue()
    {
        var pq = new PriorityQueue<string>();

        while (true)
        {
            Console.WriteLine("\n--- Управление приоритетной очередью ---");
            Console.WriteLine("1. Добавить элемент");
            Console.WriteLine("2. Извлечь элемент");
            Console.WriteLine("3. Показать очередь");
            Console.WriteLine("4. Найти по приоритету");
            Console.WriteLine("5. Удалить элемент");
            Console.WriteLine("6. Удалить все элементы с одинаковым значением");
            Console.WriteLine("7. Изменить приоритет элемента");
            Console.WriteLine("8. Показать первый элемент");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите элемент: ");
                    string item = Console.ReadLine();
                    Console.Write("Введите приоритет: ");
                    if (int.TryParse(Console.ReadLine(), out int priority))
                    {
                        pq.Enqueue(item, priority);
                        Console.WriteLine("Элемент добавлен!");
                    }
                    else
                    {
                        Console.WriteLine("Неверный приоритет!");
                    }
                    break;

                case "2":
                    try
                    {
                        string dequeued = pq.Dequeue();
                        Console.WriteLine($"Извлечен: {dequeued}");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Очередь пуста!");
                    }
                    break;

                case "3":
                    pq.Display();
                    break;

                case "4":
                    Console.Write("Введите приоритет для поиска: ");
                    if (int.TryParse(Console.ReadLine(), out int searchPriority))
                    {
                        var found = pq.FindByPriority(searchPriority);
                        if (found.Count > 0)
                            Console.WriteLine($"Найдено: {string.Join(", ", found)}");
                        else
                            Console.WriteLine("Элементы с таким приоритетом не найдены");
                    }
                    else
                    {
                        Console.WriteLine("Неверный приоритет!");
                    }
                    break;

                case "5":
                    Console.Write("Введите элемент для удаления: ");
                    string itemToRemove = Console.ReadLine();
                    if (pq.Remove(itemToRemove))
                        Console.WriteLine("Элемент удален!");
                    else
                        Console.WriteLine("Элемент не найден!");
                    break;

                case "6":
                    Console.Write("Введите элемент для удаления всех копий: ");
                    string itemToRemoveAll = Console.ReadLine();
                    int removedCount = pq.RemoveAll(itemToRemoveAll);
                    if (removedCount > 0)
                        Console.WriteLine($"Удалено {removedCount} элементов!");
                    else
                        Console.WriteLine("Элементы не найдены!");
                    break;

                case "7":
                    Console.Write("Введите элемент для изменения приоритета: ");
                    string itemToChange = Console.ReadLine();
                    Console.Write("Введите новый приоритет: ");
                    if (int.TryParse(Console.ReadLine(), out int newPriority))
                    {
                        if (pq.ChangePriority(itemToChange, newPriority))
                            Console.WriteLine("Приоритет изменен!");
                        else
                            Console.WriteLine("Элемент не найден!");
                    }
                    else
                    {
                        Console.WriteLine("Неверный приоритет!");
                    }
                    break;

                case "8":
                    try
                    {
                        string first = pq.Peek();
                        Console.WriteLine($"Первый элемент: {first}");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Очередь пуста!");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void ManageQueue()
    {
        var queue = new CustomQueue<string>();

        while (true)
        {
            Console.WriteLine("\n--- Управление очередью ---");
            Console.WriteLine("1. Добавить элемент");
            Console.WriteLine("2. Извлечь элемент");
            Console.WriteLine("3. Показать очередь");
            Console.WriteLine("4. Проверить наличие элемента");
            Console.WriteLine("5. Удалить элемент");
            Console.WriteLine("6. Показать первый элемент");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите элемент: ");
                    string item = Console.ReadLine();
                    queue.Enqueue(item);
                    Console.WriteLine("Элемент добавлен!");
                    break;

                case "2":
                    try
                    {
                        string dequeued = queue.Dequeue();
                        Console.WriteLine($"Извлечен: {dequeued}");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Очередь пуста!");
                    }
                    break;

                case "3":
                    queue.Display();
                    break;

                case "4":
                    Console.Write("Введите элемент для поиска: ");
                    string searchItem = Console.ReadLine();
                    Console.WriteLine($"Элемент найден: {queue.Contains(searchItem)}");
                    break;

                case "5":
                    Console.Write("Введите элемент для удаления: ");
                    string itemToRemove = Console.ReadLine();
                    if (queue.Remove(itemToRemove))
                        Console.WriteLine("Элемент удален!");
                    else
                        Console.WriteLine("Элемент не найден!");
                    break;

                case "6":
                    try
                    {
                        string first = queue.Peek();
                        Console.WriteLine($"Первый элемент: {first}");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Очередь пуста!");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void ManageStack()
    {
        var stack = new CustomStack<string>();

        while (true)
        {
            Console.WriteLine("\n--- Управление стеком ---");
            Console.WriteLine("1. Добавить элемент");
            Console.WriteLine("2. Извлечь элемент");
            Console.WriteLine("3. Показать стек");
            Console.WriteLine("4. Проверить наличие элемента");
            Console.WriteLine("5. Удалить элемент");
            Console.WriteLine("6. Показать верхний элемент");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите элемент: ");
                    string item = Console.ReadLine();
                    stack.Push(item);
                    Console.WriteLine("Элемент добавлен!");
                    break;

                case "2":
                    try
                    {
                        string popped = stack.Pop();
                        Console.WriteLine($"Извлечен: {popped}");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Стек пуст!");
                    }
                    break;

                case "3":
                    stack.Display();
                    break;

                case "4":
                    Console.Write("Введите элемент для поиска: ");
                    string searchItem = Console.ReadLine();
                    Console.WriteLine($"Элемент найден: {stack.Contains(searchItem)}");
                    break;

                case "5":
                    Console.Write("Введите элемент для удаления: ");
                    string itemToRemove = Console.ReadLine();
                    if (stack.Remove(itemToRemove))
                        Console.WriteLine("Элемент удален!");
                    else
                        Console.WriteLine("Элемент не найден!");
                    break;

                case "6":
                    try
                    {
                        string top = stack.Peek();
                        Console.WriteLine($"Верхний элемент: {top}");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Стек пуст!");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
}