namespace Source.Structures.SinglyLinkedList
{
    public partial class SinglyLinkedList<T>
    {
        public T RemoveFirst()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("RemoveFirst() : List is Empty");
            }

            Node<T> removedNode = _head;
            _head = _head.Next;
            Count--;

            return removedNode.Data;
        }

        public bool TryRemoveFirst(out T value)
        {
            try
            {
                value = RemoveFirst();
                return true;
            }
            catch (Exception)
            {
                value = default!;
                return false;
            }
        }

        public T RemoveLast()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("RemoveLast() : List is Empty");
            }

            Node<T> currentNode;
            Node<T>? previousNode;

            currentNode = GetLastNode(out previousNode);

            if (previousNode == null)
            {
                _head = null;
            }
            else
            {
                previousNode.Next = null;
            }

            Count--;

            return currentNode.Data;
        }

        public bool TryRemoveLast(out T value)
        {
            try
            {
                value = RemoveLast();
                return true;
            }
            catch (Exception)
            {
                value = default!;
                return false;
            }
        }

        public T Remove(T item)
        {
            if (_head == null)
            {
                throw new InvalidOperationException("Remove() : List is Empty");
            }

            Node<T> returnNode;

            if (_comparer.Equals(_head.Data, item))
            {
                returnNode = _head;
                _head = _head.Next;
                Count--;
                return returnNode.Data;
            }

            Node<T> previousNode = _head;
            Node<T> currentNode = _head.Next!;

            while (currentNode != null)
            {
                if (_comparer.Equals(currentNode.Data, item))
                {
                    previousNode.Next = currentNode.Next;
                    returnNode = currentNode;
                    Count--;
                    return returnNode.Data;
                }

                previousNode = currentNode;
                currentNode = currentNode.Next!;
            }

            throw new ArgumentException($"Remove() : 해당 데이터가 리스트에 없음 - {item}");
        }

        public bool TryRemove(T item, out T value)
        {
            try
            {
                value = Remove(item);
                return true;
            }
            catch (Exception)
            {
                value = default!;
                return false;
            }
        }

        public T RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    "RemoveAt() : 유효하지 않은 인덱스");
            }

            if (index == 0)
            {
                return RemoveFirst();
            }

            Node<T> returnNode;
            Node<T> previousNode;
            Node<T> currentNode = GetNodeAt(index, out previousNode);

            previousNode.Next = currentNode.Next;
            returnNode = currentNode;
            Count--;
            return returnNode.Data;
        }

        public bool TryRemoveAt(int index)
        {
            try
            {
                RemoveAt(index);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
