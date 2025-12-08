namespace op_homework_linked_list;
using System;
using System.Collections;



public class SimpleList : IList
{
    private object[] _contents = new object[8];
    private int _count;

    public SimpleList()
    {
        _count = 0;
    }

    // IList Members
    public int Add(object value)
    {
        if (_count < _contents.Length)
        {
            _contents[_count] = value;
            _count++;

            return (_count - 1);
        }

        return -1;
    }

    public void Clear()
    {
        _count = 0;
    }

    public bool Contains(object value)
    {
        for (int i = 0; i < Count; i++)
        {
            if (_contents[i] == value)
            {
                return true;
            }
        }
        return false;
    }

    public int IndexOf(object value)
    {
        for (int i = 0; i < Count; i++)
        {
            if (_contents[i] == value)
            {
                return i;
            }
        }
        return -1;
    }

    public void Insert(int index, object value)
    {
        if ((_count + 1 <= _contents.Length) && (index < Count) && (index >= 0))
        {
            _count++;

            for (int i = Count - 1; i > index; i--)
            {
                _contents[i] = _contents[i - 1];
            }
            _contents[index] = value;
        }
    }

    public bool IsFixedSize
    {
        get
        {
            return true;
        }
    }

    public bool IsReadOnly
    {
        get
        {
            return false;
        }
    }

    public void Remove(object value)
    {
        RemoveAt(IndexOf(value));
    }

    public void RemoveAt(int index)
    {
        if ((index >= 0) && (index < Count))
        {
            for (int i = index; i < Count - 1; i++)
            {
                _contents[i] = _contents[i + 1];
            }
            _count--;
        }
    }

    public object this[int index]
    {
        get
        {
            return _contents[index];
        }
        set
        {
            _contents[index] = value;
        }
    }

    // ICollection members.

    public void CopyTo(Array array, int index)
    {
        for (int i = 0; i < Count; i++)
        {
            array.SetValue(_contents[i], index++);
        }
    }

    public int Count
    {
        get
        {
            return _count;
        }
    }

    public bool IsSynchronized
    {
        get
        {
            return false;
        }
    }

    // Return the current instance since the underlying store is not
    // publicly available.
    public object SyncRoot
    {
        get
        {
            return this;
        }
    }

    // IEnumerable Members

    public IEnumerator GetEnumerator()
    {
        // Refer to the IEnumerator documentation for an example of
        // implementing an enumerator.
        throw new NotImplementedException("The method or operation is not implemented.");
    }

    public void PrintContents()
    {
        Console.WriteLine($"List has {_count} elements.");
        Console.Write("List contents:");
        for (int i = 0; i < Count; i++)
        {
            Console.Write($" {_contents[i]}");
        }
        Console.WriteLine();
    }
}

// This code produces output similar to the following:
// Populate the List:
// List has a capacity of 8 and currently has 8 elements.
// List contents: one two three four five six seven eight
//
// Remove elements from the list:
// List has a capacity of 8 and currently has 6 elements.
// List contents: one two three four five seven
//
// Add an element to the end of the list:
// List has a capacity of 8 and currently has 7 elements.
// List contents: one two three four five seven nine
//
// Insert an element into the middle of the list:
// List has a capacity of 8 and currently has 8 elements.
// List contents: one two three four number five seven nine
//
// Check for specific elements in the list:
// List contains "three": True
// List contains "ten": False



/// <summary>
/// Односвязный список с элементами обобщённого типа.
/// 
/// Параметр <typeparamref name="T"/> обозначает тип значений,
/// которые будут храниться в списке.
/// Например:
/// - LinkedList<int>  — список целых чисел
/// - LinkedList<string> — список строк
/// - LinkedList<MyClass> — список объектов пользовательского класса
/// </summary>
public class MyLinkedList<T>: IComparable<MyLinkedList<T>>, ICloneable
{
    // Внутренний узел списка
    private class Node
    {
        public T Value { get; set; }
        public Node? Next { get; set; }

        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }

    private Node? head;

    /// <summary>
    /// Добавить элемент в конец списка.
    /// Если список пустой – новый узел становится head.
    /// Если не пустой – в цикле (или рекурсией) пройти по Next до конца и добавить там новый узел.
    /// </summary>
    public void Add(T item)
    {
        if (head == null)
        {
            head = new Node(item);
            return;
        }
        var current = head;
        while (current.Next != null)
        {
            current = current.Next;
        }

        current.Next = new Node(item);
    }

    public void Insert(int index, T item)
    {

        var current = head;
        if (index == 0)
        {
            head = new Node(item);
            head.Next = current;
        }
        if (index < 0 || current == null)
        {
            throw new IndexOutOfRangeException();
        }
        for (int i = 1; i < index; i++)
        {
            current = current.Next;
            if (current == null)
            {
                throw new IndexOutOfRangeException();
            }
        }
        var newNode = new Node(item);
        newNode.Next = current.Next;
        current.Next = newNode;
    }
    
    public bool Contains(T item)
    {
        Node? current = head;
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, item))
            {
                return true;
            }
            current = current.Next;
        }
        return false;
    }
    
    /// <summary>
    /// Удалить первый найденный элемент по значению.
    /// Если элемент найден – удалить и вернуть true.
    /// Если элемента нет – вернуть false.
    /// </summary>
    public bool Remove(T item)
    {
        var current = head;
        if (current == null)
        {
            return false;
        }
        if (EqualityComparer<T>.Default.Equals(current.Value, item))
        {
            head = current.Next;
            return true;
        }

        var prev = head;
        while (current.Next != null)
        {
            current = current.Next;
            if (EqualityComparer<T>.Default.Equals(current.Value, item))
            {
                prev.Next = current.Next;
                return true;
            }

            prev = current;
        }

        return false;
    }

    /// <summary>
    /// Вернуть элемент по индексу (0-based).
    /// Пройти по цепочке Next, пока не дойдём до нужного индекса.
    /// Если индекс за пределами списка – выбросить ArgumentOutOfRangeException.
    /// </summary>
    public T Get(int index)
    {
        if (index >= Count() || index < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        Node? current = head;
        for (int i = 0; i < index; i++)
        {
            current = current.Next;
        }

        return current.Value;
    }

    /// <summary>
    /// Подсчитать количество элементов в списке.
    /// Пройти по цепочке Next от head до конца, увеличивая счётчик.
    /// Вернуть количество.
    /// </summary>
    public int Count()
    {
        int count = 0;
        Node? current = head;
        while (current != null)
        {
            current = current.Next;
            count++;
        }

        return count;
    }

    /// <summary>
    /// Очистить список.
    /// Достаточно обнулить head, тогда вся цепочка узлов будет недоступна и сборщик мусора освободит память.
    /// </summary>
    public void Clear()
    {
        head = null;
    }

    public void PrintContents()
    {
        Console.WriteLine($"List has {Count()} elements.");
        Console.Write("List contents:");
        Node? current = head;
        while (current != null)
        {
            Console.Write($" {current.Value}");
            current = current.Next;
        }
        Console.WriteLine();
    }

    public int CompareTo(MyLinkedList<T>? other)
    {
        if (other == null)
        {
            return 1;
        }
        return Count().CompareTo(other.Count());
    }


    public object Clone()
    {
        MyLinkedList<T> newList = new MyLinkedList<T>();
        var current = head;
        while (current != null)
        {
            newList.Add(current.Value);
            current = current.Next;
        }
        return newList;
    }
    public void Sort(IComparer<T> comparer)
    {
        if (head == null || head.Next == null)
            return;

        head = MergeSort(head, comparer);
    }

    private Node? MergeSort(Node? start, IComparer<T> comparer)
    {
        if (start == null || start.Next == null)
            return start;
        Node? middle = GetMiddle(start);
        Node? nextOfMiddle = middle.Next;
        middle.Next = null;
        Node? left = MergeSort(start, comparer);
        Node? right = MergeSort(nextOfMiddle, comparer);
        return Merge(left, right, comparer);
    }

    private Node? Merge(Node? left, Node? right, IComparer<T> comparer)
    {
        Node? result;
        if (left == null)
            return right;
        if (right == null)
            return left;
        if (comparer.Compare(left.Value, right.Value) <= 0)
        {
            result = left;
            result.Next = Merge(left.Next, right, comparer);
        }
        else
        {
            result = right;
            result.Next = Merge(left, right.Next, comparer);
        }
        return result;
    }

    private Node? GetMiddle(Node? start)
    {
        if (start == null)
            return start;
        Node? slow = start;
        Node? fast = start.Next;
        while (fast != null)
        {
            fast = fast.Next;
            if (fast != null)
            {
                slow = slow.Next;
                fast = fast.Next;
            }
        }
        return slow;
    }
}
