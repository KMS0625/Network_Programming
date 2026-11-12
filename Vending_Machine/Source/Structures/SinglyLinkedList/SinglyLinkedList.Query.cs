namespace Source.Structures.SinglyLinkedList
{
    public partial class SinglyLinkedList<T>
    {
        public bool IsEmpty()
        {
            return _head == null;
        }
        public int IndexOf(T item)
        {
            if (_head == null)
            {
                return -1;
            }
            Node<T> currentNode = _head;
            int index = 0;

            while (currentNode != null)
            {
                if (_comparer.Equals(currentNode.Data, item))
                    return index;

                currentNode = currentNode.Next!;
                index++;
            }

            return -1; // 없으면 -1
        }

        public bool Contains(T item)
        {
            return (IndexOf(item) != -1);
        }

        public T GetAt(int index)
        {
            if (_head == null)
                throw new InvalidOperationException("GetAt() : List is Empty");

            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"GetAt() : 유효하지 않은 인덱스 - {index}");

            Node<T> currentNode = _head;

            for (int i = 0; i < index; i++)
                currentNode = currentNode.Next!;

            return currentNode.Data;
        }

        public bool TryGetAt(int index, out T value)
        {
            try
            {
                value = GetAt(index);
                return true;
            }
            catch (Exception)
            {
                value = default!;
                return false;
            }
        }
    }
}
