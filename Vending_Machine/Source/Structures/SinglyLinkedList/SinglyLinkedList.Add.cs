namespace Source.Structures.SinglyLinkedList
{
    public partial class SinglyLinkedList<T>
    {
        public void AddFirst(T item)
        {
            Node<T> newNode = new Node<T>(item);
            newNode.Next = _head;
            _head = newNode;
            Count++;
        }

        public void AddLast(T item)
        {
            Node<T> newNode = new Node<T>(item);

            if (_head == null)
            {
                _head = newNode;
            }
            else
            {
                Node<T> lastNode = GetLastNode();
                lastNode.Next= newNode;
            }

            Count++;
        }

        public void AddAt(int index, T item)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    "Insert() : 유효하지 않은 인덱스");
            }
            
            if (index == 0)
            {
                AddFirst(item);
            }
            else
            {
                Node<T> newNode = new Node<T>(item);
                Node<T>? previousNode = GetNodeAt((index-1));

                newNode.Next = previousNode.Next;
                previousNode.Next = newNode;
                Count++;
            }
        }

        public bool TryAddAt(int index, T item)
        {
            try
            {
                AddAt(index, item);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
