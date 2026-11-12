namespace Source.Structures.SinglyLinkedList
{
    public partial class SinglyLinkedList<T>
    {
        private Node<T> GetNodeAt(int index)
        {
            Node<T> currentNode = _head!;
            for (int i = 0; i < index; i++)
            {
                currentNode = currentNode.Next!;
            }
            return currentNode;
        }

        private Node<T> GetNodeAt(int index, out Node<T> previousNode)
        {
            Node<T> currentNode = _head!;
            previousNode = null!;

            for (int i = 0; i < index; i++)
            {
                previousNode = currentNode;
                currentNode = currentNode.Next!;
            }

            return currentNode;
        }
        private Node<T> GetLastNode()
        {
            Node<T> current = _head!;
            while (current.Next != null)
                current = current.Next;
            return current;
        }
        private Node<T> GetLastNode(out Node<T> previousNode)
        {
            Node<T> currentNode = _head!;
            previousNode = null!;

            while (currentNode.Next != null)
            {
                previousNode = currentNode;
                currentNode = currentNode.Next;
            }

            return currentNode;
        }
    }
    
}
