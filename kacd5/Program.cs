using System;
using System.Collections.Generic;

namespace kacd5
{
    public enum HeapType
    {
        MinHeap,
        MaxHeap
    }

    public class Heap
    {
        private List<int> _elements;
        private readonly HeapType _heapType;

        public int Count => _elements.Count;
        public bool IsEmpty => _elements.Count == 0;

        // Конструктор, принимающий массив элементов и создающий из них кучу
        public Heap(int[] items, HeapType heapType = HeapType.MaxHeap)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items), "Массив не может быть пустым.");

            _heapType = heapType;
            _elements = new List<int>(items);
            BuildHeap();
        }

        // Конструктор для пустой кучи
        public Heap(HeapType heapType = HeapType.MaxHeap)
        {
            _heapType = heapType;
            _elements = new List<int>();
        }

        // Метод для нахождения максимума/минимума без удаления
        public int Peek()
        {
            if (_elements.Count == 0)
                throw new InvalidOperationException("Куча пуста");
            return _elements[0];
        }

        // Метод для удаления и возврата максимума/минимума
        public int ExtractTop()
        {
            if (_elements.Count == 0)
                throw new InvalidOperationException("Куча пуста");

            int top = _elements[0];
            _elements[0] = _elements[_elements.Count - 1];
            _elements.RemoveAt(_elements.Count - 1);

            if (_elements.Count > 0)
                SiftDown(0);

            return top;
        }

        // Метод для добавления нового элемента
        public void Add(int element)
        {
            _elements.Add(element);
            SiftUp(_elements.Count - 1);
        }

        // Метод для обновления ключа (увеличение для max-heap, уменьшение для min-heap)
        public void UpdateKey(int index, int newValue)
        {
            if (index < 0 || index >= _elements.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "индекс не подходит");

            int oldValue = _elements[index];
            int cmp = newValue.CompareTo(oldValue);

            // Проверка корректности операции для типа кучи
            if (_heapType == HeapType.MaxHeap && cmp < 0)
                throw new InvalidOperationException("Для max-heap новое значение должно быть больше или равно текущему значению");

            if (_heapType == HeapType.MinHeap && cmp > 0)
                throw new InvalidOperationException("Для min-heap новое значение должно быть меньше или равно текущему значению");

            _elements[index] = newValue;

            // Определяем направление восстановления свойства кучи
            if (_heapType == HeapType.MaxHeap && cmp > 0)
            {
                SiftUp(index); // Увеличили ключ - поднимаем вверх
            }
            else if (_heapType == HeapType.MinHeap && cmp < 0)
            {
                SiftUp(index); // Уменьшили ключ - поднимаем вверх
            }
            else
            {
                SiftDown(index); // В противном случае опускаем вниз
            }
        }

        // Метод для слияния с другой кучей
        public Heap Merge(Heap other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other), "Куча не может быть пуста");

            if (this._heapType != other._heapType)
                throw new InvalidOperationException("Невозможно соединить кучи разных типов.");

            var mergedElements = new int[this.Count + other.Count];
            this._elements.CopyTo(mergedElements, 0);
            other._elements.CopyTo(mergedElements, this.Count);

            return new Heap(mergedElements, _heapType);
        }

        private void BuildHeap()
        {
            for (int i = Parent(Count - 1); i >= 0; i--)
                SiftDown(i);
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = Parent(index);
                if (Compare(_elements[index], _elements[parent]) > 0)
                {
                    Swap(index, parent);
                    index = parent;
                }
                else break;
            }
        }

        private void SiftDown(int index)
        {
            int size = _elements.Count;
            while (true)
            {
                int left = LeftChild(index);
                int right = RightChild(index);
                int target = index;

                if (left < size && Compare(_elements[left], _elements[target]) > 0)
                    target = left;
                if (right < size && Compare(_elements[right], _elements[target]) > 0)
                    target = right;

                if (target == index)
                    break;

                Swap(index, target);
                index = target;
            }
        }

        private int Compare(int a, int b)
        {
            return _heapType == HeapType.MaxHeap ? a.CompareTo(b) : b.CompareTo(a);
        }

        private void Swap(int i, int j)
        {
            int temp = _elements[i];
            _elements[i] = _elements[j];
            _elements[j] = temp;
        }

        private int Parent(int i) => (i - 1) / 2;
        private int LeftChild(int i) => 2 * i + 1;
        private int RightChild(int i) => 2 * i + 2;

        // Метод для вывода кучи (для отладки)
        public void PrintHeap()
        {
            Console.WriteLine(string.Join(", ", _elements));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                int[] arr = { 100, 19, 36, 17, 3, 25, 1, 2, 7 };
                var maxHeap = new Heap(arr, HeapType.MaxHeap);
                maxHeap.PrintHeap();

                Console.WriteLine($"Максимум: {maxHeap.Peek()}");

                maxHeap.Add(120);
                Console.WriteLine("После добавления 120:");
                maxHeap.PrintHeap();
                Console.WriteLine($"Максимум: {maxHeap.Peek()}");

                Console.WriteLine($"Извлечённый максимум: {maxHeap.ExtractTop()}");
                Console.WriteLine($"После извлечения:");
                maxHeap.PrintHeap();
                Console.WriteLine($"Новый максимум: {maxHeap.Peek()}");

                maxHeap.UpdateKey(3, 80);
                Console.WriteLine($"После увеличения ключа (индекс 3 -> 80):");
                maxHeap.PrintHeap();

                var minHeap = new Heap(new int[] { 100, 19, 36, 17, 3, 25, 1, 2, 7 }, HeapType.MinHeap);
                minHeap.PrintHeap();
                Console.WriteLine($"Минимум в min-куче: {minHeap.Peek()}");

                minHeap.UpdateKey(1, 1);
                Console.WriteLine($"После уменьшения ключа (индекс 1 -> 1):");
                minHeap.PrintHeap();

                var mergedHeap = maxHeap.Merge(new Heap(new int[] { 150, 200 }, HeapType.MaxHeap));
                Console.WriteLine("Объединённая куча:");
                mergedHeap.PrintHeap();
                Console.WriteLine($"Максимум в объединённой куче: {mergedHeap.Peek()}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($" ошибка: {ex.Message}");
            }
        }
    }
}