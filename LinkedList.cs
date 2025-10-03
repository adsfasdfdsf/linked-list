using System;

namespace Program
{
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
    public class LinkedList<T>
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
    }
}
